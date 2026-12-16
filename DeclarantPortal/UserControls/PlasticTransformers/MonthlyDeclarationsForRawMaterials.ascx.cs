using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace DeclarantPortal.UserControls.PlasticTransformers
{
    public partial class MonthlyDeclarationsForRawMaterials : System.Web.UI.UserControl
    {
        public Declarant ConnectedUser
        {
            get
            {
                return Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            }
            set
            {
                Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
            }
        }

        public Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister MonthlyDeclarationsForRawMaterialTransformersRegister
        {
            get
            {
                Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister _MonthlyDeclarationsForRawMaterialTransformersRegister;
                if (ViewState["MonthlyDeclarationsForRawMaterialTransformersRegister"] == null || !Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.TryParse(ViewState["MonthlyDeclarationsForRawMaterialTransformersRegister"].ToString(), out _MonthlyDeclarationsForRawMaterialTransformersRegister))
                    throw new Exception("Couldn't parse the value : MonthlyDeclarationsForRawMaterialTransformersRegister");
                return _MonthlyDeclarationsForRawMaterialTransformersRegister;
            }
            set
            {
                ViewState["MonthlyDeclarationsForRawMaterialTransformersRegister"] = value;
            }
        }

        public List<Material> ViewStateMaterials
        {
            get
            {
                if (ViewState["Materials"] == null)
                    ViewState["Materials"] = new List<Material>();
                return (List<Material>)ViewState["Materials"];
            }
            set
            {
                ViewState["Materials"] = value;
            }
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
                LinkButton_AddNewType.Visible = (DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue));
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
                LinkButton_AddNewType.Visible = (DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue));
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
                    LinkButton lnkBtn = (LinkButton)e.CommandSource;
                    GridViewRow myRow = (GridViewRow)lnkBtn.Parent.Parent;
                    string ID = GridView_Declarations.DataKeys[myRow.RowIndex].Value.ToString();
                    int CodeDeclarationTypePBags;
                    if (!int.TryParse(ID, out CodeDeclarationTypePBags)) throw new Exception("Couldn't parse DataKeys");
                    HiddenField_CodeDeclarationTypePBags.Value = CodeDeclarationTypePBags.ToString();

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
                    LinkButton lnkBtn = (LinkButton)e.CommandSource;
                    GridViewRow myRow = (GridViewRow)lnkBtn.Parent.Parent;
                    string ID = GridView_Declarations.DataKeys[myRow.RowIndex].Value.ToString();
                    int CodeDeclarationTypePBags;
                    if (!int.TryParse(ID, out CodeDeclarationTypePBags)) throw new Exception("Couldn't parse DataKeys");
                    HiddenField_CodeDeclarationType.Value = CodeDeclarationTypePBags.ToString();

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
                int CodeDeclarationType;
                if (!int.TryParse(HiddenField_CodeDeclarationTypeToDelete.Value, out CodeDeclarationType)) throw new Exception("Couldn't parse HiddenField_CodeDeclarationTypeToDelete value");
                using (var u = new UtilitiesClass())
                {
                    switch (MonthlyDeclarationsForRawMaterialTransformersRegister)
                    {
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.StockRawMaterials:
                            u.DeleteRegister_PT_RawMaterialsStockTypes(CodeDeclarationType);
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsImported:
                            u.DeleteRegister_PT_RawMaterialsImportedTypes(CodeDeclarationType);
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.LocalAcquisitionsRawMaterials:
                            u.DeleteRegister_PT_LocalPurchasesForRawMaterialsTypes(CodeDeclarationType);
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsConsumed:
                            u.DeleteRegister_PT_RawMaterialsConsumedTypes(CodeDeclarationType);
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
                int codeDeclarationType = int.Parse(HiddenField_CodeDeclarationTypePBags.Value);
                int codeMonth = int.Parse(HiddenField_CodeMonth.Value);
                double total;
                if (!Double.TryParse(TextBox_NewValue.Text, out total))
                    throw new ArgumentException("Couldn't parse the text", "TextBox_NewValue");

                using (var u = new UtilitiesClass())
                {
                    switch (MonthlyDeclarationsForRawMaterialTransformersRegister)
                    {
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.StockRawMaterials:
                            u.UpdateRegister_PT_RawMaterialsStockDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsImported:
                            u.UpdateRegister_PT_RawMaterialsImportedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.LocalAcquisitionsRawMaterials:
                            u.UpdateRegister_PT_LocalPurchasesForRawMaterialsDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsConsumed:
                            u.UpdateRegister_PT_RawMaterialsConsumedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth, total);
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
                int codeDeclarationType = int.Parse(HiddenField_CodeDeclarationTypePBags.Value);
                int codeMonth = int.Parse(HiddenField_CodeMonth.Value);
                double total;
                if (!Double.TryParse(TextBox_NewValue.Text, out total))
                    throw new ArgumentException("Couldn't parse the text", "TextBox_Value");

                using (var u = new UtilitiesClass())
                {
                    switch (MonthlyDeclarationsForRawMaterialTransformersRegister)
                    {
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.StockRawMaterials:
                            u.AddRegister_PT_RawMaterialsStockDetail(codeDeclarationType, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsImported:
                            u.AddRegister_PT_RawMaterialsImportedDetail(codeDeclarationType, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.LocalAcquisitionsRawMaterials:
                            u.AddRegister_PT_LocalPurchasesForRawMaterialsDetail(codeDeclarationType, codeMonth, total);
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsConsumed:
                            u.AddRegister_PT_RawMaterialsConsumedDetail(codeDeclarationType, codeMonth, total);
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

        protected void LinkButton_AddNewType_Click(object sender, EventArgs e)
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
                int codeDeclarationType = int.Parse(HiddenField_CodeDeclarationType.Value);

                using (var u = new UtilitiesClass())
                {
                    switch (MonthlyDeclarationsForRawMaterialTransformersRegister)
                    {
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.StockRawMaterials:
                            u.UpdateRegister_PT_RawMaterialsStockTypes(codeDeclarationType, int.Parse(DropDownList_RawMaterial.SelectedValue));
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsImported:
                            u.UpdateRegister_PT_RawMaterialsImportedTypes(codeDeclarationType, int.Parse(DropDownList_RawMaterial.SelectedValue));
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.LocalAcquisitionsRawMaterials:
                            u.UpdateRegister_PT_LocalPurchasesForRawMaterialsTypes(codeDeclarationType, int.Parse(DropDownList_RawMaterial.SelectedValue));
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsConsumed:
                            u.UpdateRegister_PT_RawMaterialsConsumedTypes(codeDeclarationType, int.Parse(DropDownList_RawMaterial.SelectedValue));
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
                int codeYear = int.Parse(DropDownList_Year.SelectedValue);
                int codeOperator = int.Parse(DropDownList_Operator.SelectedValue);

                using (var u = new UtilitiesClass())
                {
                    switch (MonthlyDeclarationsForRawMaterialTransformersRegister)
                    {
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.StockRawMaterials:
                            u.AddRegister_PT_RawMaterialsStockTypes(codeYear, codeOperator, int.Parse(DropDownList_RawMaterial.SelectedValue));
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsImported:
                            u.AddRegister_PT_RawMaterialsImportedTypes(codeYear, codeOperator, int.Parse(DropDownList_RawMaterial.SelectedValue));
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.LocalAcquisitionsRawMaterials:
                            u.AddRegister_PT_LocalPurchasesForRawMaterialsTypes(codeYear, codeOperator, int.Parse(DropDownList_RawMaterial.SelectedValue));
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsConsumed:
                            u.AddRegister_PT_RawMaterialsConsumedTypes(codeYear, codeOperator, int.Parse(DropDownList_RawMaterial.SelectedValue));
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
                int codeYear = int.Parse(DropDownList_Year.SelectedValue);
                int codeOperator = int.Parse(DropDownList_Operator.SelectedValue);

                using (var u = new UtilitiesClass())
                {
                    switch (MonthlyDeclarationsForRawMaterialTransformersRegister)
                    {
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.StockRawMaterials:
                            var item = u.GetRegister_PT_RawMaterialsStockTypes(codeYear, codeOperator, int.Parse(DropDownList_RawMaterial.SelectedValue));
                            if (LinkButton_AddType.Visible)
                                args.IsValid = (item == null);
                            else
                                args.IsValid = (item == null || item.Id == int.Parse(HiddenField_CodeDeclarationType.Value));
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsImported:
                            var item2 = u.GetRegister_PT_RawMaterialsImportedTypes(codeYear, codeOperator, int.Parse(DropDownList_RawMaterial.SelectedValue));
                            if (LinkButton_AddType.Visible)
                                args.IsValid = (item2 == null);
                            else
                                args.IsValid = (item2 == null || item2.Id == int.Parse(HiddenField_CodeDeclarationType.Value));
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.LocalAcquisitionsRawMaterials:
                            var item3 = u.GetRegister_PT_LocalPurchasesForRawMaterialsTypes(codeYear, codeOperator, int.Parse(DropDownList_RawMaterial.SelectedValue));
                            if (LinkButton_AddType.Visible)
                                args.IsValid = (item3 == null);
                            else
                                args.IsValid = (item3 == null || item3.Id == int.Parse(HiddenField_CodeDeclarationType.Value));
                            break;
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsConsumed:
                            var item4 = u.GetRegister_PT_RawMaterialsConsumedTypes(codeYear, codeOperator, int.Parse(DropDownList_RawMaterial.SelectedValue));
                            if (LinkButton_AddType.Visible)
                                args.IsValid = (item4 == null);
                            else
                                args.IsValid = (item4 == null || item4.Id == int.Parse(HiddenField_CodeDeclarationType.Value));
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
            var itemsToDeleteFromDopDownList = new List<string>();

            using (var u = new UtilitiesClass())
            {
                if (DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue))
                {
                    switch (MonthlyDeclarationsForRawMaterialTransformersRegister)
                    {
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.StockRawMaterials:

                            var declaration = u.GetRegister_PT_RawMaterialsStockByYearAndImporter(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));
                            if (declaration != null)
                            {
                                var declarationTypes = declaration.Register_PT_RawMaterialsStockTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in declarationTypes)
                                {
                                    var AllValues = item.Register_PT_RawMaterialsStockDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.Material.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.Material.Name);
                                    AllValues.ForEach(val =>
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
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsImported:
                            var declarations2 = u.GetRegister_PT_RawMaterialsImportedByYearAndImporter(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));
                            if (declarations2 != null)
                            {
                                var types2 = declarations2.Register_PT_RawMaterialsImportedTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types2)
                                {
                                    var AllValues = item.Register_PT_RawMaterialsImportedDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.Material.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.Material.Name);
                                    AllValues.ForEach(val =>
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
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.LocalAcquisitionsRawMaterials:
                            var declarations3 = u.GetRegister_PT_LocalPurchasesForRawMaterialsByYearAndImporter(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));
                            if (declarations3 != null)
                            {
                                var types3 = declarations3.Register_PT_LocalPurchasesForRawMaterialsTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types3)
                                {
                                    var AllValues = item.Register_PT_LocalPurchasesForRawMaterialsDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.Material.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.Material.Name);
                                    AllValues.ForEach(val =>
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
                        case Enumerations.MonthlyDeclarationsForRawMaterialTransformersRegister.QuantityRawMaterialsConsumed:
                            var declarations4 = u.GetRegister_PT_RawMaterialsConsumedByYearAndImporter(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));
                            if (declarations4 != null)
                            {
                                var types4 = declarations4.Register_PT_RawMaterialsConsumedTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types4)
                                {
                                    var AllValues = item.Register_PT_RawMaterialsConsumedDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.Material.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.Material.Name);
                                    AllValues.ForEach(val =>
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

                GetMaterials(itemsToDeleteFromDopDownList);
                GridView_Declarations.DataSource = list;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var @operator = u.GetTransformerOperators(ConnectedUser.Id);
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

            Span_FrTitle.InnerText = (forUpdate) ? "Modification de valeur" : "Ajout d'une valeur";
            Span_ArTitle.InnerText = (forUpdate) ? "تعديل القيمة" : "إضافة قيمة";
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
            DropDownList_RawMaterial.SelectedIndex = -1;

            Span_FrForTitleType.InnerText = (forUpdate) ? "Modification de type" : "Ajout d'un type";
            Span_ArForTitleType.InnerText = (forUpdate) ? "تعديل النوع" : "إضافة نوع";
            div_OldValueType.Visible = forUpdate;
            LinkButton_UpdateType.Visible = forUpdate;
            LinkButton_AddType.Visible = !forUpdate;
            if (forUpdate)
                div_NewValueType.Attributes.Add("class", "col-md-6");
            else
                div_NewValueType.Attributes.Add("class", "col-md-12");
        }

        protected void GetMaterials(List<string> names = null)
        {
            var u = new UtilitiesClass();
            var materials = u.GetMaterials();

            ViewStateMaterials = materials;

            if (names!= null)
            {
                var materialsGridViewNames = new List<Material>();

                foreach (var name in names)
                {
                    materialsGridViewNames.Add(materials.Where(x => x.Name.Equals(name)).FirstOrDefault());
                }

                ViewStateMaterials = materials.Except(materialsGridViewNames).ToList();
            }

            DropDownList_RawMaterial.Items.Clear();
            DropDownList_RawMaterial.DataSource = ViewStateMaterials;
            DropDownList_RawMaterial.DataTextField = "CompoundName";
            DropDownList_RawMaterial.DataValueField = "Id";
            DropDownList_RawMaterial.DataBind();
            DropDownList_RawMaterial.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));
        }
    }
}