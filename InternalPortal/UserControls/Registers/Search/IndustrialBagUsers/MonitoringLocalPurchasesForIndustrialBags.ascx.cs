using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.UserControls.Registers.Search.IndustrialBagUsers
{
    public partial class MonitoringLocalPurchasesForIndustrialBags : System.Web.UI.UserControl
    {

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
                var commandName = e.CommandName;
                if (commandName.Equals("UpdateLigne", StringComparison.InvariantCultureIgnoreCase))
                {
                    if (!int.TryParse(e.CommandArgument.ToString(), out var codeDeclarationToUpdate))
                        throw new ArgumentException("Couldn't parse the element", "e.CommandArgument");

                    HiddenField_CodeDeclarationToUpdate.Value = codeDeclarationToUpdate.ToString();

                    using (var u = new UtilitiesClass())
                    {
                        var declaration = u.GetPbUsersDeclarationPBagsAcquisitionProcessessDetailById(codeDeclarationToUpdate);
                        PopulateForm(declaration);
                    }
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateModal();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_RowCommand", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_ClientICE_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (DropDownList_ClientICE.SelectedValue != "-1")
                {
                    using (var u = new UtilitiesClass())
                    {
                        var client = u.GetClientById(int.Parse(DropDownList_ClientICE.SelectedValue));
                        if (client == null) throw new Exception("Couldn't find client with selected ICE in database !!");
                        TextBox_ClientName.Text = client.Name;
                        TextBox_ClientActivity.Text = client.Activity;
                    }
                }
                else
                {
                    TextBox_ClientName.Text = string.Empty;
                    TextBox_ClientActivity.Text = string.Empty;
                }
                UpdatePanel_AddClient.Update();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_ClientICE_SelectedIndexChanged", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh(int codeOperator, int codeYear)
        {
            using (var u = new UtilitiesClass())
            {
                var declarations = new List<PBUsersDeclarationPBagsAcquisitionProcessesDetail>();

                if (codeYear != -1 && codeOperator != -1) 
                {
                    var acquisitionTracking = u.GetPbUsersDeclarationPBagsAcquisitionProcessByYearAndOperrator(codeOperator, codeYear);
                    if (acquisitionTracking != null)
                        declarations = acquisitionTracking.PBUsersDeclarationPBagsAcquisitionProcessesDetails.Where(x => !x.DeletedByDeclarant).ToList();
                }

                GridView_Declarations.DataSource = declarations;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                u.GetUsages();
               
                var clients = u.GetClients();
                DropDownList_ClientICE.DataSource = clients;
                DropDownList_ClientICE.DataTextField = "UnifiedSupplierIdentificationNumber";
                DropDownList_ClientICE.DataValueField = "Id";
                DropDownList_ClientICE.DataBind();

                var performanceTypes = u.GetPerformanceBondTypes();
                DropDownList_PerformanceBondType.DataSource = performanceTypes;
                DropDownList_PerformanceBondType.DataTextField = "CompoundName";
                DropDownList_PerformanceBondType.DataValueField = "Id";
                DropDownList_PerformanceBondType.DataBind();

            }
        }

        protected PBUsersDeclarationPBagsAcquisitionProcessesDetail GetDeclarationDetailsFromForm()
        {
            var declaration = new PBUsersDeclarationPBagsAcquisitionProcessesDetail
            {
                PBagDesignation = TextBox_PBagDesignation.Text.Trim()
            };

            if (!int.TryParse(DropDownList_ClientICE.SelectedValue, out var code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_ClientICE");
            declaration.CodeSuppplier = code;

            if (!int.TryParse(DropDownList_PerformanceBondType.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_PerformanceBondType");
            declaration.CodePerformanceBondType = code;

            //if (!int.TryParse(DropDownList_Usage.SelectedValue, out code))
            //    throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_Usage");
            //declaration.CodeUsage = code;
            declaration.Usage = TextBox_Usage.Text;

            declaration.DateFirstEntry = DateTime.Now;

            if (!int.TryParse(TextBox_DeliveryReceiptNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_DeliveryReceiptNumber");
            declaration.DeliveryReceiptNumber = code;

            if (!int.TryParse(TextBox_InvoiceNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_InvoiceNumber");
            declaration.InvoiceNumber = code;

            if (!int.TryParse(TextBox_OrderReceiptNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_OrderReceiptNumber");
            declaration.OrderReceiptNumber = code;

            if (!int.TryParse(TextBox_PerformanceBondNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_PerformanceBondNumber");
            declaration.PerformanceBondNumber = code;

            if (!DateTime.TryParse(TextBox_PerformanceDate.Text, out var date))
                throw new ArgumentException("Couldn't parse the text", "TextBox_PerformanceDate");
            declaration.PerformanceDate = date;

            if (!Double.TryParse(TextBox_Quantity.Text, out var x))
                throw new ArgumentException("Couldn't parse the text", "TextBox_Quantity");
            declaration.Quantity_Kg_ = x;

            if (!DateTime.TryParse(TextBox_SaleDate.Text, out date))
                throw new ArgumentException("Couldn't parse the text", "TextBox_SaleDate");
            declaration.PurchaseDate = date;

            if (!int.TryParse(TextBox_LotNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_LotNumber");
            declaration.LotNumber = code;

            return declaration;
        }

        protected void ClearForm()
        {
            HiddenField_CodeDeclarationToUpdate.Value = string.Empty;
            TextBox_PBagDesignation.Text = string.Empty;
            TextBox_DeliveryReceiptNumber.Text = string.Empty;
            TextBox_InvoiceNumber.Text = string.Empty;
            TextBox_OrderReceiptNumber.Text = string.Empty;
            TextBox_PerformanceBondNumber.Text = string.Empty;
            TextBox_PerformanceDate.Text = string.Empty;
            TextBox_Quantity.Text = string.Empty;
            TextBox_Usage.Text = string.Empty;
            TextBox_SaleDate.Text = string.Empty;
            DropDownList_ClientICE.SelectedValue = "-1";
            DropDownList_PerformanceBondType.SelectedValue = "-1";
            TextBox_ClientName.Text = string.Empty;
            TextBox_ClientActivity.Text = string.Empty;
            TextBox_LotNumber.Text = string.Empty;
        }

        protected void PopulateForm(PBUsersDeclarationPBagsAcquisitionProcessesDetail declaration)
        {
            TextBox_PBagDesignation.Text = declaration.PBagDesignation;
            TextBox_DeliveryReceiptNumber.Text = declaration.DeliveryReceiptNumber.ToString();
            TextBox_InvoiceNumber.Text = declaration.InvoiceNumber.ToString();
            TextBox_OrderReceiptNumber.Text = declaration.OrderReceiptNumber.ToString();
            TextBox_PerformanceBondNumber.Text = declaration.PerformanceBondNumber.ToString();
            TextBox_PerformanceDate.Text = declaration.PerformanceDate.ToShortDateString();
            TextBox_Quantity.Text = declaration.Quantity_Kg_.ToString();
            TextBox_Usage.Text = declaration.Usage;
            TextBox_SaleDate.Text = declaration.PurchaseDate.ToShortDateString();
            DropDownList_ClientICE.SelectedValue = declaration.CodeSuppplier.ToString();
            TextBox_ClientName.Text = declaration.Supplier.Name;
            TextBox_ClientActivity.Text = declaration.Supplier.Activity;
            TextBox_LotNumber.Text = declaration.LotNumber.ToString();
            DropDownList_PerformanceBondType.SelectedValue = declaration.CodePerformanceBondType.ToString();
            UpdatePanel_AddClient.Update();
        }
    }
}