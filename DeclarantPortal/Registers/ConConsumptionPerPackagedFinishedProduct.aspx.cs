using DeclarantPortal.UserControls;
using Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace DeclarantPortal.Registers
{
    public partial class ConConsumptionPerPackagedFinishedProduct : System.Web.UI.Page
    {
       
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
                        captioFr.Visible = false;
                        captioAr.Visible = true;
                    }
                    else
                    {
                        ulBreadcrumb.Style.Add("direction", "");
                        ulBreadcrumb.Style.Add("float", "");
                        captioFr.Visible = true;
                        captioAr.Visible = false;
                    }
                    MonthlyDeclarationsForPBUsers_PerFinishedProduct.MonthlyDeclarationsForRegisterOfPbUsers = Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedPerFinishedProductPackaged;
          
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
    }
}