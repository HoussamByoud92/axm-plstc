using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;
using DataAccess;
using Helpers;
using System.Configuration;
using System.Resources;
using System.Globalization;
using System.Threading;
using System.Reflection;
using Microsoft.Office.Interop.Word;
using Document = DataAccess.Document;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using System.Drawing;
using System.IO;

namespace DeclarantPortal.UserControls
{
    public partial class DocumentsV2 : System.Web.UI.UserControl
    {

        public List<Document> DocumentsViewState
        {
            get
            {
                if (ViewState["DocumentsViewState"] == null) ViewState["DocumentsViewState"] = new List<Document>();
                return ViewState["DocumentsViewState"] as List<Document>;
            }
            set => ViewState["DocumentsViewState"] = value;
        }

        public bool EditMode
        {
            get
            {
                if (ViewState["EditMode"] == null) ViewState["EditMode"] = false;
                return (bool)ViewState["EditMode"];
            }
            set =>
                //Button_EditControl.Visible = value;
                //Button_SaveControl.Visible = !value;
                //if (!value)
                //{
                //    HiddenField_IdControlEdited.Value = null;
                //}
                ViewState["EditMode"] = value;
        }

        public bool? ForView
        {
            get
            {
                if (ViewState["ForView"] == null || !bool.TryParse(ViewState["ForView"].ToString(), out var forView))
                    return null;
                return forView;
            }
            set => ViewState["ForView"] = value;
        }

        public bool? ForConsumer
        {
            get
            {
                if (ViewState["ForConsumer"] == null || !bool.TryParse(ViewState["ForConsumer"].ToString(), out var forConsumer))
                    return null;
                return forConsumer;
            }
            set => ViewState["ForConsumer"] = value;
        }

        public int? CodeOperatorType
        {
            get
            {
                if (ViewState["CodeOperatorType"] == null || !int.TryParse(ViewState["CodeOperatorType"].ToString(), out var code))
                    return null;
                return code;
            }
            set => ViewState["CodeOperatorType"] = value;
        }

        public bool IsCompany
        {
            get
            {
                if (ViewState["IsCompany"] == null || !bool.TryParse(ViewState["IsCompany"].ToString(), out var code))
                    return true;
                return code;
            }
            set => ViewState["IsCompany"] = value;
        }

