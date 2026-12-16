using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Helpers;
using Utilities;
using System.IO;

namespace DeclarantPortal.UserControls
{
    public partial class ValidatedDeclarations : System.Web.UI.UserControl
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
            try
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
                        GridView_Declarations.Style.Add("direction", "rtl");
                    }
                    else
                    {
                        TextBox_KeyWord.Attributes.Add("placeholder", "Mot clé : M/Mme, Titulaire de la Carte Nationale N, RC, ICE ...");
                        TextBox_FirstDate.Attributes.Add("placeholder", "Aprés");
                        TextBox_EndDate.Attributes.Add("placeholder", "Avant");
                        GridView_Declarations.Style.Add("direction", "");
                    }

                }

                RegisterPostbackControls();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_Declarations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("UpdateDeclaration", StringComparison.InvariantCultureIgnoreCase) ||
                    e.CommandName.Equals("ViewDeclaration", StringComparison.InvariantCultureIgnoreCase))
                {
                    var forUpdate = e.CommandName.Equals("UpdateDeclaration", StringComparison.InvariantCultureIgnoreCase);
                    var forView = e.CommandName.Equals("ViewDeclaration", StringComparison.InvariantCultureIgnoreCase);

                    var lnkBtn = (LinkButton)e.CommandSource;    // the button
                    var myRow = (GridViewRow)lnkBtn.Parent.Parent;  // the row
                    var id = GridView_Declarations.DataKeys[myRow.RowIndex].Value.ToString(); // value of the datakey 
                    if (!int.TryParse(id, out var codeImporter)) throw new Exception("Couldn't parse DataKeys");
                    var codeTypeOperator = Convert.ToInt32(e.CommandArgument);

                    switch (codeTypeOperator)
                    {
                        case (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                            Response.Redirect("~/ActivityDeclaration/ImportersExportersOfPlasticBagsDetail.aspx?Id=" + OwnedPublicId(codeImporter, false) + "&ForUpdate=" + forUpdate + "&ForView=" + forView, true);
                            break;
                        case (int)Enumerations.OperatorTypes.PlasticsRecyclers:
                            Response.Redirect("~/ActivityDeclaration/PlasticRecyclersDetail.aspx?Id=" + OwnedPublicId(codeImporter, false) + "&ForUpdate=" + forUpdate + "&ForView=" + forView, true);
                            break;
                        case (int)Enumerations.OperatorTypes.RawMaterialDistributors:
                            Response.Redirect("~/ActivityDeclaration/ImportersDistributorsOfPlasticRMDetail.aspx?Id=" + OwnedPublicId(codeImporter, false) + "&ForUpdate=" + forUpdate + "&ForView=" + forView, true);
                            break;
                        case (int)Enumerations.OperatorTypes.RawMaterialTransformers:
                            Response.Redirect("~/ActivityDeclaration/PlasticRMTransformersDetail.aspx?Id=" + OwnedPublicId(codeImporter, false) + "&ForUpdate=" + forUpdate + "&ForView=" + forView, true);
                            break;
                    }
                }
                else if (e.CommandName.Equals("DownloadCertificate", StringComparison.InvariantCultureIgnoreCase))
                {
                    var lnkBtn = (LinkButton)e.CommandSource;    // the button
                    var myRow = (GridViewRow)lnkBtn.Parent.Parent;  // the row
                    var id = Convert.ToInt32(GridView_Declarations.DataKeys[myRow.RowIndex].Value.ToString()); // value of the datakey 

                    using (var u = new UtilitiesClass())
                    {
                        var owner = u.GetOperatorById(id);
                        if (ConnectedUser == null || owner == null || owner.CodeDeclarant != ConnectedUser.Id) throw new HttpException(404, "Ressource introuvable.");
                        var document = u.GetCertificatePathOfValidatedOperator(id);
                        if (document != null && File.Exists(document.PathOnServer))
                        {
                            //var fileName = document?.Operator?.LegalInformation.CompanyName;
                            //if (!string.IsNullOrEmpty(fileName) && !string.IsNullOrEmpty(document?.Operator?.NumDepot))
                            //{
                            //    var t = document?.Operator?.NumDepot.Split('/');
                            //    if (t.Length > 0)
                            //    {
                            //        fileName = t[0] + "-" + fileName;
                            //    }
                            //}
                            this.Page.DownloadDocument(document.PathOnServer);
                        }
                        else
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Ce document n'existe pas", Enumerations.PopupImage.Error);
                        }
                    }

                }
            }
            catch (System.Threading.ThreadAbortException ex)
            {

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_RowCommand", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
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

                var declarations = u.GetValidatedDeclarations(ConnectedUser.Id, keyWord, startDate, endDate);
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

        private void RegisterPostbackControls()
        {
            for (var i = 0; i < GridView_Declarations.Rows.Count; i++)
            {
                if (GridView_Declarations.Rows[i].FindControl("LinkButton_Download") is LinkButton linkButtonDownload) ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(linkButtonDownload);
            }
        }

    }
}