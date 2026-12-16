using Helpers;
using System;
using System.Data.Entity.Core;
using System.Web.UI;
using Utilities;
using System.Linq;
using System.Collections.Generic;
using DataAccess;
using System.Security.Cryptography;
using System.Configuration;
using System.Web.UI.WebControls;

namespace DeclarantPortal
{
    public partial class LoginAr : System.Web.UI.Page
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
            }
        }
        protected void Button_Authenticate_Click(object sender, EventArgs e)
        {
            if (!LoginProtection.TryAttempt(TextBox_Email.Text, Request.UserHostAddress) || !LoginProtection.VerifyCaptcha(Session, SecurityCaptchaInput.Text))
            {
                Alert_IncorrectEmailOrPassword.InnerText = "Connexion refusee. Verifiez le code ou reessayez dans 15 minutes. / تحقق من الرمز أو أعد المحاولة لاحقا";
                Alert_IncorrectEmailOrPassword.Visible = true;
                return;
            }
            Page.Validate("LoginValidate");
            if (!Page.IsValid) return;
            try
            {
                using (var u = new UtilitiesClass())
                {
                    var result = u.GetDeclarantByEmailAndPassword(TextBox_Email.Text, TextBox_Password.Text.HashWithMd5());
                    if (result == null)
                    {
                        Alert_IncorrectEmailOrPassword.InnerText = "اسم المستخدم أو كلمة المرور غير صحيحة"; //HelperClass.AuthentificationFailedMessage;
                        Alert_IncorrectEmailOrPassword.Visible = true;
                        Tracing.Trace(Enumerations.TraceType.Information, "Authentication factory", "Failed authentication for declarant :  " + TextBox_Email.Text + " from IP " + Request.UserHostAddress);
                    }
                    else if (result.IsEmailActivated==false)
                    {
                        Alert_IncorrectEmailOrPassword.InnerHtml =                "<span style='direction: rtl; float: right'>يجب عليك تفعيل حسابك من خلال الضغط على الرابط المرسل إلى عنوان بريدك الإلكتروني</span><br><br>";
                        Alert_IncorrectEmailOrPassword.Visible = true;
                    }
                    else if (result.IsBlocked == true)
                    {
                        Alert_IncorrectEmailOrPassword.InnerHtml =                             "<span style='direction: rtl; float: right'>تم تعطيل حسابك، يرجى الاتصال بالإدارة الأقرب إليك</span><br>";
                        Alert_IncorrectEmailOrPassword.Visible = true;
                    }
                    else
                    {
                        Session["Lang"] = "ar-MA";
                        Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = result;
                        Tracing.Trace(Enumerations.TraceType.Information, "Authentication factory", "Déclarant :  " + TextBox_Email.Text + " authenticated successfully from IP " + Request.UserHostAddress);

                        if (result.ShouldUpdatePassword)
                            Response.Redirect("~/MyProfile.aspx?ForResetPassword=true", true);
                        else
                            Response.Redirect("Accueil.aspx", false);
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

        protected void CustomValidator_UniqueEmail_ServerValidate(object source, ServerValidateEventArgs args)
        {
            try
            {
                using (var u = new UtilitiesClass())
                {
                    var declarant = u.GetDeclarantByEmail(TextBox_SignUpEmail.Text.Trim());
                    args.IsValid = declarant == null;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), "ShowSignUpaForm();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ValidateResetPassword_Click", ex);
                //((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_SignUp_Click(object sender, EventArgs e)
        {
            Page.Validate("SignUpValidate");
            if (!Page.IsValid) return;
            try
            {
                using (var u = new UtilitiesClass())
                {
                    var decl = u.GetDeclarantByEmail(TextBox_SignUpEmail.Text.Trim());
                    if (decl != null)
                    {
                        Alert_IncorrectEmailOrPassword.InnerHtml = "<span style='direction: rtl; float: right'>هذا البريد الإلكتروني قيد الاستخدام، حاول استخدام عنوان آخر</span><br><br>";
                        Alert_IncorrectEmailOrPassword.Visible = true;
                        return;
                    }
                    var declarant = new Declarant
                    {
                        FullName = TextBox_SignUpFullName.Text.Trim(),
                        Email = TextBox_SignUpEmail.Text.Trim(),
                        CreationDate = DateTime.Now,
                        Password = TextBox_SignUpPassword.Text.HashWithMd5(),
                        IsEmailActivated = false,
                        IsBlocked = false,
                        ShouldUpdatePassword = false
                    };

                    u.AddDeclarant(declarant);

                    var basicLink = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.BasicLink.ToString()] as string;
                    var link = basicLink + "ActivateAccount.aspx?IdAcc=" + EncryptStringSample.Encrypt(declarant.Id.ToString());
                    try
                    {
                        new EmailingClass().SendNotification_ActivateAccount(declarant.FullName, declarant.Email, link);
                    }
                    catch (Exception exMail)
                    {
                        Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                    }

                    Alert_IncorrectEmailOrPassword.InnerHtml = " <span style='direction: rtl; float: right'>لقد أرسلنا رابط التحقق إلى عنوان البريد الإلكتروني الذي استخدمته لإنشاء حسابك. إذا لم تقم بالتحقق من صحة بريدك، فلن تتمكن من إنشاء الحساب</span><br><br>";
                    Alert_IncorrectEmailOrPassword.Visible = true;

                    //LoginInformationModalMessage.InnerHtml = "Nous avons envoyé un lien de validation à l'adresse e-mail que vous avez utilisée pour créer votre compte. Si vous ne validez pas votre adresse, vous ne pourrez pas créer le compte." +
                    //           " <span style='direction: rtl; float: right'>لقد أرسلنا رابط التحقق إلى عنوان البريد الإلكتروني الذي استخدمته لإنشاء حسابك. إذا لم تقم بالتحقق من صحة بريدك، فلن تتمكن من إنشاء الحساب.</span>";

                    //ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), "ShowSignUpaFormAndModal();", true);

                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_SignUp_Click", ex);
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
                        Alert_IncorrectEmailOrPassword.InnerHtml = "<span style='direction: rtl; float: right'>البريد الإلكتروني المقدم لا يتطابق مع أي حساب</span><br><br>";
                        Alert_IncorrectEmailOrPassword.Visible = true;

                        //Div_ResetPasswordAlert.InnerHtml = "L'e-mail fourni ne correspond à aucun compte." +
                        //    "<span style='direction: rtl; float: right'></span>";
                        //Div_ResetPasswordAlert.Visible = true;
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "ScriptForPopup", "ShowRestPasswordFrom();", true);
                    }
                    else if (!declarant.IsEmailActivated)
                    {
                        Alert_IncorrectEmailOrPassword.InnerHtml = "<span style='direction: rtl; float: right'>الحساب المطابق للبريد الإلكتروني المقدم غير نشط. يجب عليك تفعيل حسابك قبل متابعة إعادة تعيين كلمة المرور</span><br><br>";
                        Alert_IncorrectEmailOrPassword.Visible = true;

                        //Div_ResetPasswordAlert.InnerHtml = "Le compte correspondant à l'e-mail fourni est inactif. Vous devez activer votre compte avant de procéder à la réinitialisation de mot de passe." +
                        //     "<span style='direction: rtl; float: right'></span>";
                        //Div_ResetPasswordAlert.Visible = true;
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "ScriptForPopup", "ShowRestPasswordFrom();", true);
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

                        Alert_IncorrectEmailOrPassword.InnerHtml = "<span style='direction: rtl; float: right'>لقد تلقيت إشعارًا على عنوان بريدك الإلكتروني يحتوي على كلمة المرور المؤقتة. يجب عليك تغيير كلمة المرور بعد الولوج الى المنصة</span><br><br>";
                        Alert_IncorrectEmailOrPassword.Visible = true;

                        //Div_ResetPasswordAlert.Visible = false;
                        //LoginInformationModalMessage.InnerHtml = "Vous avez reçu une notification sur votre adresse e-mail, contenant votre mot de passe provisoire. Vous devez changer le mot de passe dès votre première authentification." +
                        //    " <span style='direction: rtl; float: right'> </span>";

                        //ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), "ShowRestPasswordFormAndModal();", true);
                    }
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ValidateResetPassword_Click", ex);
                // ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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