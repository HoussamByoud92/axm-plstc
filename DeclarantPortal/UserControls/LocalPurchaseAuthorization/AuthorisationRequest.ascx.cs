using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Utilities;

namespace DeclarantPortal.UserControls.LocalPurchaseAuthorization
{
    public partial class AuthorisationRequest : System.Web.UI.UserControl
    {


        public Declarant ConnectedUser
        {
            get
            {
                return Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            }
            set
            {
                Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Populate();
                    Refresh();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected void DropDownList_Operator_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LinkButton_AddNewBagType.Visible = (DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue));
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Operator_SelectedIndexChanged", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected void DropDownList_Year_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LinkButton_AddNewBagType.Visible = (DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue));
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Year_SelectedIndexChanged", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected void GridView_Declarations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                var commandName = e.CommandName;
                if (commandName.Equals("UpdateLigne", StringComparison.InvariantCultureIgnoreCase))
                {
                    int codeDeclarationToUpdate;
                    if (!int.TryParse(e.CommandArgument.ToString(), out codeDeclarationToUpdate))
                        throw new ArgumentException("Couldn't parse the element", "e.CommandArgument");

                    HiddenField_CodeDeclarationToUpdate.Value = codeDeclarationToUpdate.ToString();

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
        protected void LinkButton_AddNewBagType_Click(object sender, EventArgs e)
        {
            try
            {
                ClearForm();
                UpdatePanel_AddClient.Update();
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateModal();", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddNew_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected void LinkButton_Save_Click(object sender, EventArgs e)
        {
            Page.Validate("AuthorisationRequest");
            if (!Page.IsValid)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateModal();", true);
                return;
            }
            try
            {
                var authorisation = GetAuthorizationRequestDetailsForm();
                using (var guard = new UtilitiesClass())
                {
                    var owner = guard.GetOperatorByIdY(authorisation.CodeOperator);
                    if (ConnectedUser == null || owner == null || owner.CodeDeclarant != ConnectedUser.Id)
                        throw new System.Web.HttpException(404, "Ressource introuvable.");
                }

                Guid instanceId;
                using (var xu = new ExternalAccessClass())
                    instanceId = xu.StartWorkflowLocalPurchaseAuthorization(ConnectedUser.FullName, "", "", ConnectedUser.Id.ToString());
                if (instanceId == null) throw new Exception("Workflow can't be started !!");
                authorisation.InstanceId = instanceId;

                using (var u = new UtilitiesClass())
                {
                    u.AddLocalPurchaseAuthorisation(authorisation);
                    authorisation.Operator = u.GetOperatorById(authorisation.CodeOperator);
                    if (ConnectedUser == null || authorisation.Operator == null || authorisation.Operator.CodeDeclarant != ConnectedUser.Id) throw new System.Web.HttpException(404, "Ressource introuvable.");
                }
                var receiptPath = string.Empty;
                receiptPath = GenerateDocuments.GenerateLocalPurchaseReceipt(authorisation.Operator, Enumerations.LocalPurchaseAuthorizationTypes.AuthorizationCreated);
                var bytes = System.IO.File.ReadAllBytes(receiptPath);
                try
                {
                    using (var u = new UtilitiesClass())
                        u.SendNotificationRequiresValidation(ConnectedUser.FullName, Enumerations.OperatorTypes.RawMaterialTransformers, authorisation.Operator.LegalInformation.CompanyName, authorisation.Operator.LegalInformation.UnifiedIdentificationNumberOfCompany);
                    new EmailingClass().SendNotification_DemandeReceived(ConnectedUser.FullName, ConnectedUser.Email, bytes);
                }
                catch (Exception exMail)
                {
                    Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                }

                Refresh();
                ClearForm();

                ((MasterPage2)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessage,
                    Helpers.Enumerations.PopupImage.Success, "OK", "/../Accueil.aspx");
                //Response.Redirect("~/Accueil.aspx", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Save_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }


        protected void Refresh()
        {
            //using (var u = new UtilitiesClass())
            //{
            //    var authorisations = new List<LocalPurchaseAuthorisation>();

            //    if (DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue))
            //    {
            //        var localPurchaseAuthorisation = u.GetLocalPurchaseAuthorisationByYearAndOperrator(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));
            //        if (localPurchaseAuthorisation != null)
            //            authorisations = localPurchaseAuthorisation.Where(x => !x.DeletedByDeclarant).ToList();
            //    }
            //    GridView_Declarations.DataSource = authorisations;
            //    GridView_Declarations.DataBind();
            //}
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var @operator = u.GetTransformerOperators(ConnectedUser.Id);
                DropDownList_Operator.DataSource = @operator;
                DropDownList_Operator.DataTextField = "ICE";
                DropDownList_Operator.DataValueField = "Id";
                DropDownList_Operator.DataBind();

                var years = u.GetYears();
                DropDownList_Year.DataSource = years;
                DropDownList_Year.DataTextField = "Name";
                DropDownList_Year.DataValueField = "Id";
                DropDownList_Year.DataBind();

                var materials = u.GetMaterials(ofTransformers: true, ofRecyclers: false);
                CheckBoxList_Materials.DataSource = materials;
                CheckBoxList_Materials.DataTextField = "CompoundName";
                CheckBoxList_Materials.DataValueField = "ID";
                CheckBoxList_Materials.DataBind();

                var peGrades = u.GetPEGrades();
                CheckBoxList_PEGrades.DataSource = peGrades;
                CheckBoxList_PEGrades.DataTextField = "Name";
                CheckBoxList_PEGrades.DataValueField = "ID";
                CheckBoxList_PEGrades.DataBind();

            }
        }

        protected LocalPurchaseAuthorisation GetAuthorizationRequestDetailsForm()
        {

            var culture = CultureInfo.CreateSpecificCulture("fr-FR");
            var styles = DateTimeStyles.None;
            var localPurchaseAuthorisation = new LocalPurchaseAuthorisation();
            var localPurchaseAuthorisationMaterialsAndPEGrade = new LocalPurchaseAuthorisationMaterialsAndPEGrade();

            if (!int.TryParse(DropDownList_Operator.SelectedValue, out var code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_Operator");
            localPurchaseAuthorisation.CodeOperator = code;


            if (!int.TryParse(DropDownList_Year.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_Year");
            localPurchaseAuthorisation.CodeYear = code;

            List<LocalPurchaseAuthorisationMaterialsAndPEGrade> list = new List<LocalPurchaseAuthorisationMaterialsAndPEGrade>();


            foreach (ListItem item in CheckBoxList_Materials.Items)
            {
                if (item.Selected)
                {
                    LocalPurchaseAuthorisationMaterialsAndPEGrade material = new LocalPurchaseAuthorisationMaterialsAndPEGrade();
                    material.LocalPurchaseAuthorisation = localPurchaseAuthorisation;
                    material.CodeMaterial = Convert.ToInt32(item.Value);
                    list.Add(material);
                }
            }

            foreach (ListItem item in CheckBoxList_PEGrades.Items)
            {
                if (item.Selected)
                {
                    LocalPurchaseAuthorisationMaterialsAndPEGrade pEGrade = new LocalPurchaseAuthorisationMaterialsAndPEGrade();
                    pEGrade.LocalPurchaseAuthorisation = localPurchaseAuthorisation;
                    pEGrade.CodePEGrade = Convert.ToInt32(item.Value);
                    list.Add(pEGrade);
                }
            }

            localPurchaseAuthorisation.LocalPurchaseAuthorisationMaterialsAndPEGrades = list;

            localPurchaseAuthorisationMaterialsAndPEGrade.LocalPurchaseAuthorisation = localPurchaseAuthorisation;

            localPurchaseAuthorisation.RequestDate = DateTime.Today.Date;

            localPurchaseAuthorisation.State = "requested";

            return localPurchaseAuthorisation;
        }

        protected void ClearForm()
        {
            HiddenField_CodeDeclarationToUpdate.Value = string.Empty;

            CheckBoxList_Materials.ClearSelection();
            CheckBoxList_PEGrades.ClearSelection();
        }

        protected void PopulateForm(LocalPurchaseAuthorisation localPurchaseAuthorisation)
        {
            //DropDownList_Materials.SelectedValue = localPurchaseAuthorisation.LocalPurchaseAuthorisationMaterialsAndPEGrades .ToString();
            //DropDownList_PEGrades.SelectedValue = localPurchaseAuthorisation.LocalPurchaseAuthorisationMaterialsAndPEGrades.CodePEGrades.ToString();

            UpdatePanel_AddClient.Update();
        }

        //protected void ImageButton_MaterialsAndPEGrades_Click(object sender, ImageClickEventArgs e)
        //{
        //    try
        //    {
        //        if (!(sender is ImageButton imgShowHide)) return;
        //        var row = imgShowHide.NamingContainer as GridViewRow;

        //        if (imgShowHide.CommandArgument == "Show")
        //        {
        //            imgShowHide.CommandArgument = "Hide";
        //            imgShowHide.ImageUrl = "~/images/minus.gif";
        //            if (row == null) return;
        //            row.FindControl("trImages").Visible = true;
        //            var tdImages = (HtmlTableCell)row.FindControl("tdImages");
        //            var tdImages2 = (HtmlTableCell)row.FindControl("tdImages2");
        //            tdImages2.Visible = true;
        //            tdImages.Visible = true;
        //            if (!int.TryParse(GridView_Declarations.DataKeys[row.RowIndex]?.Values?[0].ToString(),
        //                out var idAuthorization))
        //                throw new ArgumentException("DataKeys", "Couldn't parse the element !");

        //            RefreshGridViewMaterialsAndPEGrades(row, idAuthorization);
        //        }
        //        else
        //        {
        //            imgShowHide.CommandArgument = "Show";
        //            imgShowHide.ImageUrl = "~/images/plus.gif";
        //            var tdImages = (HtmlTableCell)row?.FindControl("tdImages");
        //            var tdImages2 = (HtmlTableCell)row?.FindControl("tdImages2");
        //            if (tdImages2 != null) tdImages2.Visible = false;
        //            if (tdImages != null) tdImages.Visible = false;
        //        }

        //        UpdatePanel_authorisations.Update();
        //    }
        //    catch (Exception ex)
        //    {
        //        Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "ImageButton_MaterialsAndPEGrades_Click", ex);
        //        ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
        //            HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
        //    }
        //}

        private void RefreshGridViewMaterialsAndPEGrades(GridViewRow row, int idAuthorization)
        {
            var gridViewMaterialsAndPEGrades = row.FindControl("gridViewMaterialsAndPEGrades") as GridView;

            using (var u = new UtilitiesClass())
            {
                gridViewMaterialsAndPEGrades.DataSource = u.GetAuthorizationMaterialsAndPEGrades(idAuthorization); ;
                gridViewMaterialsAndPEGrades.DataBind();
            }
        }
    }
}