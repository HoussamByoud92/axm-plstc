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
    public partial class RepartitionAutorisation : System.Web.UI.Page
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
            }
        }

        #region Handlers      
        protected void LinkButton_Reload_Click(object sender, EventArgs e)
        {
            try
            {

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

      
        #endregion

        #region Helpers
        protected void PopulateRegion()
        {
            using (var u = new UtilitiesClass())
            {
                DropDownList_Region.DataSource = DropDownList_RegionP.DataSource = u.GetRegions();
                DropDownList_Region.DataBind();
                DropDownList_RegionP.DataBind();

                //DropDownList_TypeOperateur.DataSource = u.GetOperatorType();
                //DropDownList_TypeOperateur.DataBind();
            }
        }
       
        #endregion
    }
}