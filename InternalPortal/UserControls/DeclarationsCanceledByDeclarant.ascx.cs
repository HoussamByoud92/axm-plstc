using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using Helpers;
using Utilities;
using System.Web.UI.HtmlControls;
using Utilities.WorkflowServiceReference;

namespace InternalPortal.UserControls
{
    public partial class DeclarationsCanceledByDeclarant : System.Web.UI.UserControl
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

        protected void GridView_Declarations_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header || e.Row.RowType != DataControlRowType.DataRow) return;
            var item = (GetDeclarationsToCancel_Result)e.Row.DataItem;
            if (item == null) throw new Exception("Counldn't find element in DataItem");

            e.Row.Attributes.Add("style", "cursor:pointer;");
            var type = item.CodeOperatorType;
            switch (type)
            {
                case (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../ActivityDeclaration/ImportersExportersOfPlasticBagsDetail.aspx?Id=" + item.CodeOperator + "';");
                    break;
                case (int)Enumerations.OperatorTypes.PlasticsRecyclers:
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../ActivityDeclaration/PlasticRecyclersDetail.aspx?Id=" + item.CodeOperator + "';");
                    break;
                case (int)Enumerations.OperatorTypes.RawMaterialDistributors:
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../ActivityDeclaration/ImportersDistributorsOfPlasticRMDetail.aspx?Id=" + item.CodeOperator + "';");
                    break;
                case (int)Enumerations.OperatorTypes.RawMaterialTransformers:
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../ActivityDeclaration/PlasticRMTransformersDetail.aspx?Id=" + item.CodeOperator + "';");
                    break;
            }
        }

        protected void GridView_Declarations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("ConfirmCancellation", StringComparison.InvariantCultureIgnoreCase))
                {
                    using (var u = new UtilitiesClass())
                    {
                        var codeOperator = int.Parse(e.CommandArgument.ToString());
                        var @operator = u.GetOperatorById(codeOperator);
                        if (@operator == null) throw new Exception("Couldn't find operator in database !!");

                        var ap = new ActionParams
                        {
                            IdProcess = @operator.InstanceId.ToString(),
                            ActionName = "CancelDeclaration",
                            Comment = "",
                            MeteData = new Dictionary<string, object> { }
                        };

                        var engineResult = u.DoActionByActionName(ConnectedUser.Login, ap);
                        if (engineResult == null) throw new Exception("No result was sent by the engine");
                        try
                        {
                            new EmailingClass().SendNotification_ConfirmCancelDeclaration_Declarant(@operator.LegalInformation.CompanyName, @operator.LegalInformation.UnifiedIdentificationNumberOfCompany, @operator.Declarant.Email);
                        }
                        catch (Exception exMail)
                        {
                            Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                        }
                        
                        try
                        {
                            if(@operator.Visits.Count>0  && @operator.Visits.SelectMany(a => a.Delegation.Users) != null)   //@operator.Visits != null   youssef 22052024
                            {
                                var delegationEmails = @operator.Visits.SelectMany(a => a.Delegation.Users).Select(x => x.Email).Aggregate((i, j) => i + ';' + j);
                                new EmailingClass().SendNotification_ConfirmCancelDeclaration_Delegation(@operator.Declarant.FullName, @operator.OperatorType.Name, @operator.LegalInformation.CompanyName, @operator.LegalInformation.UnifiedIdentificationNumberOfCompany,
                                    delegationEmails);
                            }
                            
                        }
                        catch (Exception exMail)
                        {
                            Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                        }
                    }

                    Refresh();

                    ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessage, 
                        Enumerations.PopupImage.Success);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_RowCommand", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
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
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Rules_PageIndexChanging", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void ImageButton_Visits_Click(object sender, ImageClickEventArgs e)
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
                    if (!int.TryParse(GridView_Declarations.DataKeys[row.RowIndex]?.Values?[0].ToString(),
                        out var idDeclaration))
                        throw new ArgumentException("DataKeys", "Couldn't parse the element !");

                    RefreshGridViewVisits(row, idDeclaration);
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
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "ImageButton_Visits_Click", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh()
        {
            using (var u = new UtilitiesClass())
            {                              
                var declarations = u.GetDeclarationsToCancel();

                GridView_Declarations.DataSource = declarations;
                GridView_Declarations.DataBind();
            }
        }

        public void RefreshGridViewVisits(GridViewRow row, int idDeclaration)
        {
            var GridView_Visits = row.FindControl("GridView_Visits") as GridView;

            using (var u = new UtilitiesClass())
            {
                GridView_Visits.DataSource = u.GetDeclarationVisits(idDeclaration); ;
                GridView_Visits.DataBind();
            }
        }
       
    }
}