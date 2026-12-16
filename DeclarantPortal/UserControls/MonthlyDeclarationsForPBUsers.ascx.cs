using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using Utilities;
using Helpers;

namespace DeclarantPortal.UserControls
{
    public partial class MonthlyDeclarationsForPbUsers : System.Web.UI.UserControl
    {
        public Declarant ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        public Enumerations.MonthlyDeclarationsForRegisterOfPbUsers MonthlyDeclarationsForRegisterOfPbUsers
        {
            get
            {
                if (ViewState["MonthlyDeclarationsForRegisterOfPBUsers"] == null || !Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.TryParse(ViewState["MonthlyDeclarationsForRegisterOfPBUsers"].ToString(), out Enumerations.MonthlyDeclarationsForRegisterOfPbUsers monthlyDeclarationsForRegisterOfPbUsers))
                    throw new Exception("Couldn't parse the value : MonthlyDeclarationsForRegisterOfPBUsers");
                return monthlyDeclarationsForRegisterOfPbUsers;
            }
            set => ViewState["MonthlyDeclarationsForRegisterOfPBUsers"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Populate();
                    Refresh();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Search_Click(object sender, EventArgs e)
        {
            try
            {
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Search_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_Operator_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LinkButton_AddNewBagType.Visible = DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue);
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Operator_SelectedIndexChanged", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_Year_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LinkButton_AddNewBagType.Visible = DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue);
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Year_SelectedIndexChanged", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_Declarations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                var commandName = e.CommandName;
                if (commandName.Equals("EditValue", StringComparison.InvariantCultureIgnoreCase)
                    || commandName.Equals("AddValue", StringComparison.InvariantCultureIgnoreCase))
                {
                    AdjustModalValue(commandName.Equals("EditValue", StringComparison.InvariantCultureIgnoreCase));
                    var lnkBtn = (LinkButton)e.CommandSource;
                    var myRow = (GridViewRow)lnkBtn.Parent.Parent;
                    var id = GridView_Declarations.DataKeys[myRow.RowIndex].Value.ToString();
                    if (!int.TryParse(id, out var codeDeclarationTypePBags)) throw new Exception("Couldn't parse DataKeys");
                    HiddenField_CodeDeclarationTypePBags.Value = codeDeclarationTypePBags.ToString();

                    var arguments = e.CommandArgument.ToString();
                    if (commandName.Equals("EditValue", StringComparison.InvariantCultureIgnoreCase))
                    {
                        HiddenField_CodeMonth.Value = arguments.Split(';')[0];
                        TextBox_OldValue.Text = arguments.Split(';')[1];
                    }
                    else HiddenField_CodeMonth.Value = arguments;

                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateValueModal();", true);
                }
                else if (commandName.Equals("UpdateType", StringComparison.InvariantCultureIgnoreCase))
                {
                    AdjustModalType(true);
                    var lnkBtn = (LinkButton)e.CommandSource;
                    var myRow = (GridViewRow)lnkBtn.Parent.Parent;
                    var id = GridView_Declarations.DataKeys[myRow.RowIndex].Value.ToString();
                    if (!int.TryParse(id, out var codeDeclarationTypePBags)) throw new Exception("Couldn't parse DataKeys");
                    HiddenField_CodeDeclarationType.Value = codeDeclarationTypePBags.ToString();

                    var argument = e.CommandArgument.ToString();
                    TextBox_TypeOldValue.Text = argument;

                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowModalAddUpdateType();", true);
                }
                else if (commandName.Equals("DeleteLigne", StringComparison.InvariantCultureIgnoreCase))
                {
                    HiddenField_CodeDeclarationTypeToDelete.Value = e.CommandArgument.ToString();

                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowConfirmModal();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_RowCommand", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_ConfirmDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(HiddenField_CodeDeclarationTypeToDelete.Value, out var codeDeclarationTypePBags)) throw new Exception("Couldn't parse HiddenField_CodeDeclarationTypeToDelete value");
                using (var u = new UtilitiesClass())
                {
                    switch (MonthlyDeclarationsForRegisterOfPbUsers)
                    {
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.ImportedIndustrialBags:
                            u.DeletePbUsersImportedIBagsTypesPBag(codeDeclarationTypePBags);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedForPackaging:
                            u.DeletePbUsersDeclarationIBagsConsumedForPackagingTypesPBag(codeDeclarationTypePBags);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedPerFinishedProductPackaged:
                            u.DeletePbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(codeDeclarationTypePBags);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.LocalPurchasesOfIndustrialBags:
                            u.DeletePbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(codeDeclarationTypePBags);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.StockOfIndustrialBags:
                            u.DeletePbUsersDeclarationStockOfIBagsTypesPBag(codeDeclarationTypePBags);
                            break;
                    }
                }

                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ConfirmDelete_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }

        }

        protected void GridView_Declarations_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView_Declarations.PageIndex = e.NewPageIndex;
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_PageIndexChanging", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_UpdateValue_Click(object sender, EventArgs e)
        {
            try
            {
                var codeDeclarationTypePBags = int.Parse(HiddenField_CodeDeclarationTypePBags.Value);
                var codeMonth = int.Parse(HiddenField_CodeMonth.Value);
                if (!Double.TryParse(TextBox_NewValue.Text, out var total))
                    throw new ArgumentException("Couldn't parse the text", "TextBox_NewValue");

                using (var u = new UtilitiesClass())
                {
                    switch (MonthlyDeclarationsForRegisterOfPbUsers)
                    {
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.ImportedIndustrialBags:
                            u.UpdatePbUsersImportedIBagsDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedForPackaging:
                            u.UpdatePbUsersDeclarationIBagsConsumedForPackagingDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.StockOfIndustrialBags:
                            u.UpdatePbUsersDeclarationStockOfIBagsDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.LocalPurchasesOfIndustrialBags:
                            u.UpdatePbUsersDeclarationLocalPurchasesOfIBagsDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedPerFinishedProductPackaged:
                            u.UpdatePbUsersIBagsConsumedPerFinishedProductPackagedDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth, total);
                            break;
                    }
                }

                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_UpdateValue_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_AddValue_Click(object sender, EventArgs e)
        {
            try
            {
                var codeDeclarationTypePBags = int.Parse(HiddenField_CodeDeclarationTypePBags.Value);
                var codeMonth = int.Parse(HiddenField_CodeMonth.Value);
                if (!Double.TryParse(TextBox_NewValue.Text, out var total))
                    throw new ArgumentException("Couldn't parse the text", "TextBox_Value");

                using (var u = new UtilitiesClass())
                {
                    switch (MonthlyDeclarationsForRegisterOfPbUsers)
                    {
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.ImportedIndustrialBags:
                            u.AddPbUsersImportedIBagsDetail(codeDeclarationTypePBags, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedForPackaging:
                            u.AddPbUsersDeclarationIBagsConsumedForPackagingDetail(codeDeclarationTypePBags, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedPerFinishedProductPackaged:
                            u.AddPbUsersIBagsConsumedPerFinishedProductPackagedDetail(codeDeclarationTypePBags, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.LocalPurchasesOfIndustrialBags:
                            u.AddPbUsersDeclarationLocalPurchasesOfIBagsDetail(codeDeclarationTypePBags, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.StockOfIndustrialBags:
                            u.AddPbUsersDeclarationStockOfIBagsDetail(codeDeclarationTypePBags, codeMonth, total);
                            break;
                    }
                }

                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddValue_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_AddNewBagType_Click(object sender, EventArgs e)
        {
            try
            {
                AdjustModalType(false);

                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowModalAddUpdateType();", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddType_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }

        }

        protected void LinkButton_UpdateType_Click(object sender, EventArgs e)
        {
            Page.Validate("AddUpdateType");
            if (!Page.IsValid)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowModalAddUpdateType();", true);
                return;
            }
            try
            {
                var codeDeclarationTypePBags = int.Parse(HiddenField_CodeDeclarationType.Value);

                using (var u = new UtilitiesClass())
                {
                    switch (MonthlyDeclarationsForRegisterOfPbUsers)
                    {
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.ImportedIndustrialBags:
                            u.UpdatePbUsersImportedIBagsTypesPBag(codeDeclarationTypePBags, TextBox_TypeNewValue.Text.Trim());
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedForPackaging:
                            u.UpdatePbUsersDeclarationIBagsConsumedForPackagingTypesPBag(codeDeclarationTypePBags, TextBox_TypeNewValue.Text.Trim());
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedPerFinishedProductPackaged:
                            u.UpdatePbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(codeDeclarationTypePBags, TextBox_TypeNewValue.Text.Trim());
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.LocalPurchasesOfIndustrialBags:
                            u.UpdatePbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(codeDeclarationTypePBags, TextBox_TypeNewValue.Text.Trim());
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.StockOfIndustrialBags:
                            u.UpdatePbUsersDeclarationStockOfIBagsTypesPBag(codeDeclarationTypePBags, TextBox_TypeNewValue.Text.Trim());
                            break;
                    }
                }

                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_UpdateType_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_AddType_Click(object sender, EventArgs e)
        {
            Page.Validate("AddUpdateType");
            if (!Page.IsValid)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowModalAddUpdateType();", true);
                return;
            }
            try
            {
                var codeYear = int.Parse(DropDownList_Year.SelectedValue);
                var codeOperator = int.Parse(DropDownList_Operator.SelectedValue);

                using (var u = new UtilitiesClass())
                {
                    switch (MonthlyDeclarationsForRegisterOfPbUsers)
                    {
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.ImportedIndustrialBags:
                            u.AddPbUsersImportedIBagsTypesPBag(codeYear, codeOperator, TextBox_TypeNewValue.Text);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedForPackaging:
                            u.AddPbUsersDeclarationIBagsConsumedForPackagingTypesPBag(codeYear, codeOperator, TextBox_TypeNewValue.Text);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedPerFinishedProductPackaged:
                            u.AddPbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(codeYear, codeOperator, TextBox_TypeNewValue.Text);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.LocalPurchasesOfIndustrialBags:
                            u.AddPbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(codeYear, codeOperator, TextBox_TypeNewValue.Text);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.StockOfIndustrialBags:
                            u.AddPbUsersDeclarationStockOfIBagsTypesPBag(codeYear, codeOperator, TextBox_TypeNewValue.Text);
                            break;
                    }
                }

                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddType_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void CustomValidator_Uniqueness_ServerValidate(object source, ServerValidateEventArgs args)
        {
            try
            {
                var codeYear = int.Parse(DropDownList_Year.SelectedValue);
                var codeOperator = int.Parse(DropDownList_Operator.SelectedValue);

                using (var u = new UtilitiesClass())
                {
                    switch (MonthlyDeclarationsForRegisterOfPbUsers)
                    {
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.ImportedIndustrialBags:
                            var item = u.GetPbUsersImportedIBagsTypesPBag(codeYear, codeOperator, TextBox_TypeNewValue.Text);
                            if (LinkButton_AddType.Visible)
                                args.IsValid = item == null;
                            else
                                args.IsValid = item == null || item.Id == int.Parse(HiddenField_CodeDeclarationType.Value);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedForPackaging:
                            var item2 = u.GetPbUsersDeclarationIBagsConsumedForPackagingTypesPBag(codeYear, codeOperator, TextBox_TypeNewValue.Text);
                            if (LinkButton_AddType.Visible)
                                args.IsValid = item2 == null;
                            else
                                args.IsValid = item2 == null || item2.Id == int.Parse(HiddenField_CodeDeclarationType.Value);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedPerFinishedProductPackaged:
                            var item3 = u.GetPbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(codeYear, codeOperator, TextBox_TypeNewValue.Text);
                            if (LinkButton_AddType.Visible)
                                args.IsValid = item3 == null;
                            else
                                args.IsValid = item3 == null || item3.Id == int.Parse(HiddenField_CodeDeclarationType.Value);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.LocalPurchasesOfIndustrialBags:
                            var item4 = u.GetPbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(codeYear, codeOperator, TextBox_TypeNewValue.Text);
                            if (LinkButton_AddType.Visible)
                                args.IsValid = item4 == null;
                            else
                                args.IsValid = item4 == null || item4.Id == int.Parse(HiddenField_CodeDeclarationType.Value);
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.StockOfIndustrialBags:
                            var item5 = u.GetPbUsersDeclarationStockOfIBagsTypesPBag(codeYear, codeOperator, TextBox_TypeNewValue.Text);
                            if (LinkButton_AddType.Visible)
                                args.IsValid = item5 == null;
                            else
                                args.IsValid = item5 == null || item5.Id == int.Parse(HiddenField_CodeDeclarationType.Value);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "CustomValidator_Uniqueness_ServerValidate", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void Refresh()
        {
            var list = new List<MonthlyDeclarationsModel>();

            using (var u = new UtilitiesClass())
            {
                if (DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue))
                {
                    switch (MonthlyDeclarationsForRegisterOfPbUsers)
                    {
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.ImportedIndustrialBags:

                            var declaration = u.GetPbUsersImportedIBagByYearAndConsumer(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));
                            if (declaration != null)
                            {
                                var typePBags = declaration.PBUsersImportedIBagsTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in typePBags)
                                {
                                    var allValues = item.PBUsersImportedIBagsDetails.ToList();
                                    var ligne = new MonthlyDeclarationsModel
                                    {
                                        FirstColumn = item.TypeOfPlasticBags,
                                        Id = item.Id
                                    };
                                    allValues.ForEach(val =>
                                    {
                                        switch (val.CodeMonth)
                                        {
                                            case (int)Enumerations.Months.January:
                                                ligne.JanuaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.February:
                                                ligne.FebruaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.March:
                                                ligne.MarchValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.April:
                                                ligne.AprilValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.May:
                                                ligne.MayValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.June:
                                                ligne.JuneValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.July:
                                                ligne.JulyValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.August:
                                                ligne.AugustValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.September:
                                                ligne.SeptemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.October:
                                                ligne.OctoberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.November:
                                                ligne.NovemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.December:
                                                ligne.DecemberValue = val.Total_T_;
                                                break;
                                        }
                                    });

                                    list.Add(ligne);
                                }
                            }
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedForPackaging:
                            var declarations2 = u.GetPbUsersIBagsConsumedForPackagingByYearAndConsumer(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));
                            if (declarations2 != null)
                            {
                                var types2 = declarations2.PBUsersDeclarationIBagsConsumedForPackagingTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types2)
                                {
                                    var allValues = item.PBUsersDeclarationIBagsConsumedForPackagingDetails.ToList();
                                    var ligne = new MonthlyDeclarationsModel
                                    {
                                        FirstColumn = item.TypeOfPlasticBags,
                                        Id = item.Id
                                    };
                                    allValues.ForEach(val =>
                                    {
                                        switch (val.CodeMonth)
                                        {
                                            case (int)Enumerations.Months.January:
                                                ligne.JanuaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.February:
                                                ligne.FebruaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.March:
                                                ligne.MarchValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.April:
                                                ligne.AprilValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.May:
                                                ligne.MayValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.June:
                                                ligne.JuneValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.July:
                                                ligne.JulyValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.August:
                                                ligne.AugustValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.September:
                                                ligne.SeptemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.October:
                                                ligne.OctoberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.November:
                                                ligne.NovemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.December:
                                                ligne.DecemberValue = val.Total_T_;
                                                break;
                                        }
                                    });

                                    list.Add(ligne);
                                }
                            }
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedPerFinishedProductPackaged:
                            var declarations3 = u.GetPbUsersIBagsConsumedPerFinishedProductPackagedByYearAndConsumer(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));
                            if (declarations3 != null)
                            {
                                var types3 = declarations3.PBUsersIBagsConsumedPerFinishedProductPackagedTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types3)
                                {
                                    var allValues = item.PBUsersIBagsConsumedPerFinishedProductPackagedDetails.ToList();
                                    var ligne = new MonthlyDeclarationsModel
                                    {
                                        FirstColumn = item.TypeOfPlasticBags,
                                        Id = item.Id
                                    };
                                    allValues.ForEach(val =>
                                    {
                                        switch (val.CodeMonth)
                                        {
                                            case (int)Enumerations.Months.January:
                                                ligne.JanuaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.February:
                                                ligne.FebruaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.March:
                                                ligne.MarchValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.April:
                                                ligne.AprilValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.May:
                                                ligne.MayValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.June:
                                                ligne.JuneValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.July:
                                                ligne.JulyValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.August:
                                                ligne.AugustValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.September:
                                                ligne.SeptemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.October:
                                                ligne.OctoberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.November:
                                                ligne.NovemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.December:
                                                ligne.DecemberValue = val.Total_T_;
                                                break;
                                        }
                                    });

                                    list.Add(ligne);
                                }
                            }
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.LocalPurchasesOfIndustrialBags:
                            var declarations4 = u.GetPbUsersDeclarationLocalPurchasesOfIBagByYearAndConsumer(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));
                            if (declarations4 != null)
                            {
                                var types4 = declarations4.PBUsersDeclarationLocalPurchasesOfIBagsTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types4)
                                {
                                    var allValues = item.PBUsersDeclarationLocalPurchasesOfIBagsDetails.ToList();
                                    var ligne = new MonthlyDeclarationsModel
                                    {
                                        FirstColumn = item.TypeOfPlasticBags,
                                        Id = item.Id
                                    };
                                    allValues.ForEach(val =>
                                    {
                                        switch (val.CodeMonth)
                                        {
                                            case (int)Enumerations.Months.January:
                                                ligne.JanuaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.February:
                                                ligne.FebruaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.March:
                                                ligne.MarchValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.April:
                                                ligne.AprilValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.May:
                                                ligne.MayValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.June:
                                                ligne.JuneValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.July:
                                                ligne.JulyValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.August:
                                                ligne.AugustValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.September:
                                                ligne.SeptemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.October:
                                                ligne.OctoberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.November:
                                                ligne.NovemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.December:
                                                ligne.DecemberValue = val.Total_T_;
                                                break;
                                        }
                                    });

                                    list.Add(ligne);
                                }
                            }
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.StockOfIndustrialBags:
                            var declarations5 = u.GetPbUsersDeclarationStockOfIBagByYearAndConsumer(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));
                            if (declarations5 != null)
                            {
                                var types5 = declarations5.PBUsersDeclarationStockOfIBagsTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types5)
                                {
                                    var allValues = item.PBUsersDeclarationStockOfIBagsDetails.ToList();
                                    var ligne = new MonthlyDeclarationsModel
                                    {
                                        FirstColumn = item.TypeOfPlasticBags,
                                        Id = item.Id
                                    };
                                    allValues.ForEach(val =>
                                    {
                                        switch (val.CodeMonth)
                                        {
                                            case (int)Enumerations.Months.January:
                                                ligne.JanuaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.February:
                                                ligne.FebruaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.March:
                                                ligne.MarchValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.April:
                                                ligne.AprilValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.May:
                                                ligne.MayValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.June:
                                                ligne.JuneValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.July:
                                                ligne.JulyValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.August:
                                                ligne.AugustValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.September:
                                                ligne.SeptemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.October:
                                                ligne.OctoberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.November:
                                                ligne.NovemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.December:
                                                ligne.DecemberValue = val.Total_T_;
                                                break;
                                        }
                                    });

                                    list.Add(ligne);
                                }
                            }
                            break;
                    }
                }

                GridView_Declarations.DataSource = list;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var @operator = u.GetConsumersByDeclarant(ConnectedUser.Id);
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

        protected void AdjustModalValue(bool forUpdate)
        {
            TextBox_NewValue.Text = string.Empty;

            Span_FrTitle.InnerText = forUpdate ? "Modification de valeur" : "Ajout d'une valeur";
            Span_ArTitle.InnerText = forUpdate ? "تعديل القيمة" : "إضافة قيمة";
            div_OldValue.Visible = forUpdate;
            LinkButton_UpdateValue.Visible = forUpdate;
            LinkButton_AddValue.Visible = !forUpdate;
            if (forUpdate)
                div_NewValue.Attributes.Add("class", "col-md-6");
            else
                div_NewValue.Attributes.Add("class", "col-md-12");
        }

        protected void AdjustModalType(bool forUpdate)
        {
            TextBox_TypeNewValue.Text = string.Empty;

            Span_FrForTitleType.InnerText = forUpdate ? "Modification de type" : "Ajout d'un type";
            Span_ArForTitleType.InnerText = forUpdate ? "تعديل النوع" : "إضافة نوع";
            div_OldValueType.Visible = forUpdate;
            LinkButton_UpdateType.Visible = forUpdate;
            LinkButton_AddType.Visible = !forUpdate;
            if (forUpdate)
                div_NewValueType.Attributes.Add("class", "col-md-6");
            else
                div_NewValueType.Attributes.Add("class", "col-md-12");
        }
    }
}