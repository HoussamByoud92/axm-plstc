using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using System.Resources;
using System.Globalization;
using System.Threading;
using System.Reflection;
using System.Windows.Forms;

namespace DeclarantPortal
{
    public partial class MasterPage2 : System.Web.UI.MasterPage
    {
        ResourceManager rmm;
        CultureInfo cim;
        public string Language
        {
            get
            {
                if (Session["Lang"] == null)
                    Session["Lang"] = "ar-MA"; //language.SelectedValue;//Request.UserLanguages[0]; // Here for the first time we will load user default language
                return Session["Lang"] as string;
            }
            set
            {
                Session["Lang"] = value;
            }
        }
        public Declarant ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        public event EventHandler OnLanguageChange_Master;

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
            if (ConnectedUser == null)
            {
                Response.Redirect("~/Login.aspx", true);
            }
            else if (ConnectedUser.ShouldUpdatePassword && !Request.Url.AbsoluteUri.Contains("MyProfile.aspx"))
                Response.Redirect("~/MyProfile.aspx?ForResetPassword=true", true);

            DropDownList_Language.SelectedValue = Language;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            //Page.Title = System.Globalization.CultureInfo.CurrentCulture.DisplayName;
            if (!IsPostBack)
            {
                if (this.ConnectedUser != null)
                {
                    span_UserName.InnerText = this.ConnectedUser.FullName;

                    //if (ConnectedUser.Operators.Any(p => p.CodeOperatorType == (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags))
                    //{
                    //}
                }
                LoadStringMaster(Language);                
            }            
        }       
        protected void language_SelectedIndexChanged(object sender, EventArgs e)
        {
            //OnLanguageChange_Master(sender, e);
            Session["Lang"] = DropDownList_Language.SelectedValue;
            Response.Redirect(Request.Url.ToString(), true);
        }
        public void LoadStringMaster(string lang)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo(lang);
            rmm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
            cim = Thread.CurrentThread.CurrentCulture;
            AccueilLinkA.InnerText = rmm.GetString("AccueilLinkA", cim);
            Master_sa1.InnerText = rmm.GetString("Master_sa1", cim);
            Master_sa2.InnerText = rmm.GetString("Master_sa2", cim);
            Master_a3.InnerText = rmm.GetString("Master_a3", cim);
            Master_a4.InnerText = rmm.GetString("Master_a4", cim);
            Master_a5.InnerText = rmm.GetString("Master_a5", cim);
            Master_a6.InnerText = rmm.GetString("Master_a6", cim);
            Master_a7.InnerText = rmm.GetString("Master_a7", cim);
            Master_a8.InnerText = rmm.GetString("Master_a8", cim);
            Master_a9.InnerText = rmm.GetString("Master_a9", cim);
            Master_a10.InnerText = rmm.GetString("Master_a10", cim);
            Master_a11.InnerText = rmm.GetString("Master_a11", cim);
            Master_a12.InnerText = rmm.GetString("Master_a12", cim);
            Master_a13.InnerText = rmm.GetString("Master_a13", cim);
            Master_a14.InnerText = rmm.GetString("Master_a14", cim);
            Master_a15.InnerText = rmm.GetString("Master_a15", cim);
            Master_a16.InnerText = rmm.GetString("Master_a16", cim);
            Master_a17.InnerText = rmm.GetString("Master_a17", cim);
            Master_a18.InnerText = rmm.GetString("Master_a18", cim);
            Master_a19.InnerText = rmm.GetString("Master_a19", cim);
            Master_a20.InnerText = rmm.GetString("Master_a20", cim);
            Master_a21.InnerText = rmm.GetString("Master_a21", cim);
            Master_a22.InnerText = rmm.GetString("Master_a22", cim);
            Master_a23.InnerText = rmm.GetString("Master_a23", cim);
            Master_a24.InnerText = rmm.GetString("Master_a24", cim);
            Master_a25.InnerText = rmm.GetString("Master_a25", cim);
            Master_a26.InnerText = rmm.GetString("Master_a26", cim);
            Master_a27.InnerText = rmm.GetString("Master_a27", cim);
            Master_a28.InnerText = rmm.GetString("Master_a28", cim);
            Master_a29.InnerText = rmm.GetString("Master_a29", cim);
            Master_a30.InnerText = rmm.GetString("Master_a30", cim);
            Master_a31.InnerText = rmm.GetString("Master_a31", cim);
            Master_a32.InnerText = rmm.GetString("Master_a32", cim);
            Master_a33.InnerText = rmm.GetString("Master_a33", cim);
            Master_a34.InnerText = rmm.GetString("Master_a34", cim);
            Master_a35.InnerText = rmm.GetString("Master_a35", cim);
            Master_a36.InnerText = rmm.GetString("Master_a36", cim);
            Master_a37.InnerText = rmm.GetString("Master_a37", cim);
            Master_a38.InnerText = rmm.GetString("Master_a38", cim);
            Master_a39.InnerText = rmm.GetString("Master_a39", cim);
            Master_a40.InnerText = rmm.GetString("Master_a40", cim);
            Master_a41.InnerText = rmm.GetString("Master_a41", cim);
            Master_a42.InnerText = rmm.GetString("Master_a42", cim);
            Master_a43.InnerText = rmm.GetString("Master_a43", cim);
            Master_a44.InnerText = rmm.GetString("Master_a44", cim);
            Master_a45.InnerText = rmm.GetString("Master_a45", cim);
            Master_a46.InnerText = rmm.GetString("Master_a46", cim);
            Master_a47.InnerText = rmm.GetString("Master_a47", cim);
            Master_a48.InnerText = rmm.GetString("Master_a48", cim);
            Master_a49.InnerText = rmm.GetString("Master_a49", cim);
            Master_a50.InnerText = rmm.GetString("Master_a50", cim);
            Master_a51.InnerText = rmm.GetString("Master_a51", cim);
            Master_a52.InnerText = rmm.GetString("Master_a52", cim);
            Master_a53.InnerText = rmm.GetString("Master_a53", cim);
            Master_a54.InnerText = rmm.GetString("Master_a54", cim);
            Master_a55.InnerText = rmm.GetString("Master_a55", cim);
            Master_a56.InnerText = rmm.GetString("Master_a56", cim);
            Master_a57.InnerText = rmm.GetString("Master_a57", cim);
            Master_a58.InnerText = rmm.GetString("Master_a58", cim);
            Master_a59.InnerText = rmm.GetString("Master_a59", cim);
        //    Master_a60.InnerText = rmm.GetString("Master_a60", cim);
            Master_a61.InnerText = rmm.GetString("Master_a61", cim);
         //   Master_a62.InnerText = rmm.GetString("Master_a62", cim);
            Master_a63.InnerText = rmm.GetString("Master_a63", cim);
            Master_a64.InnerText = rmm.GetString("Master_a64", cim); 

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "LaunchServerSide", "AdaptStyle('" + lang + "');;", true);

            var lang1 = lang.Split('-');

            if (lang1[0] == "ar")
            {
              
                //DivMenu.Style.Add("direction", "rtl");
                //DivMenu.Style.Add("float", "right");             


            }
            else
            {
                DivMenu.Style.Add("direction", "ltr");
                DivMenu.Style.Add("float", "left");


            }
            
        }
    }
}