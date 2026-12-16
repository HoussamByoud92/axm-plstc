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
	public partial class IndustrialBagUsers : System.Web.UI.Page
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
                    MonthlyDeclarations_IndustrialBagUsers_StockOfIndustrialBags.MonthlyDeclarationsForRegisterOfPbUsers = Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.StockOfIndustrialBags;
                    MonthlyDeclarations_IndustrialBagUsers_ImportedIndustrialBags.MonthlyDeclarationsForRegisterOfPbUsers = Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.ImportedIndustrialBags;
                    MonthlyDeclarations_IndustrialBagUsers_LocalPurchasesOfIndustrialBags.MonthlyDeclarationsForRegisterOfPbUsers = Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.LocalPurchasesOfIndustrialBags;
                    MonthlyDeclarations_IndustrialBagUsers_IndustrialBagsConsumedForPackaging.MonthlyDeclarationsForRegisterOfPbUsers = Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedForPackaging;
                    MonthlyDeclarations_IndustrialBagUsers_IndustrialBagsConsumedPerFinishedProductPackaged.MonthlyDeclarationsForRegisterOfPbUsers = Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedPerFinishedProductPackaged;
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

                MonthlyDeclarations_IndustrialBagUsers_StockOfIndustrialBags.Refresh(codeYear, codeOperator);
                MonthlyDeclarations_IndustrialBagUsers_ImportedIndustrialBags.Refresh(codeYear, codeOperator);
                MonthlyDeclarations_IndustrialBagUsers_LocalPurchasesOfIndustrialBags.Refresh(codeYear, codeOperator);
                MonthlyDeclarations_IndustrialBagUsers_IndustrialBagsConsumedForPackaging.Refresh(codeYear, codeOperator);
                MonthlyDeclarations_IndustrialBagUsers_IndustrialBagsConsumedPerFinishedProductPackaged.Refresh(codeYear, codeOperator);
                MonitoringImportsForIndustrialBags_IndustrialBagUsers.Refresh(codeYear, codeOperator);
                MonitoringLocalPurchasesForIndustrialBags_IndustrialBagUsers.Refresh(codeYear, codeOperator);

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

                MonthlyDeclarations_IndustrialBagUsers_StockOfIndustrialBags.Refresh(codeYear, codeOperator);
                MonthlyDeclarations_IndustrialBagUsers_ImportedIndustrialBags.Refresh(codeYear, codeOperator);
                MonthlyDeclarations_IndustrialBagUsers_LocalPurchasesOfIndustrialBags.Refresh(codeYear, codeOperator);
                MonthlyDeclarations_IndustrialBagUsers_IndustrialBagsConsumedForPackaging.Refresh(codeYear, codeOperator);
                MonthlyDeclarations_IndustrialBagUsers_IndustrialBagsConsumedPerFinishedProductPackaged.Refresh(codeYear, codeOperator);
                MonitoringImportsForIndustrialBags_IndustrialBagUsers.Refresh(codeYear, codeOperator);
                MonitoringLocalPurchasesForIndustrialBags_IndustrialBagUsers.Refresh(codeYear, codeOperator);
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
                var @operator = u.GetConsumersByDeclarant();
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