using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;
using Utilities.WorkflowServiceReference;

namespace InternalPortal.UserControls
{
    public partial class LocalPurchaseAuthorizationMeeting : System.Web.UI.UserControl
    {
        public User ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        public List<Meeting> AuthorizationMeetings
        {
            get
            {
                if (ViewState["AuthorizationMeetings"] == null)
                {
                    return new List<Meeting>();
                }
                return ViewState["AuthorizationMeetings"] as List<Meeting>;
            }
            set => ViewState["AuthorizationMeetings"] = value;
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

        public int? CurrentAuthorizationId
        {
            get
            {
                if (Request.QueryString["Id"] == null || string.IsNullOrWhiteSpace(Request.QueryString["Id"])) return null;
                return int.Parse(Request.QueryString["Id"]);
            }
        }

        public int? CurrentMeetingId
        {
            get
            {
                if (Request.QueryString["CurrentMeetingId"] == null || string.IsNullOrWhiteSpace(Request.QueryString["CurrentMeetingId"])) return null;
                return int.Parse(Request.QueryString["CurrentMeetingId"]);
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
                modal_initiateMeeting.Style.Clear();
                modal_initiateMeeting.Style.Add("height", "150px");
            }
            else
            {
                modal_initiateMeeting.Style.Clear();
                modal_initiateMeeting.Style.Add("height", "200px");
            }

        }

        protected void GridView_Meetings_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                var lnkBtn = (LinkButton)e.CommandSource;
                HiddenField1.Value = e.CommandArgument.ToString();

                if (e.CommandName.Equals("CloseMeeting", StringComparison.InvariantCultureIgnoreCase))
                {

                    try
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowCloseMeetingModal();", true);
                    }
                    catch (Exception ex)
                    {
                        Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_CloseMeeting_Click", ex);
                        ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
                    }


                }
                if (e.CommandName.Equals("CancelMeeting", StringComparison.InvariantCultureIgnoreCase))
                {

                    try
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowCancelMeetingModal();", true);
                    }
                    catch (Exception ex)
                    {
                        Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_CancelMeeting_Click", ex);
                        ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Meetings_RowCommand", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh()
        {
            using (var u = new UtilitiesClass())
            {
                if (AuthorizationMeetings != null && AuthorizationMeetings.Count > 0)
                    u.CompleteMeetingsWithStatus(AuthorizationMeetings);
            }
            GridView_Meetings.Enabled = false;
            GridView_Meetings.DataSource = AuthorizationMeetings;
            GridView_Meetings.DataBind();
            GridView_Meetings.Enabled = true;
        }

        protected void LinkButton_InitiateMeeting_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowInitiateMeetingModal();", true);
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
                var meetings = u.GetMeetingByAuthorizationId(CurrentAuthorizationId.Value);
                AuthorizationMeetings = meetings;
                GridView_Meetings.DataSource = AuthorizationMeetings;
                GridView_Meetings.DataBind();

            }
        }

        private void RegisterPostbackControls()
        {
            for (var i = 0; i < GridView_Meetings.Rows.Count; i++)
            {
                if (GridView_Meetings.Rows[i].FindControl("LinkButton_DownloadReport") is LinkButton linkButtonDownload) ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(linkButtonDownload);
            }
        }


        protected void LinkButton_ValidateInitiation_Click(object sender, EventArgs e)
        {

            try
            {
                using (var u = new UtilitiesClass())
                {
                    var meeting = new Meeting
                    {
                        CodeUser = ConnectedUser.ID,
                        CreatedDate = DateTime.Now,
                        CodeAuthorization = CurrentAuthorizationId.Value,
                        State = Enumerations.MeetingState.waitingReport.ToString()
                    };

                    Guid instanceId;
                    using (var xu = new ExternalAccessClass())
                        instanceId = xu.StartWorkflowMeeting(ConnectedUser.Login, "", "");
                    if (instanceId == null) throw new Exception("Workflow can't be started !!");
                    meeting.InstanceId = instanceId;

                    AuthorizationMeetings.Add(meeting);
                    u.AddMeeting(meeting);
                    meeting.User = ConnectedUser;
                    Refresh();
                    //ADDED
                    var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;

                    var pathOnServer = documentsRepositoryPath;
                    var document = new Document
                    {
                        CodeDocumentType = 2014, //Rapport
                        Name = "Convocation",
                        PathOnServer = HelperClass.UploadDocument(FileUpload_Document.PostedFile, pathOnServer),
                        CreatedDate = DateTime.Now
                    };
                    //


                    var authorisation = u.GetLocalPurchaseAuthorisationById(CurrentAuthorizationId.Value);
                    try
                    {
                        var bytes = File.ReadAllBytes(document.PathOnServer);
                        new EmailingClass().SendNotification_MeetingInitiated(authorisation.Operator.Declarant.FullName, authorisation.Operator.Declarant.Email, bytes);
                    }
                    catch (Exception exMail)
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

        protected void LinkButton_CloseMeeting_Click(object sender, EventArgs e)
        {

            var meetingId = Convert.ToInt32(HiddenField1.Value);

            using (var tr = new TransactionScope())
            {
                using (var u = new UtilitiesClass())
                {

                    var meeting = u.GetMeetingById(meetingId);
                    var ap = new ActionParams
                    {
                        IdProcess = meeting.InstanceId.ToString(),
                        ActionName = "Validate",
                        Comment = TextBox_CloseComment.Text,
                        MeteData = new Dictionary<string, object> { }
                    };

                    var engineResult = u.DoActionByActionName(ConnectedUser.Login, ap);
                    if (engineResult == null) throw new Exception("No result was sent by the engine");

                    meeting.State = Enumerations.MeetingState.closed.ToString();
                    u.UpdateMeeting(meeting);
                    Populate();
                    Refresh();
                }
                tr.Complete();

            }
        }

        protected void LinkButton_CancelMeeting_Click(object sender, EventArgs e)
        {

            var meetingId = Convert.ToInt32(HiddenField1.Value);
            using (var tr = new TransactionScope())
            {
                using (var u = new UtilitiesClass())
                {
                    var meeting = u.GetMeetingById(meetingId);
                    var ap = new ActionParams
                    {
                        IdProcess = meeting.InstanceId.ToString(),
                        ActionName = "Cancel",
                        Comment = TextBox_CancelComment.Text,
                        MeteData = new Dictionary<string, object> { }
                    };

                    var engineResult = u.DoActionByActionName(ConnectedUser.Login, ap);
                    if (engineResult == null) throw new Exception("No result was sent by the engine");

                    meeting.State = Enumerations.MeetingState.canceled.ToString();
                    u.UpdateMeeting(meeting);
                    Populate();
                    Refresh();
                }
                tr.Complete();
            }

        }
    }
}