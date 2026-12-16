using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.UserControls
{
    public partial class DemandeHistoryForLocalPurchaseAuthorization : System.Web.UI.UserControl
    {
        public int CurrentCodeAuthorization
        {
            get
            {
                int code;
                if (ViewState["CurrentCodeAuthorization"] == null || !int.TryParse(ViewState["CurrentCodeAuthorization"].ToString(), out code))
                    throw new ArgumentException("Couldn't parse CurrentCodeAuthorization");
                return code;

            }
            set => ViewState["CurrentCodeAuthorization"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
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
                var items = u.GetDemandeHistoryForLPA(CurrentCodeAuthorization);

                GridView_History.DataSource = items;
                GridView_History.DataBind();

                var items2 = u.GetDemandeVisitsHistoryForLPA(CurrentCodeAuthorization);
                GridView_VisitsHistory.DataSource = items2;
                GridView_VisitsHistory.DataBind();

                var items3 = u.GetDemandeMeetingsHistoryForLPA(CurrentCodeAuthorization);
                GridView_MeetingsHistory.DataSource = items3;
                GridView_MeetingsHistory.DataBind();
                
            }
        }
    }
}