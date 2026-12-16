using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using Helpers;
using Utilities;

namespace InternalPortal.UserControls
{
    public partial class DemandeHistory : System.Web.UI.UserControl
    {
        public int CurrentCodeOperator
        {
            get
            {
                int code;
                if (ViewState["CurrentCodeOperator"] == null || !int.TryParse(ViewState["CurrentCodeOperator"].ToString(), out code))
                    throw new ArgumentException("Couldn't parse CurrentCodeOperator");
                return code;

            }
            set => ViewState["CurrentCodeOperator"] = value;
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
            using(var u = new UtilitiesClass())
            {
                var items = u.GetDemandeHistory(CurrentCodeOperator);

                GridView_History.DataSource = items;
                GridView_History.DataBind();

                var items2 = u.GetDemandeVisitsHistory(CurrentCodeOperator);
                GridView_VisitsHistory.DataSource = items2;
                GridView_VisitsHistory.DataBind();
            }
        }
    }
}