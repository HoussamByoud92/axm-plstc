using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace DeclarantPortal.UserControls.PlasticTransformers
{
    public partial class MonitoringLocalPurchasesForRawMaterials : System.Web.UI.UserControl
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

        protected void DropDownList_Operator_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LinkButton_AddNewBagType.Visible = (DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue));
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
                LinkButton_AddNewBagType.Visible = (DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue));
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
                if (commandName.Equals("UpdateLigne", StringComparison.InvariantCultureIgnoreCase))
                {
                    int codeDeclarationToUpdate;
                    if (!int.TryParse(e.CommandArgument.ToString(), out codeDeclarationToUpdate))
                        throw new ArgumentException("Couldn't parse the element", "e.CommandArgument");

                    HiddenField_CodeDeclarationToUpdate.Value = codeDeclarationToUpdate.ToString();

                    using (var u = new UtilitiesClass())
                    {
                        var declaration = u.GetRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetailById(codeDeclarationToUpdate);
                        PopulateForm(declaration);
                    }

                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateModal();", true);
                }

                else if (commandName.Equals("DeleteLigne", StringComparison.InvariantCultureIgnoreCase))
                {
                    HiddenField_CodeDeclarationTypeToDelete.Value = e.CommandArgument.ToString();
                    UpdatePanel_Global.Update();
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

        protected void LinkButton_AddNewBagType_Click(object sender, EventArgs e)
        {
            try
            {
                ClearForm();
                UpdatePanel_AddClient.Update();
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateModal();", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddNew_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Save_Click(object sender, EventArgs e)
        {
            Page.Validate("AddImportOperation");
            if (!Page.IsValid)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateModal();", true);
                return;
            }
            try
            {
                var declaration = GetDeclarationDetailsForm();

                if (string.IsNullOrWhiteSpace(HiddenField_CodeDeclarationToUpdate.Value))
                {
                    using (var u = new UtilitiesClass())
                        u.AddRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetail(int.Parse(DropDownList_Year.SelectedValue),
                            int.Parse(DropDownList_Operator.SelectedValue), declaration);
                }
                else
                {
                    var codeDeclarationToUpdate = int.Parse(HiddenField_CodeDeclarationToUpdate.Value);
                    using (var u = new UtilitiesClass())
                        u.UpdateRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetail(codeDeclarationToUpdate, declaration);
                }

                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "HideAddUpdateModal();", true);
                Refresh();
                ClearForm();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Save_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_ConfirmDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int CodeDeclaration;
                if (!int.TryParse(HiddenField_CodeDeclarationTypeToDelete.Value, out CodeDeclaration)) throw new Exception("Couldn't parse HiddenField_CodeDeclarationTypeToDelete value");
                using (var u = new UtilitiesClass())
                {
                    u.DeleteRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetail(CodeDeclaration);
                }

                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ConfirmDelete_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }

        }

        protected void Refresh()
        {
            using (var u = new UtilitiesClass())
            {
                var declarations = new List<Register_PT_MonitoringLocalPurchasesForRawMaterialsDetail>();

                if (DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue))
                {
                    var ImportsTracking = u.GetRegister_PT_MonitoringLocalPurchasesForRawMaterialsByYearAndOperrator(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));

                    if (ImportsTracking != null)
                        declarations = ImportsTracking.Register_PT_MonitoringLocalPurchasesForRawMaterialsDetail.Where(x => !x.DeletedByDeclarant).ToList();
                }

                GridView_Declarations.DataSource = declarations;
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

                var technicalApplications = u.GetTechnicalApplications();
                DropDownList_TechnicalApplication.DataSource = technicalApplications;
                DropDownList_TechnicalApplication.DataTextField = "CompoundName";
                DropDownList_TechnicalApplication.DataValueField = "ID";
                DropDownList_TechnicalApplication.DataBind();

                var performanceBondType = u.GetPerformanceBondTypes();
                DropDownList_PerformanceBondType.DataSource = performanceBondType;
                DropDownList_PerformanceBondType.DataTextField = "CompoundName";
                DropDownList_PerformanceBondType.DataValueField = "ID";
                DropDownList_PerformanceBondType.DataBind();

                var materials = u.GetMaterials();
                DropDownList_Material.DataSource = materials;
                DropDownList_Material.DataTextField = "CompoundName";
                DropDownList_Material.DataValueField = "ID";
                DropDownList_Material.DataBind();

                var pEGrades = u.GetPEGrades();
                DropDownList_PEGrade.DataSource = pEGrades;
                DropDownList_PEGrade.DataTextField = "CompoundName";
                DropDownList_PEGrade.DataValueField = "ID";
                DropDownList_PEGrade.DataBind();

            }
        }

        protected Register_PT_MonitoringLocalPurchasesForRawMaterialsDetail GetDeclarationDetailsForm()
        {
            int code;
            double x;
            long a;

            var culture = CultureInfo.CreateSpecificCulture("fr-FR");
            var styles = DateTimeStyles.None;

            var declaration = new Register_PT_MonitoringLocalPurchasesForRawMaterialsDetail();

            if (!int.TryParse(TextBox_DeliveryNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_DeliveryNumber");
            declaration.DeliveryNumber = code;

            declaration.Supplier = TextBox_Supplier.Text.Trim();
            declaration.Mark = TextBox_Mark.Text.Trim();
            declaration.Reference = TextBox_Reference.Text.Trim();

            if (!int.TryParse(DropDownList_Material.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_Material");
            declaration.CodeMaterial = code;

            if (!int.TryParse(DropDownList_PEGrade.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_PEGrade");
            declaration.CodePEGrade = code;

            if (!int.TryParse(DropDownList_TechnicalApplication.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_TechnicalApplication");
            declaration.CodeTechnicalApplication = code;

            if (!int.TryParse(TextBox_InvoiceNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_InvoiceNumber");
            declaration.InvoiceNumber = code;

            if (!int.TryParse(TextBox_DeliveryReceiptNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_DeliveryReceiptNumber");
            declaration.DeliveryReceiptNumber = code;

            if (!DateTime.TryParse(TextBox_PurchaseDate.Text, culture, styles, out var purchaseDate))
                throw new ArgumentException("Couldnt parse the text : PurchaseDate");
            declaration.PurchaseDate = purchaseDate;
            if (!int.TryParse(DropDownList_PerformanceBondType.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_PerformanceBondType");
            declaration.CodePerformanceBondType = code;

            if (!int.TryParse(TextBox_PerformanceBondNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_PerformanceBondNumber");
            declaration.PerformanceBondNumber = code;

            if (!DateTime.TryParse(TextBox_PerformanceDate.Text, culture, styles, out var performanceDate))
                throw new ArgumentException("Couldnt parse the text : PerformanceDate");
            declaration.PerformanceDate = performanceDate;

            if (!double.TryParse(TextBox_Quantity_T.Text, out x))
                throw new ArgumentException("Couldn't parse the text", "TextBox_Quantity_T");
            declaration.Quantity_T_ = x;

            declaration.DateFirstEntry = DateTime.Now.Date;

            return declaration;
        }

        protected void ClearForm()
        {
            HiddenField_CodeDeclarationToUpdate.Value = string.Empty;
            TextBox_DeliveryNumber.Text = string.Empty;
            TextBox_Supplier.Text = string.Empty;
            TextBox_Mark.Text = string.Empty;
            TextBox_Reference.Text = string.Empty;
            DropDownList_Material.SelectedValue = "-1";
            DropDownList_PEGrade.SelectedValue = "-1";
            DropDownList_TechnicalApplication.SelectedValue = "-1";
            TextBox_InvoiceNumber.Text = string.Empty;
            TextBox_DeliveryReceiptNumber.Text = string.Empty;
            TextBox_PurchaseDate.Text = string.Empty;
            DropDownList_PerformanceBondType.SelectedValue = "-1";
            TextBox_PerformanceBondNumber.Text = string.Empty;
            TextBox_PerformanceDate.Text = string.Empty;
            TextBox_Quantity_T.Text = string.Empty;
        }

        protected void PopulateForm(Register_PT_MonitoringLocalPurchasesForRawMaterialsDetail declaration)
        {
            TextBox_DeliveryNumber.Text = declaration.DeliveryNumber.ToString();
            TextBox_Supplier.Text = declaration.Supplier;
            TextBox_Mark.Text = declaration.Mark;
            TextBox_Reference.Text = declaration.Reference;
            DropDownList_Material.SelectedValue = declaration.CodeMaterial.ToString();
            DropDownList_PEGrade.SelectedValue = declaration.CodePEGrade.ToString();
            DropDownList_TechnicalApplication.SelectedValue = declaration.CodeTechnicalApplication.ToString();
            TextBox_InvoiceNumber.Text = declaration.InvoiceNumber.ToString();
            TextBox_DeliveryReceiptNumber.Text = declaration.DeliveryReceiptNumber.ToString();
            TextBox_PurchaseDate.Text = declaration.PurchaseDate.ToString("dd/MM/yyyy");
            DropDownList_PerformanceBondType.SelectedValue = declaration.CodePerformanceBondType.ToString();
            TextBox_PerformanceBondNumber.Text = declaration.PerformanceBondNumber.ToString();
            TextBox_PerformanceDate.Text = declaration.PerformanceDate.ToString("dd/MM/yyyy");
            TextBox_Quantity_T.Text = declaration.Quantity_T_.ToString();

            UpdatePanel_AddClient.Update();
        }

    }
}