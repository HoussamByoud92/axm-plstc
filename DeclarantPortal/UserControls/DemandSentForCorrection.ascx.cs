using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Transactions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Utilities;
using Utilities.WorkflowServiceReference;

namespace DeclarantPortal.UserControls
{
    public partial class DemandSentForCorrection : System.Web.UI.UserControl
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
                    var item = (GetDemandsForDeclarant_Result)e.Row.DataItem;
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

                var authorizations = u.GetDemandsForDeclarant(ConnectedUser.Id, startDate, endDate, keyWord);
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
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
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
                                u.UpdateStateLocalPurchaseAuthorisation(authorisation.Id, authorisation);

                                var ap = new ActionParams
                                {
                                    IdProcess = authorisation.InstanceId.ToString(),
                                    ActionName = "ValidateCorrection",
                                    MeteData = new Dictionary<string, object> { }
                                };

                                var engineResult = u.DoActionByActionName(ConnectedUser.Id.ToString(), ap);
                                if (engineResult == null) throw new Exception("No result was sent by the engine");
                                tr.Complete();
                            }
                        }

                        ((MasterPage2)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessage,
                            Helpers.Enumerations.PopupImage.Success, "OK", "/../SearchDemands.aspx");
                    }
                    catch (Exception ex)
                    {
                        Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Save_Click", ex);
                        ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }


        protected LocalPurchaseAuthorisation GetAuthorizationRequestDetailsForm(GridViewRow row, int idAuthorization)
        {

            using (var u = new UtilitiesClass())
            {
                var localPurchaseAuthorisation = u.GetLocalPurchaseAuthorisationById(idAuthorization);
                        var securityOwner = localPurchaseAuthorisation == null ? null : u.GetOperatorById(localPurchaseAuthorisation.CodeOperator);
                        if (ConnectedUser == null || securityOwner == null || securityOwner.CodeDeclarant != ConnectedUser.Id) throw new System.Web.HttpException(404, "Ressource introuvable.");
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

                localPurchaseAuthorisation.State = "requested";

                return localPurchaseAuthorisation;
            }
        }

        public void LoadString(ResourceManager rm, CultureInfo ci, string lang)
        {
            TextBox_KeyWord.Attributes.Add("placeholder", rm.GetString("T1", ci));
            TextBox_FirstDate.Attributes.Add("placeholder", rm.GetString("T2", ci));
            TextBox_FirstDate.Attributes.Add("ToolTip", rm.GetString("T3", ci));
            TextBox_EndDate.Attributes.Add("placeholder", rm.GetString("T4", ci));
            TextBox_EndDate.Attributes.Add("ToolTip", rm.GetString("T5", ci));
            LinkButton_Search.Attributes.Add("ToolTip", rm.GetString("L1", ci));
            LinkButton_Refresh.Attributes.Add("ToolTip", rm.GetString("L2", ci));
            s1.InnerText = rm.GetString("S1", ci);
            GridView_Authorizations.EmptyDataText = rm.GetString("G1", ci);
            GridView_Authorizations.Columns[1].HeaderText = rm.GetString("C7", ci);
            GridView_Authorizations.Columns[2].HeaderText = rm.GetString("C8", ci);
            GridView_Authorizations.Columns[3].HeaderText = rm.GetString("C9", ci);
            GridView_Authorizations.Columns[4].HeaderText = rm.GetString("C10", ci);
            GridView_Authorizations.Columns[5].HeaderText = rm.GetString("C11", ci);
            for (var i = 0; i < GridView_Authorizations.Rows.Count; i++)
            {
                var l = GridView_Authorizations.Rows[i].FindControl("LinkButton_Save") as LinkButton;
                var l2 = GridView_Authorizations.Rows[i].FindControl("LinkButton_Cancel") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("ToolTip", rm.GetString("L7", ci));
                }
                if (l2 != null)
                {
                    l2.Attributes.Add("ToolTip", rm.GetString("L8", ci));
                }
                var label = GridView_Authorizations.Rows[i].FindControl("label1") as HtmlGenericControl;
                if(label != null)
                {
                    label.InnerText = rm.GetString("L5", ci);
                    var lang1 = lang.Split('-');
                    if (lang1[0] == "ar")
                    {
                        label.Style.Add("direction", "rtl");
                        label.Style.Add("text-align", "left");
                    }
                    else
                    {
                        label.Style.Add("direction", "");
                        label.Style.Add("text-align", "");
                    }    
                }
                var CustomValidator_Materials=GridView_Authorizations.Rows[i].FindControl("CustomValidator_Materials") as CustomValidator;
                CustomValidator_Materials.ErrorMessage = rm.GetString("E1", ci);
                var label2 = GridView_Authorizations.Rows[i].FindControl("label1") as HtmlGenericControl;
                if (label2 != null)
                {
                    label2.InnerText = rm.GetString("L6", ci);
                    var lang1 = lang.Split('-');
                    if (lang1[0] == "ar")
                    {
                        label2.Style.Add("direction", "rtl");
                        label2.Style.Add("text-align", "left");
                    }
                    else
                    {
                        label2.Style.Add("direction", "");
                        label2.Style.Add("text-align", "");
                    }
                }
                var CustomValidator_PEGrades = GridView_Authorizations.Rows[i].FindControl("CustomValidator_PEGrades") as CustomValidator;
                CustomValidator_PEGrades.ErrorMessage = rm.GetString("E1", ci);
            }
        }

    }
}