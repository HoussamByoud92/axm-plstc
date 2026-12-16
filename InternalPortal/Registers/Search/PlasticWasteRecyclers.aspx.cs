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
    public partial class PlasticWasteRecyclers : System.Web.UI.Page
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
                    MonthlyDeclarationsForElectricityConsumption.MonthlyDeclarationsForElectricityConsumptionRegister = Enumerations.MonthlyDeclarationsForElectricityConsumptionRegister.ElectricityConsumptionForRecyclers;
                    
                    MonthlyDeclarationsForFinishedProducts.MonthlyDeclarationsForFinishedProductsRecyclersRegister = Enumerations.MonthlyDeclarationsForFinishedProductsRecyclersRegister.FinishedProductsManufactured;
                    MonthlyDeclarationsForFinishedProducts1.MonthlyDeclarationsForFinishedProductsRecyclersRegister = Enumerations.MonthlyDeclarationsForFinishedProductsRecyclersRegister.FinishedProductsStock;
                    MonthlyDeclarationsForFinishedProducts2.MonthlyDeclarationsForFinishedProductsRecyclersRegister = Enumerations.MonthlyDeclarationsForFinishedProductsRecyclersRegister.TotalSalesForFinishedProducts;

                    MonthlyDeclarationsForPlasticWastes.MonthlyDeclarationsForWasteRecyclersRegister = Enumerations.MonthlyDeclarationsForWasteRecyclersRegister.LocalPurchasesForPlasticWastes;
                    MonthlyDeclarationsForPlasticWastes1.MonthlyDeclarationsForWasteRecyclersRegister = Enumerations.MonthlyDeclarationsForWasteRecyclersRegister.PlasticWastesConsumed;
                    MonthlyDeclarationsForPlasticWastes2.MonthlyDeclarationsForWasteRecyclersRegister = Enumerations.MonthlyDeclarationsForWasteRecyclersRegister.PlasticWastesImported;
                    MonthlyDeclarationsForPlasticWastes3.MonthlyDeclarationsForWasteRecyclersRegister = Enumerations.MonthlyDeclarationsForWasteRecyclersRegister.PlasticWastesInventory;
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

                monitoringImportsForPlasticWastes.Refresh(codeYear, codeOperator);
                monitoringLocalPurchasesForPlasticWastes.Refresh(codeYear, codeOperator);
                monitoringSalesForFinishedProducts.Refresh(codeYear, codeOperator);

                MonthlyDeclarationsForElectricityConsumption.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForFinishedProducts.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForFinishedProducts1.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForFinishedProducts2.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForPlasticWastes.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForPlasticWastes1.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForPlasticWastes2.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForPlasticWastes3.Refresh(codeYear, codeOperator);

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

                monitoringImportsForPlasticWastes.Refresh(codeYear, codeOperator);
                monitoringLocalPurchasesForPlasticWastes.Refresh(codeYear, codeOperator);
                monitoringSalesForFinishedProducts.Refresh(codeYear, codeOperator);

                MonthlyDeclarationsForElectricityConsumption.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForFinishedProducts.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForFinishedProducts1.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForFinishedProducts2.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForPlasticWastes.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForPlasticWastes1.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForPlasticWastes2.Refresh(codeYear, codeOperator);
                MonthlyDeclarationsForPlasticWastes3.Refresh(codeYear, codeOperator);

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
                var @operator = u.GetRecyclersOfIndustrialBags();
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