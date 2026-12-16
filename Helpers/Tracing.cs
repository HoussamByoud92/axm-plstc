using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers
{
    public static class Tracing
    {
        private static Enumerations.MessageRepositoryTypes? _messagesRepository;
        private static Enumerations.MessageRepositoryTypes MessagesRepository
        {
            get
            {
                if (_messagesRepository == null)
                {
                    _messagesRepository = (Enumerations.MessageRepositoryTypes)Enum.Parse(typeof(Enumerations.MessageRepositoryTypes), ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.MessageRepository.ToString()]);
                }
                return _messagesRepository.Value;
            }
        }

        private static string _logFilePath;
        private static string LogFilePath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_logFilePath))
                {
                    _logFilePath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.LogFilePath.ToString()] as string;
                }
                return _logFilePath;
            }
        }

        private static string _secondaryLogFilePath;
        private static string SecondaryLogFilePath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_secondaryLogFilePath))
                {
                    _secondaryLogFilePath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.SecondaryLogFilePath.ToString()] as string;
                }
                return _secondaryLogFilePath;
            }
        }

        /// <summary>
        /// Save the tracing message to the repositoty specified in the AppSetting in config file > AppSetting > MessageRepository (Possible values File, Events),
        /// </summary>
        /// <param name="traceType">Information levek, can't be null</param>
        /// <param name="message">Can be null</param>
        /// <param name="source">Can be null</param>
        /// <param name="exp">Can be null</param>
        /// <param name="forcedMessageRepository"> Force the application to log to a specific repository, can be null</param>
        public static void Trace(Enumerations.TraceType traceType, string message = null, string source = null, Exception exp = null, Enumerations.MessageRepositoryTypes? forcedMessageRepository = null)
        {
            SaveMessageDispatcher(traceType, message, source, exp, forcedMessageRepository);
        }

        #region private members
        private static void SaveMessageDispatcher(Enumerations.TraceType traceType, string message = null, string source = null, Exception exp = null, Enumerations.MessageRepositoryTypes? forcedMessageRepository = null)
        {
            var task = new Task(() => SaveMessage(traceType, message, source, exp, forcedMessageRepository));
            task.Start();
        }

        private static void SaveMessage(Enumerations.TraceType traceType, string message = null, string source = null, Exception exp = null, Enumerations.MessageRepositoryTypes? forcedMessageRepository = null)
        {

            if (MessagesRepository == Enumerations.MessageRepositoryTypes.File || forcedMessageRepository.HasValue && forcedMessageRepository.Value == Enumerations.MessageRepositoryTypes.File)
            {
                SaveMessageToFile(traceType, message, source, exp);
            }
            if (MessagesRepository == Enumerations.MessageRepositoryTypes.Events || forcedMessageRepository.HasValue && forcedMessageRepository.Value == Enumerations.MessageRepositoryTypes.Events)
            {
                SaveMessageToEvents(traceType, message, source, exp);
            }
        }

        private static void SaveMessageToFile(Enumerations.TraceType traceType, string message = null, string source = null, Exception exp = null)
        {
            try
            {
                StreamWriter w;
                if (traceType == Enumerations.TraceType.Error) w = File.AppendText(LogFilePath);
                else w = File.AppendText(SecondaryLogFilePath);

                w.WriteLine("++++++++++++++++++++++++++" + DateTime.Now + "++++++++++++++++++++++++++++++");
                w.WriteLine("Type : " + traceType);
                w.WriteLine("Source : " + source);
                w.WriteLine("Message : " + message);
                if (exp != null)
                {
                    w.WriteLine("Exception : " + exp);
                    if (exp.InnerException != null) w.WriteLine("Inner Exception : " + exp.InnerException);
                }
                w.WriteLine("--------------------------" + DateTime.Now + "------------------------------");
                w.Close();
            }
            catch
            {
            }

        }

        private static void SaveMessageToEvents(Enumerations.TraceType traceType, string message = null, string source = null, Exception exp = null)
        {
            try
            {
                var finalString = new StringBuilder();
                if (!string.IsNullOrWhiteSpace(message)) finalString.Append("Message : " + message + ".");
                if (!string.IsNullOrWhiteSpace(source)) finalString.Append("Source : " + source + ".");
                if (exp != null) finalString.Append("Exception : " + exp + ".");

                using (var eventLog = new EventLog("Application"))
                {
                    if (!EventLog.SourceExists("Rendez-Vous")) EventLog.CreateEventSource("Rendez-Vous", "Application");

                    eventLog.Source = "Rendez-Vous";
                    switch (traceType)
                    {
                        case Enumerations.TraceType.Information:
                            eventLog.WriteEntry(finalString.ToString(), EventLogEntryType.Information);
                            break;
                        case Enumerations.TraceType.Warning:
                            eventLog.WriteEntry(finalString.ToString(), EventLogEntryType.Warning);
                            break;
                        case Enumerations.TraceType.Error:
                            eventLog.WriteEntry(finalString.ToString(), EventLogEntryType.Error);
                            break;
                    }
                }
            }
            catch
            {
            }

        }
        #endregion private members
    }
}
