using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.LocalPurchaseAuthorization.Delegations
{
    public partial class LocalPurchaseAuthorization1 : System.Web.UI.Page
    {


        protected override void OnPreInit(EventArgs e)
        {
            var user = Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            int id, visitId;
            if (user == null || !user.IsActive || !user.CodeDelegation.HasValue || !user.Roles.Any(r => r.ID == HelperClass.Controleur) ||
                !Int32.TryParse(Request.QueryString["Id"], out id) || id <= 0 ||
                !Int32.TryParse(Request.QueryString["CurrentVisitId"], out visitId) || visitId <= 0)
                throw new HttpException(403, "Acces refuse.");
            using (var u = new UtilitiesClass())
            {
                var visit = u.GetAuthorizationVisitById(visitId);
                if (visit == null || visit.CodeAuthorization != id || visit.CodeUser != user.ID || visit.CodeDelegation != user.CodeDelegation.Value)
                    throw new HttpException(404, "Ressource introuvable.");
            }
            base.OnPreInit(e);
        }

        public int? CurrentAuthorizationId
        {
            get
            {
                if (Request.QueryString["Id"] == null || string.IsNullOrWhiteSpace(Request.QueryString["Id"])) return null;
                return int.Parse(Request.QueryString["Id"]);
            }
        }

        public int? CurrentVisitId
        {
            get
            {
                if (Request.QueryString["CurrentVisitId"] == null || string.IsNullOrWhiteSpace(Request.QueryString["CurrentVisitId"])) return null;
                return int.Parse(Request.QueryString["CurrentVisitId"]);
            }
        }

        public User ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (!ConnectedUser.Roles.Any(x => x.ID == HelperClass.Controleur) || !ConnectedUser.CodeDelegation.HasValue)
                        Response.Redirect("~/UnauthorizedAction.aspx", true);

                    if (!CurrentAuthorizationId.HasValue) throw new Exception("No Code Declaration was found in URL !");
                    if (!CurrentVisitId.HasValue) throw new Exception("No Code Visit was found in URL !");

                    using (var u = new UtilitiesClass())
                    {
                        var authorization = u.GetLocalPurchaseAuthorisationById(CurrentAuthorizationId.Value);
                        var @operator = authorization.Operator;
                        if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");

                        //DeclarationLegalInformations.ForView = true;
                        //DeclarationLegalInformations.HideStore();
                        DeclarationLegalInformations.CurrentLegalInformation = @operator.LegalInformation;
                        TextBox_PrimaryActivityOfCompany.Text = @operator.CompanyActivity.PrimaryActivityOfCompany;
                        TextBox_SecondaryActivityOfCompany.Text = @operator.CompanyActivity.SecondaryActivityOfCompany;
                        DocumentsV2.DocumentsViewState = @operator.Documents.ToList();
                        DocumentsV2.ForView = true;
                        TextBox_PrimaryActivityOfCompany.ReadOnly = true;
                        TextBox_SecondaryActivityOfCompany.ReadOnly = true;
                        var currentVisit = u.GetAuthorizationVisitById(CurrentVisitId.Value);
                        if (currentVisit == null) throw new Exception("No visit with the supplied id was found in database !");
                        if (currentVisit.IsPrincipal)
                        {
                            LocalPurchaseAuthorizationVisit.Visible = true;
                            LocalPurchaseAuthorizationVisit.AuthorizationVisits = currentVisit.AuthorizationVisits1.ToList();
                            LocalPurchaseAuthorizationVisit.CurrentLegalInformationId = @operator.CodeLegalInformations;
                        }
                        BilanMatiere.CurrentOperator = @operator;
                    }
                    DocumentsV2.CodeOperatorType = (int)Enumerations.OperatorTypes.RawMaterialDistributors;
                    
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
            try
            {
                if (!IsPostBack)
                {
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }


      

    }
}