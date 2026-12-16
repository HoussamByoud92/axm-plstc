using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.ActivityDeclaration.Parameters
{
    public partial class ControllersAppointment : System.Web.UI.Page
    {
        public List<User> UsersViewState
        {
            get
            {
                if (Session["UsersViewState"] == null) Session["UsersViewState"] = new List<User>();
                return Session["UsersViewState"] as List<User>;
            }
            set => Session["UsersViewState"] = value;
        }

        public List<User> DelegateUsersViewState
        {
            get
            {
                if (Session["DelegateUsersViewState"] == null) Session["DelegateUsersViewState"] = new List<User>();
                return Session["DelegateUsersViewState"] as List<User>;
            }
            set => Session["DelegateUsersViewState"] = value;
        }

        public List<User> NewControllersUsersViewState
        {
            get
            {
                if (Session["NewControllersUsersViewState"] == null) Session["NewControllersUsersViewState"] = new List<User>();
                return Session["NewControllersUsersViewState"] as List<User>;
            }
            set => Session["NewControllersUsersViewState"] = value;
        }


        public List<User> UsersViewStateTemporary
        {
            get
            {
                if (ViewState["UsersViewStateTemporary"] == null) ViewState["UsersViewStateTemporary"] = new List<User>();
                return ViewState["UsersViewStateTemporary"] as List<User>;
            }
            set => ViewState["UsersViewStateTemporary"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    populate();
                    Refresh();
                }

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh()
        {
            using (var u = new UtilitiesClass())
            {
                UsersViewState = (DropDownList_Delegations.SelectedValue == "-1") ? u.GetAllUsers() : u.GetUsersByDelagation(int.Parse(DropDownList_Delegations.SelectedValue));
                GridView_Users.DataSource = UsersViewState;
                GridView_Users.DataBind();
                UsersViewStateTemporary = UsersViewState;

                var users = u.GetUsersByRole(4);
                DelegateUsersViewState = users;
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
                DropDownList_Delegations.SelectedValue = "-1";
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Refresh_Click", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Save_Click(object sender, EventArgs e)
        {
            try
            {
                NewControllersUsersViewState.Clear();
                int i = 0;
                foreach (GridViewRow row in GridView_Users.Rows)
                {
                    var checkbox_delegate = (CheckBox)row.FindControl("checkbox_delegate");
                    if (checkbox_delegate.Checked)
                    {
                        if (UsersViewState[i] != null) NewControllersUsersViewState.Add(new User() { ID = Convert.ToInt32(UsersViewState[i].ID) });//NewControllersUsersViewState.Add(new User() { ID = Convert.ToInt32(row.Cells[0].Text) });
                    }
                    i++;
                }

                var number = NewControllersUsersViewState.Count;
                using (var u = new UtilitiesClass())
                {
                    u.DeleteControllerRoles();
                    foreach (var user in NewControllersUsersViewState)
                    {
                        u.AddControllerRole(user.ID);
                    }
                }
                Refresh();
                //        Page.Response.Redirect(Page.Request.Url.ToString(), true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "checkbox_delegate_CheckedChanged", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }

        }

        protected void DropDownList_Delegations_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Delegations_SelectedIndexChanged", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void populate()
        {
            using (var u = new UtilitiesClass())
            {
                var delegations = u.GetDelegations();
                DropDownList_Delegations.DataSource = delegations;
                DropDownList_Delegations.DataValueField = "Id";
                DropDownList_Delegations.DataTextField = "Name";
                DropDownList_Delegations.DataBind();
            }
        }
    }
}