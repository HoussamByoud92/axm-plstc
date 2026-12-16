using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace InternalPortal
{
    public partial class AfficherPDF : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)

        {

            var user = Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as DataAccess.User;
            if (user == null || !user.IsActive) throw new HttpException(403, "Acces refuse.");
            try

            {
                byte[] buffer = (byte[])Session["buffer"];

                var filename = Session["filename"].ToString();

                Response.Clear();

                Response.ContentType = "application/pdf";

                Response.Headers.Set("X-Content-Type-Options", "nosniff");
                Response.Cache.SetNoStore();
                Response.AppendHeader("Content-Disposition", SecureDocuments.Disposition(filename + ".pdf", true));

                Response.BufferOutput = true;

                Response.AddHeader("Content-Length", buffer.Length.ToString());

                Response.BinaryWrite(buffer);

                Response.End();

            }

            catch (Exception ex)
            {

                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Init", ex);
                Console.WriteLine("to console: " + ex);
                return;

            }

        }
    }
}