using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Helpers;
using DataAccess;
using Utilities;
using Utilities.WorkflowServiceReference;
using System.Web.Services.Description;
using System.Text.RegularExpressions;
using System.IO;

namespace InternalPortal.UserControls
{
    public partial class VisitsToTreat : System.Web.UI.UserControl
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
            if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
            {
                var item = (GetTasksForDelegationController_Result)e.Row.DataItem;
                if (item == null) throw new Exception("Counldn't find element in DataItem");

                e.Row.Attributes.Add("style", "cursor:pointer;");
                var type = item.CodeOperatorType;
                switch (type)
                {
                    case (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/Delegations/ImportersExportersOfPlasticBagsDetail.aspx?Id=" + item.CodeOperator+ "&CurrentVisitId="+item.CodeVisit + "';");
                        break;
                    case (int)Enumerations.OperatorTypes.PlasticsRecyclers:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/Delegations/PlasticRecyclersDetail.aspx?Id=" + item.CodeOperator + "&CurrentVisitId=" + item.CodeVisit + "';");
                        break;
                    case (int)Enumerations.OperatorTypes.RawMaterialDistributors:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/Delegations/ImportersDistributorsOfPlasticRMDetail.aspx?Id=" + item.CodeOperator + "&CurrentVisitId=" + item.CodeVisit + "';");
                        break;
                    case (int)Enumerations.OperatorTypes.RawMaterialTransformers:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/Delegations/PlasticRMTransformersDetail.aspx?Id=" + item.CodeOperator + "&CurrentVisitId=" + item.CodeVisit + "';");
                        break;
                }
            }
        }

        protected void GridView_Declarations_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView_Visits.PageIndex = e.NewPageIndex;
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_PageIndexChanging", ex);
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

                var visits = u.GetTasksForDelegationController(ConnectedUser.ID, keyWord, startDate, endDate);
                GridView_Visits.DataSource = visits;
                GridView_Visits.DataBind();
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
       

        protected void GridView_Visits_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try

            {
                var lnkBtn = (LinkButton)e.CommandSource;
                var myRow = (GridViewRow)lnkBtn.Parent.Parent;
                var CodeOperator = int.Parse(GridView_Visits.DataKeys[myRow.RowIndex].Values[0].ToString());
                var CodeOperatorType = int.Parse(GridView_Visits.DataKeys[myRow.RowIndex].Values[1].ToString());
                var CodeVisit = int.Parse(GridView_Visits.DataKeys[myRow.RowIndex].Values[2].ToString());

                if (e.CommandName.Equals("Details", StringComparison.InvariantCultureIgnoreCase))
                {              

                    switch (CodeOperatorType)
                    {
                        case (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                            Response.Redirect("./ActivityDeclaration/Delegations/ImportersExportersOfPlasticBagsDetail.aspx?Id=" + CodeOperator + "&CurrentVisitId=" + CodeVisit,false);
                            break;
                        case (int)Enumerations.OperatorTypes.PlasticsRecyclers:
                            Response.Redirect("./ActivityDeclaration/Delegations/PlasticRecyclersDetail.aspx?Id=" + CodeOperator + "&CurrentVisitId=" + CodeVisit , false);
                            break;
                        case (int)Enumerations.OperatorTypes.RawMaterialDistributors:
                            Response.Redirect("./ActivityDeclaration/Delegations/ImportersDistributorsOfPlasticRMDetail.aspx?Id=" + CodeOperator + "&CurrentVisitId=" + CodeVisit , false);
                            break;
                        case (int)Enumerations.OperatorTypes.RawMaterialTransformers:
                            Response.Redirect("./ActivityDeclaration/Delegations/PlasticRMTransformersDetail.aspx?Id=" + CodeOperator + "&CurrentVisitId=" + CodeVisit + "", false);
                            break;
                    }
                }
                else if (e.CommandName.Equals("Imprimer", StringComparison.InvariantCultureIgnoreCase))
                {                   
                    using (var u = new UtilitiesClass())
                    {                      
                        var Operator = u.GetOperatorById(CodeOperator);
                     
                        if (Operator != null)
                        {
                            var receiptPath = GenerateDocuments.GenerateDonneesSociete(Operator);       
                            if (receiptPath != null && File.Exists(receiptPath))
                            {
                                    this.Page.DownloadDocument(receiptPath);
                                }
                            else
                            {
                                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Ce document n'existe pas", Enumerations.PopupImage.Error);
                            }
                            //{  methode youssef
                            //  var bytes = System.IO.File.ReadAllBytes(receiptPath);
                            //    HelperClass.DownloadFile("test.pdf",bytes); 
                            //}
                        }
                    }                   
                }
            }
            catch (System.Threading.ThreadAbortException ex)
            {

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Documents_RowCommand", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
       

    }
}