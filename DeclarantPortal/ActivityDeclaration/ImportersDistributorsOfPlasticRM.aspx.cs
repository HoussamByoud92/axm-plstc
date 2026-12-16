using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using Utilities;
using System.Configuration;
using System.IO;
using DeclarantPortal.UserControls;
using System.Resources;
using System.Globalization;
using System.Threading;
using System.Reflection;

namespace DeclarantPortal.ActivityDeclaration
{
    public partial class ImportersDistributorsOfPlasticRm : System.Web.UI.Page
    {
        ResourceManager rm;
        CultureInfo ci;
        public Declarant ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        protected void Page_PreInit(object sender, EventArgs e)
        {
            try
            {
                Master.OnLanguageChange_Master += new EventHandler(OnLanguageChange_Child);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_PreInit", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    DocumentsV2.CodeOperatorType = (int)Enumerations.OperatorTypes.RawMaterialDistributors;

                    //var value = HelperClass.getConsignesGenerales();
                    //if (!string.IsNullOrEmpty(value))
                    //{
                    //    //// chk_consignes.Text = value;
                    //    // //chk_consignes.Visible = true;
                    //    LinkButton_SaveActivityDeclaration.Enabled = false;
                    //}


                }
                DeclarationLegalInformations.ShowStores();
                DeclarationLegalInformations.HideFactories();

                DeclarationLegalInformations.GetAddedStoreFromLegalInformations_UC += GetAddedStoreFromDeclaration_UC;
                DeclarationLegalInformations.GetUpdatedStoreFromLegalInformations_UC += GetUpdatedStoreFromDeclaration_UC;
                DeclarationLegalInformations.GetDeletedStoreFromLegalInformations_UC += GetDeletedStoreFromDeclaration_UC;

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
                if (!IsPostBack)
                {
                    LoadString(Master.Language);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_SaveActivityDeclaration_Click(object sender, EventArgs e)
        {

            try
            {
                Page.Validate("ActivityDeclarationValidate");
                if (!Page.IsValid) return;
                var receiptPath = string.Empty;
                using (var u = new UtilitiesClass())
                {
                    var legalInformation = DeclarationLegalInformations.getDeclarationFromUserControl();

                    //-------------------- verifier les deux dates
                    if (legalInformation.CreationDateCompany > DateTime.Now)
                    {
                        var lang1 = Master.Language.Split('-');
                        if (lang1[0] == "ar")
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "يجب أن يكون تاريخ الإحداث أصغر من تاريخ اليوم", Enumerations.PopupImage.Error);
                        }
                        else
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "La date de création doit être inférieure à la date d'aujourd'hui", Enumerations.PopupImage.Error);
                        }
                        return;
                    }

                    if (legalInformation.DateOfStartActivity > DateTime.Now)
                    {
                        var lang1 = Master.Language.Split('-');
                        if (lang1[0] == "ar")
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "يجب أن يكون تاريخ بداية النشاط المزاول أصغر من تاريخ اليوم", Enumerations.PopupImage.Error);
                        }
                        else
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "La date de début de l'activité doit être inférieure à la date d'aujourd'hui", Enumerations.PopupImage.Error);
                        }
                        return;
                    }

                    if (legalInformation.Stores.Count == 0)
                    {
                        var lang1 = Master.Language.Split('-');
                        if (lang1[0] == "ar")
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "المرجو اضافة مخزن على الاقل", Enumerations.PopupImage.Error);
                        }
                        else
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Veuillez ajouter au moins un dépôt", Enumerations.PopupImage.Error);
                        }
                        return;
                    }
                  
                    var @operator = new Operator
                    {
                        CodeOperatorType = (int)Enumerations.OperatorTypes.RawMaterialDistributors,
                        CodeDeclarant = ConnectedUser.Id,
                        CreatedDate = DateTime.Now,
                        Version = 0
                    };

                    // y 20042024
                    foreach (ListItem item in CheckBoxList_ActivitesDeclarantes.Items)
                    {
                        if (item.Selected)
                        {
                            var IdActivitesDeclarantes = int.Parse(item.Value);
                            var ActivitesDeclarantes = u.GetActivitesDeclarantes().Where(x => x.Id == IdActivitesDeclarantes).FirstOrDefault();
                            @operator.ActivitesDeclarantes.Add(ActivitesDeclarantes);
                        }                   
                    }

                   
                    var classificationDemande = DeclarationLegalInformations.GetClassificationDemande(out string motifdemande);

                                                            @operator.CodeClassificationDemande = classificationDemande.Id;
                    @operator.MotifDemande = motifdemande;


                    var companyActivity = new CompanyActivity
                    {
                        PrimaryActivityOfCompany = "",//TextBox_PrimaryActivityOfCompany.Text.Trim(),
                        SecondaryActivityOfCompany = !string.IsNullOrWhiteSpace(TextBox_SecondaryActivityOfCompany.Text) ? TextBox_SecondaryActivityOfCompany.Text : null
                    };

                    u.AddCompanyActivity(companyActivity);
                    @operator.CodeCompanyActivity = companyActivity.Id;

                    u.AddLegalInformation(legalInformation);
                    @operator.CodeLegalInformations = legalInformation.Id;

                    u.AddOperator(@operator);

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
                        x.CodeOperator = @operator.Id;
                        u.AddDocument(x);
                        //     @operator.Documents.Add(x);
                    });
                  
                    Guid instanceId;
                    using (var xu = new ExternalAccessClass())
                        instanceId = xu.StartWorkflowValidationDeclaration(ConnectedUser.FullName, "", "", ConnectedUser.Id.ToString());
                    if (instanceId == null) throw new Exception("Workflow can't be started !!");
                    @operator.InstanceId = instanceId;

                    u.UpdateOperator(@operator);

                    receiptPath = GenerateDocuments.GenerateReceipt(@operator, Enumerations.OperatorTypes.RawMaterialDistributors);
                    var bytes = System.IO.File.ReadAllBytes(receiptPath);
                    try
                    {
                        u.SendNotificationRequiresValidation(ConnectedUser.FullName, Enumerations.OperatorTypes.RawMaterialDistributors, legalInformation.CompanyName, legalInformation.UnifiedIdentificationNumberOfCompany);
                        new EmailingClass().SendNotification_DemandeReceived(ConnectedUser.FullName, ConnectedUser.Email, bytes);
                    }
                    catch (Exception exMail)
                    {
                        Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                    }

                    Session[Enumerations.SessionKeywords.ReceiptPathToDownload.ToString()] = receiptPath;

                    ((MasterPage2)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessageDemand,Helpers.Enumerations.PopupImage.Success, "OK", "/../Accueil.aspx");
                }
             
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

        private void GetAddedStoreFromDeclaration_UC(Store store)
        {
        }

        private void GetUpdatedStoreFromDeclaration_UC(Store store)
        {
        }

        private void GetDeletedStoreFromDeclaration_UC(Store store)
        {
        }

        protected void chk_infos_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_infos.Checked /* && chk_consignes.Checked */)
            {
                LinkButton_SaveActivityDeclaration.Enabled = true;
             //   LinkButton_Enregistrer.Enabled = true;
            }
            else
            {
                LinkButton_SaveActivityDeclaration.Enabled = false;
             //   LinkButton_Enregistrer.Enabled = false;
            }
            updatePanel_Actions.Update();
        }

        protected void chk_consignes_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_infos.Checked  /* && chk_consignes.Checked */)
            {
                LinkButton_SaveActivityDeclaration.Enabled = true;
              //  LinkButton_Enregistrer.Enabled = true;
            }
            else
            {
                LinkButton_SaveActivityDeclaration.Enabled = false;
             //   LinkButton_Enregistrer.Enabled = false;
            }
            updatePanel_Actions.Update();
        }

        private void OnLanguageChange_Child(object sender, EventArgs e)
        {
            try
            {
                var DropDownList_Language = Master.FindControl("DropDownList_Language") as DropDownList;
                var lang = DropDownList_Language.SelectedValue;
                Master.Language = lang;
                Master.LoadStringMaster(lang);
                LoadString(lang);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_PreInit", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        private void LoadString(string lang)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo(lang);
            rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
            ci = Thread.CurrentThread.CurrentCulture;

            h_PageTitle1.InnerText = rm.GetString("h_PageTitle1", ci);
            hrefAccueil.InnerText = rm.GetString("hrefAccueil", ci);
            href2.InnerText = rm.GetString("href2", ci);
            href3.InnerText = rm.GetString("href3", ci);
            S2.InnerText = rm.GetString("S2", ci);
            href_tab1.InnerText = rm.GetString("href_tab1", ci);
            href_tab2.InnerText = rm.GetString("href_tab2", ci);
            href_tab3.InnerText = rm.GetString("href_tab3", ci);
            L9.InnerText = rm.GetString("L9", ci);
            L10.InnerText = rm.GetString("L10", ci);
            chk_infos.Text = rm.GetString("chk_infos", ci);
            S_SaveActivityDeclaration.InnerText = rm.GetString("S_SaveActivityDeclaration", ci);
            //----------y 20042024
            S_EnregistrerActivityDeclaration.InnerText = rm.GetString("S_EnregistrerActivityDeclaration", ci);
            //----------y 20042024
            S_Cancel.InnerText = rm.GetString("S_Cancel", ci);

            var lang1 = lang.Split('-');
            if (lang1[0] == "ar")
            {
                PageContent.Style.Add("direction", "rtl");
                ulBreadcrumb.Style.Add("direction", "rtl");
                ulBreadcrumb.Style.Add("float", "right");
                i_angle.Attributes.Add("class", "fa fa-angle-left");
                i_angle2.Attributes.Add("class", "fa fa-angle-left");
                divCaption.Style.Add("direction", "rtl");
                divCaption.Style.Add("float", "right");
                i_icon.Style.Add("float", "right");
                i_icon.Style.Add("margin-left", "5px");
                i_icon.Style.Add("margin-right", "0px");
                L9.Style.Add("direction", "rtl");
                L9.Style.Add("float", "right");
                L10.Style.Add("direction", "rtl");
                L10.Style.Add("float", "right");
            }
            else
            {
                PageContent.Style.Add("direction", "");
                ulBreadcrumb.Style.Add("direction", "");
                ulBreadcrumb.Style.Add("float", "");
                i_angle.Attributes.Add("class", "fa fa-angle-right");
                i_angle2.Attributes.Add("class", "fa fa-angle-right");
                divCaption.Style.Add("direction", "");
                divCaption.Style.Add("float", "");
                i_icon.Style.Add("float", "");
                i_icon.Style.Add("margin-left", "");
                i_icon.Style.Add("margin-right", "");
                L9.Style.Add("direction", "");
                L9.Style.Add("float", "");
                L10.Style.Add("direction", "");
                L10.Style.Add("float", "");
            }
            PopulateConsigne();
            DeclarationLegalInformations.LoadString(rm, ci, lang);
            DocumentsV2.LoadString(rm, ci, lang);

            // youssef 20042024 
            RefreshActivitesDeclarantes();
            //----------------------
        }
        public void RefreshActivitesDeclarantes()
        {
            using (var u = new UtilitiesClass())
            {
                CheckBoxList_ActivitesDeclarantes.Items.Clear();
                CheckBoxList_ActivitesDeclarantes.DataSource = u.GetActivitesDeclarantesByIdOperatorTypes(2);
                CheckBoxList_ActivitesDeclarantes.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName";
                CheckBoxList_ActivitesDeclarantes.DataValueField = "Id";
                CheckBoxList_ActivitesDeclarantes.DataBind();
            }
        }
        private void PopulateConsigne()
        {
            var value = HelperClass.getConsignesGenerales(Master.Language);
            if (!string.IsNullOrEmpty(value))
            {
                //// chk_consignes.Text = value;
                // //chk_consignes.Visible = true;
                LinkButton_SaveActivityDeclaration.Enabled = false;
        //        LinkButton_Enregistrer.Enabled = false;
            }
        }

        protected void LinkButton_Enregistrer_Click(object sender, EventArgs e)
        {

            try
            {
                //Page.Validate("ActivityDeclarationValidate");
                //if (!Page.IsValid) return;
                var receiptPath = string.Empty;
                using (var u = new UtilitiesClass())
                {
                    var @operator = new Operator
                    {
                        CodeOperatorType = (int)Enumerations.OperatorTypes.RawMaterialDistributors,
                        CodeDeclarant = ConnectedUser.Id,
                        CreatedDate = DateTime.Now,
                        Version = 0
                    };

                    // y 20042024
                    foreach (ListItem item in CheckBoxList_ActivitesDeclarantes.Items)
                    {
                        if (item.Selected)
                        {
                            var IdActivitesDeclarantes = int.Parse(item.Value);
                            var ActivitesDeclarantes = u.GetActivitesDeclarantes().Where(x => x.Id == IdActivitesDeclarantes).FirstOrDefault();
                            @operator.ActivitesDeclarantes.Add(ActivitesDeclarantes);
                        }
                    }

                    var legalInformation = DeclarationLegalInformations.getDeclarationFromUserControl();
                    var classificationDemande = DeclarationLegalInformations.GetClassificationDemande(out string motifdemande);

                 
                    @operator.CodeClassificationDemande = classificationDemande.Id;
                    @operator.MotifDemande = motifdemande;


                    var companyActivity = new CompanyActivity
                    {
                        //    y 20042024
                        PrimaryActivityOfCompany = "",// TextBox_PrimaryActivityOfCompany.Text.Trim()
                        SecondaryActivityOfCompany = !string.IsNullOrWhiteSpace(TextBox_SecondaryActivityOfCompany.Text) ? TextBox_SecondaryActivityOfCompany.Text : null
                    };

                    u.AddCompanyActivity(companyActivity);
                    @operator.CodeCompanyActivity = companyActivity.Id;

                    u.AddLegalInformation(legalInformation);
                    @operator.CodeLegalInformations = legalInformation.Id;

                    u.AddOperator(@operator);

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
                        x.CodeOperator = @operator.Id;
                        u.AddDocument(x);
                        //          @operator.Documents.Add(x);
                    });
                                       
                    Guid instanceId;
                    using (var xu = new ExternalAccessClass())
                        instanceId = xu.StartWorkflowEnregistrerDeclaration(ConnectedUser.FullName, "", "", ConnectedUser.Id.ToString());
                    if (instanceId == null) throw new Exception("Workflow can't be started !!");
                    @operator.InstanceId = instanceId;

                    u.UpdateOperator(@operator);

                    Response.Redirect("~/Accueil.aspx", true);
                }
              

              
              
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Enregistrer_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
    }
}