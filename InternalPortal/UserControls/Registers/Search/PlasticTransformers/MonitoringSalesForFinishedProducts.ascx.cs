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

namespace InternalPortal.UserControls.Registers.Search.PlasticTransformers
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
                    Refresh(-1, -1);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_Declarations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_RowCommand", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh(int codeYear, int codeOperator)
        {
            using (var u = new UtilitiesClass())
            {
                var declarations = new List<Register_PT_MonitoringSalesForFinishedProductsDetail>();

                if (codeYear != -1 && codeOperator != -1)
                {
                    var SalesTracking = u.GetRegister_PT_MonitoringSalesForFinishedProductsByYearAndOperrator(codeYear, codeOperator);
                    if (SalesTracking != null)
                        declarations = SalesTracking.Register_PT_MonitoringSalesForFinishedProductsDetail.Where(x => !x.DeletedByDeclarant).ToList();
                }

                GridView_Declarations.DataSource = declarations;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {
              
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

        protected Register_PT_MonitoringSalesForFinishedProductsDetail GetDeclarationDetailsForm()
        {

            var culture = CultureInfo.CreateSpecificCulture("fr-FR");
            var styles = DateTimeStyles.None;
            var declaration = new Register_PT_MonitoringSalesForFinishedProductsDetail();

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

        protected void PopulateForm(Register_PT_MonitoringSalesForFinishedProductsDetail declaration)
        {
            DropDownList_Products.SelectedValue = declaration.CodeProduct.ToString();
            DropDownList_Clients.SelectedValue = declaration.CodeClient.ToString();
            DropDownList_PerformanceBondType.SelectedValue = declaration.CodePerformanceBondType.ToString();
            TextBox_OrderReceiptNumber.Text = declaration.OrderReceiptNumber.ToString();
            TextBox_InvoiceNumber.Text = declaration.InvoiceNumber.ToString();
            TextBox_DeliveryReceiptNumber.Text = declaration.DeliveryReceiptNumber.ToString();
            TextBox_SaleDate.Text = declaration.SaleDate.ToShortDateString();
            TextBox_Reference.Text = declaration.Reference;
            TextBox_PerformanceBondNumber.Text = declaration.PerformanceBondNumber.ToString();
            TextBox_PerformanceDate.Text = declaration.PerformanceDate.ToShortDateString();
            TextBox_Quantity_T.Text = declaration.Quantity_T_.ToString();

            UpdatePanel_AddClient.Update();
        }

    }
}