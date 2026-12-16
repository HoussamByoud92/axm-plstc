using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Helpers;
using DataAccess;
using Utilities;

namespace InternalPortal.ActivityDeclaration.Delegations
{
    public partial class ImportersExportersOfPlasticBagsDetail : System.Web.UI.Page
    {
        protected override void OnPreInit(EventArgs e)
        {
            var user = Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            int id, visitId;
            if (user == null || !user.IsActive || !user.CodeDelegation.HasValue || !user.Roles.Any(r => r.ID == HelperClass.Controleur) ||
                !Int32.TryParse(Request.QueryString["Id"], out id) || id <= 0 ||
                !Int32.TryParse(Request.QueryString["CurrentVisitId"], out visitId) || visitId <= 0)
                throw new System.Web.HttpException(403, "Acces refuse.");
            using (var u = new UtilitiesClass())
            {
                var visit = u.GetVisitById(visitId);
                if (visit == null || visit.CodeOperator != id || visit.CodeUser != user.ID || visit.CodeDelegation != user.CodeDelegation.Value)
                    throw new System.Web.HttpException(404, "Ressource introuvable.");
            }
            base.OnPreInit(e);
        }

        public int? CurrentDeclarationId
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

        public List<PlasticBagImportersActivity> PlasticBagImportersActivitiesViewState
        {
            get
            {
                if (ViewState["PlasticBagImportersActivitiesViewState"] == null) ViewState["PlasticBagImportersActivitiesViewState"] = new List<PlasticBagImportersActivity>();
                return ViewState["PlasticBagImportersActivitiesViewState"] as List<PlasticBagImportersActivity>;
            }
            set => ViewState["PlasticBagImportersActivitiesViewState"] = value;
        }

        public List<PlasticBagExportersActivity> PlasticBagExportersActivitiesViewState
        {
            get
            {
                if (ViewState["PlasticBagExportersActivitiesViewState"] == null) ViewState["PlasticBagExportersActivitiesViewState"] = new List<PlasticBagExportersActivity>();
                return ViewState["PlasticBagExportersActivitiesViewState"] as List<PlasticBagExportersActivity>;
            }
            set => ViewState["PlasticBagExportersActivitiesViewState"] = value;
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    if (!ConnectedUser.Roles.Any(x => x.ID == HelperClass.Controleur) || !ConnectedUser.CodeDelegation.HasValue)
                        Response.Redirect("~/UnauthorizedAction.aspx", true);

                    DeclarationLegalInformations.ForView = true;
                    DocumentsV2.ForView = true;
                    CheckBox_IsImporter.Enabled = false;
                    CheckBox_IsExporter.Enabled = false;
                    CheckBoxList_ActivitesDeclarantes.Enabled = false;
                    TextBox_SecondaryActivityOfCompany.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Init", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        public void RefreshActivitesDeclarantes()
        {
            using (var u = new UtilitiesClass())
            {
                CheckBoxList_ActivitesDeclarantes.Items.Clear();
                CheckBoxList_ActivitesDeclarantes.DataSource = u.GetActivitesDeclarantesByIdOperatorTypes(4);
                CheckBoxList_ActivitesDeclarantes.DataTextField = "Name";
                CheckBoxList_ActivitesDeclarantes.DataValueField = "Id";
                CheckBoxList_ActivitesDeclarantes.DataBind();
            }

            if (!CurrentDeclarationId.HasValue) throw new Exception("No Code Declaration was found in URL !");
            using (var u = new UtilitiesClass())
            {
                var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");
                @operator.ActivitesDeclarantes.ToList().ForEach(p =>
                {
                    CheckBoxList_ActivitesDeclarantes.Items.FindByValue(p.Id.ToString()).Selected = true;
                });
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    if (!CurrentDeclarationId.HasValue) throw new Exception("No Code Declaration was found in URL !");
                    if (!CurrentVisitId.HasValue) throw new Exception("No Code Visit was found in URL !");

                    using (var u = new UtilitiesClass())
                    {
                        var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                        if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");

                        DeclarationLegalInformations.CurrentLegalInformation = @operator.LegalInformation;
                        RefreshActivitesDeclarantes();//  TextBox_PrimaryActivityOfCompany.Text = @operator.CompanyActivity.PrimaryActivityOfCompany;
                        TextBox_SecondaryActivityOfCompany.Text = @operator.CompanyActivity.SecondaryActivityOfCompany;
                        DocumentsV2.DocumentsViewState = @operator.Documents.ToList();
                        if (@operator.IsImporter.HasValue && @operator.IsImporter.Value)
                        {
                            CheckBox_IsImporter.Checked = true;
                            div_ImporterActivity.Visible = true;
                            var importerActivities = @operator.CompanyActivity.PlasticBagImportersActivities;
                            if (importerActivities != null && importerActivities.Count > 0)
                            {
                                importerActivities.ToList().ForEach(x => PlasticBagImportersActivitiesViewState.Add(x));
                            }
                        }
                        if (@operator.IsExporter.HasValue && @operator.IsExporter.Value)
                        {
                            CheckBox_IsExporter.Checked = true;
                            div_ExporterActivity.Visible = true;
                            var importerActivities = @operator.CompanyActivity.PlasticBagExportersActivities;
                            if (importerActivities != null && importerActivities.Count > 0)
                            {
                                importerActivities.ToList().ForEach(x => PlasticBagExportersActivitiesViewState.Add(x));
                            }
                        }
                        var currentVisit = u.GetVisitById(CurrentVisitId.Value);
                        if (currentVisit == null) throw new Exception("No visit with the supplied id was found in database !");
                        if (currentVisit.IsPrincipal)
                        {
                            Visits.Visible = true;
                            Visits.OperatorVisits = currentVisit.Visits1.ToList();
                            Visits.CurrentLegalInformationId = @operator.CodeLegalInformations;
                        }
                    }
                    DocumentsV2.CodeOperatorType = (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags;

                    RefreshImporterActivity();
                    RefreshExporterActivity();

                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void RefreshImporterActivity()
        {
            GridView_ImporterActivity.DataSource = PlasticBagImportersActivitiesViewState;
            GridView_ImporterActivity.DataBind();
        }

        public void RefreshExporterActivity()
        {
            GridView_ExorterActivity.DataSource = PlasticBagExportersActivitiesViewState;
            GridView_ExorterActivity.DataBind();
        }

    }
}