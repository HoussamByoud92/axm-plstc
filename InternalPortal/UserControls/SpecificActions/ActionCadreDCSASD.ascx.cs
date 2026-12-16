using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;
using Utilities.WorkflowServiceReference;
using DataAccess;
using Helpers;
using System.Configuration;
using System.Net;
using System.Transactions;
using System.IO;
using Xceed.Pdf.Layout.Shape;

namespace InternalPortal.UserControls.SpecificActions
{
    public partial class ActionCadreDCSASD : System.Web.UI.UserControl
    {

        #region Members
        public int? CurrentDeclarationId
        {
            get
            {
                if (Request.QueryString["Id"] == null || string.IsNullOrWhiteSpace(Request.QueryString["Id"])) return null;
                return int.Parse(Request.QueryString["Id"]);
            }
        }

        public User ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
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

        public string certificatePath
        {
            get
            {
                if (ViewState["certificatePath"] == null || string.IsNullOrEmpty(ViewState["certificatePath"] as string)) return null;
                return ViewState["certificatePath"] as string;
            }
            set => ViewState["certificatePath"] = value;
        }

        public List<Document> DocumentsViewState
        {
            get
            {
                if (ViewState["DocumentsViewState"] == null) ViewState["DocumentsViewState"] = new List<Document>();
                return ViewState["DocumentsViewState"] as List<Document>;
            }
            set => ViewState["DocumentsViewState"] = value;
        }
        #endregion

        #region Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    Refresh();
                }
                Page.Form.Attributes.Add("enctype", "multipart/form-data");
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_Actions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (DropDownList_Actions.SelectedValue == "HorsChamp" || DropDownList_Actions.SelectedValue == "CancelDeclaration")
                {
                    LinkButton_ValidateWithoutValidationGroup.Visible = true;
                    LinkButton_Validate.Visible = false;
                }
                else
                {
                    LinkButton_ValidateWithoutValidationGroup.Visible = false;
                    LinkButton_Validate.Visible = true;
                    if (DropDownList_Actions.SelectedValue.Equals("Validate"))
                    {
                        div_AddDocument.Visible = true;
                        LinkButton_Validate.Enabled = false;
                    }
                    else
                    {
                        div_AddDocument.Visible = false;
                        LinkButton_Validate.Enabled = true;
                    }
                }

