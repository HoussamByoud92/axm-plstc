using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Helpers;
using DataAccess;
using Utilities;
using System.IO;

namespace DeclarantPortal.UserControls
{
    public partial class DeclarationsAwaitingValidation : System.Web.UI.UserControl
    {
        private string OwnedPublicId(int id, bool consumer)
        {
            if (ConnectedUser == null) throw new System.Web.HttpException(403, "Acces refuse.");
            using (var db = new DataAccessClass())
                return db.GetOwnedPublicId(id, ConnectedUser.Id, consumer).ToString("D");
        }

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
                    var lang1 = Session["Lang"].ToString().Split('-');
                    if (lang1[0] == "ar")
                    {
                        TextBox_KeyWord.Attributes.Add("placeholder", "... كلمة مفتاحية : نحن السيد ، الحامل للبطاقة الوطنية للتعريف الالكترونية رقم , السجل التجاري , التعريف الموحد للشركة");
                        TextBox_FirstDate.Attributes.Add("placeholder", "بعد");
                        TextBox_EndDate.Attributes.Add("placeholder", "قبل");
                        GridView_Declarations.Style.Add("direction", "rtl");
                    }
                    else
                    {
                        TextBox_KeyWord.Attributes.Add("placeholder", "Mot clé : M/Mme, Titulaire de la Carte Nationale N, RC, ICE ...");
                        TextBox_FirstDate.Attributes.Add("placeholder", "Aprés");
                        TextBox_EndDate.Attributes.Add("placeholder", "Avant");
                        GridView_Declarations.Style.Add("direction", "");
                    }
                    Refresh();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_Declarations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("UpdateDeclaration", StringComparison.InvariantCultureIgnoreCase) ||
                    e.CommandName.Equals("ViewDeclaration", StringComparison.InvariantCultureIgnoreCase))
                {
                    var forUpdate = e.CommandName.Equals("UpdateDeclaration", StringComparison.InvariantCultureIgnoreCase);
                    var forView = e.CommandName.Equals("ViewDeclaration", StringComparison.InvariantCultureIgnoreCase);

                    var lnkBtn = (LinkButton)e.CommandSource;
                    var myRow = (GridViewRow)lnkBtn.Parent.Parent;
                    var id = GridView_Declarations.DataKeys[myRow.RowIndex].Value.ToString();
                    if (!int.TryParse(id, out var codeOperator)) throw new Exception("Couldn't parse DataKeys");
                    var codeTypeOperator = Convert.ToInt32(e.CommandArgument);

                    switch (codeTypeOperator)
                    {
                        case (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                            Response.Redirect("~/ActivityDeclaration/ImportersExportersOfPlasticBagsDetail.aspx?Id=" + OwnedPublicId(codeOperator, false) + "&ForUpdate=" + forUpdate + "&ForView=" + forView, true);
                            break;
                        case (int)Enumerations.OperatorTypes.PlasticsRecyclers:
                            Response.Redirect("~/ActivityDeclaration/PlasticRecyclersDetail.aspx?Id=" + OwnedPublicId(codeOperator, false) + "&ForUpdate=" + forUpdate + "&ForView=" + forView, true);
                            break;
                        case (int)Enumerations.OperatorTypes.RawMaterialDistributors:
                            Response.Redirect("~/ActivityDeclaration/ImportersDistributorsOfPlasticRMDetail.aspx?Id=" + OwnedPublicId(codeOperator, false) + "&ForUpdate=" + forUpdate + "&ForView=" + forView, true);
                            break;
                        case (int)Enumerations.OperatorTypes.RawMaterialTransformers:
                            Response.Redirect("~/ActivityDeclaration/PlasticRMTransformersDetail.aspx?Id=" + OwnedPublicId(codeOperator, false) + "&ForUpdate=" + forUpdate + "&ForView=" + forView, true);
                            break;
                    }
                }
                  else if(e.CommandName.Equals("CancelDeclaration", StringComparison.InvariantCultureIgnoreCase))
                {
                    var lnkBtn = (LinkButton)e.CommandSource;
                    var myRow = (GridViewRow)lnkBtn.Parent.Parent;
                    var ID = GridView_Declarations.DataKeys[myRow.RowIndex].Value.ToString();
                    if (!int.TryParse(ID, out var codeOperator)) throw new Exception("Couldn't parse DataKeys");
                    TextBox_Comment.Text = string.Empty;
                    HiddenField_CodeOperator.Value = codeOperator.ToString();
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowConfirmModal();", true);
                }
                else if (e.CommandName.Equals("downloaddeclaration", StringComparison.InvariantCultureIgnoreCase))
                {
                    var codeTypeOperator = Convert.ToInt32(e.CommandArgument);

                    var lnkBtn = (LinkButton)e.CommandSource;
                    var myRow = (GridViewRow)lnkBtn.Parent.Parent;
                    var ID = GridView_Declarations.DataKeys[myRow.RowIndex].Value.ToString();
                    if (!int.TryParse(ID, out var codeOperator)) throw new Exception("Couldn't parse DataKeys");
                    using (var u = new UtilitiesClass())
                    {
                        var @operator = u.GetOperatorById(codeOperator);
                    if (ConnectedUser == null || @operator == null || @operator.CodeDeclarant != ConnectedUser.Id) throw new System.Web.HttpException(404, "Ressource introuvable.");
                        var receiptPath="";

                        switch (codeTypeOperator)
                        {
                            case (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                                receiptPath = GenerateDocuments.GenerateReceipt(@operator, Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags);
                                break;
                            case (int)Enumerations.OperatorTypes.PlasticsRecyclers:
                                receiptPath = GenerateDocuments.GenerateReceipt(@operator, Enumerations.OperatorTypes.PlasticsRecyclers);
                                break;
                            case (int)Enumerations.OperatorTypes.RawMaterialDistributors:
                                receiptPath = GenerateDocuments.GenerateReceipt(@operator, Enumerations.OperatorTypes.RawMaterialDistributors);
                                break;
                            case (int)Enumerations.OperatorTypes.RawMaterialTransformers:
                                receiptPath = GenerateDocuments.GenerateReceipt(@operator, Enumerations.OperatorTypes.RawMaterialTransformers);
                                break;
                        }

                        receiptPath = GenerateDocuments.GenerateReceipt(@operator, Enumerations.OperatorTypes.PlasticsRecyclers);

                       // var bytes = System.IO.File.ReadAllBytes(receiptPath);

                        if (receiptPath != null && File.Exists(receiptPath))
                        {
                                this.Page.DownloadDocument(receiptPath);
                            }
                        else
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Ce document n'existe pas", Enumerations.PopupImage.Error);
                        }

                    }
                }
            }
            catch (System.Threading.ThreadAbortException ex)
            {

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_RowCommand", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_PageIndexChanging", ex);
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

        protected void LinkButton_ConfirmCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("CancelDemande");
                if (!Page.IsValid)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowConfirmModal();", true);
                    return;
                }
                int codeOperator;
                if (!int.TryParse(HiddenField_CodeOperator.Value, out codeOperator))
                    throw new Exception("Couldn't parse value of HiddenField_CodeOperator");
                using(var u = new UtilitiesClass())
                {
                    var @operator = u.GetOperatorById(codeOperator);
                    if (ConnectedUser == null || @operator == null || @operator.CodeDeclarant != ConnectedUser.Id) throw new System.Web.HttpException(404, "Ressource introuvable.");
                    @operator.CancellationRequestSent = true;
                    @operator.ReasonForCancellation = TextBox_Comment.Text.Trim();
                    u.UpdateOperator(@operator);
                    Refresh();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ConfirmCancel_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void Refresh()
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

                var declarations = u.GetDeclarationsAwaitingValidation(ConnectedUser.Id, keyWord, startDate, endDate);
                GridView_Declarations.DataSource = declarations;
                GridView_Declarations.DataBind();
            }
        }
       
    }
}