using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;
using DataAccess;
using Helpers;
using System.Resources;
using System.Globalization;
using System.Threading;
using System.Reflection;

namespace DeclarantPortal.UserControls
{
    public partial class PBagUsersDeclarations : System.Web.UI.UserControl
    {
        private string OwnedPublicId(int id, bool consumer)
        {
            if (ConnectedUser == null) throw new System.Web.HttpException(403, "Acces refuse.");
            using (var db = new DataAccessClass())
                return db.GetOwnedPublicId(id, ConnectedUser.Id, consumer).ToString("D");
        }

        public Declarant ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }
        public string lang
        {
            get
            {
                return Session["Lang"] as string;
            }
            
            //get
            //{
            //    if (ViewState["lang"] ==null || string.IsNullOrWhiteSpace(ViewState["lang"].ToString()))
            //        ViewState["lang"] = "fr-FR";
            //    return ViewState["lang"].ToString();
            //}
            //set => ViewState["lang"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Refresh();
            }
        }

        protected void GridView_Declarations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (!e.CommandName.Equals("UpdateDeclaration", StringComparison.InvariantCultureIgnoreCase) &&
                    !e.CommandName.Equals("ViewDeclaration", StringComparison.InvariantCultureIgnoreCase)) return;
                var forUpdate = e.CommandName.Equals("UpdateDeclaration", StringComparison.InvariantCultureIgnoreCase);
                var forView = e.CommandName.Equals("ViewDeclaration", StringComparison.InvariantCultureIgnoreCase);

                var codeConsumer = Convert.ToInt32(e.CommandArgument);

                Response.Redirect("~/ActivityDeclaration/IndustrialPlasticBagsUsersDetail.aspx?Id=" + OwnedPublicId(codeConsumer, true) + "&ForUpdate=" + forUpdate + "&ForView=" + forView, true);

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_RowCommand", ex);
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_Declarations_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView_Declarations.PageIndex = e.NewPageIndex;
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_PageIndexChanging", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Search_Click(object sender, EventArgs e)
        {
            try
            {
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Search_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Refresh_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox_KeyWord.Text = string.Empty;
                TextBox_FirstDate.Text = string.Empty;
                TextBox_EndDate.Text = string.Empty;

                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Refresh_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
       
        protected void Refresh()
        {
            using (var u = new UtilitiesClass())
            {
                var keyWord = TextBox_KeyWord.Text.Trim().ToLower();
                DateTime? startDate = null;
                DateTime? endDate = null;

                DateTime date;

                if (!string.IsNullOrWhiteSpace(TextBox_FirstDate.Text))
                {
                    if (!DateTime.TryParse(TextBox_FirstDate.Text, out date)) throw new ArgumentException("TextBox_FirstDate", "Couldn't parse the element !");
                    startDate = date;
                }
                if (!string.IsNullOrWhiteSpace(TextBox_EndDate.Text))
                {
                    if (!DateTime.TryParse(TextBox_EndDate.Text, out date)) throw new ArgumentException("TextBox_EndDate", "Couldn't parse the element !");
                    endDate = date;
                }

                var declarations = u.GetPBagConsumerForDeclarant(ConnectedUser.Id, keyWord, startDate, endDate);
                GridView_Declarations.DataSource = declarations;
                GridView_Declarations.DataBind();
            }
        }

        protected void TextBox_KeyWord_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "TextBox_KeyWord_TextChanged", ex);
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void LoadString(ResourceManager rm, CultureInfo ci)
        {
            TextBox_KeyWord.Attributes.Add("placeholder", rm.GetString("T1", ci));
            TextBox_FirstDate.Attributes.Add("placeholder", rm.GetString("T2", ci));
            TextBox_FirstDate.Attributes.Add("ToolTip", rm.GetString("T3", ci));
            TextBox_EndDate.Attributes.Add("placeholder", rm.GetString("T4", ci));
            TextBox_EndDate.Attributes.Add("ToolTip", rm.GetString("T5", ci));
           
            LinkButton_Search.Attributes.Add("ToolTip", rm.GetString("L1", ci));
            LinkButton_Refresh.Attributes.Add("ToolTip", rm.GetString("L2", ci));
            s1.InnerText = rm.GetString("S1", ci);
            GridView_Declarations.EmptyDataText = rm.GetString("G1", ci);
            GridView_Declarations.Columns[0].HeaderText = rm.GetString("C6", ci);
            GridView_Declarations.Columns[1].HeaderText = rm.GetString("C7", ci);
            GridView_Declarations.Columns[2].HeaderText = rm.GetString("C8", ci);
            GridView_Declarations.Columns[3].HeaderText = rm.GetString("C9", ci);
            GridView_Declarations.Columns[4].HeaderText = rm.GetString("C10", ci);
            GridView_Declarations.Columns[5].HeaderText = rm.GetString("C11", ci);
        
            
            for(var i=0; i< GridView_Declarations.Rows.Count; i++)
            {
               var l = GridView_Declarations.Rows[i].FindControl("LinkButton_Update") as LinkButton;
                var l2 = GridView_Declarations.Rows[i].FindControl("LinkButton_View") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("L3", ci));
                }
                if (l2 != null)
                {
                    l2.Attributes.Add("title", rm.GetString("L4", ci));
                }
            }
            Refresh();

            var lang1 = Session["Lang"].ToString().Split('-');
            if (lang1[0] == "ar")
            {
                PBagUsersDeclarationscaption2.Style.Add("direction", "rtl");
            }
            else
            {
                PBagUsersDeclarationscaption2.Style.Add("direction", "");
            }

        }

        protected void GridView_Declarations_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo(lang);
                var rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
                var ci = Thread.CurrentThread.CurrentCulture;
                var l = e.Row.FindControl("LinkButton_Update") as LinkButton;
                var l2 = e.Row.FindControl("LinkButton_View") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("L3", ci));
                }
                if (l2 != null)
                {
                    l2.Attributes.Add("title", rm.GetString("L4", ci));
                }
            }

        }
    }
}