using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.ActivityDeclaration.Parameters
{
    public partial class DownloadsList : System.Web.UI.Page
    {
        public List<DocumentsToDownload> DocumentsViewState
        {
            get
            {
                if (Session["DocumentsViewState"] == null) Session["DocumentsViewState"] = new List<DocumentsToDownload>();
                return Session["DocumentsViewState"] as List<DocumentsToDownload>;
            }
            set => Session["DocumentsViewState"] = value;
        }

        public List<DocumentsToDownload> DocumentsViewStateTemporary
        {
            get
            {
                if (ViewState["DocumentsViewStateTemporary"] == null) ViewState["DocumentsViewStateTemporary"] = new List<DocumentsToDownload>();
                return ViewState["DocumentsViewStateTemporary"] as List<DocumentsToDownload>;
            }
            set => ViewState["DocumentsViewStateTemporary"] = value;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    Refresh();
                }
                RegisterPostbackControls();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh()
        {
            using (var u = new UtilitiesClass())
            {
                DocumentsViewState = u.GetDocumentsToDownload(true);
                GridView_Documents.DataSource = DocumentsViewState;
                GridView_Documents.DataBind();
                DocumentsViewStateTemporary = DocumentsViewState;
            }
        }



        private void RegisterPostbackControls()
        {
            for (var i = 0; i < GridView_Documents.Rows.Count; i++)
            {
                if (GridView_Documents.Rows[i].FindControl("LinkButton_DownloadDocument") is LinkButton linkButtonDownload) ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(linkButtonDownload);
            }
        }

        protected void GridView_Documents_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            try
            {
                if (e.CommandName.Equals("DeleteDocument", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rowIndex = Convert.ToInt32(e.CommandArgument);
                    using (var u = new UtilitiesClass())
                    {
                        var lnkBtn = (LinkButton)e.CommandSource;
                        var myRow = (GridViewRow)lnkBtn.Parent.Parent;
                        var documentId = Convert.ToInt32(GridView_Documents.DataKeys[myRow.RowIndex].Values[0].ToString());
                        u.removeDocumentToDownload(documentId);
                    }
                    DocumentsViewState.RemoveAt(rowIndex);
                    Refresh();
                }
                else if (e.CommandName.Equals("DownloadDocument", StringComparison.InvariantCultureIgnoreCase))
                {
                    var lnkBtn = (LinkButton)e.CommandSource;
                    var myRow = (GridViewRow)lnkBtn.Parent.Parent;
                    var documentId = GridView_Documents.DataKeys[myRow.RowIndex].Values[0].ToString();
                    var pathOnServer = DocumentsViewState.Where(x => x.Id == Convert.ToInt32(documentId)).FirstOrDefault().PathOnServer;
                 
                    if (File.Exists(pathOnServer))
                    {
                        this.Page.DownloadDocument(pathOnServer);
                    }
                    else
                    {
                        ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Ce document n'existe pas", Enumerations.PopupImage.Error);
                    }
                }
            }
            catch (System.Threading.ThreadAbortException ex)
            {

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Documents_RowCommand", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_NewDocument_Click(object sender, EventArgs e)
        {
            Page.Validate("AddDocument");
            if (!Page.IsValid) return;

            try
            {
                if (FileUpload_Document.HasFile)
                {
                    var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsToDownload.ToString()] as string;
                    var pathOnServer = documentsRepositoryPath;


                    using (var u = new UtilitiesClass())
                    {
                        var document = new DocumentsToDownload
                        {
                            Name = !string.IsNullOrWhiteSpace(TextBox_Desciption.Text) ? TextBox_Desciption.Text : FileUpload_Document.PostedFile.FileName,
                            PathOnServer = HelperClass.UploadDocumentToDownload(FileUpload_Document.PostedFile, pathOnServer),
                            ForEveryone = true
                        };
                        DocumentsViewState.Add(document);
                        u.AddDocumentToDownload(document);
                    }


                    Refresh();
                    RegisterPostbackControls();
                    TextBox_Desciption.Text = "";
                    FileUpload_Document.Dispose();
                }

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_NewDocument_Click", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
    }
}