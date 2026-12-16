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

namespace InternalPortal.UserControls
{
    public partial class DocumentsV2 : System.Web.UI.UserControl
    {
        public List<Document> DocumentsViewState
        {
            get
            {
                if (Session["DocumentsViewState"] == null) Session["DocumentsViewState"] = new List<Document>();
                return Session["DocumentsViewState"] as List<Document>;
            }
            set => Session["DocumentsViewState"] = value;
        }

        public List<Document> DocumentsViewStateTemporary
        {
            get
            {
                if (ViewState["DocumentsViewStateTemporary"] == null) ViewState["DocumentsViewStateTemporary"] = new List<Document>();
                return ViewState["DocumentsViewStateTemporary"] as List<Document>;
            }
            set => ViewState["DocumentsViewStateTemporary"] = value;
        }

        public List<Document> DocumentsViewStatePrevious
        {
            get
            {
                if (ViewState["DocumentsViewStatePrevious"] == null) ViewState["DocumentsViewStatePrevious"] = new List<Document>();
                return ViewState["DocumentsViewStatePrevious"] as List<Document>;
            }
            set => ViewState["DocumentsViewStatePrevious"] = value;
        }

        public bool? ForCompare
        {
            get
            {
                if (ViewState["ForCompare"] == null || !bool.TryParse(ViewState["ForCompare"].ToString(), out var forCompare))
                    return null;
                return forCompare;
            }
            set => ViewState["ForCompare"] = value;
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

        public Operator CurrentOperator
        {
            get
            {
                if (ViewState["CurrentOperator"] == null) ViewState["CurrentOperator"] = new Operator();
                return ViewState["CurrentOperator"] as Operator;
            }
            set => ViewState["CurrentOperator"] = value;
        }
        public Operator PreviousOperator
        {
            get
            {
                if (ViewState["PreviousOperator"] == null) ViewState["PreviousOperator"] = new Operator();
                return ViewState["PreviousOperator"] as Operator;
            }
            set => ViewState["PreviousOperator"] = value;
        }

        public bool? ConformeAll
        {
            get
            {
                if (ViewState["ConformeAll"] == null || !bool.TryParse(ViewState["ConformeAll"].ToString(), out var conformeAll))
                    return null;
                return conformeAll;
            }
            set => ViewState["ConformeAll"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
            //    ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
           //     scriptManager.RegisterPostBackControl(GridView_Documents);
                if (!Page.IsPostBack)
                {
                    Refresh();
                    Populate();
                    if (ForView.HasValue && ForView.Value)
                        MakeItReadOnly();

                    if (ForCompare.HasValue && ForCompare.Value)
                    {
                        using (var u = new UtilitiesClass())
                        {
                            var previousDocuments = u.GetDocumentsByOperator(PreviousOperator.Id);
                            var currentDocuments = u.GetDocumentsByOperator(CurrentOperator.Id);
                        }
                        UpdatePanel_Images.Update();
                    }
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

        protected void GridView_Documents_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
            {
                var item = (Document)e.Row.DataItem;
                if (item == null) throw new Exception("Counldn't find element in DataItem");

                var RadioButtonList_Conformity = (RadioButtonList)e.Row.FindControl("RadioButtonList_Conformity");
                if (RadioButtonList_Conformity != null && item.IsConforme.HasValue)
                    RadioButtonList_Conformity.SelectedValue = (item.IsConforme.Value) ? "Conforme" : "NonConforme";


                if (CurrentOperator.CodePreviousVersion.HasValue && CurrentOperator.CodePreviousVersion > 0)
                {
                    if (!DocumentsViewStatePrevious.Contains(item) && item.IsConforme == null)
                    {
                        RadioButtonList_Conformity.Attributes.Add("style", "border: 3px solid red;");
                    }
                    if (item.DocumentType.Name.ToLower().Equals("attestation de declaration"))
                    {
                        RadioButtonList_Conformity.Attributes.Remove("style");
                        RadioButtonList_Conformity.Visible = false;
                    }
                }

                LinkButton LinkButton_DownloadDocument = (LinkButton)e.Row.FindControl("LinkButton_DownloadDocument");             

                ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
                scriptManager.RegisterPostBackControl(LinkButton_DownloadDocument);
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
                    var pathOnServer = GridView_Documents.DataKeys[myRow.RowIndex].Values[0].ToString();
                    if (File.Exists(pathOnServer))
                    { 
                        this.Page.DownloadDocument(pathOnServer); 
                    }
                    else
                    {
                        ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Ce document n'existe pas", Enumerations.PopupImage.Error);
                    }
                }
                else if (e.CommandName.Equals("CommentairedDocument", StringComparison.InvariantCultureIgnoreCase))
                {
                    var lnkBtn = (LinkButton)e.CommandSource;
                    var myRow = (GridViewRow)lnkBtn.Parent.Parent;
                    var ID = GridView_Documents.DataKeys[myRow.RowIndex].Values[1].ToString();
                    ViewState["IdDocument"] = ID;

                    using (var u = new UtilitiesClass())
                    {
                        TextBox_Commentaire.Text = "";
                        int docuemntId = int.Parse(ID);
                        var document = u.GetDocumentsById(docuemntId);
                        if (document != null)
                        {
                             TextBox_Commentaire.Text= document.Commentaire;                         
                        }
                    }

                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowModalAddCommentaire();", true);
                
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

        protected void RadioButtonList_Conformity_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)(((RadioButtonList)sender).NamingContainer);
                int rowIndex = row.RowIndex;
                int docuemntId = int.Parse(GridView_Documents.DataKeys[rowIndex].Values[1].ToString());

                var RadioButtonList_Conformity = (RadioButtonList)row.Cells[1].FindControl("RadioButtonList_Conformity");
                if (RadioButtonList_Conformity == null || DocumentsViewState.First(x => x.ID == docuemntId) == null)
                    throw new Exception("couldn't find RadioButtonList_Conformity or couldn't find document in viewstate");

                DocumentsViewStateTemporary.First(x => x.ID == docuemntId).IsConforme = RadioButtonList_Conformity.SelectedItem.Value == "Conforme";
                DocumentsViewState.First(x => x.ID == docuemntId).IsConforme = RadioButtonList_Conformity.SelectedItem.Value == "Conforme";

                using (var u = new UtilitiesClass())
                {
                    var documentsFromDb = u.GetDocumentsByOperator(CurrentOperator.Id);
                    documentsFromDb.ForEach(a =>
                    {
                        if (DocumentsViewStateTemporary.First(b => b.ID == a.ID) == null)
                            throw new Exception("couldn't find document in session !");
                        a.IsConforme = DocumentsViewStateTemporary.First(b => b.ID == a.ID).IsConforme;
                    });
                    u.UpdateDocuments(documentsFromDb);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "RadioButton_PartiellementAdmis_CheckedChanged", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh()
        {
            GridView_Documents.DataSource = DocumentsViewState;
            GridView_Documents.DataBind();
            DocumentsViewStateTemporary = DocumentsViewState;
        }

        public void Populate()
        {
            using (var u = new UtilitiesClass())
            {

            }
        }

        public void MakeItReadOnly()
        {
            foreach (GridViewRow item in GridView_Documents.Rows)
            {
                if (item.FindControl("LinkButton_DeleteDocument") is LinkButton linkButtonDeleteDocument) linkButtonDeleteDocument.Visible = false;
                if (item.FindControl("RadioButtonList_Conformity") is RadioButtonList radioButtonList_Conformity) radioButtonList_Conformity.Enabled = false;
                if (item.FindControl("LinkButton_Commentaire") is LinkButton LinkButton_Commentaire) LinkButton_Commentaire.Visible = false;
                
                item.Cells[1].Enabled = false;

            }

        }

        private void RegisterPostbackControls()
        {
            for (var i = 0; i < GridView_Documents.Rows.Count; i++)
            {
                if (GridView_Documents.Rows[i].FindControl("LinkButton_DownloadDocument") is LinkButton linkButtonDownload) ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(linkButtonDownload);
            }
        }

        protected void RadioButtonList_Conformity_All_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = (GridViewRow)(((RadioButtonList)sender).NamingContainer);
                int rowIndex = row.RowIndex;


                var RadioButtonList_Conformity_All = (RadioButtonList)row.Cells[1].FindControl("RadioButtonList_Conformity_All");
                if (RadioButtonList_Conformity_All == null || DocumentsViewState.Count == 0)
                    throw new Exception("couldn't find RadioButtonList_Conformity or couldn't find document in viewstate");

                if (RadioButtonList_Conformity_All.SelectedItem.Value == "Conforme")
                {
                    ConformeAll = true;
                    DocumentsViewStateTemporary.ForEach(x => x.IsConforme = true);
                    DocumentsViewState.ForEach(x => x.IsConforme = true);
                }
                else if (RadioButtonList_Conformity_All.SelectedItem.Value == "NonConforme")
                {
                    ConformeAll = false;
                    DocumentsViewStateTemporary.ForEach(x => x.IsConforme = false);
                    DocumentsViewState.ForEach(x => x.IsConforme = false);
                }

                using (var u = new UtilitiesClass())
                {
                    var documentsFromDb = u.GetDocumentsByOperator(CurrentOperator.Id);
                    documentsFromDb.ForEach(a =>
                    {
                        if (DocumentsViewStateTemporary.First(b => b.ID == a.ID) == null)
                            throw new Exception("couldn't find document in session !");
                        a.IsConforme = DocumentsViewStateTemporary.First(b => b.ID == a.ID).IsConforme;
                    });
                    u.UpdateDocuments(documentsFromDb);
                }
                Refresh();

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "RadioButton_PartiellementAdmis_CheckedChanged", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_AddCommentaireDocument_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["IdDocument"] != null)
                {
                    using (var u = new UtilitiesClass())
                    {
                        int docuemntId = int.Parse(ViewState["IdDocument"].ToString());
                        var document=u.GetDocumentsById(docuemntId);
                        if(document!=null)
                        {
                            document.Commentaire = TextBox_Commentaire.Text;
                            u.UpdateDocument();
                            var doc = DocumentsViewState.Where(b => b.ID == docuemntId).FirstOrDefault();
                            if(doc!=null) doc.Commentaire = TextBox_Commentaire.Text;
                            Refresh();
                            Populate();
                            TextBox_Commentaire.Text="";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddCommentaireDocument_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
    }
}