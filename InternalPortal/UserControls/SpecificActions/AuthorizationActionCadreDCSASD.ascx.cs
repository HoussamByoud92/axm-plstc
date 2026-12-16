using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;
using Utilities.WorkflowServiceReference;

namespace InternalPortal.UserControls.SpecificActions
{
    public partial class AuthorizationActionCadreDCSASD : System.Web.UI.UserControl
    {

        #region Members
        public int? CurrentAuthorizationId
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
                    //Refresh();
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

        public void Validate()
        {

            var certificatePath = string.Empty;

            using (var u = new UtilitiesClass())
            {
                using (var tr = new TransactionScope())
                {
                    var authorization = u.GetLocalPurchaseAuthorisationById(CurrentAuthorizationId.Value);
                    var _operator = authorization.Operator;
                    if (_operator == null) throw new Exception("No declaration with the supplied id was found in database !!");

                    if (authorization.AuthorizationVisits.Count == 0)
                    {
                        Label_Error.Text = "Vous ne pouvez pas traiter la demande avant d'effectuer une visite !!";
                        Label_Error.Visible = true;
                        UpdatePanel_Actions.Update();
                        return;
                    }
                    else
                    {
                        Label_Error.Visible = false;
                    }
                    if (authorization.AuthorizationVisits.Count != 0 && authorization.AuthorizationVisits.FirstOrDefault(x => x.IsClosed.HasValue && !x.IsClosed.Value) != null)
                    {
                        Label_Error.Text = "Vous ne pouvez pas traiter la demande avant de clôturer tous les visites initiées !! ";
                        Label_Error.Visible = true;
                        UpdatePanel_Actions.Update();
                        return;
                    }
                    else
                    {
                        Label_Error.Visible = false;
                    }

                    if (authorization.Meetings.Count != 0 && authorization.Meetings.FirstOrDefault(x => x.State == "waitingReport") != null)
                    {
                        Label_Error.Text = "Vous ne pouvez pas traiter la demande avant de clôturer tous les réunions initiés !! ";
                        Label_Error.Visible = true;
                        UpdatePanel_Actions.Update();
                        return;
                    }
                    else
                    {
                        Label_Error.Visible = false;
                    }

                    var ap = new ActionParams
                    {
                        IdProcess = authorization.InstanceId.ToString(),
                        ActionName = DropDownList_Actions.SelectedValue,
                        Comment = TextBox_Comment.Text,
                        MeteData = new Dictionary<string, object> { }
                    };

                    var engineResult = u.DoActionByActionName(ConnectedUser.Login, ap);
                    if (engineResult == null) throw new Exception("No result was sent by the engine");

                    if (DropDownList_Actions.SelectedValue == "RejectDemand")
                    {
                        authorization.State = "rejected";
                        u.UpdateLocalPurchaseAuthorisation(authorization.Id, authorization);

                        try
                        {
                            new EmailingClass().SendNotification_RejectDemand(_operator.Declarant.FullName, _operator.Declarant.Email);
                        }
                        catch (Exception exMail)
                        {
                            Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                        }
                    }
                    if (DropDownList_Actions.SelectedValue == "SendForCompletion")
                    {
                        authorization.State = "sentForCompletion";
                        u.UpdateLocalPurchaseAuthorisation(authorization.Id, authorization);

                        try
                        {
                            new EmailingClass().SendNotification_SentDemandForCompletion(_operator.Declarant.FullName, _operator.Declarant.Email);
                        }
                        catch (Exception exMail)
                        {
                            Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                        }
                    }
                    if (engineResult.processEnded && DropDownList_Actions.SelectedValue == "SendForSignature")
                    {
                        //try
                        //{
                        //    var doc = DocumentsViewState.ElementAt(0);
                        //    _operator.Documents.Add(doc);
                        //    u.UpdateOperator(_operator);
                        //    var pathOnServer = doc.PathOnServer;
                        //    var bytes = System.IO.File.ReadAllBytes(pathOnServer);
                        //    new EmailingClass().SendNotification_DemandeReceived(_operator.Declarant.FullName, _operator.Declarant.Email, bytes);
                        //}
                        //catch (NullReferenceException ex)
                        //{
                        //    Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Validate_Click", ex);
                        //}
                        //catch (Exception exMail)
                        //{
                        //    Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                        //}
                    }
                    
                    tr.Complete();
                }
            }
            ((MasterPage)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessage,
                         Enumerations.PopupImage.Success, "OK", "/../Accueil.aspx");
            //Response.Redirect("~/Accueil.aspx", true);
        }

        public void AddCancelAction()
        {
            DropDownList_Actions.Items.Insert(3, new ListItem("Confirmer l'annulation de la demande", "CancelDeclaration"));
        }

        #endregion
    }
}