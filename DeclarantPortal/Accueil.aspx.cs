using Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace DeclarantPortal
{
    public partial class Accueil : System.Web.UI.Page
    {
        ResourceManager rm;
        CultureInfo ci;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            try
            {
                Master.OnLanguageChange_Master += new EventHandler(OnLanguageChange_Child);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_PreInit", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        public string ReceiptPathToDownload
        {
            get
            {
                if (Session[Enumerations.SessionKeywords.ReceiptPathToDownload.ToString()] != null)
                    return Session[Enumerations.SessionKeywords.ReceiptPathToDownload.ToString()].ToString();
                return null;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    LoadString(Master.Language);
                }
                else
                {
                    Page.Form.Attributes.Add("enctype", "multipart/form-data");
                    DownloadReceipt();
                }

                if (!string.IsNullOrWhiteSpace(ReceiptPathToDownload))
                {
                    DownloadHided.Value = "true";
                }
            }
            catch (System.Threading.ThreadAbortException ex)
            {
             
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        private void DownloadReceipt()
        {

            if (!string.IsNullOrWhiteSpace(ReceiptPathToDownload))
            {
                var path = ReceiptPathToDownload;
                Session[Enumerations.SessionKeywords.ReceiptPathToDownload.ToString()] = null;

                this.Page.DownloadDocument(path);

                if (File.Exists(path))
                {
                    this.Page.DownloadDocument(path);
                }
                else
                {
                    ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Ce document n'existe pas", Enumerations.PopupImage.Error);
                }
            }
        }
        private void OnLanguageChange_Child(object sender, EventArgs e)
        {
            try
            {
                var DropDownList_Language = Master.FindControl("DropDownList_Language") as DropDownList;
                var lang = DropDownList_Language.SelectedValue;
                Master.Language = lang;
                Master.LoadStringMaster(lang);
                LoadString(lang);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_PreInit", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        private void LoadString(string lang)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo(lang);
            rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
            ci = Thread.CurrentThread.CurrentCulture;

            h_PageTitle.InnerText = rm.GetString("PageTitle", ci);
            hrefAccueil.InnerText = rm.GetString("hrefAccueil", ci);
            span_Notifications.InnerText = rm.GetString("span_Notifications", ci);
            span2.InnerText = rm.GetString("span2", ci);
            span3.InnerText = rm.GetString("span3", ci);
            span1.InnerText = rm.GetString("span1", ci);

            var lang1 = lang.Split('-');
            if (lang1[0] == "ar")
            {
                ulBreadcrumb.Style.Add("direction", "rtl");
                ulBreadcrumb.Style.Add("float", "right");
                divCaption.Style.Add("direction", "rtl");
                divCaption.Style.Add("float", "right");
                i_icon.Style.Add("float", "right");
                i_icon.Style.Add("margin-left", "5px");
                i_icon.Style.Add("margin-right", "0px");
                caption2.Style.Add("direction", "rtl");
                caption2.Style.Add("float", "right");
                i2.Style.Add("float", "right");
                i2.Style.Add("margin-left", "5px");
                i2.Style.Add("margin-right", "0px");
                caption3.Style.Add("direction", "rtl");
                caption3.Style.Add("float", "right");
                i3.Style.Add("float", "right");
                i3.Style.Add("margin-left", "5px");
                i3.Style.Add("margin-right", "0px");

                i1.Style.Add("float", "right");
                i1.Style.Add("margin-left", "5px");
                i1.Style.Add("margin-right", "0px");

                caption4.Style.Add("direction", "rtl");
                caption4.Style.Add("float", "right");
            }
            else
            {
                ulBreadcrumb.Style.Add("direction", "");
                ulBreadcrumb.Style.Add("float", "");
                divCaption.Style.Add("direction", "");
                divCaption.Style.Add("float", "");
                i_icon.Style.Add("float", "");
                i_icon.Style.Add("margin-left", "");
                i_icon.Style.Add("margin-right", "");
                caption2.Style.Add("direction", "");
                caption2.Style.Add("float", "");
                i2.Style.Add("float", "");
                i2.Style.Add("margin-left", "");
                i2.Style.Add("margin-right", "");
                caption3.Style.Add("direction", "");
                caption3.Style.Add("float", "");
                i3.Style.Add("float", "");
                i3.Style.Add("margin-left", "");
                i3.Style.Add("margin-right", "");

                i1.Style.Add("float", "");
                i1.Style.Add("margin-left", "");
                i1.Style.Add("margin-right", "");

                caption4.Style.Add("direction", "");
                caption4.Style.Add("float", "");
            }
            DeclarationSentForCorrection.LoadString(rm, ci);
            PBagUsersDeclarations.LoadString(rm, ci);
            DeclarationEnregistrerForCorrection.LoadString(rm, ci);
        }
    }
}
    
