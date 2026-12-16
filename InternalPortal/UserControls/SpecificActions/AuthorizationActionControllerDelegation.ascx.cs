using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;
using Utilities.WorkflowServiceReference;

namespace InternalPortal.UserControls.SpecificActions
{
    public partial class AuthorizationActionControllerDelegation : System.Web.UI.UserControl
    {
        public User ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        public int? CurrentVisitId
        {
            get
            {
                if (Request.QueryString["CurrentVisitId"] == null || string.IsNullOrWhiteSpace(Request.QueryString["CurrentVisitId"])) return null;
                return int.Parse(Request.QueryString["CurrentVisitId"]);
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (!CurrentVisitId.HasValue) throw new Exception("No Code CurrentVisitId was found in URL !");
                    if (!ConnectedUser.Roles.Any(x => x.ID == HelperClass.Controleur) || !ConnectedUser.CodeDelegation.HasValue)
                        Response.Redirect("~/UnauthorizedAction.aspx", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Init", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void LinkButton_Validate_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("TreatVisit");
                if (!Page.IsValid) return;

                using (var tr = new TransactionScope())
                {
                    using (var u = new UtilitiesClass())
                    {
                        var document = new Document();

                        if (DropDownList_Actions.SelectedValue == "Validate")
                        {
                            var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;

                            var pathOnServer = documentsRepositoryPath;
                            document = new Document
                            {
                                CodeDocumentType = 1012, //Rapport
                                Name = "Rapport",
                                PathOnServer = HelperClass.UploadDocument(FileUpload_Document.PostedFile, pathOnServer),
                                CreatedDate = DateTime.Now
                            };
                        }

                        var visit = u.GetAuthorizationVisitById(CurrentVisitId.Value);
                        if (visit == null) throw new Exception("No visit with the supplied id was found in database !!");

                        if (visit.AuthorizationVisits1 != null && visit.AuthorizationVisits1.FirstOrDefault(x => x.IsClosed.HasValue && !x.IsClosed.Value) != null)
                        {
                            Label_Error.Text = "Vous ne pouvez pas envoyer le rapport ou bien annuler la visite avant de clôturer tous les visites initiées !! ";
                            Label_Error.Visible = true;
                            return;
                        }
                        var ap = new ActionParams
                        {
                            IdProcess = visit.InstanceId.ToString(),
                            ActionName = DropDownList_Actions.SelectedValue,
                            Comment = TextBox_Comment.Text,
                            MeteData = new Dictionary<string, object> { }
                        };

                        var engineResult = u.DoActionByActionName(ConnectedUser.Login, ap);
                        if (engineResult == null) throw new Exception("No result was sent by the engine");
                        if (DropDownList_Actions.SelectedValue == "Validate")
                        {
                            u.AddDocument(document);
                            visit.CodeRapport = document.ID;

                            if (visit.IsPrincipal)
                            {
                                try
                                {
                                    // Echange entre delegation principal et DSASD*
                                    var bytes = File.ReadAllBytes(document.PathOnServer);
                                    new EmailingClass().SendNotification_Report(visit.User.Name, visit.User.Email, bytes);
                                }
                                catch (Exception exMail)
                                {
                                    Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                                }
                            }

                            visit.RealReportDate = DateTime.Now;
                        }

                        visit.IsClosed = true;
                        u.UpdateAuthorizationVisit(visit);
                    }
                    tr.Complete();
                }

                ((MasterPage)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessage,
                         Enumerations.PopupImage.Success, "OK", "/../Accueil.aspx");

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Validate_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_Actions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Label_Error.Text = string.Empty;
                Label_Error.Visible = false;

                if (DropDownList_Actions.SelectedValue == "Annuler")
                {
                    RequiredFieldValidator_Report.Enabled = false;
                    RegularExpressionValidator_Report.Enabled = false;
                    CustomValidator_Report.Enabled = false;
                }
                else if (DropDownList_Actions.SelectedValue == "Validate")
                {
                    RequiredFieldValidator_Report.Enabled = true;
                    RegularExpressionValidator_Report.Enabled = true;
                    CustomValidator_Report.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Actions_SelectedIndexChanged", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
    }
}