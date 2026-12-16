using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;
using DataAccess;
using Helpers;

namespace InternalPortal.UserControls
{
    public partial class DeclarationSentForCorrection : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Refresh();
            }
        }

        protected void GridView_Declarations_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView_Declarations.PageIndex = e.NewPageIndex;
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Rules_PageIndexChanging", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_Declarations_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
            {
                var item = (GetAllDeclarations_Result)e.Row.DataItem;
                if (item == null) throw new Exception("Counldn't find element in DataItem");

                e.Row.Attributes.Add("style", "cursor:pointer;");
                var type = item.CodeOperatorType;
                var forView = true;
                switch (type)
                {
                    case (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/ImportersExportersOfPlasticBagsDetail.aspx?Id=" + item.CodeOperator + "&ForView=" + forView + "';");
                        break;
                    case (int)Enumerations.OperatorTypes.PlasticsRecyclers:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/PlasticRecyclersDetail.aspx?Id=" + item.CodeOperator + "&ForView=" + forView + "';");
                        break;
                    case (int)Enumerations.OperatorTypes.RawMaterialDistributors:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/ImportersDistributorsOfPlasticRMDetail.aspx?Id=" + item.CodeOperator + "&ForView="+ forView + "';");
                        break;
                    case (int)Enumerations.OperatorTypes.RawMaterialTransformers:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/PlasticRMTransformersDetail.aspx?Id=" + item.CodeOperator + "&ForView=" + forView + "';");
                        break;
                }
            }
        }

        protected void LinkButton_Search_Click(object sender, EventArgs e)
        {
            try
            {
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Search_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Refresh_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox_KeyWord.Text = string.Empty;
                TextBox_FirstDate.Text = string.Empty;
                TextBox_EndDate.Text = string.Empty;

                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Refresh_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh()
        {
            using (var u = new UtilitiesClass())
            {
                var keyWord = TextBox_KeyWord.Text.Trim().ToLower();
                DateTime? startDate = null;
                DateTime? endDate = null;

                DateTime date;

                if (!string.IsNullOrWhiteSpace(TextBox_FirstDate.Text))
                {
                    if (!DateTime.TryParse(TextBox_FirstDate.Text, out date)) throw new ArgumentException("TextBox_FirstDate", "Couldn't parse the element !");
                    startDate = date;
                }
                if (!string.IsNullOrWhiteSpace(TextBox_EndDate.Text))
                {
                    if (!DateTime.TryParse(TextBox_EndDate.Text, out date)) throw new ArgumentException("TextBox_EndDate", "Couldn't parse the element !");
                    endDate = date;
                }

                var declarations = u.GetAllDeclarations(keyWord, startDate, endDate);
                GridView_Declarations.DataSource = declarations;
                GridView_Declarations.DataBind();
            }
        }

        protected void TextBox_KeyWord_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TextBox_KeyWord.Text))
                {
                    TextBox_KeyWord.Text = string.Empty;
                    TextBox_FirstDate.Text = string.Empty;
                    TextBox_EndDate.Text = string.Empty;
                }

                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "TextBox_KeyWord_TextChanged", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
    }
}