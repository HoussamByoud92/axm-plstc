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

namespace DeclarantPortal.UserControls.PlasticRecyclers
{
    public partial class MonitoringSalesForFinishedProducts : System.Web.UI.UserControl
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
                        var declaration = u.GetRegister_PWR_MonitoringSalesForFinishedProductsDetailById(codeDeclarationToUpdate);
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
                        u.AddRegister_PWR_MonitoringSalesForFinishedProductsDetail(int.Parse(DropDownList_Year.SelectedValue),
                            int.Parse(DropDownList_Operator.SelectedValue), declaration);
                }
                else
                {
                    var codeDeclarationToUpdate = int.Parse(HiddenField_CodeDeclarationToUpdate.Value);
                    using (var u = new UtilitiesClass())
                        u.UpdateRegister_PWR_MonitoringSalesForFinishedProductsDetail(codeDeclarationToUpdate, declaration);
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
                    u.DeleteRegister_PWR_MonitoringSalesForFinishedProductsDetail(CodeDeclaration);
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
                var declarations = new List<Register_PWR_MonitoringSalesForFinishedProductsDetail>();

                if (DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue))
                {
                    var SalesTracking = u.GetRegister_PWR_MonitoringSalesForFinishedProductsByYearAndOperrator(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));
                    if (SalesTracking != null)
                        declarations = SalesTracking.Register_PWR_MonitoringSalesForFinishedProductsDetail.Where(x => !x.DeletedByDeclarant).ToList();
                }

                GridView_Declarations.DataSource = declarations;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var @operator = u.GetRecyclerOperators(ConnectedUser.Id);
                DropDownList_Operator.DataSource = @operator;
                DropDownList_Operator.DataTextField = "ICE";
                DropDownList_Operator.DataValueField = "Id";
                DropDownList_Operator.DataBind();

                var years = u.GetYears();
                DropDownList_Year.DataSource = years;
                DropDownList_Year.DataTextField = "Name";
                DropDownList_Year.DataValueField = "Id";
                DropDownList_Year.DataBind();

                var clients = u.GetClients();
                DropDownList_Clients.DataSource = clients;
                DropDownList_Clients.DataTextField = "Name";
                DropDownList_Clients.DataValueField = "ID";
                DropDownList_Clients.DataBind();

                var products = u.GetProducts();
                DropDownList_Products.DataSource = products;
                DropDownList_Products.DataTextField = "CompoundName";
                DropDownList_Products.DataValueField = "ID";
                DropDownList_Products.DataBind();

                var performanceBondTypes = u.GetPerformanceBondTypes();
                DropDownList_PerformanceBondType.DataSource = performanceBondTypes;
                DropDownList_PerformanceBondType.DataTextField = "CompoundName";
                DropDownList_PerformanceBondType.DataValueField = "ID";
                DropDownList_PerformanceBondType.DataBind();

            }
        }

        protected Register_PWR_MonitoringSalesForFinishedProductsDetail GetDeclarationDetailsForm()
        {

            var culture = CultureInfo.CreateSpecificCulture("fr-FR");
            var styles = DateTimeStyles.None;
            var declaration = new Register_PWR_MonitoringSalesForFinishedProductsDetail();

            if (!int.TryParse(DropDownList_Products.SelectedValue, out var code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_Products");
            declaration.CodeProduct = code;

            if (!int.TryParse(DropDownList_Clients.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_Clients");
            declaration.CodeClient = code;

            if (!int.TryParse(TextBox_OrderReceiptNumber.Text, out var number))
                throw new ArgumentException("Couldn't parse the text", "TextBox_OrderReceiptNumber");
            declaration.OrderReceiptNumber = number;

            if (!int.TryParse(TextBox_InvoiceNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_InvoiceNumber");
            declaration.InvoiceNumber = code;

            if (!int.TryParse(TextBox_DeliveryReceiptNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_DeliveryReceiptNumber");
            declaration.DeliveryReceiptNumber = code;

            declaration.Reference = TextBox_Reference.Text.Trim();

            if (!int.TryParse(DropDownList_PerformanceBondType.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_PerformanceBondType");
            declaration.CodePerformanceBondType = code;

            if (!int.TryParse(TextBox_Quantity_T.Text, out var quantity))
                throw new ArgumentException("Couldn't parse the text", "TextBox_Quantity_T");
            declaration.Quantity_T_ = quantity;

            if (!int.TryParse(TextBox_PerformanceBondNumber.Text, out var performanceBountNumber))
                throw new ArgumentException("Couldn't parse the text", "TextBox_PerformanceBondNumber");
            declaration.PerformanceBondNumber = performanceBountNumber;

            if (!DateTime.TryParse(TextBox_PerformanceDate.Text, culture, styles, out var performanceDate))
                throw new ArgumentException("Couldnt parse the text : TextBox_PerformanceDate");
            declaration.PerformanceDate = performanceDate;

            if (!DateTime.TryParse(TextBox_SaleDate.Text, culture, styles, out var saleDate))
                throw new ArgumentException("Couldnt parse the text : TextBox_SaleDate");
            declaration.SaleDate = saleDate;

            declaration.DateFirstEntry = DateTime.Now;

            return declaration;
        }

        protected void ClearForm()
        {
            HiddenField_CodeDeclarationToUpdate.Value = string.Empty;

            DropDownList_Products.SelectedValue = "-1";
            DropDownList_Clients.SelectedValue = "-1";
            DropDownList_PerformanceBondType.SelectedValue = "-1";
            TextBox_OrderReceiptNumber.Text = string.Empty;
            TextBox_InvoiceNumber.Text = string.Empty;
            TextBox_DeliveryReceiptNumber.Text = string.Empty;
            TextBox_SaleDate.Text = string.Empty;
            TextBox_Reference.Text = string.Empty;
            TextBox_PerformanceBondNumber.Text = string.Empty;
            TextBox_PerformanceDate.Text = string.Empty;
            TextBox_Quantity_T.Text = string.Empty;
        }

        protected void PopulateForm(Register_PWR_MonitoringSalesForFinishedProductsDetail declaration)
        {
            DropDownList_Products.SelectedValue = declaration.CodeProduct.ToString();
            DropDownList_Clients.SelectedValue = declaration.CodeClient.ToString();
            DropDownList_PerformanceBondType.SelectedValue = declaration.CodePerformanceBondType.ToString();
            TextBox_OrderReceiptNumber.Text = declaration.OrderReceiptNumber.ToString();
            TextBox_InvoiceNumber.Text = declaration.InvoiceNumber.ToString();
            TextBox_DeliveryReceiptNumber.Text = declaration.DeliveryReceiptNumber.ToString();
            TextBox_SaleDate.Text = declaration.SaleDate.ToString("dd/MM/yyyy");
            TextBox_Reference.Text = declaration.Reference;
            TextBox_PerformanceBondNumber.Text = declaration.PerformanceBondNumber.ToString();
            TextBox_PerformanceDate.Text = declaration.PerformanceDate.ToString("dd/MM/yyyy");
            TextBox_Quantity_T.Text = declaration.Quantity_T_.ToString();

            UpdatePanel_AddClient.Update();
        }

    }
}