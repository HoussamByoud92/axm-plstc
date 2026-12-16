using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;
using Utilities.WorkflowServiceReference;

namespace InternalPortal.UserControls.SpecificActions
{
    public partial class SuspendLocalPurchaseAuthorisation : System.Web.UI.UserControl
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

            using (var u = new UtilitiesClass())
            {
                using (var tr = new TransactionScope())
                {
                    var authorization = u.GetLocalPurchaseAuthorisationById(CurrentAuthorizationId.Value);
                    var _operator = authorization.Operator;
                    if (_operator == null) throw new Exception("No declaration with the supplied id was found in database !!");

                    if (DropDownList_Actions.SelectedValue == "SuspendAuthorization")
                    {
                        authorization.State = "suspended";
                        u.UpdateLocalPurchaseAuthorisation(authorization.Id, authorization);


                        var pathOnServer = GenerateDocuments.GenerateLettreAutorisation(authorization);
                        var bytes = System.IO.File.ReadAllBytes(pathOnServer);
                        new EmailingClass().SendNotification_DemandeReceived(_operator.Declarant.FullName, _operator.Declarant.Email, bytes);

                        try
                        {
                            new EmailingClass().SendNotification_DemandSuspended(_operator.Declarant.FullName, _operator.Declarant.Email);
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
                            Helpers.Enumerations.PopupImage.Success, "OK", "/../Accueil.aspx");

        }

        public void AddCancelAction()
        {
            DropDownList_Actions.Items.Insert(3, new ListItem("Confirmer l'annulation de la demande", "CancelDeclaration"));
        }

        #endregion
    }
}