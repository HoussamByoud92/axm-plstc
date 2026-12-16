using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;
using System.Configuration;
using System.Globalization;
using System.Threading;

namespace DeclarantPortal
{
    public partial class ActivateAccount : System.Web.UI.Page
    {
        public string IdAccount => Request.QueryString["IdAcc"] != null ? Request.QueryString["IdAcc"] : string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (IsPostBack) return;
                var basicLink = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.BasicLink.ToString()] as string;
                Href_Text.InnerText = basicLink + "Login.aspx";
                Href_Text2.InnerText = basicLink + "Login.aspx"; ;

                ActivateAccountDeclarant();
                table_Success.Visible = true;
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);              
                table_Erreur.Visible = true;
            }
        }

        public void ActivateAccountDeclarant()
        {
            if (!int.TryParse(EncryptStringSample.Decrypt(IdAccount), out var idAccount))
                throw new ArgumentException("Couldn't parse the id of Accout PSH !!");
            using (var u = new UtilitiesClass())
            {
                var declarant = u.GetDeclarantById(idAccount);
                if (declarant == null) throw new Exception("Couldn't find declarant with the supplied Id in database!");              
                declarant.IsEmailActivated = true;
                u.UpdateDeclarant(declarant);                
            }
        }
        protected override void InitializeCulture()
        {
            CultureInfo ci = new CultureInfo(Session["Lang"] != null ? Session["Lang"].ToString() : "fr-FR", false);
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;
            base.InitializeCulture();
        }
    }
}