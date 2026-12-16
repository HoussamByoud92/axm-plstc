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

namespace InternalPortal.ActivityDeclaration.Search
{
    public partial class PlasticRmTransformersView : System.Web.UI.Page
    {
        public int? CurrentDeclarationId
        {
            get
            {
                if (Request.QueryString["Id"] == null || string.IsNullOrWhiteSpace(Request.QueryString["Id"])) return null;
                return int.Parse(Request.QueryString["Id"]);
            }
        }

        public bool? ForUpdate
        {
            get
            {
                if (Request.QueryString["ForUpdate"] == null || string.IsNullOrWhiteSpace(Request.QueryString["ForUpdate"])
                                                             || !bool.TryParse(Request.QueryString["ForUpdate"], out var @bool)) return null;
                return @bool;
            }
        }

        public bool? ForView
        {
            get
            {
                if (Request.QueryString["ForView"] == null || string.IsNullOrWhiteSpace(Request.QueryString["ForView"])
                                                           || !bool.TryParse(Request.QueryString["ForView"], out var @bool)) return null;
                return @bool;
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
                    DocumentsV2.ForView = true;
                    DropDownList_SourceSupplyOfRawMaterial.Enabled = false;
                    TextBox_PrimaryActivityOfCompany.ReadOnly = true;
                    TextBox_SecondaryActivityOfCompany.ReadOnly = true;
                    GridView_MechanismHangar.Columns[3].Visible = false;
                    div_AddMechanismHangar.Visible = false;
                    GridView_ManufacturedProduct.Columns[3].Visible = false;
                    div_AddManufacturedProduct.Visible = false;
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
                        TextBox_PrimaryActivityOfCompany.Text = @operator.CompanyActivity.PrimaryActivityOfCompany;
                        TextBox_SecondaryActivityOfCompany.Text = @operator.CompanyActivity.SecondaryActivityOfCompany;
                        DocumentsV2.DocumentsViewState = @operator.Documents.ToList();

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

        protected void LinkButton_AddMechanismHangar_Click(object sender, EventArgs e)
        {
            Page.Validate("AddMechanismHangar");
            if (!Page.IsValid) return;
            try
            {
                var mechanismHangar = new MechanismHangar
                {
                    CodeMechanismActivity = int.Parse(DropDownList_MechanismActivity.SelectedValue),
                };

                if (!double.TryParse(TextBox_DailyProductionCapacity.Text, out var @decimal))
                    throw new ArgumentException("Couldnt parse the text : TextBox_DailyProductionCapacity");
                mechanismHangar.DailyProductionCapacity__tons_ = @decimal;

                var code = TextBox_SerialNumber.Text;
                mechanismHangar.SerialNumber = code;

                mechanismHangar.MechanismActivity = new MechanismActivity { Name = DropDownList_MechanismActivity.SelectedItem.Text };
                MechanismHangarsViewState.Add(mechanismHangar);
                RefreshMechanismHangar();

                DropDownList_MechanismActivity.ClearSelection();
                TextBox_DailyProductionCapacity.Text = string.Empty;
                TextBox_SerialNumber.Text = string.Empty;

                var id = "tab_1_1_3";
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddMechanismHangar_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_MechanismHangar_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteMechanism", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rowIndex = Convert.ToInt32(e.CommandArgument);
                    MechanismHangarsViewState.RemoveAt(rowIndex);
                    RefreshMechanismHangar();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_MechanismHangar_RowCommand", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_AddManufacturedProduct_Click(object sender, EventArgs e)
        {
            Page.Validate("AddManufacturedProduct");
            if (!Page.IsValid) return;
            try
            {
                var manufacturedProduct = new ManufacturedProduct
                {
                    CodeProduct = int.Parse(DropDownList_Product.SelectedValue),
                    Description = TextBox_Description.Text.Trim(),
                    Product = new Product { Name = DropDownList_Product.SelectedItem.Text }
                };
                foreach (ListItem item in CheckBoxList_MaterialsUsed.Items)
                {
                    if (item.Selected)
                        manufacturedProduct.Materials.Add(new Material { Id = int.Parse(item.Value), Name = item.Text });
                }

                ManufacturedProductsViewState.Add(manufacturedProduct);
                RefreshManufacturedProduct();

                DropDownList_Product.ClearSelection();
                TextBox_Description.Text = string.Empty;
                CheckBoxList_MaterialsUsed.ClearSelection();

                var id = "tab_1_1_3";
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddManufacturedProduct_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_ManufacturedProduct_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteProduct", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rowIndex = Convert.ToInt32(e.CommandArgument);
                    ManufacturedProductsViewState.RemoveAt(rowIndex);
                    RefreshManufacturedProduct();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_ExorterActivity_RowCommand", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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

                var materials = u.GetMaterials();
                CheckBoxList_MaterialsUsed.DataSource = materials;
                CheckBoxList_MaterialsUsed.DataTextField = "Name";
                CheckBoxList_MaterialsUsed.DataValueField = "Id";
                CheckBoxList_MaterialsUsed.DataBind();

                var mechanismActivities = u.GetMechanismActivities();
                DropDownList_MechanismActivity.DataSource = mechanismActivities;
                DropDownList_MechanismActivity.DataTextField = "Name";
                DropDownList_MechanismActivity.DataValueField = "Id";
                DropDownList_MechanismActivity.DataBind();

                var products = u.GetProducts(ofTransformers:true);
                DropDownList_Product.DataSource = products;
                DropDownList_Product.DataTextField = "Name";
                DropDownList_Product.DataValueField = "Id";
                DropDownList_Product.DataBind();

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
    }
}