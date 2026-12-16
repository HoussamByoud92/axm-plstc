using Helpers;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.Reports
{
    public partial class DeclarationsUtilisateurs : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                ReportViewer1.LocalReport.EnableHyperlinks = true;
                ReportViewer1.AsyncRendering = false;
                ReportViewer1.SizeToReportContent = true;
                ReportViewer1.ZoomMode = ZoomMode.FullPage;
                PopulateRegion();
                //PopulateProvince();
                //PopulateCommune();
            }
        }

        #region Handlers      
        protected void LinkButton_Reload_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox_ICE.Text = string.Empty;
                ReportViewer1.LocalReport.Refresh();
                UpdatePanel_Filter.Update();
                UpdatePanel_report.Update();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Reload_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Filter_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("Filter");
                if (!Page.IsValid) return;
                ReportViewer1.LocalReport.Refresh();
                UpdatePanel_report.Update();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Filter_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_Region_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(DropDownList_Region.SelectedValue))
            {
                DropDownList_Province.Items.Clear();
                using (var u = new UtilitiesClass())
                {
                    if (!int.TryParse(DropDownList_Region.SelectedValue, out var code))
                        throw new ArgumentException("Couldn't parse the selected value : DropDownList_Region");
                    DropDownList_Province.DataSource = u.GetProvincesByRegion(code);
                    DropDownList_Province.DataBind();
                    DropDownList_Province.Items.Insert(0, new ListItem("--Sélectionner--", ""));
                }
            }
        }

        protected void DropDownList_Province_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(DropDownList_Province.SelectedValue))
            {
                DropDownList_Commune.Items.Clear();
                using (var u = new UtilitiesClass())
                {
                    if (!int.TryParse(DropDownList_Province.SelectedValue, out var code))
                        throw new ArgumentException("Couldn't parse the selected value : DropDownList_Province");
                    DropDownList_Commune.DataSource = u.GetCommunesByProvince(code);
                    DropDownList_Commune.DataBind();
                    DropDownList_Commune.Items.Insert(0, new ListItem("--Sélectionner--", ""));
                }
            }
        }
       
        #endregion

        #region Helpers
        protected void PopulateRegion()
        {
            using (var u = new UtilitiesClass())
            {
                DropDownList_Region.DataSource = u.GetRegions();
                DropDownList_Region.DataBind();
            }
        }
        protected void PopulateProvince()
        {
            using (var u = new UtilitiesClass())
            {
                DropDownList_Province.DataSource = u.GetProvinces();
                DropDownList_Province.DataBind();
            }
        }
        protected void PopulateCommune()
        {
            using (var u = new UtilitiesClass())
            {
                DropDownList_Commune.DataSource = u.GetCommunes();
                DropDownList_Commune.DataBind();
            }
        }
      
        #endregion

    }
}