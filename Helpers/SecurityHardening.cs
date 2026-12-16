using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Threading;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Web;
using System.Web.SessionState;

namespace Helpers
{
    // Local worker protection. For a web farm, replace with an atomic shared store.
    public static class LoginProtection
    {
        private sealed class Window { public DateTime Until; public int Count; }
        private static readonly object Sync = new object();
        private static readonly Dictionary<string, Window> Windows = new Dictionary<string, Window>();
        private static DateTime nextCleanup = DateTime.MinValue;
        public static bool TryAttempt(string account, string ip)
        {
            var now = DateTime.UtcNow;
            var keys = new[] { "account:" + (account ?? "").Trim().ToUpperInvariant(), "ip:" + (ip ?? "unknown") };
            lock (Sync)
            {
                if (now >= nextCleanup)
                {
                    foreach (var key in Windows.Where(x => x.Value.Until <= now).Select(x => x.Key).ToArray()) Windows.Remove(key);
                    nextCleanup = now.AddMinutes(1);
                }
                if (Windows.Count >= 50000) return false;
                var limits = new[] { 5, 30 };
                for (int i = 0; i < keys.Length; i++)
                {
                    Window w;
                    if (!Windows.TryGetValue(keys[i], out w) || w.Until <= now)
                        Windows[keys[i]] = new Window { Until = now.AddMinutes(15) };
                    if (Windows[keys[i]].Count >= limits[i]) return false;
                }
                foreach (var key in keys) Windows[key].Count++;
                return true;
            }
        }
        private const string Challenge = "SI.Security.Captcha";
        public static bool VerifyCaptcha(HttpSessionState session, string input)
        {
            var expected = session[Challenge] as string;
            var expiry = session[Challenge + ".expiry"] as DateTime?;
            session.Remove(Challenge); session.Remove(Challenge + ".expiry");
            return expected != null && expiry.HasValue && expiry.Value > DateTime.UtcNow &&
                String.Equals(expected, (input ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
        }
        public static string NewCaptcha(HttpSessionState session)
        {
            const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var random = new byte[48];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(random);
            var answer = new string(random.Take(6).Select(b => alphabet[b % alphabet.Length]).ToArray());
            session[Challenge] = answer; session[Challenge + ".expiry"] = DateTime.UtcNow.AddMinutes(5);
            using (var bitmap = new Bitmap(220, 65))
            using (var g = Graphics.FromImage(bitmap))
            using (var font = new Font("Arial", 24, FontStyle.Bold))
            using (var pen = new Pen(Color.SlateGray, 1))
            using (var memory = new MemoryStream())
            {
                g.Clear(Color.WhiteSmoke);
                for (int i = 0; i < 6; i++)
                {
                    g.TranslateTransform(12 + i * 33, 12 + random[6+i] % 9);
                    g.RotateTransform((random[12+i] % 21) - 10);
                    g.DrawString(answer[i].ToString(), font, Brushes.DarkSlateGray, 0, 0);
                    g.ResetTransform();
                }
                for (int i = 18; i < 46; i += 4)
                    g.DrawLine(pen, random[i] % 220, random[i+1] % 65, random[i+2] % 220, random[i+3] % 65);
                bitmap.Save(memory, ImageFormat.Png);
                return "data:image/png;base64," + Convert.ToBase64String(memory.ToArray());
            }
        }
    }

    public static class SecureDocuments
    {
        public const int MaxBytes = 20 * 1024 * 1024;
        private static readonly Dictionary<string,string> Types = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase) {
            {".pdf","application/pdf"}, {".jpg","image/jpeg"}, {".jpeg","image/jpeg"}, {".png","image/png"},
            {".gif","image/gif"}, {".bmp","image/bmp"}, {".doc","application/msword"},
            {".docx","application/vnd.openxmlformats-officedocument.wordprocessingml.document"} };
        public static string SafeName(string name)
        {
            name = Path.GetFileName(name ?? "");
            if (String.IsNullOrWhiteSpace(name) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                name.Any(c => Char.IsControl(c)) || name.EndsWith(".") || name.EndsWith(" ") || name.Length > 180)
                throw new InvalidDataException("Nom de fichier invalide.");
            return name;
        }
        public static string Disposition(string name, bool inline = false)
        {
            name = SafeName(name);
            var fallback = new string(name.Select(c => c >= 32 && c <= 126 && c != '"' && c != '\\' && c != ';' ? c : '_').ToArray());
            return (inline ? "inline" : "attachment") + "; filename=\"" + fallback + "\"; filename*=UTF-8''" + Uri.EscapeDataString(name);
        }
        private static bool Starts(byte[] data, params byte[] prefix)
        { return data.Length >= prefix.Length && prefix.SequenceEqual(data.Take(prefix.Length)); }
        public static string ValidatedType(string name, byte[] data)
        {
            var ext = Path.GetExtension(name).ToLowerInvariant();
            string type;
            if (!Types.TryGetValue(ext, out type)) throw new InvalidDataException("Format de fichier non autorise.");
            bool valid = false;
            switch (ext)
            {
                case ".pdf": valid = Starts(data, 0x25,0x50,0x44,0x46,0x2d); break;
                case ".jpg": case ".jpeg": valid = Starts(data,0xff,0xd8,0xff); break;
                case ".png": valid = Starts(data,0x89,0x50,0x4e,0x47,0x0d,0x0a,0x1a,0x0a); break;
                case ".gif": valid = Starts(data,71,73,70,56,55,97) || Starts(data,71,73,70,56,57,97); break;
                case ".bmp": valid = Starts(data,66,77); break;
                case ".doc": valid = Starts(data,0xd0,0xcf,0x11,0xe0,0xa1,0xb1,0x1a,0xe1); break;
                case ".docx":
                    if (Starts(data,0x50,0x4b,0x03,0x04))
                    using (var zip = new System.IO.Compression.ZipArchive(new MemoryStream(data), System.IO.Compression.ZipArchiveMode.Read))
                        valid = zip.GetEntry("[Content_Types].xml") != null && zip.GetEntry("word/document.xml") != null &&
                            !zip.Entries.Any(e => e.FullName.EndsWith("vbaProject.bin",StringComparison.OrdinalIgnoreCase)) &&
                            zip.Entries.Count <= 2000 && zip.Entries.Sum(e => e.Length) <= 100L*1024*1024;
                    break;
            }
            if (!valid) throw new InvalidDataException("Contenu incompatible avec le format annonce.");
            return type;
        }
        public static byte[] ReadLimited(Stream stream)
        {
            using (var memory = new MemoryStream())
            {
                var buffer = new byte[8192]; int count;
                while ((count = stream.Read(buffer,0,buffer.Length)) > 0)
                {
                    if (memory.Length + count > MaxBytes) throw new InvalidDataException("Fichier trop volumineux (20 Mio maximum).");
                    memory.Write(buffer,0,count);
                }
                if (memory.Length == 0) throw new InvalidDataException("Fichier vide.");
                return memory.ToArray();
            }
        }
        // Explicit synchronous scan; never accept a missing or ambiguous verdict.
        private static readonly SemaphoreSlim ScanSlots = new SemaphoreSlim(2, 2);
        public static void Scan(string name, byte[] data)
        {
            string folder = null;
            bool acquired = false;
            try
            {
                acquired = ScanSlots.Wait(5000);
                if (!acquired) throw new IOException("Antivirus busy.");
                var profile = ConfigurationManager.AppSettings["Security.KasperskyProfile"];
                var exe = ConfigurationManager.AppSettings["Security.KasperskyExecutable"];
                var root = ConfigurationManager.AppSettings["Security.AntivirusStaging"];
                if (String.IsNullOrWhiteSpace(exe) || !Path.IsPathRooted(exe) || !File.Exists(exe) ||
                    String.IsNullOrWhiteSpace(root) || !Path.IsPathRooted(root) || !Directory.Exists(root))
                    throw new IOException("Antivirus not configured.");
                var isServer = String.Equals(profile, "KSWS", StringComparison.Ordinal);
                var isEndpoint = String.Equals(profile, "KES", StringComparison.Ordinal);
                if ((!isServer && !isEndpoint) || !String.Equals(Path.GetFileName(exe), isServer ? "kavshell.exe" : "avp.com", StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Unknown antivirus profile.");
                var pattern = ConfigurationManager.AppSettings["Security.KesCleanReportPattern"];
                if (isEndpoint && (String.IsNullOrWhiteSpace(pattern) || !pattern.Contains("{FILE}")))
                    throw new IOException("KES clean report contract not configured.");
                root = Path.GetFullPath(root);
                var webRoot = Path.GetFullPath(HttpRuntime.AppDomainAppPath).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                if ((root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar).StartsWith(webRoot, StringComparison.OrdinalIgnoreCase) ||
                    (File.GetAttributes(root) & FileAttributes.ReparsePoint) != 0 || root.Contains("\""))
                    throw new IOException("Unsafe staging directory.");
                folder = Path.Combine(root, Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(folder);
                var file = Path.Combine(folder, "object" + Path.GetExtension(SafeName(name)).ToLowerInvariant());
                var report = Path.Combine(folder, "scan.log");
                using (var stream = new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    stream.Write(data, 0, data.Length);
                var args = isServer
                    ? "SCAN \"" + file + "\" /FA /AI:REPORT /AS:REPORT /NOICHECKER /NOISWIFT /W:\"" + report + "\""
                    : "SCAN \"" + file + "\" /i0 /fa /iChecker=off /iSwift=off /RA:\"" + report + "\"";
                using (var process = new Process())
                {
                    process.StartInfo = new ProcessStartInfo(exe, args) {
                        UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = Path.GetDirectoryName(exe)
                    };
                    if (!process.Start()) throw new IOException("Antivirus start failed.");
                    if (!process.WaitForExit(60000))
                    {
                        try { process.Kill(); process.WaitForExit(3000); } catch (Exception) { }
                        throw new IOException("Antivirus timeout.");
                    }
                    if (process.ExitCode != 0) throw new IOException("Antivirus rejected scan (" + process.ExitCode + ").");
                }
                if (!File.Exists(report) || new FileInfo(report).Length == 0 || new FileInfo(report).Length > 1024 * 1024)
                    throw new IOException("Missing or invalid antivirus report.");
                if (isEndpoint)
                {
                    // Entire report must match an administrator-validated clean, completed, single-file scan contract.
                    // No permissive default. {FILE} binds the verdict to this unique staging object.
                    var regex = new Regex(@"\A(?:" + pattern.Replace("{FILE}", Regex.Escape(file)) + @")\z", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
                    if (!regex.IsMatch(File.ReadAllText(report))) throw new IOException("Unverified KES verdict.");
                }
                // Real-time protection may delete/quarantine a file even when the on-demand task returns success.
                if (!File.Exists(file) || new FileInfo(file).Length != data.Length || !File.ReadAllBytes(file).SequenceEqual(data))
                    throw new IOException("Scanned object missing or changed.");
            }
            catch (Exception ex)
            {
                Trace.TraceWarning("SI Plastique antivirus refused: {0}", ex.GetType().Name);
                throw new InvalidDataException("Controle antivirus impossible ou fichier refuse.", ex);
            }
            finally
            {
                if (folder != null)
                    try { Directory.Delete(folder, true); } catch (Exception) { Trace.TraceWarning("SI Plastique: antivirus staging cleanup failed."); }
                if (acquired) ScanSlots.Release();
            }
        }
        public static string Store(string name, byte[] data, string repository)
        {
            name=SafeName(name);
            if (data==null || data.Length==0 || data.Length>MaxBytes) throw new InvalidDataException("Taille de fichier invalide.");
            ValidatedType(name,data); Scan(name,data);
            var folder=Path.Combine(repository,Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
            var path=Path.Combine(folder,name);
            using (var file=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)) file.Write(data,0,data.Length);
            return path;
        }
        public static void Send(string name, byte[] data)
        {
            name=SafeName(name);
            if(data==null || data.Length==0 || data.Length>MaxBytes) throw new InvalidDataException("Taille de fichier invalide.");
            var mime=ValidatedType(name,data); Scan(name,data);
            var r=HttpContext.Current.Response;
            r.Clear(); r.ContentType=mime;
            r.Cache.SetCacheability(HttpCacheability.NoCache); r.Cache.SetNoStore();
            r.Headers.Set("X-Content-Type-Options","nosniff");
            r.AddHeader("Content-Disposition",Disposition(name));
            r.AddHeader("Content-Length",data.Length.ToString(System.Globalization.CultureInfo.InvariantCulture));
            r.BinaryWrite(data); r.Flush(); r.End();
        }
    }
}
