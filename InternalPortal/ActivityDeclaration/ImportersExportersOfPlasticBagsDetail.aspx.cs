using DataAccess;
using Helpers;
using InternalPortal.UserControls;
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

namespace InternalPortal.ActivityDeclaration
{
    public partial class ImportersExportersOfPlasticBagsDetail : System.Web.UI.Page
    {
        protected override void OnPreInit(EventArgs e)
        {
            var user = Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            int id;
            if (user == null || !user.IsActive || !user.Roles.Any(r => r.ID == HelperClass.CadreDsasd))
                throw new System.Web.HttpException(403, "Acces refuse.");
            if (!Int32.TryParse(Request.QueryString["Id"], out id) || id <= 0)
                throw new System.Web.HttpException(404, "Ressource introuvable.");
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

        public bool? ForView
        {
            get
            {
                if (Request.QueryString["ForView"] == null || string.IsNullOrWhiteSpace(Request.QueryString["ForView"])
                                                           || !bool.TryParse(Request.QueryString["ForView"], out var _bool)) return null;
                return _bool;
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
                if (!Page.IsPostBack)
                {
                    if (!ConnectedUser.Roles.Any(x => x.ID == HelperClass.CadreDsasd))
                        Response.Redirect("~/UnauthorizedAction.aspx", true);

                    DeclarationLegalInformations.ForView = true;
                    //DocumentsV2.ForView = true;
                    CheckBox_IsImporter.Enabled = false;
                    CheckBox_IsExporter.Enabled = false;
                    CheckBox_IsImporterCurrent.Enabled = false;
                    CheckBox_IsExporterCurrent.Enabled = false;
                    CheckBox_IsImporterCompare.Enabled = false;
                    CheckBox_IsExporterCompare.Enabled = false;

                    if (ForView.HasValue && ForView.Value)
                    {
                        ThirdA.InnerText = "Détails";
                    }
                    if (ForView.HasValue && ForView.Value)
                    {
                        liTraitement.Visible = false;
                        tab_1_1_1.Visible = false;
                        var id = "tab_1_1_2";

                        SecondA.InnerText = "Recherche";
                        SecondA.Attributes.Add("href", "../Search.aspx");

                        ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                    }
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
                if (!Page.IsPostBack)
                {
                    if (!CurrentDeclarationId.HasValue) throw new Exception("No Code Declaration was found in URL !");
                   
                    DocumentsV2.CodeOperatorType = (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags;
                    ActionCadreDCSASD.CodeOperatorType = (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags;
                }

                using (var u = new UtilitiesClass())
                {
                    var _operator = u.GetOperatorById(CurrentDeclarationId.Value);
                    if (_operator == null) throw new Exception("No declaration with the supplied id was found in database !!");



                    // EDITING START BY SOUFIANE
                    if (_operator.CodePreviousVersion != null && _operator.CodePreviousVersion > 0)
                    {
                        // START OF tab_1_1_2 
                        PlaceHolder_DeclarationLegalInformationsOnly.Controls.Clear();
                        div_importerOrExporterOnly.Visible = false;
                        var DeclarationLegalInformationsCurrent = (DeclarationLegalInformations)LoadControl("~/UserControls/DeclarationLegalInformations.ascx");
                        DeclarationLegalInformationsCurrent.ID = "DeclarationLegalInformationsCurrent";
                        var DeclarationLegalInformationsCompare = (DeclarationLegalInformationsCompare)LoadControl("~/UserControls/DeclarationLegalInformationsCompare.ascx");
                        DeclarationLegalInformationsCompare.ID = "DeclarationLegalInformationsCompare";

                        var previousOperator = u.GetOperatorById(_operator.CodePreviousVersion.Value);
                        DeclarationLegalInformationsCurrent.CurrentLegalInformation = _operator.LegalInformation;
                        DeclarationLegalInformationsCompare.CurrentLegalInformationCompare = _operator.LegalInformation;
                        DeclarationLegalInformationsCompare.PreviousLegalInformationCompare = previousOperator.LegalInformation;

                        CheckBox_IsImporterCurrent.Checked = (_operator.IsImporter.HasValue && _operator.IsImporter.Value);
                        CheckBox_IsExporterCurrent.Checked = (_operator.IsExporter.HasValue && _operator.IsExporter.Value);
                        CheckBox_IsImporterCompare.Checked = (previousOperator.IsImporter.HasValue && previousOperator.IsImporter.Value);
                        CheckBox_IsExporterCompare.Checked = (previousOperator.IsExporter.HasValue && previousOperator.IsExporter.Value);

                        div_legalInformationsTabs.Visible = true;
                        PlaceHolder_DeclarationLegalInformationsCurrent.Controls.Add(DeclarationLegalInformationsCurrent);
                        PlaceHolder_DeclarationLegalInformationsCompare.Controls.Add(DeclarationLegalInformationsCompare);
                        // END OF tab_1_1_2 

                        // START OF tab_1_1_3
                        Activities.CurrentOperator = _operator;
                        Activities.PreviousOperator = previousOperator;
                        Activities.ForCompare = true;
                        Activities.PrimaryActivityOfCompanyCurrent = _operator.CompanyActivity.PrimaryActivityOfCompany;
                        Activities.SecondaryActivityOfCompanyCurrent = _operator.CompanyActivity.SecondaryActivityOfCompany;
                        Activities.PrimaryActivityOfCompanyCompare = previousOperator.CompanyActivity.PrimaryActivityOfCompany;
                        Activities.SecondaryActivityOfCompanyCompare = previousOperator.CompanyActivity.SecondaryActivityOfCompany;
                        // END OF tab_1_1_3

                        // START OF tab_1_1_4
                        DocumentsV2.ForCompare = true;
                        DocumentsV2.DocumentsViewState = _operator.Documents.ToList();
                        DocumentsV2.DocumentsViewStatePrevious = previousOperator.Documents.ToList();
                        DocumentsV2.CurrentOperator = _operator;
                        DocumentsV2.PreviousOperator = previousOperator;
                        // END OF tab_1_1_4

                        if ((_operator.IsImporter.HasValue && _operator.IsImporter.Value) != (previousOperator.IsImporter.HasValue && previousOperator.IsImporter.Value))
                            CheckBox_IsImporterCompare.Attributes.Add("style", "border: 3px solid red;");
                        if ((_operator.IsExporter.HasValue && _operator.IsExporter.Value) != (previousOperator.IsExporter.HasValue && previousOperator.IsExporter.Value))
                            CheckBox_IsExporterCompare.Attributes.Add("style", "border: 3px solid red;");
                    }
                    else
                    {
                        // START OF tab_1_1_2 
                        DeclarationLegalInformations.CurrentLegalInformation = _operator.LegalInformation;
                        CheckBox_IsImporter.Checked = (_operator.IsImporter.HasValue && _operator.IsImporter.Value);
                        CheckBox_IsExporter.Checked = (_operator.IsExporter.HasValue && _operator.IsExporter.Value);
                        // END OF tab_1_1_2

                        // START OF tab_1_1_3
                        Activities.CurrentOperator = _operator;
                        Activities.ForCompare = false;
                        Activities.PrimaryActivityOfCompany = _operator.CompanyActivity.PrimaryActivityOfCompany;
                        Activities.SecondaryActivityOfCompany = _operator.CompanyActivity.SecondaryActivityOfCompany;
                        // END OF tab_1_1_3

                        // START OF tab_1_1_4
                        DocumentsV2.DocumentsViewState = _operator.Documents.ToList();
                        DocumentsV2.CurrentOperator = _operator;
                        // END OF tab_1_1_4
                    }
                    // EDITING END BY SOUFIANE


                    //DocumentsV2.ForView = true;
                    Visits.CurrentLegalInformationId = _operator.CodeLegalInformations;
                    Visits.OperatorVisits = _operator.Visits.Where(a => a.IsPrincipal).ToList();
                    if (_operator.CancellationRequestSent != null && _operator.CancellationRequestSent.Value)
                        ActionCadreDCSASD.ShowCancelAction();
                    else
                        ActionCadreDCSASD.HideCancelAction();
                    DemandeHistory.CurrentCodeOperator = _operator.Id;
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

       


    }
}