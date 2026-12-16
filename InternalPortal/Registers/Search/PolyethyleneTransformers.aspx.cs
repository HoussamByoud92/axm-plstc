using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.Registers.Search
{
    public partial class PolyethyleneTransformers : System.Web.UI.Page
    {
        public User ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Populate();

                    // Refresh();
                }
                if (!Page.IsPostBack)
                {
                    MonthlyDeclarationsForElectricityConsumption.MonthlyDeclarationsForElectricityConsumptionRegister = Enumerations.MonthlyDeclarationsForElectricityConsumptionRegister.ElectricityConsumptionForTransformers;

                    MonthlyDeclarationsForFinishedProducts.MonthlyDeclarationsForFinishedProductsTransformersRegister = Enumerations.MonthlyDeclarationsForFinishedProductsTransformersRegister.FinishedProducts;
                    MonthlyDeclarationsForFinishedProducts1.MonthlyDeclarationsForFinishedProductsTransformersRegister = Enumerations.MonthlyDeclarationsForFinishedProductsTransformersRegister.FinalStockFinishedProducts;
                    MonthlyDeclarationsForFinishedProducts2.MonthlyDeclarationsForFinishedProductsTransformersRegister = Enumerations.MonthlyDeclarationsForFinishedProductsTransformersRegister.TotalSalesFinishedProduct;
                    
                    MonthlyDeclarationsForRawMaterials.MonthlyDeclarationsForRawMaterialTransformersRegister = Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.LocalAcquisitionsRawMaterials;
                    MonthlyDeclarationsForRawMaterials1.MonthlyDeclarationsForRawMaterialTransformersRegister = Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsConsumed;
                    MonthlyDeclarationsForRawMaterials2.MonthlyDeclarationsForRawMaterialTransformersRegister = Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsImported;
                    MonthlyDeclarationsForRawMaterials3.MonthlyDeclarationsForRawMaterialTransformersRegister = Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.StockRawMaterials;
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_Operator_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var codeYear = int.Parse(DropDownList_Year.SelectedValue);
                var codeOperator = int.Parse(DropDownList_Operator.SelectedValue);

                monitoringImportsForRawMaterials.Refresh(codeYear, codeOperator);
                monitoringLocalPurchasesForRawMaterials.Refresh(codeYear, codeOperator);
                monitoringSalesForFinishedProducts.Refresh(codeYear, codeOperator);

                MonthlyDeclarationsForFinishedProducts.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForFinishedProducts1.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForFinishedProducts2.Refresh(codeYear, codeOperator);

                MonthlyDeclarationsForRawMaterials.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForRawMaterials1.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForRawMaterials2.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForRawMaterials3.Refresh(codeYear, codeOperator);

                MonthlyDeclarationsForElectricityConsumption.Refresh(codeYear, codeOperator);

                BilanMatiere.Refresh(codeOperator, codeYear);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Operator_SelectedIndexChanged", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_Year_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var codeYear = int.Parse(DropDownList_Year.SelectedValue);
                var codeOperator = int.Parse(DropDownList_Operator.SelectedValue);

                monitoringImportsForRawMaterials.Refresh(codeYear, codeOperator);
                monitoringLocalPurchasesForRawMaterials.Refresh(codeYear, codeOperator);
                monitoringSalesForFinishedProducts.Refresh(codeYear, codeOperator);

                MonthlyDeclarationsForFinishedProducts.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForFinishedProducts1.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForFinishedProducts2.Refresh(codeYear, codeOperator);

                MonthlyDeclarationsForRawMaterials.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForRawMaterials1.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForRawMaterials2.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForRawMaterials3.Refresh(codeYear, codeOperator);

                MonthlyDeclarationsForElectricityConsumption.Refresh(codeYear, codeOperator);

                BilanMatiere.Refresh(codeOperator, codeYear);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Year_SelectedIndexChanged", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var @operator = u.GetPolyethyleneTransformers();
                DropDownList_Operator.DataSource = @operator;
                DropDownList_Operator.DataTextField = "ICE";
                DropDownList_Operator.DataValueField = "Id";
                DropDownList_Operator.DataBind();

                var years = u.GetYears();
                DropDownList_Year.DataSource = years;
                DropDownList_Year.DataTextField = "Name";
                DropDownList_Year.DataValueField = "Id";
                DropDownList_Year.DataBind();
            }
        }
    }
}