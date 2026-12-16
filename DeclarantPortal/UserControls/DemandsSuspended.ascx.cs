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

namespace DeclarantPortal.UserControls
{
    public partial class DemandsSuspended : System.Web.UI.UserControl
    {


        public Declarant ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Refresh();
                    var lang1 = Session["Lang"].ToString().Split('-');
                    if (lang1[0] == "ar")
                    {
                        TextBox_KeyWord.Attributes.Add("placeholder", "... كلمة مفتاحية : نحن السيد ، الحامل للبطاقة الوطنية للتعريف الالكترونية رقم , السجل التجاري , التعريف الموحد للشركة");
                        TextBox_FirstDate.Attributes.Add("placeholder", "بعد");
                        TextBox_EndDate.Attributes.Add("placeholder", "قبل");
                    }
                    else
                    {
                        TextBox_KeyWord.Attributes.Add("placeholder", "Mot clé : M/Mme, Titulaire de la Carte Nationale N, RC, ICE ...");
                        TextBox_FirstDate.Attributes.Add("placeholder", "Aprés");
                        TextBox_EndDate.Attributes.Add("placeholder", "Avant");
                    }
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_Authorizations_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
                {
                    var item = (GetSuspendedAuthorizationsForDeclarant_Result)e.Row.DataItem;
                    if (item == null) throw new Exception("Counldn't find element in DataItem");

                    e.Row.Attributes.Add("style", "cursor:pointer;");
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../LocalPurchaseAuthorizationDetail.aspx?Id=" + item.IdLPA + "';");
                }

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Authorizations_RowDataBound", ex);
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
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
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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

                var authorizations = u.GetSuspendedAuthorizationsForDeclarant(ConnectedUser.Id, startDate, endDate, keyWord);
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
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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

                UpdatePanel_authorisations.Update();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "ImageButton_MaterialsAndPEGrades_Click", ex);
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        private void RefreshGridViewMaterialsAndPEGrades(GridViewRow row, int idAuthorization)
        {

            var CheckBoxList_Materials = row.FindControl("CheckBoxList_Materials") as CheckBoxList;
            var CheckBoxList_PEGrades = row.FindControl("CheckBoxList_PEGrades") as CheckBoxList;

            CheckBoxList_Materials.Enabled = false;
            CheckBoxList_PEGrades.Enabled = false;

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
                if (commandName.Equals("UpdateLigne", StringComparison.InvariantCultureIgnoreCase))
                {
                    int codeDeclarationToUpdate;
                    if (!int.TryParse(e.CommandArgument.ToString(), out codeDeclarationToUpdate))
                        throw new ArgumentException("Couldn't parse the element", "e.CommandArgument");

                    using (var u = new UtilitiesClass())
                    {
                        var declaration = u.GetLocalPurchaseAuthorisationById(codeDeclarationToUpdate);
                        var securityOwner = declaration == null ? null : u.GetOperatorById(declaration.CodeOperator);
                        if (ConnectedUser == null || securityOwner == null || securityOwner.CodeDeclarant != ConnectedUser.Id) throw new System.Web.HttpException(404, "Ressource introuvable.");
                        PopulateForm(declaration);
                    }

                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateModal();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_RowCommand", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void PopulateForm(LocalPurchaseAuthorisation localPurchaseAuthorisation)
        {
            //DropDownList_Materials.SelectedValue = localPurchaseAuthorisation.LocalPurchaseAuthorisationMaterialsAndPEGrades .ToString();
            //DropDownList_PEGrades.SelectedValue = localPurchaseAuthorisation.LocalPurchaseAuthorisationMaterialsAndPEGrades.CodePEGrades.ToString();

            UpdatePanel_Global.Update();
        }
    }
}