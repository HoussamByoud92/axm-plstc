using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using Utilities;
using System.IO;

namespace InternalPortal.UserControls
{
    public partial class Visits : System.Web.UI.UserControl
    {

        public User ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        public List<Visit> OperatorVisits
        {
            get
            {
                if (ViewState["OperatorVisits"] == null)
                {
                    return new List<Visit>();
                }
                return ViewState["OperatorVisits"] as List<Visit>;
            }
            set => ViewState["OperatorVisits"] = value;
        }

        public int? CurrentLegalInformationId
        {
            get
            {
                if (ViewState["CurrentLegalInformationId"] == null)
                {
                    return null;
                }
                return int.Parse(ViewState["CurrentLegalInformationId"].ToString());
            }
            set => ViewState["CurrentLegalInformationId"] = value;
        }

        public int? CurrentDeclarationId
        {
            get
            {
                if (Request.QueryString["Id"] == null || string.IsNullOrWhiteSpace(Request.QueryString["Id"])) return null;
                return int.Parse(Request.QueryString["Id"]);
            }
        }

        public int? CurrentVisitId
        {
            get
            {
                if (Request.QueryString["CurrentVisitId"] == null || string.IsNullOrWhiteSpace(Request.QueryString["CurrentVisitId"])) return null;
                return int.Parse(Request.QueryString["CurrentVisitId"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Populate();
                Refresh();
                CheckReportDateVisibility();
            }
            RegisterPostbackControls();
        }

        private void CheckReportDateVisibility()
        {
            if (ConnectedUser.Roles.All(x => x.ID != HelperClass.CadreDsasd))
            {
                div_ExpectedReportDate.Visible = false;
                RFV__ExpectedReportDate.Enabled = false;
                modal_initiateVisit.Style.Clear();
                modal_initiateVisit.Style.Add("height", "150px");
            }
            else
            {
                div_ExpectedReportDate.Visible = true;
                RFV__ExpectedReportDate.Enabled = true;
                modal_initiateVisit.Style.Clear();
                modal_initiateVisit.Style.Add("height", "200px");
            }
               
        }

        protected void GridView_Visits_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DownloadReport", StringComparison.InvariantCultureIgnoreCase))
                {
                    var lnkBtn = (LinkButton)e.CommandSource;
                    var pathOnServer = e.CommandArgument.ToString();
                    if (File.Exists(pathOnServer))
                    {
                        this.Page.DownloadDocument(pathOnServer);
                    }
                    else
                    {
                        ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Ce document n'existe pas", Enumerations.PopupImage.Error);
                    }
                 
                }
            }
            catch (System.Threading.ThreadAbortException ex)
            {

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Visits_RowCommand", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh()
        {
            using (var u = new UtilitiesClass())
            {
                if (OperatorVisits != null && OperatorVisits.Count > 0)
                    u.CompleteVisitsWithStatus(OperatorVisits);
            }
            GridView_Visits.DataSource = OperatorVisits;
            GridView_Visits.DataBind();
        }

        protected void LinkButton_InitiateVisit_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowInitiateVisitModal();", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ConfirmDelete_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_ValidateInitiation_Click(object sender, EventArgs e)
        {
            try
            {
         
                using (var u = new UtilitiesClass())
                {
                    var visit = new Visit
                    {
                        CodeUser = ConnectedUser.ID,
                        CreatedDate = DateTime.Now,
                        CodeDelegation = int.Parse(DropDownList_Delegation.SelectedValue),
                        CodeOperator = CurrentDeclarationId.Value,
                        IsClosed = false,
                        IsPrincipal = ConnectedUser.Roles.Any(x => x.ID == HelperClass.CadreDsasd),
                        CodeVisitParent = ConnectedUser.Roles.Any(x => x.ID == HelperClass.Controleur) ? CurrentVisitId : null

                    };

                    DateTime reportDate;
                    if (!string.IsNullOrWhiteSpace(TextBox_ExpectedReportDate.Text))
                    {
                        if (!DateTime.TryParse(TextBox_ExpectedReportDate.Text, out reportDate)) throw new ArgumentException("TextBox_ExpectedReportDate", "Couldn't parse the element !");
                        visit.ExpectedReportDate = reportDate;
                    }
                    
                    

                    Guid instanceId;
                    using (var xu = new ExternalAccessClass())
                        instanceId = xu.StartWorkflowVisit(ConnectedUser.Login, "", "", DropDownList_Delegation.SelectedValue);
                    if (instanceId == null) throw new Exception("Workflow can't be started !!");
                    visit.InstanceId = instanceId;

                    u.AddVisit(visit);
                    visit.User = ConnectedUser;
                    var delegation = new Delegation { Id = visit.CodeDelegation, ArabicName = DropDownList_Delegation.SelectedItem.Text };
                    visit.Delegation = delegation;
                    OperatorVisits.Add(visit);
                    Refresh();
                    var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                    try
                    {
                        new EmailingClass().SendNotification_VisitInitiated(@operator.Declarant.FullName, @operator.Declarant.Email);
                    }
                    catch(Exception exMail)
                    {
                        Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                    }
                    ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessage, Enumerations.PopupImage.Success);
                }

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ConfirmDelete_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
         
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var delegations = u.GetDelegations();

                DropDownList_Delegation.DataSource = delegations;
                DropDownList_Delegation.DataTextField = "ArabicName";
                DropDownList_Delegation.DataValueField = "Id";
                DropDownList_Delegation.DataBind();

                if (ConnectedUser.Roles.Any(x => x.ID == HelperClass.CadreDsasd))
                {
                    var delegation = u.GetDelegationByAdresse(CurrentLegalInformationId.Value);
                    if (delegation != null)
                    {
                        DropDownList_Delegation.SelectedValue = delegation.Id.ToString();
                        DropDownList_Delegation.Enabled = false;
                    }
                }
            }
        }

        private void RegisterPostbackControls()
        {
            for (var i = 0; i < GridView_Visits.Rows.Count; i++)
            {
                if (GridView_Visits.Rows[i].FindControl("LinkButton_DownloadReport") is LinkButton linkButtonDownload) ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(linkButtonDownload);
            }
        }
    }
}