        public string lang
        {
            get
            {
                return Session["Lang"] as string;
            }

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    //---Y 17-04-2024

                    if (Request.Url.ToString().Contains("IndustrialPlasticBagsUsers.aspx"))
                    {
                        ShowEngagement.Visible = false;
                    }
                    if (Request.Url.ToString().Contains("Detail.aspx") && Request["Save"] == null)
                    {
                        GridView_Documents.Columns[1].Visible = true;
                        GridView_Documents.Columns[2].Visible = true;
                    }


                    if (Request["Save"] != null)
                    {
                        MakeLinkButton_DeleteDocument();
                    }

                    //----------


                    Refresh();
                    Populate();

                    if (ForView.HasValue && ForView.Value)
                        MakeItReadOnly();


                }
                RegisterPostbackControls();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_NewDocument_Click(object sender, EventArgs e)
        {
            Page.Validate("AddDocument");
            if (!Page.IsValid) return;
            try
            {
                //var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
                var documentsRepositoryTemporaryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryTemporaryPath.ToString()] as string;

                //var documentType = (Enumerations.DocumentTypes)int.Parse(DropDownList_DocumentsType.SelectedValue);

                var document = new Document
                {
                    CodeDocumentType = int.Parse(DropDownList_DocumentsType.SelectedValue),
                    Name = DropDownList_DocumentsType.SelectedItem.Text,
                    PathOnServer = HelperClass.UploadDocument(FileUpload_Document.PostedFile, documentsRepositoryTemporaryPath),
                    CreatedDate = DateTime.Now
                };
                DocumentsViewState.Add(document);
                Refresh();
                Populate();
                RegisterPostbackControls();
                var id = Request.Url.AbsoluteUri.Contains("Detail") ? "tab_1_1_4" : "tab_1_1_3";
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_NewDocument_Click", ex);
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_Documents_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteDocument", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rowIndex = Convert.ToInt32(e.CommandArgument);
                    DocumentsViewState.RemoveAt(rowIndex);
                    Refresh();
                    Populate();
                }
                else if (e.CommandName.Equals("DownloadDocument", StringComparison.InvariantCultureIgnoreCase))
                {
                    var lnkBtn = (LinkButton)e.CommandSource;
                    var myRow = (GridViewRow)lnkBtn.Parent.Parent;
                    var pathOnServer = GridView_Documents.DataKeys[myRow.RowIndex]?.Value.ToString();

                    if (File.Exists(pathOnServer))
                    {
                        this.Page.DownloadDocument(pathOnServer);
                    }
                    else
                    {
                        ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Ce document n'existe pas", Enumerations.PopupImage.Error);
                    }
                }
            }
            catch (System.Threading.ThreadAbortException ex)
            {

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Documents_RowCommand", ex);
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh()
        {
            GridView_Documents.DataSource = DocumentsViewState;
            GridView_Documents.DataBind();
        }

        public void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var documentTypes = ForConsumer.HasValue && ForConsumer.Value ? u.GetDocumentTypeForBagConsumer()
                        : u.GetDocumentTypeByOperatorType(CodeOperatorType.Value);
                if (CodeOperatorType != null)
                {

                    if (CodeOperatorType == (int)Enumerations.OperatorTypes.RawMaterialTransformers ||
                       CodeOperatorType == (int)Enumerations.OperatorTypes.PlasticsRecyclers)
                    {
                        var patente = documentTypes.Where(x => x.ID == (int)Enumerations.DocumentTypes.Patent);
                        var status = documentTypes.Where(x => x.ID == (int)Enumerations.DocumentTypes.Statuts);
                        documentTypes = IsCompany ? documentTypes.Except(patente).ToList()
                            : documentTypes.Except(status).ToList();
                    }

                    DropDownList_DocumentsType.Items.Clear();
                    DropDownList_DocumentsType.DataSource = documentTypes.Where(x => !DocumentsViewState.Select(a => a.CodeDocumentType).Contains(x.ID) //Ajouter les types de documents qui n'existe pas déjà 
                    || (DocumentsViewState.First(b => b.CodeDocumentType == x.ID).IsConforme.HasValue && !DocumentsViewState.First(b => b.CodeDocumentType == x.ID).IsConforme.Value
                    && (DocumentsViewState.Count(b => b.CodeDocumentType == x.ID && b.IsConforme.HasValue && b.IsConforme.Value) == 0)) //Ajouter les types de documents non conformes / et qui n'on aucune occurence conforme
                    && !DocumentsViewState.Where(c => c.ID == 0).Select(a => a.CodeDocumentType).Contains(x.ID));
                }
                else
                {
                    DropDownList_DocumentsType.Items.Clear();
                    DropDownList_DocumentsType.DataSource = documentTypes.Where(x => !DocumentsViewState.Select(a => a.CodeDocumentType).Contains(x.ID)); ;
                }


                DropDownList_DocumentsType.DataTextField = "CompoundName";
                //   DropDownList_DocumentsType.DataTextField = (lang == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
                DropDownList_DocumentsType.DataValueField = "ID";
                DropDownList_DocumentsType.DataBind();
                if ((lang == "fr-FR"))
                    DropDownList_DocumentsType.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
                else
                    DropDownList_DocumentsType.Items.Insert(0, new ListItem("--إختر--", "-1"));


                //DropDownList_DocumentsType.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));

                UpdatePanel_Images.Update();


                //---Y 17-04-2024
                if (Request["Save"] != null)
                {
                    MakeLinkButton_DeleteDocument();
                }
                //----------
            }
        }

        public void RefreshFromPage()
        {
            if (CodeOperatorType == (int)Enumerations.OperatorTypes.RawMaterialTransformers ||
                   CodeOperatorType == (int)Enumerations.OperatorTypes.PlasticsRecyclers)
            {
                var patente = DocumentsViewState.FirstOrDefault(x => x.CodeDocumentType == (int)Enumerations.DocumentTypes.Patent);
                var status = DocumentsViewState.FirstOrDefault(x => x.CodeDocumentType == (int)Enumerations.DocumentTypes.Statuts);
                DocumentsViewState.Remove(IsCompany ? patente : status);
                Refresh();

                UpdatePanel_Images.Update();
            }
        }

        public void MakeItReadOnly()
        {
            div_AddDocument.Visible = false;
            foreach (GridViewRow item in GridView_Documents.Rows)
            {
                if (item.FindControl("LinkButton_DeleteDocument") is LinkButton linkButtonDeleteDocument) linkButtonDeleteDocument.Visible = false;
            }
        }
        //- y 23042024
        public void MakeLinkButton_DeleteDocument()
        {
            div_AddDocument.Visible = true;
            foreach (GridViewRow item in GridView_Documents.Rows)
            {
                if (item.FindControl("LinkButton_DeleteDocument") is LinkButton linkButtonDeleteDocument) linkButtonDeleteDocument.Visible = true;
            }
        }

        private void RegisterPostbackControls()
        {
            for (var i = 0; i < GridView_Documents.Rows.Count; i++)
            {
                if (GridView_Documents.Rows[i].FindControl("LinkButton_DownloadDocument") is LinkButton linkButtonDownload) ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(linkButtonDownload);
            }
            ScriptManager.GetCurrent(this.Page)?.RegisterPostBackControl(LinkButton_commitmentToHonor);
            //ScriptManager.GetCurrent(this.Page)?.RegisterPostBackControl(LinkButton_commitmentToHonor2);
        }

        protected void LinkButton_commitmentToHonor_Click(object sender, EventArgs e)
        {
            try
            {
                using (var u = new UtilitiesClass())
                {
                    var document = u.GetDocumentById((int)Enumerations.DocumentToDownload.CommitmentToHonor);
                    if (document != null && File.Exists(document.PathOnServer))
                        {
                        this.Page.DownloadDocument(document.PathOnServer);
                    }
                    else
                    {
                        ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Ce document n'existe pas", Enumerations.PopupImage.Error);
                    }


                }
            }
            catch (System.Threading.ThreadAbortException ex)
            {

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_commitmentToHonor_Click", ex);
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void LoadString(ResourceManager rm, CultureInfo ci, string lang)
        {
            var lang1 = lang.Split('-');

            if (lang1[0] == "ar")
            {




            }
            else
            {



            }

            S_CV_DocumentsIncmplets.InnerText = rm.GetString("S_CV_DocumentsIncmplets", ci);
            GridView_Documents.EmptyDataText = rm.GetString("G1", ci);
            GridView_Documents.Columns[0].HeaderText = rm.GetString("GridView_Documents_0", ci);
            GridView_Documents.Columns[1].HeaderText = rm.GetString("GridView_Documents_1", ci);
            GridView_Documents.Columns[2].HeaderText = rm.GetString("GridView_Documents_3", ci);
            GridView_Documents.Columns[3].HeaderText = rm.GetString("GridView_Documents_2", ci);
            for (var i = 0; i < GridView_Documents.Rows.Count; i++)
            {
                var l = GridView_Documents.Rows[i].FindControl("LinkButton_DeleteDocument") as LinkButton;
                var l2 = GridView_Documents.Rows[i].FindControl("LinkButton_DownloadDocument") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("LinkButton_DeleteDocument", ci));
                }
                if (l2 != null)
                {
                    l2.Attributes.Add("title", rm.GetString("LinkButton_DownloadDocument", ci));
                }
            }
            Refresh();
            label_type.InnerText = rm.GetString("label_type", ci);
            label_doc.InnerText = rm.GetString("label_doc", ci);
            S_RE_doc.InnerText = rm.GetString("S_RE_doc", ci);
            S_cv_doc.InnerText = rm.GetString("S_cv_doc", ci);
            LinkButton_NewDocument.Attributes.Add("title", rm.GetString("LinkButton_NewDocument", ci));
            S_note.InnerText = rm.GetString("S_note", ci);
            s_EH.InnerText = rm.GetString("s_EH", ci);
            s_ici.InnerText = rm.GetString("s_ici", ci);
            s_signe.InnerText = rm.GetString("s_signe", ci);
            SpanMessage.InnerText = rm.GetString("SpanMessage", ci);
            Populate();
        }

        protected void GridView_Documents_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo(lang);
                var rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
                var ci = Thread.CurrentThread.CurrentCulture;
                var l = e.Row.FindControl("LinkButton_DeleteDocument") as LinkButton;
                var l2 = e.Row.FindControl("LinkButton_DownloadDocument") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("LinkButton_DeleteDocument", ci));
                }
                if (l2 != null)
                {
                    l2.Attributes.Add("title", rm.GetString("LinkButton_DownloadDocument", ci));
                }
            }
        }
    }
}