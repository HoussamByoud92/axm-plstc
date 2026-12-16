using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime.Remoting.Contexts;
using System.Threading;
using System.Transactions;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using Helpers;
using Utilities;
using Utilities.WorkflowServiceReference;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace DeclarantPortal.ActivityDeclaration
{
    public partial class ImportersExportersOfPlasticBagsDetail : Page
    {
        private int? resolvedDeclarationId;

        protected override void OnPreInit(EventArgs e)
        {
            if (ConnectedUser == null) throw new System.Web.HttpException(403, "Acces refuse.");
            Guid publicId;
            if (!Guid.TryParseExact(Request.QueryString["Id"], "D", out publicId) || publicId == Guid.Empty)
                throw new System.Web.HttpException(404, "Ressource introuvable.");
            using (var db = new DataAccessClass())
                resolvedDeclarationId = db.ResolveOwnedPublicId(publicId, ConnectedUser.Id, false);
            if (!resolvedDeclarationId.HasValue) throw new System.Web.HttpException(404, "Ressource introuvable.");
            int id = resolvedDeclarationId.Value;
            using (var u = new UtilitiesClass())
            {
                var resource = u.GetOperatorByIdY(id);
                if (resource == null || resource.CodeDeclarant != ConnectedUser.Id || resource.CodeOperatorType != (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags)
                    throw new System.Web.HttpException(404, "Ressource introuvable.");
            }
            base.OnPreInit(e);
        }

        public int? CurrentDeclarationId
        {
            get
            {
                return resolvedDeclarationId;
            }
        }

        public bool? ForUpdate
        {
            get
            {
                if (Request.QueryString["ForUpdate"] == null || string.IsNullOrWhiteSpace(Request.QueryString["ForUpdate"])
                                                             || !bool.TryParse(Request.QueryString["ForUpdate"], out var @bool)) return null;
                return @bool;
            }
        }

        public bool? ForView
        {
            get
            {
                if (Request.QueryString["ForView"] == null || string.IsNullOrWhiteSpace(Request.QueryString["ForView"])
                                                           || !bool.TryParse(Request.QueryString["ForView"], out var @bool)) return null;
                return @bool;
            }
        }

        public Declarant ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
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

        public List<Store> ViewStateStores
        {
            get
            {
                if (ViewState["Stores"] == null) ViewState["Stores"] = new List<Store>();
                return ViewState["Stores"] as List<Store>;
            }
            set => ViewState["Stores"] = value;
        }
        protected override void InitializeCulture()
        {
            CultureInfo ci = new CultureInfo(Session["Lang"] != null ? Session["Lang"].ToString() : "fr-FR", false);
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;
            base.InitializeCulture();
        }
        protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    if (ForUpdate.HasValue && ForUpdate.Value)
                    {
                        ThirdA.InnerText = "Modification";
                        div_UpdateButton.Visible = true;
                    }
                    if (ForView.HasValue && ForView.Value)
                    {
                        ThirdA.InnerText = "Détails";
                    }
                    if (ForUpdate.HasValue && ForUpdate.Value || ForView.HasValue && ForView.Value)
                    {
                        liTraitement.Visible = false;
                        tab_1_1_1.Visible = false;
                        const string id = "tab_1_1_2";

                        SecondA.InnerText = "Recherche";
                        SecondA.Attributes.Add("href", "../Search.aspx");

                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                    }


                    //var value = HelperClass.getConsignesGenerales();
                    //if (!string.IsNullOrEmpty(value) && ForUpdate.HasValue && ForUpdate.Value)
                    //{
                    //    chk_consignes.Text = value;
                    //    chk_consignes.Visible = true;
                    //    LinkButton_SaveActivityDeclaration.Enabled = false;
                    //}

                    //----------------youssef
                    ResourceManager rm;
                    CultureInfo ci;
                    Thread.CurrentThread.CurrentCulture = new CultureInfo(Master.Language);
                    rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
                    ci = Thread.CurrentThread.CurrentCulture;
                    DeclarationLegalInformations.LoadString(rm, ci, Master.Language);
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
                ((MasterPage2)Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Page.IsPostBack) return;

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

                if (!CurrentDeclarationId.HasValue) throw new Exception("No Code Declaration was found in URL !");
                using (var u = new UtilitiesClass())
                {
                    RefreshActivitesDeclarantes();

                    var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                    if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");
                    if (@operator.CodeDeclarant != ConnectedUser.Id)
                        Response.Redirect("~/UnauthorizedAction.aspx", true);

                    DeclarationLegalInformations.ForEdit = true;
                    DeclarationLegalInformations.CurrentLegalInformation = @operator.LegalInformation;
                    if ((!ForUpdate.HasValue || !ForUpdate.Value) && (!ForView.HasValue || !ForView.Value))
                        ReturnReason.InnerText = u.GetComment(@operator.InstanceId.ToString(), "Correction");

                    // youssef 20042024 
                    if (Request["Save"] != null)
                    {
                        AfficheCommentaire.Visible = false;
                        LinkButton_SaveData.Visible = true;
                    }
                    else
                    {
                        ReturnReason.InnerText = u.GetComment(@operator.InstanceId.ToString(), "Correction");
                    }

                    //TextBox_PrimaryActivityOfCompany.Text = @operator.CompanyActivity.PrimaryActivityOfCompany;
                    TextBox_SecondaryActivityOfCompany.Text = @operator.CompanyActivity.SecondaryActivityOfCompany;
                    DocumentsV2.DocumentsViewState = @operator.Documents.ToList();
                    if (@operator.IsImporter.HasValue && @operator.IsImporter.Value)
                    {
                        CheckBox_IsImporter.Checked = true;
                        div_ImporterActivity.Visible = true;
                        @operator.LegalInformation.Stores.ToList().ForEach(x =>
                            ViewStateStores.Add(new Store
                            {
                                Uiid = x.Id,
                                Name = x.Name,
                                Headquarters = x.Headquarters,
                                isPrincipal = x.isPrincipal,
                                Longitude = x.Longitude,
                                Latitude = x.Latitude,
                                CodeRegion = x.CodeRegion,
                                CodeProvince = x.CodeProvince,
                                CodeCommune = x.CodeCommune,
                                Region = x.Region,
                                Province = x.Province,
                                Commune = x.Commune
                            })
                        );

                        var importerActivities = @operator.CompanyActivity.PlasticBagImportersActivities;
                        if (importerActivities != null && importerActivities.Count > 0)
                        {
                            importerActivities.ToList().ForEach(x => PlasticBagImportersActivitiesViewState.Add(x));
                        }
                    }
                    if (@operator.IsExporter.HasValue && @operator.IsExporter.Value)
                    {
                        CheckBox_IsExporter.Checked = true;
                        div_ExporterActivity.Visible = true;
                        var importerActivities = @operator.CompanyActivity.PlasticBagExportersActivities;
                        if (importerActivities != null && importerActivities.Count > 0)
                        {
                            importerActivities.ToList().ForEach(x => PlasticBagExportersActivitiesViewState.Add(x));
                        }
                    }
                }
                DocumentsV2.CodeOperatorType = (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags;

                Populate();

                RefreshImporterActivity();
                RefreshExporterActivity();

                if (ForView.HasValue && ForView.Value) // if (!ForView.HasValue || !ForView.Value) return;
                {
                    DeclarationLegalInformations.ForView = true;
                    DocumentsV2.ForView = true;
                    CheckBox_IsImporter.Enabled = false;
                    CheckBox_IsExporter.Enabled = false;
                    CheckBoxList_ActivitesDeclarantes.Enabled = false;
                    TextBox_SecondaryActivityOfCompany.ReadOnly = true;
                    GridView_ImporterActivity.Columns[2].Visible = false;
                    div_AddImporterActivity.Visible = false;
                    GridView_ExorterActivity.Columns[2].Visible = false;
                    div_AddExporterActivity.Visible = false;
                    //chk_consignes.Visible = false;
                    chk_infos.Visible = false;
                }
                if (Literal3.Text.Equals("Correction") && !ForView.HasValue && !ForUpdate.HasValue) // if (ThirdA.InnerText.Equals("Correction") && !ForView.HasValue && !ForUpdate.HasValue)
                {
                    DeclarationLegalInformations.ForCorrection = true;
                }
                PopulateConsigne();

                //---------------30052024
                Thread.CurrentThread.CurrentCulture = new CultureInfo(Master.Language);
                var rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
                var ci = Thread.CurrentThread.CurrentCulture;
                DocumentsV2.LoadString(rm, ci, Master.Language);
               
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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

            if (!CurrentDeclarationId.HasValue) throw new Exception("No Code Declaration was found in URL !");
            try
            {
                using (var u = new UtilitiesClass())
                {
                    var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                    if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");
                    @operator.ActivitesDeclarantes.ToList().ForEach(p =>
                    {
                       if(CheckBoxList_ActivitesDeclarantes.Items.FindByValue(p.Id.ToString())!=null) CheckBoxList_ActivitesDeclarantes.Items.FindByValue(p.Id.ToString()).Selected = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "RefreshActivitesDeclarantes", ex);

            }
        }
        protected void LinkButton_Validate_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("ActivityDeclarationValidate");
                if (!Page.IsValid) return;

                using (var u = new UtilitiesClass())
                {                
                    {
                        var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                        if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");

                        // y 20042024
                        @operator.ActivitesDeclarantes.Clear();
                        foreach (ListItem item in CheckBoxList_ActivitesDeclarantes.Items)
                        {
                            if (item.Selected)
                            {
                                var IdActivitesDeclarantes = int.Parse(item.Value);
                                var ActivitesDeclarantes = u.GetActivitesDeclarantes().Where(x => x.Id == IdActivitesDeclarantes).FirstOrDefault();
                                @operator.ActivitesDeclarantes.Add(ActivitesDeclarantes);
                            }
                        }

                        @operator.IsImporter = CheckBox_IsImporter.Checked;
                        @operator.IsExporter = CheckBox_IsExporter.Checked;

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


                        var dbLegalInformation = u.GetLegalInformationById(@operator.CodeLegalInformations);

                        PropertyCopier<LegalInformation, LegalInformation>.Copy(legalInformation, dbLegalInformation);

                        var storesAdd = legalInformation.Stores.Where(x => !dbLegalInformation.Stores.Select(a => a.Id).Contains(x.Id)).ToList();
                        if (storesAdd.Count > 0) { storesAdd.ToList().ForEach(x => { x.CodeLegalInformation = dbLegalInformation.Id; u.AddStore(x); }); }

                        var StoresToDelete = dbLegalInformation.Stores.Where(x => !legalInformation.Stores.Select(a => a.Id).Contains(x.Id)).ToList();
                        if (StoresToDelete.Count > 0) u.RemoveStores(StoresToDelete);


                        u.UpdateLegalInformation(dbLegalInformation);

                        var documents = DocumentsV2.DocumentsViewState;
                        var documentsToDelete = @operator.Documents.Where(x => !documents.Select(a => a.ID).Contains(x.ID)).ToList();
                        var documentsToAdd = documents.Where(a => a.ID == 0).ToList();
                        documentsToDelete.ForEach(x => @operator.Documents.Remove(x));
                        
                        u.RemoveDocuments(documentsToDelete);

                        var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()];

                        documentsToAdd.ForEach(x =>
                        {
                            var pathOnServer = documentsRepositoryPath;
                            pathOnServer += Guid.NewGuid();
                            Directory.CreateDirectory(pathOnServer);
                            pathOnServer += @"\" + Path.GetFileName(x.PathOnServer);

                            File.Move(x.PathOnServer, pathOnServer);
                            x.PathOnServer = pathOnServer;
                            @operator.Documents.Add(x);
                        });


                        var companyActivity = u.GetCompanyActivityById(@operator.CodeCompanyActivity.Value);
                        if (companyActivity == null) throw new ArgumentException("No CompanyActivity was found in database with the supplied id !!");

                        companyActivity.PrimaryActivityOfCompany = "";// TextBox_PrimaryActivityOfCompany.Text.Trim();
                        companyActivity.SecondaryActivityOfCompany = !string.IsNullOrWhiteSpace(TextBox_SecondaryActivityOfCompany.Text) ? TextBox_SecondaryActivityOfCompany.Text : null;

                        if (CheckBox_IsImporter.Checked)
                        {
                            var activitiesToDelete = companyActivity.PlasticBagImportersActivities.Where(x => !PlasticBagImportersActivitiesViewState.Select(a => a.Id).Contains(x.Id)).ToList();
                            var activitiesToAdd = PlasticBagImportersActivitiesViewState.Where(a => a.Id == 0).ToList();

                            activitiesToAdd.ForEach(x => companyActivity.PlasticBagImportersActivities.Add(
                                new PlasticBagImportersActivity { CodeBagType = x.CodeBagType, CodeUsage = x.CodeUsage, Store = legalInformation.Stores.First(a => a.Uiid == x.CodeStore) }));

                            activitiesToDelete.ForEach(x => companyActivity.PlasticBagImportersActivities.Remove(x));
                            u.RemovePlasticBagImportersActivities(activitiesToDelete);
                        }
                        else
                        {
                            var activitiesToDelete = companyActivity.PlasticBagImportersActivities.ToList();

                            activitiesToDelete.ForEach(x => companyActivity.PlasticBagImportersActivities.Remove(x));
                            u.RemovePlasticBagImportersActivities(activitiesToDelete);
                        }
                        if (CheckBox_IsExporter.Checked)
                        {
                            var activitiesToDelete = companyActivity.PlasticBagExportersActivities.Where(x => !PlasticBagExportersActivitiesViewState.Select(a => a.Id).Contains(x.Id)).ToList();
                            var activitiesToAdd = PlasticBagExportersActivitiesViewState.Where(a => a.Id == 0).ToList();

                            activitiesToAdd.ForEach(x => companyActivity.PlasticBagExportersActivities.Add(
                                new PlasticBagExportersActivity { CodeBagType = x.CodeBagType, CodeSourceSupplyOfPBags = x.CodeSourceSupplyOfPBags, Store = legalInformation.Stores.First(a => a.Uiid == x.CodeStore) }));

                            activitiesToDelete.ForEach(x => companyActivity.PlasticBagExportersActivities.Remove(x));
                            u.RemovePlasticBagExportersActivities(activitiesToDelete);
                        }
                        else
                        {
                            var activitiesToDelete = companyActivity.PlasticBagExportersActivities.ToList();

                            activitiesToDelete.ForEach(x => companyActivity.PlasticBagExportersActivities.Remove(x));
                            u.RemovePlasticBagExportersActivities(activitiesToDelete);
                        }

                        u.UpdateCompanyActivity(companyActivity);
                     
                        if (Request["Save"] != null)
                        {
                          
                            u.UpdateOperator(@operator);

                            var ap = new ActionParams
                            {
                                IdProcess = @operator.InstanceId.ToString(),
                                ActionName = "Validation",
                                Comment = TextBox_Comment.Text,
                                MeteData = new Dictionary<string, object> { }
                            };

                            var engineResult = u.DoActionByActionName(ConnectedUser.Id.ToString(), ap);
                            if (engineResult == null) throw new Exception("No result was sent by the engine");                                                 

                           
                            var receiptPath = GenerateDocuments.GenerateReceipt(@operator, Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags);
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

                            Session[Enumerations.SessionKeywords.ReceiptPathToDownload.ToString()] = receiptPath;

                            ((MasterPage2)this.Page.Master)?.ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessageDemand,
                                Helpers.Enumerations.PopupImage.Success, "OK", "/../Accueil.aspx");

                        }
                        else
                        {
                            @operator.CIReceiptDate = DateTime.Now;
                            u.UpdateOperator(@operator);

                            var ap = new ActionParams
                            {
                                IdProcess = @operator.InstanceId.ToString(),
                                ActionName = "ValidateCorrection",
                                Comment = TextBox_Comment.Text,
                                MeteData = new Dictionary<string, object>()
                            };

                            var engineResult = u.DoActionByActionName(ConnectedUser.Id.ToString(), ap);
                            if (engineResult == null) throw new Exception("No result was sent by the engine");

                         

                            try
                            {
                                u.SendNotificationModificationRequiresValidation(ConnectedUser.FullName, Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags, legalInformation.CompanyName, legalInformation.UnifiedIdentificationNumberOfCompany);
                            }
                            catch (Exception exMail)
                            {
                                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                            }
                            Response.Redirect("~/Accueil.aspx", false);
                        }

                    }
                }


            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Validate_Click", ex);
                ((MasterPage2)Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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
                const string id = "tab_1_1_3";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ImporterActivity_Click", ex);
                ((MasterPage2)Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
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
                ((MasterPage2)Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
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
                ((MasterPage2)Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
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
                RefreshExporterActivity();
                ClearFormExporterActivity();
                const string id = "tab_1_1_3";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ExporterActivity_Click", ex);
                ((MasterPage2)Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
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

        protected void LinkButton_SaveActivityDeclaration_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("ActivityDeclarationValidate");
                if (!Page.IsValid) return;

                using (var u = new UtilitiesClass())
                {
                    using (var tr = new TransactionScope())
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


                        var currentVersionOperator = u.GetOperatorById(CurrentDeclarationId.Value);
                        if (currentVersionOperator == null) throw new Exception("No declaration with the supplied id was found in database !!");

                        var newOperator = new Operator
                        {
                            CodeOperatorType = (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags,
                            CodeDeclarant = ConnectedUser.Id,
                            CreatedDate = DateTime.Now,
                            IsImporter = CheckBox_IsImporter.Checked,
                            IsExporter = CheckBox_IsExporter.Checked,
                            Version = currentVersionOperator.Version + 1,
                            CodePreviousVersion = currentVersionOperator.Id
                        };

                        // y 20042024
                        foreach (ListItem item in CheckBoxList_ActivitesDeclarantes.Items)
                        {
                            if (item.Selected)
                            {
                                var IdActivitesDeclarantes = int.Parse(item.Value);
                                var ActivitesDeclarantes = u.GetActivitesDeclarantes().Where(x => x.Id == IdActivitesDeclarantes).FirstOrDefault();
                                newOperator.ActivitesDeclarantes.Add(ActivitesDeclarantes);
                            }
                        }

                       
                        var classificationDemande = DeclarationLegalInformations.GetClassificationDemande(out string motifdemande);
                        newOperator.CodeClassificationDemande = classificationDemande.Id;
                        newOperator.MotifDemande = motifdemande;
                        newOperator.LegalInformation = legalInformation;

                        var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()];

                        var documents = DocumentsV2.DocumentsViewState;
                        documents.ForEach(x =>
                        {
                            if (!x.DocumentType.Name.ToLower().Equals("attestation de declaration"))
                            {
                                if (x.ID == 0)
                                {
                                    var pathOnServer = documentsRepositoryPath;
                                    pathOnServer += Guid.NewGuid();
                                    Directory.CreateDirectory(pathOnServer);
                                    pathOnServer += @"\" + Path.GetFileName(x.PathOnServer);
                                    if (x.PathOnServer != null) File.Move(x.PathOnServer, pathOnServer);
                                    x.PathOnServer = pathOnServer;
                                }
                                newOperator.Documents.Add(new Document
                                {
                                    CodeDocumentType = x.CodeDocumentType,
                                    CreatedDate = x.CreatedDate,
                                    Name = x.Name,
                                    PathOnServer = x.PathOnServer,
                                    IsConforme = x.IsConforme
                                });

                            }
                        });

                        var companyActivity = new CompanyActivity
                        {
                            PrimaryActivityOfCompany = "",//TextBox_PrimaryActivityOfCompany.Text.Trim(),
                            SecondaryActivityOfCompany = !string.IsNullOrWhiteSpace(TextBox_SecondaryActivityOfCompany.Text) ? TextBox_SecondaryActivityOfCompany.Text : null
                        };

                        if (CheckBox_IsImporter.Checked)
                            foreach (var item in PlasticBagImportersActivitiesViewState)
                            {
                                var x = new PlasticBagImportersActivity { CodeUsage = item.CodeUsage };

                                var bagType = BagTypesViewState.FirstOrDefault(a => a.Uiid == item.CodeBagType);

                                if (bagType != null && !bagType.IsFromUi)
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
                                    BagTypesViewState.First(a => a.Uiid == item.CodeBagType).IsActif = bt.IsActif;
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

                                if (bagType != null && !bagType.IsFromUi)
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
                                    BagTypesViewState.First(a => a.Uiid == item.CodeBagType).IsActif = bt.IsActif;
                                    BagTypesViewState.First(a => a.Uiid == item.CodeBagType).CompoundName = bt.CompoundName;
                                    BagTypesViewState.First(a => a.Uiid == item.CodeBagType).IsFromUi = false;
                                }

                                x.Store = legalInformation.Stores.First(a => a.Uiid == item.CodeStore);

                                companyActivity.PlasticBagExportersActivities.Add(x);
                            }


                        newOperator.CompanyActivity = companyActivity;

                        Guid instanceId;
                        using (var xu = new ExternalAccessClass())
                            instanceId = xu.StartWorkflowValidationDeclaration(ConnectedUser.FullName, "", "", ConnectedUser.Id.ToString());
                        if (instanceId == null) throw new Exception("Workflow can't be started !!");
                        newOperator.InstanceId = instanceId;

                        u.AddOperator(newOperator);

                        currentVersionOperator.IsRemplaced = true;
                        u.UpdateOperator(currentVersionOperator);

                        if (!currentVersionOperator.IsCompanyDeclarationValidated)
                        {
                            var ap = new ActionParams
                            {
                                IdProcess = currentVersionOperator.InstanceId.ToString(),
                                ActionName = "CloseForReplacement",
                                Comment = "",
                                IsSuperUser = true,
                                MeteData = new Dictionary<string, object>()
                            };

                            u.DoActionByActionName("System", ap);
                        }
                      

                        try
                        {
                            u.SendNotificationRequiresValidation(ConnectedUser.FullName, Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags, legalInformation.CompanyName, legalInformation.UnifiedIdentificationNumberOfCompany);
                        }
                        catch (Exception exMail)
                        {
                            Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                        }

                        tr.Complete();
                    }
                }
                  ((MasterPage2)Page.Master)?.ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessage,
                    Enumerations.PopupImage.Success, "OK", "/../Search.aspx");
                //Response.Redirect("~/Search.aspx", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_SaveActivityDeclaration_Click", ex);
                ((MasterPage2)Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Cancel_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("~/Search.aspx", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Cancel_Click", ex);
                ((MasterPage2)Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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

                    if (BagTypesViewState != null)
                    {
                        BagTypesViewState.Add(bagTpe);
                        BagTypesViewState.OrderBy(x => x.Name);
                    }

                    RefreshBagTypeLists();
                    UpdatePanel_ImporterActivity.Update();
                    UpdatePanel_ExporterActivity.Update();

                    const string id = "tab_1_1_3";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), Guid.NewGuid().ToString(), "ShowAddBagTypesImporterModal();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddBagType_Click", ex);
                ((MasterPage2)Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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

                    const string id = "tab_1_1_3";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), Guid.NewGuid().ToString(), "ShowAddBagTypesExporterModal();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddBagType2_Click", ex);
                ((MasterPage2)Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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
                DropDownList_Usage_Importer.DataTextField = "CompoundName";
                DropDownList_Usage_Importer.DataValueField = "ID";
                DropDownList_Usage_Importer.DataBind();

                var sources = u.GetSourceSupplyOfPBags();
                DropDownList_SourceSupplyOfPBags.DataSource = sources;
                DropDownList_SourceSupplyOfPBags.DataTextField = "CompoundName";
                DropDownList_SourceSupplyOfPBags.DataValueField = "ID";
                DropDownList_SourceSupplyOfPBags.DataBind();

                RefreshListOfExporterActivityStores();
                RefreshListOfIporterActivityStores();
            }
        }

        public void RefreshBagTypeLists()
        {
            DropDownList_BagTypes_Importer.Items.Clear();
            DropDownList_BagTypes_Importer.DataSource = BagTypesViewState;
            DropDownList_BagTypes_Importer.DataTextField = "CompoundName";
            DropDownList_BagTypes_Importer.DataValueField = "UIID";
            DropDownList_BagTypes_Importer.DataBind();
            DropDownList_BagTypes_Importer.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));

            DropDownList_BagTypes_Exporter.Items.Clear();
            DropDownList_BagTypes_Exporter.DataSource = BagTypesViewState;
            DropDownList_BagTypes_Exporter.DataTextField = "CompoundName";
            DropDownList_BagTypes_Exporter.DataValueField = "UIID";
            DropDownList_BagTypes_Exporter.DataBind();
            DropDownList_BagTypes_Exporter.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));
        }

        public void RefreshListOfExporterActivityStores()
        {
            DropDownList_ExporterActivityStore.Items.Clear();
            DropDownList_ExporterActivityStore.DataSource = ViewStateStores;
            DropDownList_ExporterActivityStore.DataTextField = "CompoundName";
            DropDownList_ExporterActivityStore.DataValueField = "UIID";
            DropDownList_ExporterActivityStore.DataBind();
            DropDownList_ExporterActivityStore.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));
        }

        public void RefreshListOfIporterActivityStores()
        {
            DropDownList_ImporterActivityStore.Items.Clear();
            DropDownList_ImporterActivityStore.DataSource = ViewStateStores;
            DropDownList_ImporterActivityStore.DataTextField = "CompoundName";
            DropDownList_ImporterActivityStore.DataValueField = "UIID";
            DropDownList_ImporterActivityStore.DataBind();
            DropDownList_ImporterActivityStore.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));
        }
        protected void chk_infos_CheckedChanged(object sender, EventArgs e)
        {
            if (ForUpdate.HasValue && ForUpdate.Value)
            {
                if (chk_infos.Checked /*&& chk_consignes.Checked*/)
                    LinkButton_SaveActivityDeclaration.Enabled = true;
                else
                    LinkButton_SaveActivityDeclaration.Enabled = false;
                updatePanel_Actions.Update();
            }
            else
            {
                if (/*chk_consignes.Checked &&*/ chk_infos.Checked)
                    LinkButton_Validate.Enabled = true;
                else
                    LinkButton_Validate.Enabled = false;

                updatePaneLinkButton_Validate.Update();
            }
        }
        protected void chk_consignes_CheckedChanged(object sender, EventArgs e)
        {
            if (ForUpdate.HasValue && ForUpdate.Value)
            {
                if (chk_infos.Checked /*&& chk_consignes.Checked*/)
                    LinkButton_SaveActivityDeclaration.Enabled = true;
                else
                    LinkButton_SaveActivityDeclaration.Enabled = false;
                updatePanel_Actions.Update();
            }
            else
            {
                if (/*chk_consignes.Checked &&*/ chk_infos.Checked)
                    LinkButton_Validate.Enabled = true;
                else
                    LinkButton_Validate.Enabled = false;

                updatePaneLinkButton_Validate.Update();
            }
        }

        private void PopulateConsigne()
        {
            var value = HelperClass.getConsignesGenerales(Master.Language);
            if (!string.IsNullOrEmpty(value))
            {
                //chk_consignes.Text = value;
           //     chk_consignes.Visible = true;
                LinkButton_SaveActivityDeclaration.Enabled = false;
            }
        }

        protected  void LinkButton_SaveData_Click(object sender, EventArgs e)
        {
            try
            {

                using (var u = new UtilitiesClass())
                {
                    using (var tr = new TransactionScope())
                    {
                        var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                        if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");

                        // y 20042024
                        @operator.ActivitesDeclarantes.Clear();
                        foreach (ListItem item in CheckBoxList_ActivitesDeclarantes.Items)
                        {
                            if (item.Selected)
                            {
                                var IdActivitesDeclarantes = int.Parse(item.Value);
                                var ActivitesDeclarantes = u.GetActivitesDeclarantes().Where(x => x.Id == IdActivitesDeclarantes).FirstOrDefault();
                                @operator.ActivitesDeclarantes.Add(ActivitesDeclarantes);
                            }
                        }

                        @operator.IsImporter = CheckBox_IsImporter.Checked;
                        @operator.IsExporter = CheckBox_IsExporter.Checked;

                        var legalInformation = DeclarationLegalInformations.getDeclarationFromUserControl();
                        var dbLegalInformation = u.GetLegalInformationById(@operator.CodeLegalInformations);

                        PropertyCopier<LegalInformation, LegalInformation>.Copy(legalInformation, dbLegalInformation);

                        var storesAdd = legalInformation.Stores.Where(x => !dbLegalInformation.Stores.Select(a => a.Id).Contains(x.Id)).ToList();
                        if (storesAdd.Count > 0) { storesAdd.ToList().ForEach(x => { x.CodeLegalInformation = dbLegalInformation.Id; u.AddStore(x); }); }

                        var StoresToDelete = dbLegalInformation.Stores.Where(x => !legalInformation.Stores.Select(a => a.Id).Contains(x.Id)).ToList();
                        if (StoresToDelete.Count > 0) u.RemoveStores(StoresToDelete);


                        u.UpdateLegalInformation(dbLegalInformation);

                        var documents = DocumentsV2.DocumentsViewState;
                        var documentsToDelete = @operator.Documents.Where(x => !documents.Select(a => a.ID).Contains(x.ID)).ToList();
                        var documentsToAdd = documents.Where(a => a.ID == 0).ToList();
                        documentsToDelete.ForEach(x => @operator.Documents.Remove(x));
                        u.RemoveDocuments(documentsToDelete);
                        var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()];
                        documentsToAdd.ForEach(x =>
                        {
                            var pathOnServer = documentsRepositoryPath;
                            pathOnServer += Guid.NewGuid();
                            Directory.CreateDirectory(pathOnServer);
                            pathOnServer += @"\" + Path.GetFileName(x.PathOnServer);

                            File.Move(x.PathOnServer, pathOnServer);
                            x.PathOnServer = pathOnServer;
                            @operator.Documents.Add(x);
                        });


                        var companyActivity = u.GetCompanyActivityById(@operator.CodeCompanyActivity.Value);
                        if (companyActivity == null) throw new ArgumentException("No CompanyActivity was found in database with the supplied id !!");

                        companyActivity.PrimaryActivityOfCompany = "";// TextBox_PrimaryActivityOfCompany.Text.Trim();
                        companyActivity.SecondaryActivityOfCompany = !string.IsNullOrWhiteSpace(TextBox_SecondaryActivityOfCompany.Text) ? TextBox_SecondaryActivityOfCompany.Text : null;
                        if (CheckBox_IsImporter.Checked)
                        {
                            var activitiesToDelete = companyActivity.PlasticBagImportersActivities.Where(x => !PlasticBagImportersActivitiesViewState.Select(a => a.Id).Contains(x.Id)).ToList();
                            var activitiesToAdd = PlasticBagImportersActivitiesViewState.Where(a => a.Id == 0).ToList();

                            activitiesToAdd.ForEach(x => companyActivity.PlasticBagImportersActivities.Add(
                                new PlasticBagImportersActivity { CodeBagType = x.CodeBagType, CodeUsage = x.CodeUsage, Store = legalInformation.Stores.First(a => a.Uiid == x.CodeStore) }));

                            activitiesToDelete.ForEach(x => companyActivity.PlasticBagImportersActivities.Remove(x));
                            u.RemovePlasticBagImportersActivities(activitiesToDelete);
                        }
                        else
                        {
                            var activitiesToDelete = companyActivity.PlasticBagImportersActivities.ToList();

                            activitiesToDelete.ForEach(x => companyActivity.PlasticBagImportersActivities.Remove(x));
                            u.RemovePlasticBagImportersActivities(activitiesToDelete);
                        }
                        if (CheckBox_IsExporter.Checked)
                        {
                            var activitiesToDelete = companyActivity.PlasticBagExportersActivities.Where(x => !PlasticBagExportersActivitiesViewState.Select(a => a.Id).Contains(x.Id)).ToList();
                            var activitiesToAdd = PlasticBagExportersActivitiesViewState.Where(a => a.Id == 0).ToList();

                            activitiesToAdd.ForEach(x => companyActivity.PlasticBagExportersActivities.Add(
                                new PlasticBagExportersActivity { CodeBagType = x.CodeBagType, CodeSourceSupplyOfPBags = x.CodeSourceSupplyOfPBags, Store = legalInformation.Stores.First(a => a.Uiid == x.CodeStore) }));

                            activitiesToDelete.ForEach(x => companyActivity.PlasticBagExportersActivities.Remove(x));
                            u.RemovePlasticBagExportersActivities(activitiesToDelete);
                        }
                        else
                        {
                            var activitiesToDelete = companyActivity.PlasticBagExportersActivities.ToList();
                            activitiesToDelete.ForEach(x => companyActivity.PlasticBagExportersActivities.Remove(x));
                            u.RemovePlasticBagExportersActivities(activitiesToDelete);
                        }

                        u.UpdateCompanyActivity(companyActivity);

                      //  @operator.CIReceiptDate = DateTime.Now;
                        u.UpdateOperator(@operator);
                        tr.Complete();
                        Response.Redirect("~/Accueil.aspx", true);
                                              
                    }
                }


            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_SaveData_Click", ex);
                ((MasterPage2)Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
    }
}