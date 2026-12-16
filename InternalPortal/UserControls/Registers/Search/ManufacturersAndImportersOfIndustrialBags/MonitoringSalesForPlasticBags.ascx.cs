using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Helpers;
using DataAccess;
using Utilities;

namespace InternalPortal.UserControls.Registers.Search.ManufacturersAndImportersOfIndustrialBags
{
    public partial class MonitoringSalesForPlasticBags : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (IsPostBack) return;
                Populate();
                Refresh(-1, -1);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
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
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh(int codeOperator, int codeYear)
        {
            using (var u = new UtilitiesClass())
            {
                var declarations = new List<DeclarationFinalSalesOfPBagsDetail>();

                if (codeYear != -1 && codeOperator != -1)
                {
                    var importsTracking = u.GetDeclarationFinalSalesOfPBagByYearAndOperrator(codeOperator, codeYear);
                    if (importsTracking != null)
                        declarations = importsTracking.DeclarationFinalSalesOfPBagsDetails.Where(x => !x.DeletedByDeclarant).ToList();
                }

                GridView_Declarations.DataSource = declarations;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var usages = u.GetUsages();
                DropDownList_Usage.DataSource = usages;
                DropDownList_Usage.DataTextField = "CompoundName";
                DropDownList_Usage.DataValueField = "ID";
                DropDownList_Usage.DataBind();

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
            DropDownList_Usage.SelectedValue = "-1";
            TextBox_SaleDate.Text = string.Empty;
            DropDownList_ClientICE.SelectedValue = "-1";
            DropDownList_PerformanceBondType.SelectedValue = "-1";
            TextBox_ClientName.Text = string.Empty;
            TextBox_ClientActivity.Text = string.Empty;
        }

        protected void PopulateForm(DeclarationFinalSalesOfPBagsDetail declaration)
        {
            TextBox_PBagDesignation.Text = declaration.PBagDesignation;
            TextBox_DeliveryReceiptNumber.Text = declaration.DeliveryReceiptNumber.ToString();
            TextBox_InvoiceNumber.Text = declaration.InvoiceNumber.ToString();
            TextBox_OrderReceiptNumber.Text = declaration.OrderReceiptNumber.ToString();
            TextBox_PerformanceBondNumber.Text = declaration.PerformanceBondNumber.ToString();
            TextBox_PerformanceDate.Text = declaration.PerformanceDate.ToShortDateString();
            TextBox_Quantity.Text = declaration.Quantity.ToString();
            DropDownList_Usage.SelectedValue = declaration.CodeUsage.ToString();
            TextBox_SaleDate.Text = declaration.SaleDate.ToShortDateString();
            DropDownList_ClientICE.SelectedValue = declaration.CodeClient.ToString();
            TextBox_ClientName.Text = declaration.Client.Name;
            TextBox_ClientActivity.Text = declaration.Client.Activity;
            DropDownList_PerformanceBondType.SelectedValue = declaration.CodePerformanceBondType.ToString();
            UpdatePanel_AddClient.Update();
        }
    }
}