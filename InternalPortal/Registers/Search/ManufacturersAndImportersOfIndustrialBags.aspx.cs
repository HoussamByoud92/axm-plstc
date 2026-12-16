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
	public partial class ManufacturersAndImportersOfIndustrialBags : System.Web.UI.Page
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
                    MonthlyDeclarations_QuantityOfBagsImportedAndManufactured.MonthlyDeclarationsForRegisterOfManufacturers = Enumerations.MonthlyDeclarationsForRegisterOfManufacturers.QuantityOfBagsImportedAndManufactured;
                    MonthlyDeclarations_FinalStockOfPBags.MonthlyDeclarationsForRegisterOfManufacturers = Enumerations.MonthlyDeclarationsForRegisterOfManufacturers.FinalStockOfPBags;
                    MonthlyDeclarations_TotalBagSalesTransactions.MonthlyDeclarationsForRegisterOfManufacturers = Enumerations.MonthlyDeclarationsForRegisterOfManufacturers.TotalBagSalesTransactions;
                    
                  
                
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

                MonthlyDeclarations_QuantityOfBagsImportedAndManufactured.Refresh(codeYear, codeOperator);
                MonthlyDeclarations_FinalStockOfPBags.Refresh(codeYear, codeOperator);
                MonthlyDeclarations_TotalBagSalesTransactions.Refresh(codeYear, codeOperator);

                MonitoringImportsForIndustrialBags.Refresh(codeYear, codeOperator);
                MonitoringManufacturesForPlasticBags.Refresh(codeYear, codeOperator);
                MonitoringSalesForPlasticBags.Refresh(codeYear, codeOperator);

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

                MonthlyDeclarations_QuantityOfBagsImportedAndManufactured.Refresh(codeYear, codeOperator);
                MonthlyDeclarations_FinalStockOfPBags.Refresh(codeYear, codeOperator);
                MonthlyDeclarations_TotalBagSalesTransactions.Refresh(codeYear, codeOperator);

                MonitoringImportsForIndustrialBags.Refresh(codeYear, codeOperator);
                MonitoringManufacturesForPlasticBags.Refresh(codeYear, codeOperator);
                MonitoringSalesForPlasticBags.Refresh(codeYear, codeOperator);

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
                var @operator = u.GetManufacturersAndImportersOfIndustrialBags();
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