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
    public partial class MonitoringManufacturesForPlasticBags : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Refresh(-1, -1);
                }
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

        public void Refresh(int codeOperator, int codeYear)
        {
            using (var u = new UtilitiesClass())
            {
                var declarations = new List<DeclarationPBagsManufacturingProcessDetail>();

                if (codeYear != -1 && codeOperator != -1)
                {
                    var manufacturingTracking = u.GetDeclarationPBagsManufacturingProcessByYearAndOperrator(codeOperator, codeYear);
                    if (manufacturingTracking != null)
                        declarations = manufacturingTracking.DeclarationPBagsManufacturingProcessDetails.Where(x => !x.DeletedByDeclarant).ToList();
                }

                    

                GridView_Declarations.DataSource = declarations;
                GridView_Declarations.DataBind();
            }
        }

        protected void ClearForm()
        {
            HiddenField_CodeDeclarationToUpdate.Value = string.Empty;
            TextBox_PBagDesignation.Text = string.Empty;
            TextBox_AmountOfRawMaterialConsumed_T.Text = string.Empty;
            TextBox_Quantity_T.Text = string.Empty;
            DropDownList_Material.SelectedValue = "-1";
        }

        protected void PopulateForm(DeclarationPBagsManufacturingProcessDetail declaration)
        {
            TextBox_PBagDesignation.Text = declaration.PBagDesignation;
            TextBox_AmountOfRawMaterialConsumed_T.Text = declaration.AmountOfRawMaterialConsumed_T.ToString();
            TextBox_Quantity_T.Text = declaration.Quantity_T.ToString();
            DropDownList_Material.SelectedValue = declaration.CodeRawMaterialTypeConsumed.ToString();
            UpdatePanel_AddClient.Update();
        }
    }
}