using DataAccess;
using Helpers;
using Microsoft.Office.Interop.Word;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal
{
    public partial class Login : System.Web.UI.Page
    {
        protected override void OnPreRender(EventArgs e)
        {
            SecurityCaptchaImage.ImageUrl = LoginProtection.NewCaptcha(Session);
            SecurityCaptchaInput.Text = String.Empty;
            Response.Cache.SetNoStore();
            base.OnPreRender(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Clear();

                //desactiver le 24092024 youssef
                //if (Session["aha"] == null) Session["aha"] = "hicham";
                //else TextBox_Login.Text = Session["aha"].ToString();
            }
        }

        protected void LinkButton_Login_Click(object sender, EventArgs e)
        {
            Tracing.Trace(Enumerations.TraceType.Information, "Authentication factory", "LinkButton_Login_Click  Page.Validate(\"LoginValidate\")  avant");

            if (!LoginProtection.TryAttempt(TextBox_Login.Text, Request.UserHostAddress) || !LoginProtection.VerifyCaptcha(Session, SecurityCaptchaInput.Text))
            {
                Alert_IncorrectEmailOrPassword.InnerText = "Connexion refusee. Verifiez le code ou reessayez dans 15 minutes.";
                Alert_IncorrectEmailOrPassword.Visible = true;
                return;
            }
            Page.Validate("LoginValidate");
            if (!Page.IsValid) return;
            try
            {
                Tracing.Trace(Enumerations.TraceType.Information, "Authentication factory", "LinkButton_Login_Click  Page.Validate(\"LoginValidate\")  après");

                User result;

                using (var u = new UtilitiesClass())
                {
                    result = u.GetUserByLoginAndPassword(TextBox_Login.Text, TextBox_Password.Text.HashWithMd5());
                    if (result == null)
                    {
                        Alert_IncorrectEmailOrPassword.InnerText = HelperClass.AuthentificationFailedMessage;
                        Alert_IncorrectEmailOrPassword.Visible = true;
                        Tracing.Trace(Enumerations.TraceType.Information, "Authentication factory", "Failed authentication for declarant :  " + TextBox_Login.Text + " from IP " + Request.UserHostAddress);
                    }
                    else if (!result.IsActive)
                    {
                        Alert_IncorrectEmailOrPassword.InnerHtml = "Vous devez activer votre compte, en cliquant sur le lien envoyé à votre adresse e-mail.";
                        Alert_IncorrectEmailOrPassword.Visible = true;
                        Tracing.Trace(Enumerations.TraceType.Information, "Authentication factory", "Vous devez activer votre compte, en cliquant sur le lien envoyé à votre adresse e-mail.");
                    }
                    else
                    {
                        Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = result;
                        Session["test"] = "test";
                        Tracing.Trace(Enumerations.TraceType.Information, "Authentication factory", "Déclarant :  " + TextBox_Login.Text + " authenticated successfully from IP " + Request.UserHostAddress);

                        //if (result.ShouldUpdatePassword)
                        //    Response.Redirect("~/MyProfile.aspx?ForResetPassword=true", true);
                        //else

                        Tracing.Trace(Enumerations.TraceType.Information, "Authentication factory", "LinkButton_Login_Click -Response.Redirect(\"Accueil.aspx\", false) ->Accueil.aspx avant");
                        
                        Response.Redirect("Accueil.aspx", false);
                        //  ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), "redirect('Accueil.aspx')", true);    

                    }
                }
            }
            catch (Exception ex)
            {
                Alert_IncorrectEmailOrPassword.InnerText = HelperClass.GeneralErrorMessage;
                Alert_IncorrectEmailOrPassword.Visible = true;
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Button_Authenticate_Click", ex);
            }
        }

        protected void LinkButton_ValidateResetPassword_Click(object sender, EventArgs e)
        {
            Page.Validate("ResetPasswordValidate");
            if (!Page.IsValid) return;
            try
            {
                using (var u = new UtilitiesClass())
                {
                    var declarant = u.GetDeclarantByEmail(TextBox_EmailForResetPassword.Text.Trim());
                    if (declarant == null)
                    {
                        Div_ResetPasswordAlert.InnerHtml = "L'e-mail fourni ne correspond à aucun compte." +
                            "<span style='direction: rtl; float: right'>البريد الإلكتروني الذي تمَ إدخاله لا يطابق أي حساب.</span>";
                        Div_ResetPasswordAlert.Visible = true;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "ScriptForPopup", "ShowRestPasswordFrom();", true);
                    }
                    else if (!declarant.IsEmailActivated)
                    {
                        Div_ResetPasswordAlert.InnerHtml = "Le compte correspondant à l'e-mail fourni est inactif. Vous devez activer votre compte avant de procéder à la réinitialisation de mot de passe." +
                             "<span style='direction: rtl; float: right'>الحساب المقابل للبريد الإلكتروني الذي تمَ إدخاله غير نشط. يجب عليك تنشيط حسابك قبل إعادة تعيين كلمة المرور.</span>";
                        Div_ResetPasswordAlert.Visible = true;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "ScriptForPopup", "ShowRestPasswordFrom();", true);
                    }
                    else
                    {
                        var password = GetRandomAlphanumericString(8);
                        declarant.Password = password.HashWithMd5();
                        declarant.ShouldUpdatePassword = true;
                        u.UpdateDeclarant(declarant);
                        try
                        {
                            new EmailingClass().SendNotification_ResetPassword(declarant.FullName, declarant.Email, password);
                        }
                        catch (Exception exMail)
                        {
                            Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                        }
                        Div_ResetPasswordAlert.Visible = false;
                        LoginInformationModalMessage.InnerHtml = "Vous avez reçu une notification sur votre adresse e-mail, contenant votre mot de passe provisoire. Vous devez changer le mot de passe dès votre première authentification." +
                            " <span style='direction: rtl; float: right'>لقد تلقيت إشعارًا على عنوان بريدك الإلكتروني ، يحتوي على كلمة المرور المؤقتة الخاصة بك. يجب عليك تغيير كلمة المرور عند تسجيل دخولك الأول .</span>";

                        ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), "ShowRestPasswordFormAndModal();", true);
                    }
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ValidateResetPassword_Click", ex);
                // ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public static string GetRandomAlphanumericString(int length)
        {
            const string alphanumericCharacters =
                "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
                "abcdefghijklmnopqrstuvwxyz" +
                "0123456789";
            return GetRandomString(length, alphanumericCharacters);
        }

        public static string GetRandomString(int length, IEnumerable<char> characterSet)
        {
            if (length < 0)
                throw new ArgumentException("length must not be negative", "length");
            if (length > int.MaxValue / 8) // 250 million chars ought to be enough for anybody
                throw new ArgumentException("length is too big", "length");
            if (characterSet == null)
                throw new ArgumentNullException("characterSet");
            var characterArray = characterSet.Distinct().ToArray();
            if (characterArray.Length == 0)
                throw new ArgumentException("characterSet must not be empty", "characterSet");

            var bytes = new byte[length * 8];
            new RNGCryptoServiceProvider().GetBytes(bytes);
            var result = new char[length];
            for (var i = 0; i < length; i++)
            {
                var value = BitConverter.ToUInt64(bytes, i * 8);
                result[i] = characterArray[value % (uint)characterArray.Length];
            }
            return new string(result);
        }


    }
}