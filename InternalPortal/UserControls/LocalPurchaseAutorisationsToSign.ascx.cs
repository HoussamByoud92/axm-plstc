using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.UserControls
{
    public partial class LocalPurchaseAutorisationsToSign : System.Web.UI.UserControl
    {
        public User ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Refresh();
            }
        }

        protected void GridView_Authorizations_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header || e.Row.RowType != DataControlRowType.DataRow) return;
            var item = (GetAuthorisationsForDirector_Result)e.Row.DataItem;
            if (item == null) throw new Exception("Counldn't find element in DataItem");

            e.Row.Attributes.Add("style", "cursor:pointer;");
            e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../LocalPurchaseAuthorization/Directeor/LocalPurchaseAuthorizationDetailForDirector.aspx?Id=" + item.CodeAuthorization + "';");
        }

        protected void GridView_Authorizations_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView_Authorizations.PageIndex = e.NewPageIndex;
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Rules_PageIndexChanging", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void ImageButton_MaterialsAndPEGrades_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (!(sender is ImageButton imgShowHide)) return;
                var row = imgShowHide.NamingContainer as GridViewRow;

                if (imgShowHide.CommandArgument == "Show")
                {
                    imgShowHide.CommandArgument = "Hide";
                    imgShowHide.ImageUrl = "~/images/minus.gif";
                    if (row == null) return;
                    row.FindControl("trImages").Visible = true;
                    var tdImages = (HtmlTableCell)row.FindControl("tdImages");
                    var tdImages2 = (HtmlTableCell)row.FindControl("tdImages2");
                    tdImages2.Visible = true;
                    tdImages.Visible = true;
                    if (!int.TryParse(GridView_Authorizations.DataKeys[row.RowIndex]?.Values?[0].ToString(),
                        out var idAuthorization))
                        throw new ArgumentException("DataKeys", "Couldn't parse the element !");

                    RefreshGridViewMaterialsAndPEGrades(row, idAuthorization);
                }
                else
                {
                    imgShowHide.CommandArgument = "Show";
                    imgShowHide.ImageUrl = "~/images/plus.gif";
                    var tdImages = (HtmlTableCell)row?.FindControl("tdImages");
                    var tdImages2 = (HtmlTableCell)row?.FindControl("tdImages2");
                    if (tdImages2 != null) tdImages2.Visible = false;
                    if (tdImages != null) tdImages.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "ImageButton_MaterialsAndPEGrades_Click", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        private void RefreshGridViewMaterialsAndPEGrades(GridViewRow row, int idAuthorization)
        {
            var gridViewMaterialsAndPEGrades = row.FindControl("gridViewMaterialsAndPEGrades") as GridView;

            using (var u = new UtilitiesClass())
            {
                gridViewMaterialsAndPEGrades.DataSource = u.GetAuthorizationMaterialsAndPEGrades(idAuthorization); ;
                gridViewMaterialsAndPEGrades.DataBind();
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

                var authorizations = u.GetAuthorisationsForDirector(keyWord,startDate, endDate);
                GridView_Authorizations.DataSource = authorizations;
                GridView_Authorizations.DataBind();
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