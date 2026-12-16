using Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace DeclarantPortal
{
    public partial class Download : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Refresh();
            }
            RegisterPostbackControls();
        }

        protected void Refresh()
        {
            using (var u = new UtilitiesClass())
            {
                var documents = u.GetDocumentsToDownload();
                GridView_ToDownload.DataSource = documents;
                GridView_ToDownload.DataBind();
            }
        }

        protected void GridView_ToDownload_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (!e.CommandName.Equals("Download", StringComparison.InvariantCultureIgnoreCase)) return;
                var pathOnServer = e.CommandArgument.ToString();
              

                if (File.Exists(pathOnServer))
                {
                    this.Page.DownloadDocument(pathOnServer);
                }
                else
                {
                    ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Ce document n'existe pas", Enumerations.PopupImage.Error);
                }

            }
            catch (System.Threading.ThreadAbortException ex)
            {

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_RowCommand", ex);
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        private void RegisterPostbackControls()
        {
            for (var i = 0; i < GridView_ToDownload.Rows.Count; i++)
            {
                if (GridView_ToDownload.Rows[i].FindControl("LinkButton_Download") is LinkButton linkButtonDownload) ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(linkButtonDownload);
            }
        }
        protected override void InitializeCulture()
        {
            CultureInfo ci = new CultureInfo(Session["Lang"] != null ? Session["Lang"].ToString() : "fr-FR", false);
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;
            base.InitializeCulture();
        }
    }
}