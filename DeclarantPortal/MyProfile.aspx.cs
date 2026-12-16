using DataAccess;
using Helpers;
using System;
using System.Globalization;
using System.Threading;
using System.Web.UI;
using Utilities;

namespace DeclarantPortal
{
    public partial class MyProfile : System.Web.UI.Page
    {
        public bool? ForResetPassword
        {           
            get
            {
                if (Request.QueryString["ForResetPassword"] == null || string.IsNullOrWhiteSpace(Request.QueryString["ForResetPassword"])
                                                                    || !bool.TryParse(Request.QueryString["ForResetPassword"], out var forResetPassword)) return null;
                return forResetPassword;
            }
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
                if (!Page.IsPostBack)
                {
                    var lang1 = Master.Language.Split('-');
                    if (lang1[0] == "ar")
                    {
                        ulBreadcrumb.Style.Add("direction", "rtl");
                        ulBreadcrumb.Style.Add("float", "right");

                    }
                    else
                    {
                        ulBreadcrumb.Style.Add("direction", "");
                        ulBreadcrumb.Style.Add("float", "");

                    }


                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected override void InitializeCulture()
        {
            CultureInfo ci = new CultureInfo(Session["Lang"] != null ? Session["Lang"].ToString() : "fr-FR", false);
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;
            base.InitializeCulture();
        }
       

        protected void LinkButton_Update_Click(object sender, EventArgs e)
        {
            Page.Validate("UpdatePassword");
            if (!Page.IsValid) return;
            try
            {
                using (var u = new UtilitiesClass())
                {
                    var declarant = u.GetDeclarantByEmailAndPassword(ConnectedUser.Email, TextBox_OldPassword.Text.HashWithMd5());
                    if (declarant == null)
                    {
                        // var test = (string)GetLocalResourceObject("LocalResourceString1");
                     //   ((MasterPage2)Page.Master).ShowInformationPopup("Erreur de saisie <span style='direction: rtl; float: right; margin - right:10px; '>خطأ في إدخال كلمة المرور</span>", "L'ancien mot de passe est incorrect .. كلمة المرور القديمة غير صحيحة", Enumerations.PopupImage.Tip);
                        ((MasterPage2)Page.Master).ShowInformationPopup(HelperClass.ErreurMotDepasseTire, HelperClass.ErreurMotDepasseMessage, Enumerations.PopupImage.Tip);
                    }
                    else
                    {
                        declarant.Password = TextBox_Password.Text.HashWithMd5();
                        declarant.ShouldUpdatePassword = false;

                        u.UpdateDeclarant(declarant);

                        Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = declarant;
                        //if (ForResetPassword.HasValue && ForResetPassword.Value)
                        //    ((MasterPage2)this.Page.Master).ShowRedirectionPopup("Succès <span style='direction: rtl; float: right; margin - right:10px; '>نجاح</span>", "Mot de passe modifié avec succès .. تم تغيير كلمة المرور بنجاح", Helpers.Enumerations.PopupImage.Success, "OK", "Accueil.aspx");
                        //else
                        //    ((MasterPage2)this.Page.Master).ShowInformationPopup("Succès <span style='direction: rtl; float: right; margin - right:10px; '>نجاح</span>", "Mot de passe modifié avec succès .. تم تغيير كلمة المرور بنجاح", Helpers.Enumerations.PopupImage.Success);
                      
                        if (ForResetPassword.HasValue && ForResetPassword.Value)
                            ((MasterPage2)this.Page.Master).ShowRedirectionPopup(HelperClass.ChangementMotDepasseTire, HelperClass.ChangementMotDepasseMessage, Helpers.Enumerations.PopupImage.Success, "OK", "Accueil.aspx");
                        else
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.ChangementMotDepasseTire, HelperClass.ChangementMotDepasseMessage, Helpers.Enumerations.PopupImage.Success);

                    }
                }
            }            
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Update_Click", ex);
                ((MasterPage2)Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
    }
}