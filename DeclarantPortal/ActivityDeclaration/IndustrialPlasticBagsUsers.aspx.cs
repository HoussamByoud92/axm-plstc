using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Helpers;
using DataAccess;
using Utilities;
using System.Configuration;
using System.IO;
using System.Globalization;
using System.Threading;
using System.Resources;
using System.Reflection;
using System.Web.Services.Description;

namespace DeclarantPortal.ActivityDeclaration
{
    public partial class IndustrialPlasticBagsUsers : System.Web.UI.Page
    {
        public Declarant ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        public PBagConsumer CurrentPBagConsumer
        {
            get
            {
                if (ViewState["currentPBagConsumer"] == null) return null;
                return ViewState["currentPBagConsumer"] as PBagConsumer;
            }
            set => ViewState["currentPBagConsumer"] = value;


        }

        protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    DocumentsV2.ForConsumer = true;

                    //var value = HelperClass.getConsignesGenerales();
                    //if (!string.IsNullOrEmpty(value))
                    //{
                    //    chk_consignes.Text = value;
                    //    chk_consignes.Visible = true;
                    //    LinkButton_SaveActivityDeclaration.Enabled = false;
                    //}
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Init", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    // youssef 20042024 
                    RefreshActivitesDeclarantes();
                    //----------------------

                    var lang1 = Master.Language.Split('-');
                    if (lang1[0] == "ar")
                    {
                        ulBreadcrumb.Style.Add("direction", "rtl");
                        ulBreadcrumb.Style.Add("float", "right");
                    }
                    else
                    {
                        ulBreadcrumb.Style.Add("direction", "");
                        ulBreadcrumb.Style.Add("float", "");
                    }
                    PopulateConsigne();


                    ///-----------youssef 19052024
                    LoadString(Master.Language);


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

        protected void LinkButton_SaveActivityDeclaration_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("ActivityDeclarationValidate");
                
          //      if (!Page.IsValid) return;
                using (var u = new UtilitiesClass())
                {

                    var pBagConsumer = DeclarationLegalInformationsForPBUsers.getDeclarationFromUserControl();
                    pBagConsumer.CodeDeclarant = ConnectedUser.Id;
                    pBagConsumer.CreatedDate = DateTime.Now;
                    // pBagConsumer.PrimaryActivityOfCompany = TextBox_PrimaryActivityOfCompany.Text.Trim();

                    // y 20042024
                    //foreach (ListItem item in CheckBoxList_ActivitesDeclarantes.Items)
                    //{
                    //    if (item.Selected)
                    //    {
                    //        var IdActivitesDeclarantes = int.Parse(item.Value);
                    //        var ActivitesDeclarantes = u.GetActivitesDeclarantes().Where(x => x.Id == IdActivitesDeclarantes).FirstOrDefault();
                    //        pBagConsumer.ActivitesDeclarantes.Add(ActivitesDeclarantes);
                    //    }
                    //}
                    pBagConsumer.SecondaryActivityOfCompany = !string.IsNullOrWhiteSpace(TextBox_SecondaryActivityOfCompany.Text) ? TextBox_SecondaryActivityOfCompany.Text : null;




                    var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
                    var documents = DocumentsV2.DocumentsViewState;
                    documents.ForEach(x =>
                    {
                        var pathOnServer = documentsRepositoryPath;
                        pathOnServer += Guid.NewGuid();
                        System.IO.Directory.CreateDirectory(pathOnServer);
                        pathOnServer += @"\" + Path.GetFileName(x.PathOnServer);
                        File.Move(x.PathOnServer, pathOnServer);
                        x.PathOnServer = pathOnServer;
                        pBagConsumer.Documents.Add(x);
                    });

                    CurrentPBagConsumer = u.AddPBagConsumer(pBagConsumer);
                }

                 ((MasterPage2)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessageDemand,
                    Helpers.Enumerations.PopupImage.Success, "OK", "/../Accueil.aspx");

                //Response.Redirect("~/Accueil.aspx", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_SaveActivityDeclaration_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Cancel_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("~/Accueil.aspx", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Cancel_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected void chk_infos_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_infos.Checked /*&& chk_consignes.Checked*/)
                LinkButton_SaveActivityDeclaration.Enabled = true;
            else
                LinkButton_SaveActivityDeclaration.Enabled = false;

            updatePanel_Actions.Update();
        }
        protected void chk_consignes_CheckedChanged(object sender, EventArgs e)
        {
            if (/*chk_consignes.Checked &&*/ chk_infos.Checked)
                LinkButton_SaveActivityDeclaration.Enabled = true;
            else
                LinkButton_SaveActivityDeclaration.Enabled = false;

            updatePanel_Actions.Update();
        }

        private void PopulateConsigne()
        {
            var value = HelperClass.getConsignesGenerales(Master.Language);
            if (!string.IsNullOrEmpty(value))
            {
                //chk_consignes.Text = value;
                //chk_consignes.Visible = true;
                LinkButton_SaveActivityDeclaration.Enabled = false;
            }
        }

        //---youssef 19052024

        private void LoadString(string lang)
        {
            ResourceManager rm;
            CultureInfo ci;
            Thread.CurrentThread.CurrentCulture = new CultureInfo(lang);
            rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
            ci = Thread.CurrentThread.CurrentCulture;
            var lang1 = lang.Split('-');        
         
            DeclarationLegalInformationsForPBUsers.LoadString(rm, ci, lang);
            DocumentsV2.LoadString(rm, ci, lang);

        }
        public void RefreshActivitesDeclarantes()
        {
            using (var u = new UtilitiesClass())
            {
                //CheckBoxList_ActivitesDeclarantes.Items.Clear();
                //CheckBoxList_ActivitesDeclarantes.DataSource = u.GetActivitesDeclarantes();
                //CheckBoxList_ActivitesDeclarantes.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName";
                //CheckBoxList_ActivitesDeclarantes.DataValueField = "Id";
                //CheckBoxList_ActivitesDeclarantes.DataBind();
            }
        }
    }
}