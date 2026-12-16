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
    public partial class PlasticRMTransformersDetail : System.Web.UI.Page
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

        public bool? ForViewRepporting
        {
            get
            {
                if (Request.QueryString["ForViewRepporting"] == null || string.IsNullOrWhiteSpace(Request.QueryString["ForViewRepporting"])
                                                           || !bool.TryParse(Request.QueryString["ForViewRepporting"], out var _bool)) return null;
                return _bool;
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

        public List<MechanismHangar> MechanismHangarsViewState
        {
            get
            {
                if (ViewState["MechanismHangarsViewState"] == null) ViewState["MechanismHangarsViewState"] = new List<MechanismHangar>();
                return ViewState["MechanismHangarsViewState"] as List<MechanismHangar>;
            }
            set => ViewState["MechanismHangarsViewState"] = value;
        }

        public List<ManufacturedProduct> ManufacturedProductsViewState
        {
            get
            {
                if (ViewState["ManufacturedProductsViewState"] == null) ViewState["ManufacturedProductsViewState"] = new List<ManufacturedProduct>();
                return ViewState["ManufacturedProductsViewState"] as List<ManufacturedProduct>;
            }
            set => ViewState["ManufacturedProductsViewState"] = value;
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
                if (!ConnectedUser.Roles.Any(x => x.ID == HelperClass.CadreDsasd))
                    Response.Redirect("~/UnauthorizedAction.aspx", true);

                if (!Page.IsPostBack)
                {                   
                    DeclarationLegalInformations.ForView = true;
                   
                    DropDownList_SourceSupplyOfRawMaterial.Enabled = false;
                    DropDownList_SourceOfRecycledRawMaterial.Enabled = false;
                    DropDownList_RawMaterialSupply.Enabled = false;
                    RadioButton_IsCompany.Enabled = false;
                    RadioButton_IsPhysicalPerson.Enabled = false;

                    DropDownList_SourceSupplyOfRawMaterial_Compare.Enabled = false;
                    DropDownList_SourceOfRecycledRawMaterial_Compare.Enabled = false;
                    DropDownList_RawMaterialSupply_Compare.Enabled = false;
                    RadioButton_IsCompany_Compare.Enabled = false;
                    RadioButton_IsPhysicalPerson_Compare.Enabled = false;

                    DropDownList_SourceSupplyOfRawMaterial_Current.Enabled = false;
                    DropDownList_SourceOfRecycledRawMaterial_Current.Enabled = false;
                    DropDownList_RawMaterialSupply_Current.Enabled = false;
                    RadioButton_IsCompany_Current.Enabled = false;
                    RadioButton_IsPhysicalPerson_Current.Enabled = false;

                    if (ForViewRepporting.HasValue && ForViewRepporting.Value)
                    {
                        DocumentsV2.ForView = true;
                        ThirdA.InnerText = "Détails";
                        liTraitement.Visible = false;
                        tab_1_1_1.Visible = false;
                        var id = "tab_1_1_2";
                        SecondA.InnerText = "Recherche";
                        SecondA.Attributes.Add("href", "../Search.aspx");
                        ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                    }

                    if (ForView.HasValue && ForView.Value)
                    {
                        ThirdA.InnerText = "Détails";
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
                    DocumentsV2.CodeOperatorType = (int)Enumerations.OperatorTypes.RawMaterialTransformers;
                    ActionCadreDCSASD.CodeOperatorType = (int)Enumerations.OperatorTypes.RawMaterialTransformers;
                }

                using (var u = new UtilitiesClass())
                {
                    var _operator = u.GetOperatorById(CurrentDeclarationId.Value);
                    if (_operator == null) throw new Exception("No declaration with the supplied id was found in database !!");


                    // EDITING START BY SOUFIANE
                    if (_operator.CodePreviousVersion != null && _operator.CodePreviousVersion > 0)
                    {
                        PopulateCurrent();
                        PopulateCompare();

                        // START OF tab_1_1_2 
                        PlaceHolder_DeclarationLegalInformations.Controls.Clear();
                        div_specificLegalInfos.Visible = false;
                        var DeclarationLegalInformationsCurrent = (DeclarationLegalInformations)LoadControl("~/UserControls/DeclarationLegalInformations.ascx");
                        DeclarationLegalInformationsCurrent.ID = "DeclarationLegalInformationsCurrent";
                        var DeclarationLegalInformationsCompare = (DeclarationLegalInformationsCompare)LoadControl("~/UserControls/DeclarationLegalInformationsCompare.ascx");
                        DeclarationLegalInformationsCompare.ID = "DeclarationLegalInformationsCompare";

                        var previousOperator = u.GetOperatorById(_operator.CodePreviousVersion.Value);
                        DeclarationLegalInformationsCurrent.CurrentLegalInformation = _operator.LegalInformation;
                        DeclarationLegalInformationsCompare.CurrentLegalInformationCompare = _operator.LegalInformation;
                        DeclarationLegalInformationsCompare.PreviousLegalInformationCompare = previousOperator.LegalInformation;

                        DropDownList_SourceSupplyOfRawMaterial_Current.SelectedValue = _operator.LegalInformation.CodeSourceSupplyOfRawMaterial.ToString();
                        DropDownList_SourceOfRecycledRawMaterial_Current.SelectedValue = _operator.LegalInformation.CodeSourceOfRecycledRawMaterial.ToString();
                        DropDownList_RawMaterialSupply_Current.SelectedValue = _operator.LegalInformation.CodeRawMaterialSupply.ToString();
                        RadioButton_IsCompany_Current.Checked = _operator.IsCompany.HasValue && _operator.IsCompany.Value;
                        RadioButton_IsPhysicalPerson_Current.Checked = !(_operator.IsCompany.HasValue && _operator.IsCompany.Value);

                        DropDownList_SourceSupplyOfRawMaterial_Compare.SelectedValue = previousOperator.LegalInformation.CodeSourceSupplyOfRawMaterial.ToString();
                        DropDownList_SourceOfRecycledRawMaterial_Compare.SelectedValue = previousOperator.LegalInformation.CodeSourceOfRecycledRawMaterial.ToString();
                        DropDownList_RawMaterialSupply_Compare.SelectedValue = previousOperator.LegalInformation.CodeRawMaterialSupply.ToString();
                        RadioButton_IsCompany_Compare.Checked = previousOperator.IsCompany.HasValue && previousOperator.IsCompany.Value;
                        RadioButton_IsPhysicalPerson_Compare.Checked = !(previousOperator.IsCompany.HasValue && previousOperator.IsCompany.Value);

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

                        if (_operator.LegalInformation.CodeSourceSupplyOfRawMaterial != previousOperator.LegalInformation.CodeSourceSupplyOfRawMaterial)
                            DropDownList_SourceSupplyOfRawMaterial_Compare.Attributes.Add("style", "border: 3px solid red;");
                        if ((_operator.IsCompany.HasValue && _operator.IsCompany.Value) != (previousOperator.IsCompany.HasValue && previousOperator.IsCompany.Value))
                            div_IsCompanyOrPhysicalPerson_Compare.Attributes.Add("style", "border: 3px solid red;");
                        if (_operator.LegalInformation.SourceOfRecycledRawMaterial != previousOperator.LegalInformation.SourceOfRecycledRawMaterial)
                            DropDownList_SourceOfRecycledRawMaterial_Compare.Attributes.Add("style", "border: 3px solid red;");
                        if (_operator.LegalInformation.RawMaterialSupply != previousOperator.LegalInformation.RawMaterialSupply)
                            DropDownList_RawMaterialSupply_Compare.Attributes.Add("style", "border: 3px solid red;");
                    }
                    else
                    {
                        Populate();
                        // START OF tab_1_1_2 
                        DeclarationLegalInformations.CurrentLegalInformation = _operator.LegalInformation;

                        if (_operator.LegalInformation.CodeRawMaterialSupply != null) DropDownList_RawMaterialSupply.SelectedValue = _operator.LegalInformation.CodeRawMaterialSupply.ToString();
                        if (_operator.LegalInformation.CodeSourceSupplyOfRawMaterial != null) DropDownList_SourceSupplyOfRawMaterial.SelectedValue = _operator.LegalInformation.CodeSourceSupplyOfRawMaterial.ToString();
                        if (_operator.LegalInformation.CodeSourceOfRecycledRawMaterial != null) DropDownList_SourceOfRecycledRawMaterial.SelectedValue = _operator.LegalInformation.CodeSourceOfRecycledRawMaterial.ToString();


                        //DropDownList_SourceSupplyOfRawMaterial.SelectedValue = _operator.LegalInformation.CodeSourceSupplyOfRawMaterial.ToString();
                        //DropDownList_SourceOfRecycledRawMaterial.SelectedValue = _operator.LegalInformation.CodeSourceOfRecycledRawMaterial.ToString();
                        //DropDownList_RawMaterialSupply.SelectedValue = _operator.LegalInformation.CodeRawMaterialSupply.ToString();




                        RadioButton_IsCompany.Checked = _operator.IsCompany.HasValue && _operator.IsCompany.Value;
                        RadioButton_IsPhysicalPerson.Checked = !(_operator.IsCompany.HasValue && _operator.IsCompany.Value);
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

        public void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var sources = u.GetSourceSupplyOfRawMaterial();
                DropDownList_SourceSupplyOfRawMaterial.DataSource = sources;
                DropDownList_SourceSupplyOfRawMaterial.DataTextField = "Name";
                DropDownList_SourceSupplyOfRawMaterial.DataValueField = "ID";
                DropDownList_SourceSupplyOfRawMaterial.DataBind();

                var rawMaterialSupplies = u.GetRawMaterialSupplies();
                DropDownList_RawMaterialSupply.DataSource = rawMaterialSupplies;
                DropDownList_RawMaterialSupply.DataTextField = "Name";
                DropDownList_RawMaterialSupply.DataValueField = "Id";
                DropDownList_RawMaterialSupply.DataBind();

                var SourceOfRecycledRawMaterials = u.GetSourceOfRecycledRawMaterials();
                DropDownList_SourceOfRecycledRawMaterial.DataSource = SourceOfRecycledRawMaterials;
                DropDownList_SourceOfRecycledRawMaterial.DataTextField = "Name";
                DropDownList_SourceOfRecycledRawMaterial.DataValueField = "Id";
                DropDownList_SourceOfRecycledRawMaterial.DataBind();
            }
        }

        public void PopulateCurrent()
        {
            using (var u = new UtilitiesClass())
            {
                var sources = u.GetSourceSupplyOfRawMaterial();
                DropDownList_SourceSupplyOfRawMaterial_Current.DataSource = sources;
                DropDownList_SourceSupplyOfRawMaterial_Current.DataTextField = "Name";
                DropDownList_SourceSupplyOfRawMaterial_Current.DataValueField = "ID";
                DropDownList_SourceSupplyOfRawMaterial_Current.DataBind();

                var rawMaterialSupplies = u.GetRawMaterialSupplies();
                DropDownList_RawMaterialSupply_Current.DataSource = rawMaterialSupplies;
                DropDownList_RawMaterialSupply_Current.DataTextField = "Name";
                DropDownList_RawMaterialSupply_Current.DataValueField = "Id";
                DropDownList_RawMaterialSupply_Current.DataBind();

                var SourceOfRecycledRawMaterials = u.GetSourceOfRecycledRawMaterials();
                DropDownList_SourceOfRecycledRawMaterial_Current.DataSource = SourceOfRecycledRawMaterials;
                DropDownList_SourceOfRecycledRawMaterial_Current.DataTextField = "Name";
                DropDownList_SourceOfRecycledRawMaterial_Current.DataValueField = "Id";
                DropDownList_SourceOfRecycledRawMaterial_Current.DataBind();
            }
        }

        public void PopulateCompare()
        {
            using (var u = new UtilitiesClass())
            {
                var sources = u.GetSourceSupplyOfRawMaterial();
                DropDownList_SourceSupplyOfRawMaterial_Compare.DataSource = sources;
                DropDownList_SourceSupplyOfRawMaterial_Compare.DataTextField = "Name";
                DropDownList_SourceSupplyOfRawMaterial_Compare.DataValueField = "ID";
                DropDownList_SourceSupplyOfRawMaterial_Compare.DataBind();

                var rawMaterialSupplies = u.GetRawMaterialSupplies();
                DropDownList_RawMaterialSupply_Compare.DataSource = rawMaterialSupplies;
                DropDownList_RawMaterialSupply_Compare.DataTextField = "Name";
                DropDownList_RawMaterialSupply_Compare.DataValueField = "Id";
                DropDownList_RawMaterialSupply_Compare.DataBind();

                var SourceOfRecycledRawMaterials = u.GetSourceOfRecycledRawMaterials();
                DropDownList_SourceOfRecycledRawMaterial_Compare.DataSource = SourceOfRecycledRawMaterials;
                DropDownList_SourceOfRecycledRawMaterial_Compare.DataTextField = "Name";
                DropDownList_SourceOfRecycledRawMaterial_Compare.DataValueField = "Id";
                DropDownList_SourceOfRecycledRawMaterial_Compare.DataBind();
            }
        }

      
    }
}