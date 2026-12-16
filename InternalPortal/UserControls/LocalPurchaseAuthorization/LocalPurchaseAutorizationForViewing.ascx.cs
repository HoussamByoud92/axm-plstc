using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.UserControls.LocalPurchaseAuthorization
{
    public partial class LocalPurchaseAutorizationForViewing : System.Web.UI.UserControl
    {
        public User ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Refresh();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_Authorizations_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
                {
                    var item = (GetAuthorizationsForViewing_Result)e.Row.DataItem;
                    if (item == null) throw new Exception("Counldn't find element in DataItem");

                    e.Row.Attributes.Add("style", "cursor:pointer;");
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../LocalPurchaseAuthorizationDetail.aspx?Id=" + item.IdLPA + "';");

                }

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Authorizations_RowDataBound", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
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
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Authorizations_PageIndexChanging", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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

                //var declarations = u.GetDeclarationsForViewing(startDate, endDate, keyWord);
                var authorizations = u.GetAuthorizationsForViewing(startDate, endDate, keyWord);
                GridView_Authorizations.DataSource = authorizations;
                GridView_Authorizations.DataBind();
            }
        }

        protected void TextBox_KeyWord_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "TextBox_KeyWord_TextChanged", ex);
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
                    HF_IdAuthorization.Value = idAuthorization.ToString();
                    HF_Row.Value = row.RowIndex.ToString();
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
                UpdatePanel_authorisations.Update();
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

            var CheckBoxList_Materials = row.FindControl("CheckBoxList_Materials") as CheckBoxList;
            var CheckBoxList_PEGrades = row.FindControl("CheckBoxList_PEGrades") as CheckBoxList;

            using (var u = new UtilitiesClass())
            {
                var selectedMaterials = u.GetAuthorizationMaterials(idAuthorization);
                var selectedPEGrades = u.GetAuthorizationPEGrades(idAuthorization);

                var materials = u.GetMaterials();
                CheckBoxList_Materials.DataSource = materials;
                CheckBoxList_Materials.DataTextField = "CompoundName";
                CheckBoxList_Materials.DataValueField = "ID";
                CheckBoxList_Materials.DataBind();

                var peGrades = u.GetPEGrades();
                CheckBoxList_PEGrades.DataSource = peGrades;
                CheckBoxList_PEGrades.DataTextField = "CompoundName";
                CheckBoxList_PEGrades.DataValueField = "ID";
                CheckBoxList_PEGrades.DataBind();

                foreach (var item in selectedMaterials)
                {
                    CheckBoxList_Materials.Items.FindByValue(item.Id.ToString()).Selected = true;
                }
                foreach (var item in selectedPEGrades)
                {
                    CheckBoxList_PEGrades.Items.FindByValue(item.Id.ToString()).Selected = true;
                }
            }
        }



        protected void GridView_Authorizations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                var commandName = e.CommandName;

                if (commandName.Equals("SaveNewMaterialsAndPEGrades", StringComparison.InvariantCultureIgnoreCase))
                {

                    try
                    {
                        if (HF_IdAuthorization.Value == null || HF_Row.Value == null)
                            return;

                        var idAuthorization = Convert.ToInt32(HF_IdAuthorization.Value);
                        var row = GridView_Authorizations.Rows[Convert.ToInt32(HF_Row.Value)];

                        var CheckBoxList_Materials = row.FindControl("CheckBoxList_Materials") as CheckBoxList;
                        var CheckBoxList_PEGrades = row.FindControl("CheckBoxList_PEGrades") as CheckBoxList;

                        var CustomValidator_PEGrades = row.FindControl("CustomValidator_PEGrades") as CustomValidator;
                        var CustomValidator_Materials = row.FindControl("CustomValidator_Materials") as CustomValidator;


                        int selectedMaterials = CheckBoxList_Materials.Items.Cast<ListItem>()
                            .Count(li => li.Selected);
                        int selectedPEGrades = CheckBoxList_PEGrades.Items.Cast<ListItem>()
                            .Count(li => li.Selected);

                        if (selectedMaterials == 0 && selectedPEGrades == 0)
                        {
                            CustomValidator_Materials.IsValid = false;
                            UpdatePanel_authorisations.Update();
                            return;
                        }

                        if (selectedPEGrades == 0)
                        {
                            CustomValidator_PEGrades.IsValid = false;
                            UpdatePanel_authorisations.Update();
                            return;
                        }
                        Page.Validate("validation");
                        if (!Page.IsValid)
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateModal();", true);
                            return;
                        }

                        using (var u = new UtilitiesClass())
                        {
                            using (var tr = new TransactionScope())
                            {
                                var authorisation = GetAuthorizationRequestDetailsForm(row, idAuthorization);
                                u.DeleteLocalPurchaseAuthorisationMaterialsAndPEGrades(idAuthorization);
                                u.UpdateLocalPurchaseAuthorisationMaterialsAndPEGrades(authorisation);

                                tr.Complete();
                            }
                        }

                        //((MasterPage)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessage,
                        //    Helpers.Enumerations.PopupImage.Success, "OK", "/../SearchDemands.aspx");
                    }
                    catch (Exception ex)
                    {
                        Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Save_Click", ex);
                        ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
                    }
                }
                else if (commandName.Equals("Annuler", StringComparison.InvariantCultureIgnoreCase))
                {
                    if (HF_Row.Value == null)
                        return;

                    var idAuthorization = Convert.ToInt32(HF_IdAuthorization.Value);
                    var row = GridView_Authorizations.Rows[Convert.ToInt32(HF_Row.Value)];
                    var imgShowHide = (ImageButton)row?.FindControl("ImageButton_MaterialsAndPEGrades");

                    imgShowHide.CommandArgument = "Show";
                    imgShowHide.ImageUrl = "~/images/plus.gif";
                    var tdImages = (HtmlTableCell)row?.FindControl("tdImages");
                    var tdImages2 = (HtmlTableCell)row?.FindControl("tdImages2");
                    if (tdImages2 != null) tdImages2.Visible = false;
                    if (tdImages != null) tdImages.Visible = false;
                    UpdatePanel_authorisations.Update();
                }

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_RowCommand", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }


        protected LocalPurchaseAuthorisation GetAuthorizationRequestDetailsForm(GridViewRow row, int idAuthorization)
        {

            using (var u = new UtilitiesClass())
            {
                var localPurchaseAuthorisation = u.GetLocalPurchaseAuthorisationById(idAuthorization);
                var localPurchaseAuthorisationMaterialsAndPEGrade = new LocalPurchaseAuthorisationMaterialsAndPEGrade();


                var CheckBoxList_Materials = row.FindControl("CheckBoxList_Materials") as CheckBoxList;
                var CheckBoxList_PEGrades = row.FindControl("CheckBoxList_PEGrades") as CheckBoxList;
                List<LocalPurchaseAuthorisationMaterialsAndPEGrade> list = new List<LocalPurchaseAuthorisationMaterialsAndPEGrade>();


                foreach (ListItem item in CheckBoxList_Materials.Items)
                {
                    if (item.Selected)
                    {
                        LocalPurchaseAuthorisationMaterialsAndPEGrade material = new LocalPurchaseAuthorisationMaterialsAndPEGrade();
                        material.CodeAuthorisation = localPurchaseAuthorisation.Id;
                        material.CodeMaterial = Convert.ToInt32(item.Value);
                        list.Add(material);
                    }
                }

                foreach (ListItem item in CheckBoxList_PEGrades.Items)
                {
                    if (item.Selected)
                    {
                        LocalPurchaseAuthorisationMaterialsAndPEGrade pEGrade = new LocalPurchaseAuthorisationMaterialsAndPEGrade();
                        pEGrade.CodeAuthorisation = localPurchaseAuthorisation.Id;
                        pEGrade.CodePEGrade = Convert.ToInt32(item.Value);
                        list.Add(pEGrade);
                    }
                }

                localPurchaseAuthorisation.LocalPurchaseAuthorisationMaterialsAndPEGrades = list;

                localPurchaseAuthorisationMaterialsAndPEGrade.LocalPurchaseAuthorisation = localPurchaseAuthorisation;

                return localPurchaseAuthorisation;
            }
        }

    }
}