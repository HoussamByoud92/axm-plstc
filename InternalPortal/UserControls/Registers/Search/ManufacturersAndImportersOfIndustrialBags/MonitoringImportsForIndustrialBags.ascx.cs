using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.UserControls.Registers.Search.ManufacturersAndImportersOfIndustrialBags
{
    public partial class MonitoringImportsForIndustrialBags : System.Web.UI.UserControl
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
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh(int codeOperator, int codeYear)
        {
            using (var u = new UtilitiesClass())
            {
                var declarations = new List<DeclarationImportOperationsOfPBagsDetail>();

                if (codeYear != -1 && codeOperator != -1)
                {
                    var importsTracking = u.GetDeclarationImportOperationsOfPBagByYearAndOperrator(codeOperator, codeYear);
                    if (importsTracking != null)
                        declarations = importsTracking.DeclarationImportOperationsOfPBagsDetails.Where(x => !x.DeletedByDeclarant).ToList();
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

                var countries = u.GetCountries();
                DropDownList_SourceCountry.DataSource = countries;
                DropDownList_SourceCountry.DataTextField = "CompoundName";
                DropDownList_SourceCountry.DataValueField = "ID";
                DropDownList_SourceCountry.DataBind();

                var currencies = u.GetCurrencies();
                DropDownList_Devise.DataSource = currencies;
                DropDownList_Devise.DataTextField = "Symbole";
                DropDownList_Devise.DataValueField = "ID";
                DropDownList_Devise.DataBind();

            }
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
            DropDownList_SourceCountry.SelectedValue = "-1";
            DropDownList_Usage.SelectedValue = "-1";
            TextBox_FinalInvoiceNumber.Text = string.Empty;
            TextBox_ProformaInvoiceNumber.Text = string.Empty;
            TextBox_Quantity_T.Text = string.Empty;
            TextBox_InvoiceAmount.Text = string.Empty;
            DropDownList_Devise.SelectedValue = "-1";
            TextBox_Date.Text = string.Empty;
            TextBox_NPermanentMICEVNNotice.Text = string.Empty;
        }

        protected void PopulateForm(DeclarationImportOperationsOfPBagsDetail declaration)
        {
            TextBox_CustomsRegistryNumber.Text = declaration.CustomsRegistryNumber.ToString();
            TextBox_ImportLicenseNumber.Text = declaration.ImportLicenseNumber.ToString();
            TextBox_DeliveryNumber.Text = declaration.DeliveryNumber.ToString();
            TextBox_Supplier.Text = declaration.Supplier;
            TextBox_Mark.Text = declaration.Mark;
            TextBox_Reference.Text = declaration.Reference;
            DropDownList_SourceCountry.SelectedValue = declaration.CodeSourceCountry.ToString(); ;
            DropDownList_Usage.SelectedValue = declaration.CodeUsage.ToString();
            TextBox_FinalInvoiceNumber.Text = declaration.FinalInvoiceNumber.ToString(); ;
            TextBox_ProformaInvoiceNumber.Text = declaration.ProformaInvoiceNumber.ToString();
            TextBox_Quantity_T.Text = declaration.Quantity_T_.ToString();
            TextBox_InvoiceAmount.Text = declaration.InvoiceAmount.ToString();
            DropDownList_Devise.SelectedValue = declaration.CodeCurrency.ToString();
            TextBox_Date.Text = declaration.Date.ToShortDateString();
            TextBox_NPermanentMICEVNNotice.Text = declaration.NPermanentMICEVNNotice;
            UpdatePanel_AddClient.Update();
        }
    }
}