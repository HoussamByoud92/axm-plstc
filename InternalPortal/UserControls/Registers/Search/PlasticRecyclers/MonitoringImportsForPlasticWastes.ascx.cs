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

namespace InternalPortal.UserControls.Registers.Search.PlasticRecyclers
{
    public partial class MonitoringImportsForPlasticWastes : System.Web.UI.UserControl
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
                var declarations = new List<Register_PWR_MonitoringImportsForPlasticWastesDetail>();

                if (codeYear != -1 && codeOperator != -1)
                {
                    var ImportsTracking = u.GetRegister_PWR_MonitoringImportsForPlasticWastesByYearAndOperrator(codeYear,codeOperator);

                    if (ImportsTracking != null)
                        declarations = ImportsTracking.Register_PWR_MonitoringImportsForPlasticWastesDetail.Where(x => !x.DeletedByDeclarant).ToList();
                }

                GridView_Declarations.DataSource = declarations;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {

                var technicalApplications = u.GetTechnicalApplications();
                DropDownList_TechnicalApplication.DataSource = technicalApplications;
                DropDownList_TechnicalApplication.DataTextField = "CompoundName";
                DropDownList_TechnicalApplication.DataValueField = "ID";
                DropDownList_TechnicalApplication.DataBind();

                var countries = u.GetCountries();
                DropDownList_SourceCountry.DataSource = countries;
                DropDownList_SourceCountry.DataTextField = "CompoundName";
                DropDownList_SourceCountry.DataValueField = "ID";
                DropDownList_SourceCountry.DataBind();

                var plasticWastes = u.GetPlasticWastes();
                DropDownList_PlasticWastes.DataSource = plasticWastes;
                DropDownList_PlasticWastes.DataTextField = "CompoundName";
                DropDownList_PlasticWastes.DataValueField = "ID";
                DropDownList_PlasticWastes.DataBind();

            }
        }
        protected void ClearForm()
        {
            HiddenField_CodeDeclarationToUpdate.Value = string.Empty;
            TextBox_CustomsRegistryNumber.Text = string.Empty;
            TextBox_ImportLicenseNumber.Text = string.Empty;
            TextBox_Supplier.Text = string.Empty;
            DropDownList_SourceCountry.SelectedValue = "-1";
            DropDownList_TechnicalApplication.SelectedValue = "-1";
            DropDownList_PlasticWastes.SelectedValue = "-1";
            TextBox_FinalInvoiceNumber.Text = string.Empty;
            TextBox_ProformaInvoiceNumber.Text = string.Empty;
            TextBox_Quantity_T.Text = string.Empty;
            TextBox_DeliveryNumber.Text = string.Empty;
        }

        protected void PopulateForm(Register_PWR_MonitoringImportsForPlasticWastesDetail declaration)
        {
            TextBox_CustomsRegistryNumber.Text = declaration.CustomsRegistryNumber.ToString();
            TextBox_ImportLicenseNumber.Text = declaration.ImportLicenseNumber.ToString();
            TextBox_Supplier.Text = declaration.Supplier;
            DropDownList_SourceCountry.SelectedValue = declaration.CodeSourceCountry.ToString(); 
            DropDownList_TechnicalApplication.SelectedValue = declaration.CodeTechnicalApplication.ToString();
            DropDownList_PlasticWastes.SelectedValue = declaration.CodePlasticWaste.ToString();
            TextBox_FinalInvoiceNumber.Text = declaration.FinalInvoiceNumber.ToString(); ;
            TextBox_ProformaInvoiceNumber.Text = declaration.ProformaInvoiceNumber.ToString();
            TextBox_Quantity_T.Text = declaration.Quantity_T_.ToString();
            TextBox_DeliveryNumber.Text = declaration.DeliveryNumber.ToString();
            UpdatePanel_AddClient.Update();
        }

    }
}