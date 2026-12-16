
using Helpers;
using System;

namespace InternalPortal.UserControls
{
    public partial class CaptchaControl : System.Web.UI.UserControl
    {
        public bool IsCaptchaValid()
        {
            if (string.IsNullOrWhiteSpace(TextBox_Captcha.Text) || ViewState["CaptchaImageText"] == null || (ViewState["CaptchaImageText"] != null && string.IsNullOrWhiteSpace(ViewState["CaptchaImageText"].ToString())))
            {
                ErrorMessage.Text = "Captcha incorrect";
                Recaptcha();
                return false;
            }
            else
            {
                string str1 = ViewState["CaptchaImageText"].ToString();
                string str2 = TextBox_Captcha.Text.HashWithMd5();
                if (str1.Equals(str2, StringComparison.InvariantCultureIgnoreCase))
                {
                    ErrorMessage.Text = string.Empty;
                    Recaptcha();
                    return true;
                }
                else
                {
                    ErrorMessage.Text = "Captcha incorrect";
                    Recaptcha();
                    return false;
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Recaptcha();
            }
        }

        protected void Recaptcha()
        {
            TextBox_Captcha.Text = string.Empty;
            string CaptchaImageText = GenerateRandomCode();
            ViewState["CaptchaImageText"] = CaptchaImageText.HashWithMD5();
            Image_Captcha.ImageUrl = "~/CImage.ashx?CaptchaImageText=" + CaptchaImageText;
        }

        protected string GenerateRandomCode()
        {
            Random r = new Random();
            string s = "";
            for (int j = 0; j < 5; j++)
            {
                int i = r.Next(3);
                int ch;
                switch (i)
                {
                    case 1:
                        ch = r.Next(0, 9);
                        s = s + ch.ToString();
                        break;
                    case 2:
                        ch = r.Next(65, 90);
                        s = s + Convert.ToChar(ch).ToString();
                        break;
                    case 3:
                        ch = r.Next(97, 122);
                        s = s + Convert.ToChar(ch).ToString();
                        break;
                    default:
                        ch = r.Next(97, 122);
                        s = s + Convert.ToChar(ch).ToString();
                        break;
                }
                r.NextDouble();
                r.Next(100, 1999);
            }
            return s;
        }
    }
}