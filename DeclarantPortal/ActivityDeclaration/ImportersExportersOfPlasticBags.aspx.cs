using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using Utilities;
using Helpers;
using System.Configuration;
using System.IO;
using DeclarantPortal.UserControls;
using System.Web.Services;
using System.Threading;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace DeclarantPortal.ActivityDeclaration
{
    public partial class ImportersExportersOfPlasticBags : System.Web.UI.Page
    {
        ResourceManager rm;
        CultureInfo ci;
        public Declarant ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        public List<Store> ViewStateStores
        {
            get
            {
                if (ViewState["Stores"] == null) ViewState["Stores"] = new List<Store>();
                return ViewState["Stores"] as List<Store>;
            }
            set => ViewState["Stores"] = value;
        }

        public List<PlasticBagImportersActivity> PlasticBagImportersActivitiesViewState
        {
            get
            {
                if (ViewState["PlasticBagImportersActivitiesViewState"] == null) ViewState["PlasticBagImportersActivitiesViewState"] = new List<PlasticBagImportersActivity>();
                return ViewState["PlasticBagImportersActivitiesViewState"] as List<PlasticBagImportersActivity>;
            }
            set => ViewState["PlasticBagImportersActivitiesViewState"] = value;
        }

        public List<PlasticBagExportersActivity> PlasticBagExportersActivitiesViewState
        {
            get
            {
                if (ViewState["PlasticBagExportersActivitiesViewState"] == null) ViewState["PlasticBagExportersActivitiesViewState"] = new List<PlasticBagExportersActivity>();
                return ViewState["PlasticBagExportersActivitiesViewState"] as List<PlasticBagExportersActivity>;
            }
            set => ViewState["PlasticBagExportersActivitiesViewState"] = value;
        }

        public List<BagType> BagTypesViewState
        {
            get
            {
                if (ViewState["BagTypesViewState"] == null) ViewState["BagTypesViewState"] = new List<BagType>();
                return ViewState["BagTypesViewState"] as List<BagType>;
            }
            set => ViewState["BagTypesViewState"] = value;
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
                    DocumentsV2.CodeOperatorType = (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags;

                }

                DeclarationLegalInformations.ShowStores();
                DeclarationLegalInformations.HideFactories();

                DeclarationLegalInformations.GetAddedStoreFromLegalInformations_UC += new DeclarationLegalInformations.addedStoreControlDelegate(GetAddedStoreFromDeclaration_UC);
                DeclarationLegalInformations.GetUpdatedStoreFromLegalInformations_UC += new DeclarationLegalInformations.updatedStoreControlDelegate(GetUpdatedStoreFromDeclaration_UC);
                DeclarationLegalInformations.GetDeletedStoreFromLegalInformations_UC += new DeclarationLegalInformations.deletedStoreControlDelegate(GetDeletedStoreFromDeclaration_UC);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Init", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        private void GetAddedStoreFromDeclaration_UC(Store store)
        {
            ViewStateStores.Add(store);

            RefreshListOfExporterActivityStores();
            RefreshListOfIporterActivityStores();

            UpdatePanel_ImporterActivity.Update();
            UpdatePanel_ExporterActivity.Update();
        }

        private void GetUpdatedStoreFromDeclaration_UC(Store store)
        {

            ViewStateStores.First(x => x.Uiid == store.Uiid).Uiid = store.Uiid;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Id = store.Id;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Name = store.Name;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Headquarters = store.Headquarters;
            ViewStateStores.First(x => x.Uiid == store.Uiid).isPrincipal = store.isPrincipal;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Latitude = store.Latitude;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Longitude = store.Longitude;
            ViewStateStores.First(x => x.Uiid == store.Uiid).CodeRegion = store.CodeRegion;
            ViewStateStores.First(x => x.Uiid == store.Uiid).CodeProvince = store.CodeProvince;
            ViewStateStores.First(x => x.Uiid == store.Uiid).CodeCommune = store.CodeCommune;
            ViewStateStores.First(x => x.Uiid == store.Uiid).CodeLegalInformation = store.CodeLegalInformation;
            ViewStateStores.First(x => x.Uiid == store.Uiid).CompoundName = store.CompoundName;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Region = store.Region;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Province = store.Province;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Commune = store.Commune;

            ViewStateStores.ToList().OrderBy(x => x.Name);

            PlasticBagImportersActivitiesViewState.ToList().ForEach(x =>
            {
                var plasticBagImportersActivities = PlasticBagImportersActivitiesViewState.FirstOrDefault(a => a.Id == x.Id);
                PlasticBagImportersActivitiesViewState.Remove(plasticBagImportersActivities);
                PlasticBagImportersActivitiesViewState.Add(new PlasticBagImportersActivity
                {
                    CodeCompanyActivity = x.CodeCompanyActivity,
                    CodeStore = x.CodeStore,
                    CodeBagType = x.CodeBagType,
                    CodeUsage = x.CodeUsage,
                    Store = new Store { CompoundName = store.Name + " [ " + store.Region.Name + " | " + store.Province.Name + " | " + store.Commune.Name + " ]" },
                    BagType = new BagType { CompoundName = x.BagType.CompoundName },
                    Usage = new Usage { CompoundName = x.Usage.CompoundName },
                });
            }
            );

            PlasticBagExportersActivitiesViewState.ToList().ForEach(x =>
            {
                var plasticBagExportersActivities = PlasticBagExportersActivitiesViewState.FirstOrDefault(a => a.Id == x.Id);
                PlasticBagExportersActivitiesViewState.Remove(plasticBagExportersActivities);
                PlasticBagExportersActivitiesViewState.Add(new PlasticBagExportersActivity
                {
                    CodeCompanyActivity = x.CodeCompanyActivity,
                    CodeStore = x.CodeStore,
                    CodeBagType = x.CodeBagType,
                    CodeSourceSupplyOfPBags = x.CodeSourceSupplyOfPBags,
                    Store = new Store { CompoundName = store.Name + " [ " + store.Region.Name + " | " + store.Province.Name + " | " + store.Commune.Name + " ]" },
                    BagType = new BagType { CompoundName = x.BagType.CompoundName },
                    SourceSupplyOfPBag = new SourceSupplyOfPBag { CompoundName = x.SourceSupplyOfPBag.CompoundName },
                });
            }
            );

            RefreshImporterActivity();
            RefreshExporterActivity();

            RefreshListOfExporterActivityStores();
            RefreshListOfIporterActivityStores();

            UpdatePanel_ImporterActivity.Update();
            UpdatePanel_ExporterActivity.Update();
        }

        private void GetDeletedStoreFromDeclaration_UC(Store store)
        {
            var storeToDelete = ViewStateStores.FirstOrDefault(x => x.Uiid == store.Uiid);
            ViewStateStores.Remove(storeToDelete);

            PlasticBagImportersActivitiesViewState.ToList().ForEach(x =>
            {
                var plasticBagImportersActivitieToDelete = PlasticBagImportersActivitiesViewState.FirstOrDefault(a => a.CodeStore == store.Uiid);
                PlasticBagImportersActivitiesViewState.Remove(plasticBagImportersActivitieToDelete);
            }
            );

            PlasticBagExportersActivitiesViewState.ToList().ForEach(x =>
            {
                var plasticBagExportersActivitieToDelete = PlasticBagExportersActivitiesViewState.FirstOrDefault(a => a.CodeStore == store.Uiid);
                PlasticBagExportersActivitiesViewState.Remove(plasticBagExportersActivitieToDelete);
            }
            );

            RefreshImporterActivity();
            RefreshExporterActivity();

            RefreshListOfExporterActivityStores();
            RefreshListOfIporterActivityStores();

            if (CheckBox_IsImporter.Checked)
            {
                UpdatePanel_ImporterActivity.Update();
            }

            if (CheckBox_IsExporter.Checked)
            {
                UpdatePanel_ExporterActivity.Update();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Page.IsPostBack) return;
                if (!IsPostBack)
                {

                }
                LoadString(Master.Language);
                //Populate();
                //RefreshImporterActivity();
                //RefreshExporterActivity();

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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
                        CodeOperatorType = (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags,
                        CodeDeclarant = ConnectedUser.Id,
                        CreatedDate = DateTime.Now,
                        IsImporter = CheckBox_IsImporter.Checked,
                        IsExporter = CheckBox_IsExporter.Checked,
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
                                                        

                    if (CheckBox_IsImporter.Checked)
                        foreach (var item in PlasticBagImportersActivitiesViewState)
                        {
                            var x = new PlasticBagImportersActivity { CodeUsage = item.CodeUsage };

                            var bagType = BagTypesViewState.FirstOrDefault(a => a.Uiid == item.CodeBagType);

                            if (!bagType.IsFromUi)
                            {
                                x.CodeBagType = bagType.Id;
                            }
                            else
                            {
                                var bt = new BagType { Name = bagType.Name, ArabicName = bagType.ArabicName, IsActif = true, Uiid = bagType.Uiid };
                                bt = u.AddBagType(bt);
                                x.CodeBagType = bt.Id;

                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).Id = bt.Id;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).Uiid = bt.Uiid;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).Name = bt.Name;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).IsActif = true;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).CompoundName = bt.CompoundName;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).IsFromUi = false;
                            }

                            x.Store = legalInformation.Stores.First(a => a.Uiid == item.CodeStore);

                            companyActivity.PlasticBagImportersActivities.Add(x);
                        }

                    if (CheckBox_IsExporter.Checked)
                        foreach (var item in PlasticBagExportersActivitiesViewState)
                        {
                            var x = new PlasticBagExportersActivity { CodeSourceSupplyOfPBags = item.CodeSourceSupplyOfPBags };

                            var bagType = BagTypesViewState.FirstOrDefault(a => a.Uiid == item.CodeBagType);

                            if (!bagType.IsFromUi)
                            {
                                x.CodeBagType = bagType.Id;
                            }
                            else
                            {
                                var bt = new BagType { Name = bagType.Name, ArabicName = bagType.ArabicName, IsActif = false, Uiid = bagType.Uiid };
                                bt = u.AddBagType(bt);
                                x.CodeBagType = bt.Id;

                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).Id = bt.Id;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).Uiid = bt.Uiid;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).Name = bt.Name;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).IsActif = true;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).CompoundName = bt.CompoundName;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).IsFromUi = false;
                            }

                            x.Store = legalInformation.Stores.First(a => a.Uiid == item.CodeStore);

                            companyActivity.PlasticBagExportersActivities.Add(x);
                        }
                                      

                    Guid instanceId;
                    using (var xu = new ExternalAccessClass())
                        instanceId = xu.StartWorkflowValidationDeclaration(ConnectedUser.FullName, "", "", ConnectedUser.Id.ToString());
                    if (instanceId == null) throw new Exception("Workflow can't be started !!");
                    @operator.InstanceId = instanceId;

                    u.UpdateOperator(@operator);

                    receiptPath = GenerateDocuments.GenerateReceipt(@operator, Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags);
                    var bytes = System.IO.File.ReadAllBytes(receiptPath);

                    try
                    {
                        u.SendNotificationRequiresValidation(ConnectedUser.FullName, Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags, legalInformation.CompanyName, legalInformation.UnifiedIdentificationNumberOfCompany);
                        new EmailingClass().SendNotification_DemandeReceived(ConnectedUser.FullName, ConnectedUser.Email, bytes);
                    }
                    catch (Exception exMail)
                    {
                        Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                    }
                }

                Session[Enumerations.SessionKeywords.ReceiptPathToDownload.ToString()] = receiptPath;

                ((MasterPage2)this.Page.Master)?.ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessageDemand,
                    Helpers.Enumerations.PopupImage.Success, "OK", "/../Accueil.aspx");
              
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_SaveActivityDeclaration_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_ImporterActivity_Click(object sender, EventArgs e)
        {
            Page.Validate("AddImporterActivity");
            if (!Page.IsValid) return;
            try
            {
                var activity = new PlasticBagImportersActivity
                {
                    CodeBagType = int.Parse(DropDownList_BagTypes_Importer.SelectedValue),
                    CodeStore = int.Parse(DropDownList_ImporterActivityStore.SelectedValue),
                    CodeUsage = int.Parse(DropDownList_Usage_Importer.SelectedValue),
                    Store = new Store
                    {
                        Uiid = int.Parse(DropDownList_ImporterActivityStore.SelectedValue),
                        CompoundName = DropDownList_ImporterActivityStore.SelectedItem.ToString(),
                    },
                    BagType = new BagType { CompoundName = DropDownList_BagTypes_Importer.SelectedItem.Text },
                    Usage = new Usage { CompoundName = DropDownList_Usage_Importer.SelectedItem.Text }
                };

                PlasticBagImportersActivitiesViewState.Add(activity);
                RefreshImporterActivity();
                ClearFormImporterActivity();
                var id = "tab_1_1_2";
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ImporterActivity_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_ImporterActivity_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteActivity", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rowIndex = Convert.ToInt32(e.CommandArgument);
                    PlasticBagImportersActivitiesViewState.RemoveAt(rowIndex);
                    RefreshImporterActivity();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_ImporterActivity_RowCommand", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_ExorterActivity_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteActivity", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rowIndex = Convert.ToInt32(e.CommandArgument);
                    PlasticBagExportersActivitiesViewState.RemoveAt(rowIndex);
                    RefreshExporterActivity();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_ExorterActivity_RowCommand", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_ExporterActivity_Click(object sender, EventArgs e)
        {
            Page.Validate("AddExporterActivity");
            if (!Page.IsValid) return;
            try
            {

                var activity = new PlasticBagExportersActivity
                {
                    CodeBagType = int.Parse(DropDownList_BagTypes_Exporter.SelectedValue),
                    CodeStore = int.Parse(DropDownList_ExporterActivityStore.SelectedValue),
                    CodeSourceSupplyOfPBags = int.Parse(DropDownList_SourceSupplyOfPBags.SelectedValue),
                    Store = new Store
                    {
                        Uiid = int.Parse(DropDownList_ExporterActivityStore.SelectedValue),
                        CompoundName = DropDownList_ExporterActivityStore.SelectedItem.ToString(),
                    },
                    BagType = new BagType { CompoundName = DropDownList_BagTypes_Exporter.SelectedItem.Text },
                    SourceSupplyOfPBag = new SourceSupplyOfPBag { CompoundName = DropDownList_SourceSupplyOfPBags.SelectedItem.Text }
                };

                PlasticBagExportersActivitiesViewState.Add(activity);
                ClearFormExporterActivity();
                RefreshExporterActivity();
                var id = "tab_1_1_2";
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ExporterActivity_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void CheckBox_IsImporter_CheckedChanged(object sender, EventArgs e)
        {
            div_ImporterActivity.Visible = CheckBox_IsImporter.Checked;
            UpdatePanel_ImporterActivity.Update();
        }

        protected void CheckBox_IsExporter_CheckedChanged(object sender, EventArgs e)
        {
            div_ExporterActivity.Visible = CheckBox_IsExporter.Checked;
            UpdatePanel_ExporterActivity.Update();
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

        protected void LinkButton_AddImporterBagType_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("AddImporterBagType");
                if (Page.IsValid)
                {
                    var bagTpe = new BagType
                    {
                        // Id = BagTypesViewState.Select(x => x.Id).Max() + 1,
                        Uiid = BagTypesViewState == null || BagTypesViewState.Count == 0 ? 1 : BagTypesViewState.Select(x => x.Uiid).DefaultIfEmpty().Max() + 1,
                        Name = TextBox_ImporterFrName.Text.Trim(),
                        ArabicName = TextBox_ImporterArName.Text.Trim(),
                        IsFromUi = true
                    };

                    BagTypesViewState.Add(bagTpe);
                    BagTypesViewState.OrderBy(x => x.Name);
                    RefreshBagTypeLists();
                    UpdatePanel_ImporterActivity.Update();
                    UpdatePanel_ExporterActivity.Update();

                    var id = "tab_1_1_2";
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddBagTypesImporterModal();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddBagType_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void CustomValidatorBagTypesImporter_Uniqueness_ServerValidate(object source, ServerValidateEventArgs args)
        {
            var name = TextBox_ImporterFrName.Text;

            var item = BagTypesViewState.FirstOrDefault(x => x.Name.Trim().ToUpper().Equals(name.Trim().ToUpper()));
            args.IsValid = item == null;
        }

        protected void LinkButton_AddExporterBagType_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("AddExporterBagType");
                if (Page.IsValid)
                {
                    var bagTpe = new BagType
                    {
                        // Id = BagTypesViewState.Select(x => x.Id).Max() + 1,
                        Uiid = BagTypesViewState == null || BagTypesViewState.Count == 0 ? 1 : BagTypesViewState.Select(x => x.Uiid).DefaultIfEmpty().Max() + 1,
                        Name = TextBox_ExporterFrName.Text.Trim(),
                        ArabicName = TextBox_ExporterArName.Text.Trim(),
                        IsFromUi = true
                    };

                    BagTypesViewState.Add(bagTpe);
                    BagTypesViewState.OrderBy(x => x.Name);
                    RefreshBagTypeLists();
                    UpdatePanel_ImporterActivity.Update();
                    UpdatePanel_ExporterActivity.Update();

                    var id = "tab_1_1_2";
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddBagTypesExporterModal();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddBagType2_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void CustomValidatorBagTypesExporter_Uniqueness_ServerValidate(object source, ServerValidateEventArgs args)
        {
            var name = TextBox_ExporterFrName.Text;

            var item = BagTypesViewState.FirstOrDefault(x => x.Name.Trim().ToUpper().Equals(name.Trim().ToUpper()));
            args.IsValid = item == null;
        }

        public void RefreshImporterActivity()
        {
            GridView_ImporterActivity.DataSource = PlasticBagImportersActivitiesViewState;
            GridView_ImporterActivity.DataBind();
        }

        public void RefreshExporterActivity()
        {
            GridView_ExorterActivity.DataSource = PlasticBagExportersActivitiesViewState;
            GridView_ExorterActivity.DataBind();
        }

        public void ClearFormImporterActivity()
        {
            DropDownList_BagTypes_Importer.ClearSelection();
            DropDownList_ImporterActivityStore.ClearSelection();
            DropDownList_Usage_Importer.ClearSelection();
        }

        public void ClearFormExporterActivity()
        {
            DropDownList_BagTypes_Exporter.ClearSelection();
            DropDownList_ExporterActivityStore.ClearSelection();
            DropDownList_SourceSupplyOfPBags.ClearSelection();
        }

        public void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var bagTypes = u.GetBagTypes();
                BagTypesViewState = bagTypes;

                RefreshBagTypeLists();

                var usages = u.GetUsages();
                DropDownList_Usage_Importer.DataSource = usages;
                DropDownList_Usage_Importer.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
                DropDownList_Usage_Importer.DataValueField = "ID";
                DropDownList_Usage_Importer.DataBind();
                if ((Master.Language == "fr-FR"))
                    DropDownList_Usage_Importer.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
                else
                    DropDownList_Usage_Importer.Items.Insert(0, new ListItem("--إختر--", "-1"));

                var sources = u.GetSourceSupplyOfPBags();
                DropDownList_SourceSupplyOfPBags.DataSource = sources;
                DropDownList_SourceSupplyOfPBags.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
                DropDownList_SourceSupplyOfPBags.DataValueField = "ID";
                DropDownList_SourceSupplyOfPBags.DataBind();
                if ((Master.Language == "fr-FR"))
                    DropDownList_SourceSupplyOfPBags.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
                else
                    DropDownList_SourceSupplyOfPBags.Items.Insert(0, new ListItem("--إختر--", "-1"));

                RefreshListOfExporterActivityStores();
                RefreshListOfIporterActivityStores();
            }
        }

        public void RefreshBagTypeLists()
        {
            DropDownList_BagTypes_Importer.Items.Clear();
            DropDownList_BagTypes_Importer.DataSource = BagTypesViewState;
            DropDownList_BagTypes_Importer.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
            DropDownList_BagTypes_Importer.DataValueField = "UIID";
            DropDownList_BagTypes_Importer.DataBind();
            if ((Master.Language == "fr-FR"))
                DropDownList_BagTypes_Importer.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
            else
                DropDownList_BagTypes_Importer.Items.Insert(0, new ListItem("--إختر--", "-1"));
            //DropDownList_BagTypes_Importer.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));

            DropDownList_BagTypes_Exporter.Items.Clear();
            DropDownList_BagTypes_Exporter.DataSource = BagTypesViewState;
            DropDownList_BagTypes_Exporter.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
            DropDownList_BagTypes_Exporter.DataValueField = "UIID";
            DropDownList_BagTypes_Exporter.DataBind();
            if ((Master.Language == "fr-FR"))
                DropDownList_BagTypes_Exporter.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
            else
                DropDownList_BagTypes_Exporter.Items.Insert(0, new ListItem("--إختر--", "-1"));
            //DropDownList_BagTypes_Exporter.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));
        }

        public void RefreshListOfExporterActivityStores()
        {
            DropDownList_ExporterActivityStore.Items.Clear();
            DropDownList_ExporterActivityStore.DataSource = ViewStateStores;
            DropDownList_ExporterActivityStore.DataTextField = "CompoundName";
            DropDownList_ExporterActivityStore.DataValueField = "UIID";
            DropDownList_ExporterActivityStore.DataBind();
            if ((Master.Language == "fr-FR"))
                DropDownList_ExporterActivityStore.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
            else
                DropDownList_ExporterActivityStore.Items.Insert(0, new ListItem("--إختر--", "-1"));
        }

        public void RefreshListOfIporterActivityStores()
        {
            DropDownList_ImporterActivityStore.Items.Clear();
            DropDownList_ImporterActivityStore.DataSource = ViewStateStores;
            DropDownList_ImporterActivityStore.DataTextField = "CompoundName";
            DropDownList_ImporterActivityStore.DataValueField = "UIID";
            DropDownList_ImporterActivityStore.DataBind();
            if ((Master.Language == "fr-FR"))
                DropDownList_ImporterActivityStore.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
            else
                DropDownList_ImporterActivityStore.Items.Insert(0, new ListItem("--إختر--", "-1"));
            //DropDownList_ImporterActivityStore.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));
        }

        protected void chk_infos_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_infos.Checked /* && chk_consignes.Checked */)
            {
                LinkButton_SaveActivityDeclaration.Enabled = true;
              //  LinkButton_Enregistrer.Enabled = true;
            }
            else
            {
                LinkButton_SaveActivityDeclaration.Enabled = false;
               // LinkButton_Enregistrer.Enabled = false;
            }

            updatePanel_Actions.Update();
        }

        protected void chk_consignes_CheckedChanged(object sender, EventArgs e)
        {
            if (/* chk_consignes.Checked && */ chk_infos.Checked)
            {
                LinkButton_SaveActivityDeclaration.Enabled = true;
              //  LinkButton_Enregistrer.Enabled = true;
            }
            else
            {
                LinkButton_SaveActivityDeclaration.Enabled = false;
               // LinkButton_Enregistrer.Enabled = false;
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
            href3.InnerText = rm.GetString("Master_a56", ci);
            S2.InnerText = rm.GetString("Master_a56", ci);
            href_tab1.InnerText = rm.GetString("href_tab1", ci);
            href_tab2.InnerText = rm.GetString("href_tab2", ci);
            href_tab3.InnerText = rm.GetString("href_tab3", ci);

            L9.InnerText = rm.GetString("L9", ci);
            L10.InnerText = rm.GetString("L10", ci);
            s_CV_ImporterExporter_FV.InnerText = rm.GetString("s_CV_ImporterExporter_FV", ci);
            L_Categorie.InnerText = rm.GetString("L_Categorie", ci);
            s_Importer.InnerText = rm.GetString("s_Importer", ci);
            S_Exporter.InnerText = rm.GetString("S_Exporter", ci);
            S_SaveActivityDeclaration.InnerText = rm.GetString("S_SaveActivityDeclaration", ci);
            //----------y 20042024
            S_EnregistrerActivityDeclaration.InnerText = rm.GetString("S_EnregistrerActivityDeclaration", ci);
            //----------y 20042024
            S_Cancel.InnerText = rm.GetString("S_Cancel", ci);
            chk_infos.Text = rm.GetString("chk_infos", ci);
            S_ImpoSac.InnerText = rm.GetString("S_ImpoSac", ci);
            GridView_ImporterActivity.EmptyDataText = rm.GetString("G1", ci);
            GridView_ImporterActivity.Columns[0].HeaderText = rm.GetString("GridView_ImporterActivity_0", ci);
            GridView_ImporterActivity.Columns[1].HeaderText = rm.GetString("GridView_ImporterActivity_1", ci);
            GridView_ImporterActivity.Columns[2].HeaderText = rm.GetString("GridView_ImporterActivity_2", ci);
            GridView_ImporterActivity.Columns[3].HeaderText = rm.GetString("GridView_ImporterActivity_3", ci);
            for (var i = 0; i < GridView_ImporterActivity.Rows.Count; i++)
            {
                var l = GridView_ImporterActivity.Rows[i].FindControl("LinkButton_DeleteDocument") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("LinkButton_Delete", ci));
                }
            }
            L47.InnerText = rm.GetString("L47", ci);
            L48.InnerText = rm.GetString("L48", ci);
            L49.InnerText = rm.GetString("L49", ci);
            LinkButton_AddBagTypes.Attributes.Add("title", rm.GetString("LinkButton_AddBagTypes", ci));
            S_note.InnerText = rm.GetString("S_note", ci);
            s_ajouter.InnerText = rm.GetString("s_ajouter", ci);
            s_BR.InnerText = rm.GetString("s_BR", ci);
            S27.InnerText = rm.GetString("S27", ci);
            L50.InnerText = rm.GetString("L50", ci);
            S29.InnerText = rm.GetString("S29", ci);
            L51.InnerText = rm.GetString("L51", ci);
            S_Cancel2.InnerText = rm.GetString("S_Cancel", ci);
            S_save.InnerText = rm.GetString("S17", ci);
            S30.InnerText = rm.GetString("S30", ci);
            GridView_ExorterActivity.EmptyDataText = rm.GetString("G1", ci);
            GridView_ExorterActivity.Columns[0].HeaderText = rm.GetString("GridView_ExorterActivity_0", ci);
            GridView_ExorterActivity.Columns[1].HeaderText = rm.GetString("GridView_ExorterActivity_1", ci);
            GridView_ExorterActivity.Columns[2].HeaderText = rm.GetString("GridView_ExorterActivity_2", ci);
            GridView_ExorterActivity.Columns[3].HeaderText = rm.GetString("GridView_ImporterActivity_3", ci);
            for (var i = 0; i < GridView_ExorterActivity.Rows.Count; i++)
            {
                var l = GridView_ExorterActivity.Rows[i].FindControl("LinkButton_DeleteActivity") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("LinkButton_Delete", ci));
                }
            }
            L52.InnerText = rm.GetString("L52", ci);
            L53.InnerText = rm.GetString("L53", ci);
            L54.InnerText = rm.GetString("L54", ci);
            LinkButton_AddBagTypesExporter.Attributes.Add("title", rm.GetString("LinkButton_AddBagTypes", ci));
            Span1.InnerText = rm.GetString("S_note", ci);
            Span2.InnerText = rm.GetString("s_ajouter", ci);
            Span3.InnerText = rm.GetString("s_BR", ci);
            LinkButton_ExporterActivity.Attributes.Add("title", rm.GetString("LinkButton_ExporterActivity", ci));
            LinkButton_ImporterActivity.Attributes.Add("title", rm.GetString("LinkButton_ExporterActivity", ci));
            S32.InnerText = rm.GetString("S32", ci);
            L55.InnerText = rm.GetString("L55", ci);
            S33.InnerText = rm.GetString("S33", ci);
            L56.InnerText = rm.GetString("L56", ci);
            S_Cancel3.InnerText = rm.GetString("S_Cancel", ci);
            S_save2.InnerText = rm.GetString("S17", ci);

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

                L_Categorie.Style.Add("float", "right");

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

                L_Categorie.Style.Add("float", "");

                L9.Style.Add("direction", "");
                L9.Style.Add("float", "");
                L10.Style.Add("direction", "");
                L10.Style.Add("float", "");
            }

            DeclarationLegalInformations.LoadString(rm, ci, lang);
            DocumentsV2.LoadString(rm, ci, lang);
            PopulateConsigne();
            Populate();
            RefreshImporterActivity();
            RefreshExporterActivity();

            // youssef 20042024 
            RefreshActivitesDeclarantes();
            //----------------------
        }
        public void RefreshActivitesDeclarantes()
        {
            using (var u = new UtilitiesClass())
            {
                CheckBoxList_ActivitesDeclarantes.Items.Clear();
                CheckBoxList_ActivitesDeclarantes.DataSource = u.GetActivitesDeclarantesByIdOperatorTypes(4);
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
               // chk_consignes.Text = value;
                //chk_consignes.Visible = true;
                LinkButton_SaveActivityDeclaration.Enabled = false;
         //       LinkButton_Enregistrer.Enabled = false;
            }
        }

        protected void GridView_ImporterActivity_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo(Master.Language);
                var rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
                var ci = Thread.CurrentThread.CurrentCulture;
                var l = e.Row.FindControl("LinkButton_DeleteDocument") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("LinkButton_Delete", ci));
                }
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
                        CodeOperatorType = (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags,
                        CodeDeclarant = ConnectedUser.Id,
                        CreatedDate = DateTime.Now,
                        IsImporter = CheckBox_IsImporter.Checked,
                        IsExporter = CheckBox_IsExporter.Checked,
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

                    if (CheckBox_IsImporter.Checked)
                        foreach (var item in PlasticBagImportersActivitiesViewState)
                        {
                            var x = new PlasticBagImportersActivity { CodeUsage = item.CodeUsage };

                            var bagType = BagTypesViewState.FirstOrDefault(a => a.Uiid == item.CodeBagType);

                            if (!bagType.IsFromUi)
                            {
                                x.CodeBagType = bagType.Id;
                            }
                            else
                            {
                                var bt = new BagType { Name = bagType.Name, ArabicName = bagType.ArabicName, IsActif = true, Uiid = bagType.Uiid };
                                bt = u.AddBagType(bt);
                                x.CodeBagType = bt.Id;

                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).Id = bt.Id;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).Uiid = bt.Uiid;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).Name = bt.Name;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).IsActif = true;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).CompoundName = bt.CompoundName;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).IsFromUi = false;
                            }

                            x.Store = legalInformation.Stores.First(a => a.Uiid == item.CodeStore);

                            companyActivity.PlasticBagImportersActivities.Add(x);
                        }

                    if (CheckBox_IsExporter.Checked)
                        foreach (var item in PlasticBagExportersActivitiesViewState)
                        {
                            var x = new PlasticBagExportersActivity { CodeSourceSupplyOfPBags = item.CodeSourceSupplyOfPBags };

                            var bagType = BagTypesViewState.FirstOrDefault(a => a.Uiid == item.CodeBagType);

                            if (!bagType.IsFromUi)
                            {
                                x.CodeBagType = bagType.Id;
                            }
                            else
                            {
                                var bt = new BagType { Name = bagType.Name, ArabicName = bagType.ArabicName, IsActif = false, Uiid = bagType.Uiid };
                                bt = u.AddBagType(bt);
                                x.CodeBagType = bt.Id;

                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).Id = bt.Id;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).Uiid = bt.Uiid;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).Name = bt.Name;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).IsActif = true;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).CompoundName = bt.CompoundName;
                                BagTypesViewState.First(a => a.Uiid == item.CodeBagType).IsFromUi = false;
                            }

                            x.Store = legalInformation.Stores.First(a => a.Uiid == item.CodeStore);

                            companyActivity.PlasticBagExportersActivities.Add(x);
                        }
                                       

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