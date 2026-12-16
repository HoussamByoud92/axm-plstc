using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;
using DataAccess;
using System.Resources;
using Helpers;
using System.Globalization;
using System.Drawing;
using System.Windows.Forms;

namespace DeclarantPortal.UserControls
{
    public partial class DeclarationSentForCorrection : System.Web.UI.UserControl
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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Refresh();
                var lang1 = Session["Lang"].ToString().Split('-');
                if (lang1[0] == "ar")
                {
                    TextBox_KeyWord.Attributes.Add("placeholder", "... كلمة مفتاحية : نحن السيد ، الحامل للبطاقة الوطنية للتعريف الالكترونية رقم , السجل التجاري , التعريف الموحد للشركة");
                    TextBox_FirstDate.Attributes.Add("placeholder", "بعد");
                    TextBox_EndDate.Attributes.Add("placeholder", "قبل");
                }
                else
                {
                    TextBox_KeyWord.Attributes.Add("placeholder", "Mot clé : M/Mme, Titulaire de la Carte Nationale N, RC, ICE ...");
                    TextBox_FirstDate.Attributes.Add("placeholder", "Aprés");
                    TextBox_EndDate.Attributes.Add("placeholder", "Avant");
                }
            }
        }

        protected void GridView_Declarations_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
            {
                var item = (GetDeclarationsForDeclarant_Result)e.Row.DataItem;
                if (item == null) throw new Exception("Counldn't find element in DataItem");              

                e.Row.Attributes.Add("style", "cursor:pointer;");
                var type = item.CodeOperatorType;
                switch (type)
                {
                    case (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/ImportersExportersOfPlasticBagsDetail.aspx?Id=" + OwnedPublicId(item.CodeOperator, false) + "';");
                        break;
                    case (int)Enumerations.OperatorTypes.PlasticsRecyclers:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/PlasticRecyclersDetail.aspx?Id=" + OwnedPublicId(item.CodeOperator, false) + "';");
                        break;
                    case (int)Enumerations.OperatorTypes.RawMaterialDistributors:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/ImportersDistributorsOfPlasticRMDetail.aspx?Id=" + OwnedPublicId(item.CodeOperator, false) + "';");
                        break;
                    case (int)Enumerations.OperatorTypes.RawMaterialTransformers:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/PlasticRMTransformersDetail.aspx?Id=" + OwnedPublicId(item.CodeOperator, false) + "';");
                        break;
                }              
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
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Rules_PageIndexChanging", ex);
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
            using(var u =  new UtilitiesClass())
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

                var declarations = u.GetDeclarationsForDeclarant(ConnectedUser.Id, keyWord, startDate, endDate);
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
            s1.InnerText = rm.GetString("S1", ci);
            LinkButton_Search.Attributes.Add("ToolTip", rm.GetString("L1", ci));
            LinkButton_Refresh.Attributes.Add("ToolTip", rm.GetString("L2", ci));           
            GridView_Declarations.EmptyDataText= rm.GetString("G1", ci);
            //03062024
            //GridView_Declarations.Columns[0].HeaderText = rm.GetString("QOB0", ci);
            //GridView_Declarations.Columns[1].HeaderText = rm.GetString("QOB1", ci);
            //GridView_Declarations.Columns[2].HeaderText = rm.GetString("QOB2", ci);
            //GridView_Declarations.Columns[3].HeaderText = rm.GetString("QOB3", ci);
            //GridView_Declarations.Columns[4].HeaderText = rm.GetString("QOB4", ci);
            //GridView_Declarations.Columns[5].HeaderText = rm.GetString("QOB5", ci);
            //GridView_Declarations.Columns[1].HeaderText = rm.GetString("QOB6", ci);
            //GridView_Declarations.Columns[2].HeaderText = rm.GetString("QOB7", ci);
            //GridView_Declarations.Columns[3].HeaderText = rm.GetString("QOB8", ci);
            //GridView_Declarations.Columns[4].HeaderText = rm.GetString("QOB9", ci);
            //GridView_Declarations.Columns[5].HeaderText = rm.GetString("QOB10", ci); 
            //GridView_Declarations.Columns[1].HeaderText = rm.GetString("QOB11", ci);
            //GridView_Declarations.Columns[2].HeaderText = rm.GetString("QOB12", ci);
            //GridView_Declarations.Columns[3].HeaderText = rm.GetString("QOB13", ci);
            GridView_Declarations.Columns[0].HeaderText = rm.GetString("TypeOperation", ci);
            GridView_Declarations.Columns[1].HeaderText = rm.GetString("DateDeclaration", ci);
            GridView_Declarations.Columns[2].HeaderText = rm.GetString("CompanyName", ci);
            GridView_Declarations.Columns[3].HeaderText = rm.GetString("UnifiedIdentificationNumberOfCompany", ci);
            GridView_Declarations.Columns[4].HeaderText = rm.GetString("CommercialRegistrationNum", ci);
            GridView_Declarations.Columns[5].HeaderText = rm.GetString("StepName", ci);

            
            var lang1 = Session["Lang"].ToString().Split('-');
            if (lang1[0] == "ar")
            {
                GridView_Declarations.Style.Add("direction", "rtl");              
            }
            else
            {
                GridView_Declarations.Style.Add("direction", "");
               


            }

        }
    }

    }
    