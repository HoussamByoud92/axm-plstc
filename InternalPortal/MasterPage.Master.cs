using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;

namespace InternalPortal
{
    public partial class MasterPage : System.Web.UI.MasterPage
    {
        //public User ConnectedUser
        //{
        //    get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
        //    set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        //}

        #region popups

        public void ShowInformationPopup(string title, string message, Enumerations.PopupImage popupImage)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "LaunchServerSide", "ShowInformationPopup(\"" + title + "\",\"" + message + "\",\"" + popupImage + "\");", true);
        }

        public void ShowInformationPopup(string title, string message, Enumerations.PopupImage popupImage, string buttonText, string link)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "LaunchServerSide", "ShowInformationPopup(\"" + title + "\",\"" + message + "\",\"" + popupImage + "\",\"" + buttonText + "\",\"" + link + "\");", true);
        }

        public void ShowRedirectionPopup(string title, string message, Enumerations.PopupImage popupImage, string buttonText, string link)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "LaunchServerSide", "ShowRedirectionPopup(\"" + title + "\",\"" + message + "\",\"" + popupImage + "\",\"" + buttonText + "\",\"" + link + "\");", true);
        }

        public void ShowSideNotification(string title, string message, string link = null)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "LaunchServerSide", "ShowSideNotification(\"" + title + "\",\"" + message + "\",\"" + link + "\");", true);
        }

        #endregion

        protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
               
                try
                {
                //    Tracing.Trace(Enumerations.TraceType.Information, Session["test"].ToString(), "Page_Init MasterPage.aspx avant");
                //Tracing.Trace(Enumerations.TraceType.Information, Session[Enumerations.SessionKeywords.ConnectedUser.ToString()].ToString(), "Page_Init MasterPage.aspx avant");
                }
                catch (Exception ex)
                {
                    Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "test session", ex);
                }

                var ConnectedUser = (User)Session[Enumerations.SessionKeywords.ConnectedUser.ToString()];
                if (ConnectedUser == null)
                {
                    Tracing.Trace(Enumerations.TraceType.Information, "11-Authentication factory", "Page_Init MasterPage.aspx ConnectedUser == null");
                    Response.Redirect("~/Login.aspx", false);
                }
                //else if (ConnectedUser.IsActive && !Request.Url.AbsoluteUri.Contains("MyProfile.aspx"))
                //    Response.Redirect("~/MyProfile.aspx?ForResetPassword=true", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "12-Page_Init", ex);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Tracing.Trace(Enumerations.TraceType.Information, "Authentication factory", "Page_Load MasterPage.aspx avant");
                if (!IsPostBack)
                {
                    var ConnectedUser = (User)Session[Enumerations.SessionKeywords.ConnectedUser.ToString()];
                    if (ConnectedUser != null)
                    {
                        span_UserName.InnerText = ConnectedUser.Name;

                        if (ConnectedUser.Roles.Any(x => x.ID == HelperClass.Delegate))
                        {
                            li_delegate.Visible = true;
                        }
                        else li_delegate.Visible = false;

                        if (ConnectedUser.Roles.Any(x => x.Name.ToLower().Contains(HelperClass.Administrateur.ToLower())))
                        {
                            ParamsUsers.Visible = true;
                        }
                        else ParamsUsers.Visible = false;

                    }
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "13-Page_Load", ex);
            }
        }
    }
}