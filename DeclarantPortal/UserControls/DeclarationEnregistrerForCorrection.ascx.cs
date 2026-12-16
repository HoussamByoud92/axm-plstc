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

namespace DeclarantPortal.UserControls
{
    public partial class DeclarationEnregistrerForCorrection : System.Web.UI.UserControl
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
                    DeclarationEnregistrerForCorrectioncaption2.Style.Add("direction", "rtl");

                }
                else
                {
                    TextBox_KeyWord.Attributes.Add("placeholder", "Mot clé : M/Mme, Titulaire de la Carte Nationale N, RC, ICE ...");
                    TextBox_FirstDate.Attributes.Add("placeholder", "Aprés");
                    TextBox_EndDate.Attributes.Add("placeholder", "Avant");

                    DeclarationEnregistrerForCorrectioncaption2.Style.Add("direction", "");

                }
            }
        }

        protected void GridView_DeclarationsSave_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
            {
                var item = (GetDeclarationsEnregistrerForDeclarant_Result)e.Row.DataItem;
                if (item == null) throw new Exception("Counldn't find element in DataItem");              

                e.Row.Attributes.Add("style", "cursor:pointer;");
                var type = item.CodeOperatorType;
                switch (type)
                {
                    case (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/ImportersExportersOfPlasticBagsDetail.aspx?Save=Ok&Id=" + OwnedPublicId(item.CodeOperator, false) + "';");
                        break;
                    case (int)Enumerations.OperatorTypes.PlasticsRecyclers:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/PlasticRecyclersDetail.aspx?Save=Ok&Id=" + OwnedPublicId(item.CodeOperator, false) + "';");
                        break;
                    case (int)Enumerations.OperatorTypes.RawMaterialDistributors:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/ImportersDistributorsOfPlasticRMDetail.aspx?Save=Ok&Id=" + OwnedPublicId(item.CodeOperator, false) + "';");
                        break;
                    case (int)Enumerations.OperatorTypes.RawMaterialTransformers:
                        e.Row.Attributes.Add("onclick", "$(this).removeAttr('onclick'); window.location='../ActivityDeclaration/PlasticRMTransformersDetail.aspx?Save=Ok&Id=" + OwnedPublicId(item.CodeOperator, false) + "';");
                        break;
                }              
            }
        }

        protected void GridView_DeclarationsSave_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView_DeclarationsSave.PageIndex = e.NewPageIndex;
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

                var declarations = u.GetDeclarationsEnregistrerForDeclarant(ConnectedUser.Id, keyWord, startDate, endDate);
                GridView_DeclarationsSave.DataSource = declarations;
                GridView_DeclarationsSave.DataBind();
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
            GridView_DeclarationsSave.EmptyDataText= rm.GetString("G1", ci);
            GridView_DeclarationsSave.Columns[0].HeaderText = rm.GetString("TypeOperation", ci);
            GridView_DeclarationsSave.Columns[1].HeaderText = rm.GetString("DateDeclaration", ci);
            GridView_DeclarationsSave.Columns[2].HeaderText = rm.GetString("CompanyName", ci);
            GridView_DeclarationsSave.Columns[3].HeaderText = rm.GetString("UnifiedIdentificationNumberOfCompany", ci);
            GridView_DeclarationsSave.Columns[4].HeaderText = rm.GetString("CommercialRegistrationNum", ci);
            GridView_DeclarationsSave.Columns[5].HeaderText = rm.GetString("StepName", ci);
          
        }
    }

    }
    