                UpdatePanel_Actions.Update();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Actions_SelectedIndexChanged", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Validate_Click(object sender, EventArgs e)
        {
            try
            {
                Validate();

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Validate_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_ValidateWithoutValidationGroup_Click(object sender, EventArgs e)
        {
            try
            {
                Validate();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ValidateWithoutValidationGroup_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Validate()
        {
            var certificatePath = string.Empty;

            using (var u = new UtilitiesClass())
            {
                using (var tr = new TransactionScope())
                {
                    var _operator = u.GetOperatorById(CurrentDeclarationId.Value);
                    if (_operator == null) throw new Exception("No declaration with the supplied id was found in database !!");

                    if (_operator.Visits != null && _operator.Visits.FirstOrDefault(x => x.IsClosed.HasValue && !x.IsClosed.Value) != null)
                    {
                        Label_Error.Text = "Vous ne pouvez pas traiter la demande avant de clôturer tous les visites initiées !! ";
                        Label_Error.Visible = true;
                        return;
                    }

                    var ap = new ActionParams
                    {
                        IdProcess = _operator.InstanceId.ToString(),
                        ActionName = DropDownList_Actions.SelectedValue,
                        Comment = TextBox_Comment.Text,
                        MeteData = new Dictionary<string, object> { }
                    };
                    
                    var engineResult = u.DoActionByActionName(ConnectedUser.Login, ap);
                    if (engineResult == null) throw new Exception("No result was sent by the engine");

                    if (DropDownList_Actions.SelectedValue == "HorsChamp")
                    {
                        u.CallSecurityForSpam(_operator.CodeDeclarant);
                    }
                    if (DropDownList_Actions.SelectedValue == "SendForCorrection")
                    {
                        _operator.CISendingDate = DateTime.Now;
                        u.UpdateOperator(_operator);

                        try
                        {
                            new EmailingClass().SendNotification_SentForCorrection(_operator.Declarant.FullName, _operator.Declarant.Email);
                        }
                        catch (Exception exMail)
                        {
                            Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                        }
                    }
                    if (engineResult.processEnded && DropDownList_Actions.SelectedValue == "Validate")
                    {
                        _operator.IsCompanyDeclarationValidated = true;
                        _operator.ValidationDate = DateTime.Today;
                        u.UpdateOperator(_operator);

                        if (DocumentsViewState.Count <= 0) return;

                        if (!CodeOperatorType.HasValue || !Enum.TryParse(CodeOperatorType.Value.ToString(), true, out Enumerations.OperatorTypes parsedEnumValue))
                            throw new Exception("CodeOperatorType is null or couldn't parse the value !!");
                        try
                        {
                            var doc = DocumentsViewState.ElementAt(0);
                            _operator.Documents.Add(doc);
                            u.UpdateOperator(_operator);
                            var pathOnServer = doc.PathOnServer;
                            var bytes = System.IO.File.ReadAllBytes(pathOnServer);
                            new EmailingClass().SendNotification_DemandeReceived(_operator.Declarant.FullName, _operator.Declarant.Email, bytes);
                        }
                        catch (NullReferenceException ex)
                        {
                            Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Validate_Click", ex);
                        }
                        catch (Exception exMail)
                        {
                            Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                        }
                    }

                    tr.Complete();
                }
            }

            ((MasterPage)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessage,
                         Enumerations.PopupImage.Success, "OK", "/../Accueil.aspx");
        }

        public void HideCancelAction()
        {
            DropDownList_Actions.Items.FindByValue("CancelDeclaration").Enabled = false;
        }
        public void ShowCancelAction()
        {
            DropDownList_Actions.Items.FindByValue("Validate").Enabled = false;
            DropDownList_Actions.Items.FindByValue("HorsChamp").Enabled = false;
            DropDownList_Actions.Items.FindByValue("SendForCorrection").Enabled = false;
        }

        //public void populateActions()
        //{
        //    DropDownList_Actions.Items.Insert(0, new ListItem("Sélectionner", "-1"));
        //    DropDownList_Actions.Items.Insert(1, new ListItem("Envoyer pour complément", "SendForCorrection"));
        //    DropDownList_Actions.Items.Insert(2, new ListItem("Valider la déclaration", "Validate" ));
        //    DropDownList_Actions.Items.Insert(3, new ListItem("Rejeter la déclaration", "HorsChamp" ));
        //    DropDownList_Actions.Items.Insert(4, new ListItem("Confirmer l'annulation de la demande", "CancelDeclaration"));
        //}

        protected void LinkButton_GenerateCertificate_Click(object sender, EventArgs e)
        {
            try
            {
                if (LinkButton_GenerateCertificate.Text == "Générer certificat")
                {
                    using (var u = new UtilitiesClass())
                    {
                        var _operator = u.GetOperatorById(CurrentDeclarationId.Value);

                        if (DropDownList_Actions.SelectedValue == "Validate")
                        {
                            if (!CodeOperatorType.HasValue || !Enum.TryParse(CodeOperatorType.Value.ToString(), true, out Enumerations.OperatorTypes parsedEnumValue))
                                throw new Exception("CodeOperatorType is null or couldn't parse the value !!");

                            certificatePath = GenerateDocuments.GenerateCertificate(_operator, parsedEnumValue);
                        }
                    }

                    if (string.IsNullOrEmpty(certificatePath)) return;
                    LinkButton_GenerateCertificate.Text = "Télécharger certificat";
                    LinkButton_GenerateCertificate.CssClass = "btn green btn-block";
                }
                else if (LinkButton_GenerateCertificate.Text == "Télécharger certificat")
                {
                   
                    if (File.Exists(certificatePath))
                    {
                        Page.DownloadDocument(certificatePath);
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
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_GenerateCertificate_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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
                    UpdatePanel_Valider.Update();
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
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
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
                    var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
                    var pathOnServer = documentsRepositoryPath + "SignedCertificates";

                   
                    using (var u = new UtilitiesClass())
                    {
                        var _operator = u.GetOperatorById(CurrentDeclarationId.Value);
                        pathOnServer += @"\" + _operator.LegalInformation.UnifiedIdentificationNumberOfCompany + Guid.NewGuid();

                        var docType = u.GetDocumentTypeByName("Attestation de declaration");
                        var document = new Document
                        {
                            CodeDocumentType = docType.ID,
                            Name = docType.CompoundName,
                            PathOnServer = HelperClass.UploadDocument(FileUpload_Document.PostedFile, pathOnServer),
                            CreatedDate = DateTime.Now,
                            CodeOperator = _operator.Id
                        };
                        DocumentsViewState.Add(document);
                    }

                
                    Refresh();
                    RegisterPostbackControls();
                }

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_NewDocument_Click", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh()
        {
            GridView_Documents.DataSource = DocumentsViewState;
            GridView_Documents.DataBind();

            if (GridView_Documents.Rows.Count > 0)
            {
                FileUpload_Document.Enabled = false;
                LinkButton_NewDocument.Enabled = false;
                LinkButton_Validate.Enabled = true;
            }
            else
            {
                FileUpload_Document.Enabled = true;
                LinkButton_NewDocument.Enabled = true;
                LinkButton_Validate.Enabled = false;
            }
            
        }

        private void RegisterPostbackControls()
        {
            for (var i = 0; i < GridView_Documents.Rows.Count; i++)
            {
                if (GridView_Documents.Rows[i].FindControl("LinkButton_DownloadDocument") is LinkButton linkButtonDownload) ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(linkButtonDownload);
            }
        }
        #endregion
    }
}