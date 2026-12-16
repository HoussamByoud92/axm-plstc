using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;
using Utilities.WorkflowServiceReference;

namespace InternalPortal.ActivityDeclaration.Delegations
{
    public partial class PlasticRmTransformersDetail : System.Web.UI.Page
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
                if (!ConnectedUser.Roles.Any(x => x.ID == HelperClass.Controleur) || !ConnectedUser.CodeDelegation.HasValue)
                    Response.Redirect("~/UnauthorizedAction.aspx", true);

                if (!Page.IsPostBack)
                {
                    DeclarationLegalInformations.ForView = true;
                    DocumentsV2.ForView = true;
                    DropDownList_SourceSupplyOfRawMaterial.Enabled = false;
                    DropDownList_SourceOfRecycledRawMaterial.Enabled = false;
                    DropDownList_RawMaterialSupply.Enabled = false;
                    CheckBoxList_ActivitesDeclarantes.Enabled = false;
                    TextBox_SecondaryActivityOfCompany.ReadOnly = true;
                    RadioButton_IsCompany.Enabled = false;
                    RadioButton_IsPhysicalPerson.Enabled = false;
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
                    if (!CurrentVisitId.HasValue) throw new Exception("No Code Visit was found in URL !");
                    if (!ConnectedUser.Roles.Any(x => x.ID == HelperClass.Controleur) || !ConnectedUser.CodeDelegation.HasValue)
                        Response.Redirect("~/UnauthorizedAction.aspx", true);

                    using (var u = new UtilitiesClass())
                    {
                        var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                        if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");

                        Populate();

                        //DeclarationLegalInformations.HideStore();
                        DeclarationLegalInformations.CurrentLegalInformation = @operator.LegalInformation;
                        DropDownList_SourceSupplyOfRawMaterial.SelectedValue = @operator.LegalInformation.CodeSourceSupplyOfRawMaterial.ToString();
                        DropDownList_SourceOfRecycledRawMaterial.SelectedValue = @operator.LegalInformation.CodeSourceOfRecycledRawMaterial.ToString();
                        DropDownList_RawMaterialSupply.SelectedValue = @operator.LegalInformation.CodeRawMaterialSupply.ToString();
                        RefreshActivitesDeclarantes(); // TextBox_PrimaryActivityOfCompany.Text = @operator.CompanyActivity.PrimaryActivityOfCompany;
                        TextBox_SecondaryActivityOfCompany.Text = @operator.CompanyActivity.SecondaryActivityOfCompany;
                        RadioButton_IsCompany.Checked = @operator.IsCompany.HasValue && @operator.IsCompany.Value;
                        RadioButton_IsPhysicalPerson.Checked = !(@operator.IsCompany.HasValue && @operator.IsCompany.Value);
                        DocumentsV2.DocumentsViewState = @operator.Documents.ToList();
                        var currentVisit = u.GetVisitById(CurrentVisitId.Value);
                        if (currentVisit == null) throw new Exception("No visit with the supplied id was found in database !");
                        if (currentVisit.IsPrincipal)
                        {
                            Visits.Visible = true;
                            Visits.OperatorVisits = currentVisit.Visits1.ToList();
                            Visits.CurrentLegalInformationId = @operator.CodeLegalInformations;
                        }                        

                        var mechanismHangars = @operator.CompanyActivity.MechanismHangars;
                        if (mechanismHangars != null && mechanismHangars.Count > 0)
                            mechanismHangars.ToList().ForEach(x => MechanismHangarsViewState.Add(x));

                        var manufacturedProducts = @operator.CompanyActivity.ManufacturedProducts;
                        if (manufacturedProducts != null && manufacturedProducts.Count > 0)
                            ManufacturedProductsViewState = manufacturedProducts.ToList();
                    }
                    DocumentsV2.CodeOperatorType = (int)Enumerations.OperatorTypes.RawMaterialTransformers;

                    RefreshMechanismHangar();
                    RefreshManufacturedProduct();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        public void RefreshActivitesDeclarantes()
        {
            using (var u = new UtilitiesClass())
            {
                CheckBoxList_ActivitesDeclarantes.Items.Clear();
                CheckBoxList_ActivitesDeclarantes.DataSource = u.GetActivitesDeclarantesByIdOperatorTypes(1);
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
        public void RefreshMechanismHangar()
        {
            GridView_MechanismHangar.DataSource = MechanismHangarsViewState;
            GridView_MechanismHangar.DataBind();
        }

        public void RefreshManufacturedProduct()
        {
            GridView_ManufacturedProduct.DataSource = ManufacturedProductsViewState;
            GridView_ManufacturedProduct.DataBind();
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

                var sourceOfRecycledRawMaterials = u.GetSourceOfRecycledRawMaterials();
                DropDownList_SourceOfRecycledRawMaterial.DataSource = sourceOfRecycledRawMaterials;
                DropDownList_SourceOfRecycledRawMaterial.DataTextField = "Name";
                DropDownList_SourceOfRecycledRawMaterial.DataValueField = "Id";
                DropDownList_SourceOfRecycledRawMaterial.DataBind();
            }
        }

        protected void LinkButton_ImprimerDataSociete_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    using (var u = new UtilitiesClass())
            //    {
            //        var Operator = u.GetOperatorById(CurrentDeclarationId.Value);
            //        if (Operator != null)
            //        {
            //            var receiptPath = GenerateDocuments.GenerateDonneesSociete(Operator);
            //            //var bytes = System.IO.File.ReadAllBytes(receiptPath);
            //            if (!string.IsNullOrWhiteSpace(receiptPath))
            //            {
            //                this.Page.DownloadDocument(receiptPath);
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
            //    ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            //}
        }
    }
}