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

namespace DeclarantPortal.UserControls.PolyethyleneDistributors
{
    public partial class MonitoringImportsForPolyethylene : System.Web.UI.UserControl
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
                        var declaration = u.GetRegister_PD_MonitoringImportsForRawMaterialsDetailById(codeDeclarationToUpdate);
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
                        u.AddRegister_PD_MonitoringImportsForRawMaterialsDetail(int.Parse(DropDownList_Year.SelectedValue),
                            int.Parse(DropDownList_Operator.SelectedValue), declaration);
                }
                else
                {
                    var codeDeclarationToUpdate = int.Parse(HiddenField_CodeDeclarationToUpdate.Value);
                    using (var u = new UtilitiesClass())
                        u.UpdateRegister_PD_MonitoringImportsForRawMaterialsDetail(codeDeclarationToUpdate, declaration);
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
                    u.DeleteRegister_PD_MonitoringImportsForRawMaterialsDetail(CodeDeclaration);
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
                var declarations = new List<Register_PD_MonitoringImportsForRawMaterialsDetail>();

                if (DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue))
                {
                    var ImportsTracking = u.GetRegister_PD_MonitoringImportsForRawMaterialsByYearAndOperrator(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));
                    if (ImportsTracking != null)
                        declarations = ImportsTracking.Register_PD_MonitoringImportsForRawMaterialsDetail.Where(x => !x.DeletedByDeclarant).ToList();
                }

                GridView_Declarations.DataSource = declarations;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var @operator = u.GetDistributorOperators(ConnectedUser.Id);
                DropDownList_Operator.DataSource = @operator;
                DropDownList_Operator.DataTextField = "ICE";
                DropDownList_Operator.DataValueField = "Id";
                DropDownList_Operator.DataBind();

                var years = u.GetYears();
                DropDownList_Year.DataSource = years;
                DropDownList_Year.DataTextField = "Name";
                DropDownList_Year.DataValueField = "Id";
                DropDownList_Year.DataBind();

                var pEGrades = u.GetPEGrades();
                DropDownList_PEGrade.DataSource = pEGrades;
                DropDownList_PEGrade.DataTextField = "CompoundName";
                DropDownList_PEGrade.DataValueField = "ID";
                DropDownList_PEGrade.DataBind();

                var technicalApplications = u.GetTechnicalApplications();
                DropDownList_TechnicalApplication.DataSource = technicalApplications;
                DropDownList_TechnicalApplication.DataTextField = "CompoundName";
                DropDownList_TechnicalApplication.DataValueField = "ID";
                DropDownList_TechnicalApplication.DataBind();

            }
        }

        protected Register_PD_MonitoringImportsForRawMaterialsDetail GetDeclarationDetailsForm()
        {
            int code;
            double x;
            long a;

            var culture = CultureInfo.CreateSpecificCulture("fr-FR");
            var styles = DateTimeStyles.None;

            var declaration = new Register_PD_MonitoringImportsForRawMaterialsDetail();
            if (!long.TryParse(TextBox_CustomsRegistryNumber.Text, out a))
                throw new ArgumentException("Couldn't parse the text", "TextBox_CustomsRegistryNumber");
            declaration.CustomsRegistryNumber = a;

            if (!int.TryParse(TextBox_ImportLicenseNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_ImportLicenseNumber");
            declaration.ImportLicenseNumber = code;

            if (!int.TryParse(TextBox_DeliveryNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_DeliveryNumber");
            declaration.DeliveryNumber = code;

            declaration.Supplier = TextBox_Supplier.Text.Trim();
            declaration.Mark = TextBox_Mark.Text.Trim();
            declaration.Reference = TextBox_Reference.Text.Trim();
            

            if (!int.TryParse(DropDownList_PEGrade.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_PEGrade");
            declaration.CodePEGrade = code;

            if (!int.TryParse(DropDownList_TechnicalApplication.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_TechnicalApplication");
            declaration.CodeTechnicalApplication = code;

            if (!int.TryParse(TextBox_ProformaInvoiceNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_ProformaInvoiceNumber");
            declaration.ProformaInvoiceNumber = code;

            if (!int.TryParse(TextBox_FinalInvoiceNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_FinalInvoiceNumber");
            declaration.FinalInvoiceNumber = code;

            if (!Double.TryParse(TextBox_Quantity_T.Text, out x))
                throw new ArgumentException("Couldn't parse the text", "TextBox_Quantity_T");
            declaration.Quantity_T_ = x;

            if (!DateTime.TryParse(TextBox_Date.Text, culture, styles, out var performanceDate))
                throw new ArgumentException("Couldnt parse the text : TextBox_Date");
            declaration.Date = performanceDate;

            //if (!DateTime.TryParse(DateTime.Now.ToString(), culture, styles, out _date))
            //    throw new ArgumentException("Couldnt parse the text : DateFirstEntry");
            declaration.DateFirstEntry = DateTime.Now;

            return declaration;
        }

        protected void ClearForm()
        {
            HiddenField_CodeDeclarationToUpdate.Value = string.Empty;
            TextBox_CustomsRegistryNumber.Text = string.Empty;
            TextBox_ImportLicenseNumber.Text = string.Empty;
            TextBox_DeliveryNumber.Text = string.Empty;
            TextBox_Supplier.Text = string.Empty;
            TextBox_Mark.Text = string.Empty;
            TextBox_Reference.Text = string.Empty;
            DropDownList_PEGrade.SelectedValue = "-1";
            DropDownList_TechnicalApplication.SelectedValue = "-1";
            TextBox_FinalInvoiceNumber.Text = string.Empty;
            TextBox_ProformaInvoiceNumber.Text = string.Empty;
            TextBox_Quantity_T.Text = string.Empty;
            TextBox_Date.Text = string.Empty;

        }

        protected void PopulateForm(Register_PD_MonitoringImportsForRawMaterialsDetail declaration)
        {
            TextBox_CustomsRegistryNumber.Text = declaration.CustomsRegistryNumber.ToString();
            TextBox_ImportLicenseNumber.Text = declaration.ImportLicenseNumber.ToString();
            TextBox_DeliveryNumber.Text = declaration.DeliveryNumber.ToString();
            TextBox_Supplier.Text = declaration.Supplier;
            TextBox_Mark.Text = declaration.Mark;
            TextBox_Reference.Text = declaration.Reference;
            DropDownList_PEGrade.SelectedValue = declaration.CodePEGrade.ToString();
            DropDownList_TechnicalApplication.SelectedValue = declaration.CodeTechnicalApplication.ToString();
            TextBox_ProformaInvoiceNumber.Text = declaration.ProformaInvoiceNumber.ToString();
            TextBox_FinalInvoiceNumber.Text = declaration.FinalInvoiceNumber.ToString(); 
            TextBox_Quantity_T.Text = declaration.Quantity_T_.ToString();
            TextBox_Date.Text = declaration.Date.ToString("dd/MM/yyyy");
            UpdatePanel_AddClient.Update();
        }

    }
}