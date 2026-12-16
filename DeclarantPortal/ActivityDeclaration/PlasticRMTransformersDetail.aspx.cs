using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using Utilities;
using Helpers;
using System.Transactions;
using Utilities.WorkflowServiceReference;
using System.IO;
using System.Configuration;
using DeclarantPortal.UserControls;
using System.Web.Services;
using static DeclarantPortal.UserControls.DeclarationLegalInformations;
using System.Reflection;
using System.Globalization;
using System.Threading;
using System.Resources;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using System.Drawing;

namespace DeclarantPortal.ActivityDeclaration
{
    public partial class PlasticRmTransformersDetail : System.Web.UI.Page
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
                if (resource == null || resource.CodeDeclarant != ConnectedUser.Id || resource.CodeOperatorType != (int)Enumerations.OperatorTypes.RawMaterialTransformers)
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

        public List<MechanismHangar> MechanismHangarsViewState
        {
            get
            {
                if (ViewState["MechanismHangarsViewState"] == null) ViewState["MechanismHangarsViewState"] = new List<MechanismHangar>();
                return ViewState["MechanismHangarsViewState"] as List<MechanismHangar>;
            }
            set => ViewState["MechanismHangarsViewState"] = value;
        }

        public List<ManufacturedProduct> ManufacturedProductsViewState
        {
            get
            {
                if (ViewState["ManufacturedProductsViewState"] == null) ViewState["ManufacturedProductsViewState"] = new List<ManufacturedProduct>();
                return ViewState["ManufacturedProductsViewState"] as List<ManufacturedProduct>;
            }
            set => ViewState["ManufacturedProductsViewState"] = value;
        }

        public List<Product> ProductsViewState
        {
            get
            {
                if (ViewState["ProductsViewState"] == null) ViewState["ProductsViewState"] = new List<Product>();
                return ViewState["ProductsViewState"] as List<Product>;
            }
            set => ViewState["ProductsViewState"] = value;
        }

        public List<MechanismActivity> MechanismActivitiesViewState
        {
            get
            {
                if (ViewState["MechanismActivitiesViewState"] == null) ViewState["MechanismActivitiesViewState"] = new List<MechanismActivity>();
                return ViewState["MechanismActivitiesViewState"] as List<MechanismActivity>;
            }
            set => ViewState["MechanismActivitiesViewState"] = value;
        }

        public List<Factory> ViewStateFactories
        {
            get
            {
                if (ViewState["Factories"] == null) ViewState["Factories"] = new List<Factory>();
                return ViewState["Factories"] as List<Factory>;
            }
            set => ViewState["Factories"] = value;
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

        public List<Material> MaterialsViewState
        {
            get
            {
                if (ViewState["MaterialsViewState"] == null) ViewState["MaterialsViewState"] = new List<Material>();
                return ViewState["MaterialsViewState"] as List<Material>;
            }
            set => ViewState["MaterialsViewState"] = value;
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    var lang1 = Master.Language.Split('-');
                    if (lang1[0] == "ar")
                    {

                    }
                    else
                    {

                    }

                    if (ForUpdate.HasValue && ForUpdate.Value)
                    {
                        if (lang1[0] == "ar")
                        {
                            Literal3.Text = "تعديل";
                        }
                        else
                        {
                            Literal3.Text = "Modification";
                        }

                        div_UpdateButton.Visible = true;

                    }
                    if (ForView.HasValue && ForView.Value)
                    {
                        if (lang1[0] == "ar")
                        {
                            Literal3.Text = "تفاصيل";
                        }
                        else
                        {
                            Literal3.Text = "Détails";
                        }

                    }
                    if (ForUpdate.HasValue && ForUpdate.Value || ForView.HasValue && ForView.Value)
                    {
                        liTraitement.Visible = false;
                        tab_1_1_1.Visible = false;
                        var id = "tab_1_1_2";

                        //SecondA.InnerText = "Recherche";
                        //SecondA.Attributes.Add("href", "../Search.aspx");

                        ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                    }


                    //var value = HelperClass.getConsignesGenerales();
                    //if (!string.IsNullOrEmpty(value) && ForUpdate.HasValue && ForUpdate.Value)
                    //{
                    //    //// chk_consignes.Text = value;
                    //    // //chk_consignes.Visible = true;
                    //    LinkButton_SaveActivityDeclaration.Enabled = false;

                    //----------------youssef
                    ResourceManager rm;
                    CultureInfo ci;
                    Thread.CurrentThread.CurrentCulture = new CultureInfo(Master.Language);
                    rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
                    ci = Thread.CurrentThread.CurrentCulture;


                  
                    if (lang1[0] == "ar")
                    {
                        PageContent.Style.Add("direction", "rtl");

                        ulBreadcrumb.Style.Add("direction", "rtl");
                        ulBreadcrumb.Style.Add("float", "right");                   

                    }
                    else
                    {
                        PageContent.Style.Add("direction", "");

                        ulBreadcrumb.Style.Add("direction", "");
                        ulBreadcrumb.Style.Add("float", "");
                       
                    }




                    DeclarationLegalInformations.LoadString(rm, ci, Master.Language);



                }
                DeclarationLegalInformations.ShowFactories();
                DeclarationLegalInformations.ShowStores();

                DeclarationLegalInformations.GetAddedFactoryFromLegalInformations_UC += GetAddedFactoryFromDeclaration_UC;
                DeclarationLegalInformations.GetUpdatedFactoryFromLegalInformations_UC += GetUpdatedFactoryFromDeclaration_UC;
                DeclarationLegalInformations.GetDeletedFactoryFromLegalInformations_UC += GetDeletedFactoryFromDeclaration_UC;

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

        private void GetAddedFactoryFromDeclaration_UC(Factory factory)
        {
            ViewStateFactories.Add(factory);

            RefreshListOfMechanismHangarFactories();
            RefreshListOfManufacturedProductFactories();

            UpdatePanel_MechanismHangar.Update();
            UpdatePanel_ManufacturedProduct.Update();
        }

        private void GetUpdatedFactoryFromDeclaration_UC(Factory factory)
        {
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).Uiid = factory.Uiid;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).Id = factory.Id;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).Name = factory.Name;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).Headquarters = factory.Headquarters;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).isPrincipal = factory.isPrincipal;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).Latitude = factory.Latitude;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).Longitude = factory.Longitude;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).CodeRegion = factory.CodeRegion;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).CodeProvince = factory.CodeProvince;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).CodeCommune = factory.CodeCommune;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).CodeLegalInformation = factory.CodeLegalInformation;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).CompoundName = factory.CompoundName;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).Region = factory.Region;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).Province = factory.Province;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).Commune = factory.Commune;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).ContactName = factory.ContactName;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).ContactPhone = factory.ContactPhone;
            ViewStateFactories.First(x => x.Uiid == factory.Uiid).DeclaredActivity = factory.DeclaredActivity;

            ViewStateFactories.ToList().OrderBy(x => x.Name);

            MechanismHangarsViewState.ToList().ForEach(x =>
            {
                var mechanismHangarsToDelete = MechanismHangarsViewState.FirstOrDefault(a => a.Id == x.Id);
                MechanismHangarsViewState.Remove(mechanismHangarsToDelete);
                MechanismHangarsViewState.Add(new MechanismHangar
                {
                    CodeCompanyActivity = x.CodeCompanyActivity,
                    CodeFactory = x.CodeFactory,
                    CodeMechanismActivity = x.CodeMechanismActivity,
                    DailyProductionCapacity__tons_ = x.DailyProductionCapacity__tons_,
                    SerialNumber = x.SerialNumber,
                    Factory = new Factory { CompoundName = factory.Name + " [ " + factory.Region.Name + " | " + factory.Province.Name + " | " + factory.Commune.Name + " ]" },
                    MechanismActivity = new MechanismActivity { CompoundName = x.MechanismActivity.CompoundName }
                });
            }
            );

            ManufacturedProductsViewState.ToList().ForEach(x =>
            {
                var manufacturedProductsToDelete = ManufacturedProductsViewState.FirstOrDefault(a => a.Id == x.Id);
                ManufacturedProductsViewState.Remove(manufacturedProductsToDelete);
                ManufacturedProductsViewState.Add(new ManufacturedProduct
                {
                    CodeCompanyActivity = x.CodeCompanyActivity,
                    CodeFactory = x.CodeFactory,
                    CodeProduct = x.CodeProduct,
                    Description = x.Description,
                    Materials = x.Materials,
                    Factory = new Factory { CompoundName = factory.Name + " [ " + factory.Region.Name + " | " + factory.Province.Name + " | " + factory.Commune.Name + " ]" },
                    Product = new Product { CompoundName = x.Product.CompoundName }
                });
            }
            );

            RefreshMechanismHangar();
            RefreshManufacturedProduct();
            RefreshListOfMechanismHangarFactories();
            RefreshListOfManufacturedProductFactories();

            UpdatePanel_MechanismHangar.Update();
            UpdatePanel_ManufacturedProduct.Update();
        }

        private void GetDeletedFactoryFromDeclaration_UC(Factory factory)
        {
            var factoryToDelete = ViewStateFactories.FirstOrDefault(x => x.Uiid == factory.Uiid);
            ViewStateFactories.Remove(factoryToDelete);

            MechanismHangarsViewState.ToList().ForEach(x =>
                {
                    var mechanismHangarsToDelete = MechanismHangarsViewState.FirstOrDefault(a => a.CodeFactory == factory.Uiid);
                    MechanismHangarsViewState.Remove(mechanismHangarsToDelete);
                }
            );

            ManufacturedProductsViewState.ToList().ForEach(x =>
                {
                    var manufacturedProductsToDelete = ManufacturedProductsViewState.FirstOrDefault(a => a.CodeFactory == factory.Uiid);
                    ManufacturedProductsViewState.Remove(manufacturedProductsToDelete);
                }
            );

            RefreshMechanismHangar();
            RefreshManufacturedProduct();
            RefreshListOfMechanismHangarFactories();
            RefreshListOfManufacturedProductFactories();

            UpdatePanel_MechanismHangar.Update();
            UpdatePanel_ManufacturedProduct.Update();


        }

        #region Stores
        private void GetAddedStoreFromDeclaration_UC(Store store)
        {
            ViewStateStores.Add(store);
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
        }

        private void GetDeletedStoreFromDeclaration_UC(Store store)
        {
            var storeToDelete = ViewStateStores.FirstOrDefault(x => x.Uiid == store.Uiid);
            ViewStateStores.Remove(storeToDelete);
        }
        #endregion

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
            var lang1 = Master.Language.Split('-');
            if (lang1[0] == "ar")
            {
                PageContent.Style.Add("direction", "rtl");

                ulBreadcrumb.Style.Add("direction", "rtl");
                ulBreadcrumb.Style.Add("float", "right");
                captioFr.Visible = false;
                captioAr.Visible = true;
            }
            else
            {
                PageContent.Style.Add("direction", "");
                ulBreadcrumb.Style.Add("direction", "");
                ulBreadcrumb.Style.Add("float", "");
                captioFr.Visible = true;
                captioAr.Visible = false;
            }

            Thread.CurrentThread.CurrentCulture = new CultureInfo(Master.Language);
            var rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
            var ci = Thread.CurrentThread.CurrentCulture;

            DocumentsV2.LoadString(rm, ci, Master.Language);
        }
            protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {

                    

                    if (!CurrentDeclarationId.HasValue) throw new Exception("No Code Declaration was found in URL !");

                    using (var u = new UtilitiesClass())
                    {
                        var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                        if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");
                        if (@operator.CodeDeclarant != ConnectedUser.Id)
                            Response.Redirect("~/UnauthorizedAction.aspx", true);



                        DeclarationLegalInformations.ForEdit = true;
                        DeclarationLegalInformations.CurrentLegalInformation = @operator.LegalInformation;

              if (@operator.LegalInformation.CodeRawMaterialSupply != null) DropDownList_RawMaterialSupply.SelectedValue = @operator.LegalInformation.CodeRawMaterialSupply.ToString();
                        if (@operator.LegalInformation.CodeSourceSupplyOfRawMaterial != null) DropDownList_SourceSupplyOfRawMaterial.SelectedValue = @operator.LegalInformation.CodeSourceSupplyOfRawMaterial.ToString();
                        if (@operator.LegalInformation.CodeSourceOfRecycledRawMaterial != null) DropDownList_SourceOfRecycledRawMaterial.SelectedValue = @operator.LegalInformation.CodeSourceOfRecycledRawMaterial.ToString();
                       


                 


                        //   RadioButton_IsCompany.Checked = @operator.IsCompany.HasValue && @operator.IsCompany.Value;
                        //  RadioButton_IsPhysicalPerson.Checked = !(@operator.IsCompany.HasValue && @operator.IsCompany.Value);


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

                        // TextBox_PrimaryActivityOfCompany.Text = @operator.CompanyActivity.PrimaryActivityOfCompany;
                        TextBox_SecondaryActivityOfCompany.Text = @operator.CompanyActivity.SecondaryActivityOfCompany;
                        DocumentsV2.DocumentsViewState = @operator.Documents.ToList();
                        //    DocumentsV2.IsCompany = @operator.IsCompany.HasValue && @operator.IsCompany.Value;

                        var mechanismHangars = @operator.CompanyActivity.MechanismHangars;
                        if (mechanismHangars != null && mechanismHangars.Count > 0)
                            mechanismHangars.ToList().ForEach(x => MechanismHangarsViewState.Add(x));


                        var manufacturedProducts = @operator.CompanyActivity.ManufacturedProducts;
                        if (manufacturedProducts != null && manufacturedProducts.Count > 0)
                            ManufacturedProductsViewState = manufacturedProducts.ToList();
                        @operator.LegalInformation.Factories.ToList().ForEach(x =>
                       ViewStateFactories.Add(new Factory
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
                           Commune = x.Commune,
                           ContactName = x.ContactName,
                           ContactPhone = x.ContactPhone,
                           DeclaredActivity = x.DeclaredActivity
                       })
                      );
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

                    }

                    DocumentsV2.CodeOperatorType = (int)Enumerations.OperatorTypes.RawMaterialTransformers;
                    Populate();
                    RefreshMechanismHangar();
                    RefreshManufacturedProduct();

                    if (ForView.HasValue && ForView.Value)
                    {
                        DeclarationLegalInformations.ForView = true;
                        DocumentsV2.ForView = true;
                        DropDownList_SourceSupplyOfRawMaterial.Enabled = false;
                        DropDownList_SourceOfRecycledRawMaterial.Enabled = false;
                        DropDownList_RawMaterialSupply.Enabled = false;
                        //   RadioButton_IsCompany.Enabled = false;
                        //   RadioButton_IsPhysicalPerson.Enabled = false;
                        //    TextBox_PrimaryActivityOfCompany.ReadOnly = true;
                        TextBox_SecondaryActivityOfCompany.ReadOnly = true;
                        GridView_MechanismHangar.Columns[3].Visible = false;
                        div_AddMechanismHangar.Visible = false;
                        GridView_ManufacturedProduct.Columns[3].Visible = true;  //Rendre true le 29/09/2024
                        div_AddManufacturedProduct.Visible = false;
                        //  //chk_consignes.Visible = false;
                        // chk_infos.Visible = false;
                    }

                    if (Literal3.Text.Equals("Correction") && !ForView.HasValue && !ForUpdate.HasValue)
                    {
                        DeclarationLegalInformations.ForCorrection = true;
                    }

                    PopulateConsigne();

                    //---------------30052024

                    LoadString(Master.Language);



                    cacherDropdown();
                }

                //PlasticRMTransformersDetail factories = new PlasticRMTransformersDetail(ViewStateFactories);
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
        protected void LinkButton_Validate_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("ActivityDeclarationValidate");
                if (!Page.IsValid) return;
                using (var u = new UtilitiesClass())
                {
                    var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                    if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");
                                     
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

                    //   @operator.IsCompany = RadioButton_IsCompany.Checked;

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

                    if (legalInformation.Factories.Count == 0)
                    {
                        var lang1 = Master.Language.Split('-');
                        if (lang1[0] == "ar")
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "المرجو اضافة مصنع على الاقل", Enumerations.PopupImage.Error);
                        }
                        else
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Veuillez ajouter au moins une usine", Enumerations.PopupImage.Error);
                        }
                        return;
                    }

                    legalInformation.CodeSourceSupplyOfRawMaterial =null;
                     legalInformation.CodeRawMaterialSupply = null;
                     legalInformation.CodeSourceOfRecycledRawMaterial = null;

                    if (int.Parse(DropDownList_SourceSupplyOfRawMaterial.SelectedValue) > 0) legalInformation.CodeSourceSupplyOfRawMaterial = int.Parse(DropDownList_SourceSupplyOfRawMaterial.SelectedValue);
                    if (int.Parse(DropDownList_RawMaterialSupply.SelectedValue) > 0) legalInformation.CodeRawMaterialSupply = int.Parse(DropDownList_RawMaterialSupply.SelectedValue);
                    if (int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue) > 0) legalInformation.CodeSourceOfRecycledRawMaterial = int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue);

                    var dbLegalInformation = u.GetLegalInformationById(@operator.CodeLegalInformations);

                    PropertyCopier<LegalInformation, LegalInformation>.Copy(legalInformation, dbLegalInformation);


                    //---------------19062024

                    dbLegalInformation.CodeSourceSupplyOfRawMaterial = null;
                    dbLegalInformation.CodeRawMaterialSupply = null;
                    dbLegalInformation.CodeSourceOfRecycledRawMaterial = null;

                    if (int.Parse(DropDownList_SourceSupplyOfRawMaterial.SelectedValue) > 0) dbLegalInformation.CodeSourceSupplyOfRawMaterial = int.Parse(DropDownList_SourceSupplyOfRawMaterial.SelectedValue);
                    if (int.Parse(DropDownList_RawMaterialSupply.SelectedValue) > 0) dbLegalInformation.CodeRawMaterialSupply = int.Parse(DropDownList_RawMaterialSupply.SelectedValue);
                    if (int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue) > 0) dbLegalInformation.CodeSourceOfRecycledRawMaterial = int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue);


                    //---------------------

                    var storesAdd = legalInformation.Stores.Where(x => !dbLegalInformation.Stores.Select(a => a.Id).Contains(x.Id)).ToList();
                    if (storesAdd.Count > 0) { storesAdd.ToList().ForEach(x => { x.CodeLegalInformation = dbLegalInformation.Id; u.AddStore(x); }); }

                    var FactoriesAdd = legalInformation.Factories.Where(x => !dbLegalInformation.Factories.Select(a => a.Id).Contains(x.Id)).ToList();
                    if (FactoriesAdd.Count > 0) { FactoriesAdd.ToList().ForEach(x => { x.CodeLegalInformation = dbLegalInformation.Id; u.AddFactory(x); }); }

                    u.UpdateLegalInformation(dbLegalInformation);

                    var companyActivity = u.GetCompanyActivityById(@operator.CodeCompanyActivity.Value);
                    if (companyActivity == null) throw new ArgumentException("No CompanyActivity was found in database with the supplied id !!");

                    var StoresToDelete = dbLegalInformation.Stores.Where(x => !legalInformation.Stores.Select(a => a.Id).Contains(x.Id)).ToList();
                    if (StoresToDelete.Count > 0) u.RemoveStores(StoresToDelete);

                    var mechanismHangarsToDelete = companyActivity.MechanismHangars.Where(x => !MechanismHangarsViewState.Select(a => a.Id).Contains(x.Id)).ToList();
                    mechanismHangarsToDelete.ForEach(x => companyActivity.MechanismHangars.Remove(x));
                    if (mechanismHangarsToDelete.Count > 0) u.RemoveMechanismHangars(mechanismHangarsToDelete);

                    var manufacturedProductsToDelete = companyActivity.ManufacturedProducts.Where(x => !ManufacturedProductsViewState.Select(a => a.Id).Contains(x.Id)).ToList();
                    manufacturedProductsToDelete.ForEach(x => companyActivity.ManufacturedProducts.Remove(x));
                    if (manufacturedProductsToDelete.Count > 0) u.RemoveManufacturedProducts(manufacturedProductsToDelete);

                    var FactoriesToDelete = dbLegalInformation.Factories.Where(x => !legalInformation.Factories.Select(a => a.Id).Contains(x.Id)).ToList();
                    if (FactoriesToDelete.Count > 0) u.RemoveFactories(FactoriesToDelete);

                    var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
                    var documents = DocumentsV2.DocumentsViewState;
                                        var documentsToDelete = @operator.Documents.Where(x => !documents.Select(a => a.ID).Contains(x.ID)).ToList();
                    var documentsToAdd = documents.Where(a => a.ID == 0).ToList();
                    documentsToDelete.ForEach(x => @operator.Documents.Remove(x));
           if(documentsToDelete.Count>0)         u.RemoveDocuments(documentsToDelete);
                    documentsToAdd.ForEach(x =>
                    {
                        var pathOnServer = documentsRepositoryPath;
                        pathOnServer += Guid.NewGuid();
                        System.IO.Directory.CreateDirectory(pathOnServer);
                        pathOnServer += @"\" + Path.GetFileName(x.PathOnServer);
                        File.Move(x.PathOnServer, pathOnServer);
                        x.PathOnServer = pathOnServer;
                        x.CodeOperator = @operator.Id;
                        @operator.Documents.Add(x);
                    });                  

                    companyActivity.PrimaryActivityOfCompany = "";// TextBox_PrimaryActivityOfCompany.Text.Trim();
                    companyActivity.SecondaryActivityOfCompany = !string.IsNullOrWhiteSpace(TextBox_SecondaryActivityOfCompany.Text) ? TextBox_SecondaryActivityOfCompany.Text : null;
                    var mechanismHangarsToAdd = MechanismHangarsViewState.Where(a => a.Id == 0).ToList();
                    mechanismHangarsToAdd.ForEach(x => companyActivity.MechanismHangars.Add(
                        new MechanismHangar
                        {
                            CodeMechanismActivity = x.CodeMechanismActivity,
                            SerialNumber = x.SerialNumber,
                            DailyProductionCapacity__tons_ = x.DailyProductionCapacity__tons_,
                            Factory = legalInformation.Factories.First(a => a.Uiid == x.CodeFactory)
                        }));

                    var manufacturedProductsToAdd = ManufacturedProductsViewState.Where(a => a.Id == 0).ToList();
                    var materialsIds = manufacturedProductsToAdd.SelectMany(x => x.Materials.Select(a => a.Id)).ToList();
                    var materials = u.GetMaterialsByIds(materialsIds);
                    foreach (var item in manufacturedProductsToAdd)
                    {
                        var x = new ManufacturedProduct
                        {
                            CodeProduct = item.CodeProduct,
                            CodeFactory = item.CodeFactory,
                            Description = item.Description
                        };
                        var materialsToAdd = materials.Where(a => item.Materials.Select(b => b.Id).Contains(a.Id)).ToList();
                        x.Materials = materialsToAdd;
                        x.Factory = legalInformation.Factories.First(a => a.Uiid == item.CodeFactory);
                        companyActivity.ManufacturedProducts.Add(x);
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

                        var receiptPath = GenerateDocuments.GenerateReceipt(@operator, Enumerations.OperatorTypes.RawMaterialTransformers);
                        var bytes = System.IO.File.ReadAllBytes(receiptPath);
                        try
                        {
                            u.SendNotificationRequiresValidation(ConnectedUser.FullName, Enumerations.OperatorTypes.RawMaterialTransformers, legalInformation.CompanyName, legalInformation.UnifiedIdentificationNumberOfCompany);
                            new EmailingClass().SendNotification_DemandeReceived(ConnectedUser.FullName, ConnectedUser.Email, bytes);
                        }
                        catch (Exception exMail)
                        {
                            Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                        }
                        Session[Enumerations.SessionKeywords.ReceiptPathToDownload.ToString()] = receiptPath;
                        ((MasterPage2)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessageDemand,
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
                            MeteData = new Dictionary<string, object> { }
                        };
                        var engineResult = u.DoActionByActionName(ConnectedUser.Id.ToString(), ap);
                        if (engineResult == null) throw new Exception("No result was sent by the engine");
                        try
                        {
                            u.SendNotificationModificationRequiresValidation(ConnectedUser.FullName, Enumerations.OperatorTypes.RawMaterialTransformers, legalInformation.CompanyName, legalInformation.UnifiedIdentificationNumberOfCompany);
                        }
                        catch (Exception exMail)
                        {
                            Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                        }
                        Response.Redirect("~/Accueil.aspx", false);
                    }
                }

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Validate_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_AddMechanismHangar_Click(object sender, EventArgs e)
        {
            Page.Validate("AddMechanismHangar");
            if (!Page.IsValid) return;
            try
            {
                var mechanismHangar = new MechanismHangar
                {
                    CodeMechanismActivity = int.Parse(DropDownList_MechanismActivity.SelectedValue),
                    CodeFactory = int.Parse(DropDownList_MechanismHangarFactory.SelectedValue),

                };

                if (!double.TryParse(TextBox_DailyProductionCapacity.Text, out var @decimal))
                    throw new ArgumentException("Couldnt parse the text : TextBox_DailyProductionCapacity");
                mechanismHangar.DailyProductionCapacity__tons_ = @decimal;

                var code = TextBox_SerialNumber.Text;
                mechanismHangar.SerialNumber = code;

                mechanismHangar.MechanismActivity = new MechanismActivity
                {
                    CompoundName = DropDownList_MechanismActivity.SelectedItem.Text,
                    Name = DropDownList_MechanismActivity.SelectedItem.Text.Split('|')[0].Trim()
                };

                mechanismHangar.Factory = new Factory { Id = int.Parse(DropDownList_MechanismHangarFactory.SelectedValue), CompoundName = DropDownList_MechanismHangarFactory.SelectedItem.Text };

                MechanismHangarsViewState.Add(mechanismHangar);

                var id = "tab_1_1_3";
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);

                RefreshMechanismHangar();
                ClearFormMechanismHangar();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddMechanismHangar_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_MechanismHangar_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteMechanism", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rowIndex = Convert.ToInt32(e.CommandArgument);
                    MechanismHangarsViewState.RemoveAt(rowIndex);
                    RefreshMechanismHangar();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_MechanismHangar_RowCommand", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_AddManufacturedProduct_Click(object sender, EventArgs e)
        {
            Page.Validate("AddManufacturedProduct");
            if (!Page.IsValid) return;
            try
            {
                var manufacturedProduct = new ManufacturedProduct
                {
                    CodeProduct = int.Parse(DropDownList_Product.SelectedValue),
                    CodeFactory = int.Parse(DropDownList_ManufacturedProductFactory.SelectedValue),
                    Description = TextBox_Description.Text.Trim(),
                    Product = new Product
                    {
                        CompoundName = DropDownList_Product.SelectedItem.Text,
                        Name = DropDownList_Product.SelectedItem.Text.Split('|')[0].Trim()
                    },
                    Factory = new Factory { CompoundName = DropDownList_ManufacturedProductFactory.SelectedItem.Text }
                };

                foreach (ListItem item in CheckBoxList_MaterialsUsed.Items)
                {
                    if (item.Selected)
                    {
                        var uiid = int.Parse(item.Value);
                        var material = MaterialsViewState.FirstOrDefault(x => x.Uiid == uiid);
                        manufacturedProduct.Materials.Add(new Material { Uiid = int.Parse(item.Value), Name = material.Name, ArabicName = material.ArabicName, IsFromUi = material.IsFromUi, OfTransformers = true });
                    }
                }


                ManufacturedProductsViewState.Add(manufacturedProduct);
                RefreshManufacturedProduct();
                ClearFormManufacturedProduct();
                var id = "tab_1_1_3";
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddManufacturedProduct_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_ManufacturedProduct_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteProduct", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rowIndex = Convert.ToInt32(e.CommandArgument);
                    ManufacturedProductsViewState.RemoveAt(rowIndex);
                    RefreshManufacturedProduct();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_ExorterActivity_RowCommand", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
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

                        if (legalInformation.Factories.Count == 0)
                        {
                            var lang1 = Master.Language.Split('-');
                            if (lang1[0] == "ar")
                            {
                                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "المرجو اضافة مصنع على الاقل", Enumerations.PopupImage.Error);
                            }
                            else
                            {
                                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Veuillez ajouter au moins une usine", Enumerations.PopupImage.Error);
                            }
                            return;
                        }

                        var currentVersionOperator = u.GetOperatorById(CurrentDeclarationId.Value);
                        if (currentVersionOperator == null) throw new Exception("No declaration with the supplied id was found in database !!");

                        var newOperator = new Operator
                        {
                            CodeOperatorType = (int)Enumerations.OperatorTypes.RawMaterialTransformers,
                            CodeDeclarant = ConnectedUser.Id,
                            CreatedDate = DateTime.Now,
                            Version = currentVersionOperator.Version + 1,
                            CodePreviousVersion = currentVersionOperator.Id,
                            //  IsCompany = RadioButton_IsCompany.Checked
                        };
                                             

                        legalInformation.CodeSourceSupplyOfRawMaterial = null;
                        legalInformation.CodeRawMaterialSupply = null;
                        legalInformation.CodeSourceOfRecycledRawMaterial = null;

                        if (int.Parse(DropDownList_SourceSupplyOfRawMaterial.SelectedValue) > 0) legalInformation.CodeSourceSupplyOfRawMaterial = int.Parse(DropDownList_SourceSupplyOfRawMaterial.SelectedValue);
                        if (int.Parse(DropDownList_RawMaterialSupply.SelectedValue) > 0) legalInformation.CodeRawMaterialSupply = int.Parse(DropDownList_RawMaterialSupply.SelectedValue);
                        if (int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue) > 0) legalInformation.CodeSourceOfRecycledRawMaterial = int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue);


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
                        newOperator.LegalInformation = legalInformation;

                        var classificationDemande = DeclarationLegalInformations.GetClassificationDemande(out string motifdemande);

                        newOperator.CodeClassificationDemande = classificationDemande.Id;
                        newOperator.MotifDemande = motifdemande;

                        var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;

                        var documents = DocumentsV2.DocumentsViewState;

                        documents.ForEach(x =>
                        {
                            if (x.DocumentType?.Name.ToLower().Equals("attestation de declaration")==false)
                            {
                                if (x.ID == 0)
                                {
                                    var pathOnServer = documentsRepositoryPath;
                                    pathOnServer += Guid.NewGuid();
                                    System.IO.Directory.CreateDirectory(pathOnServer);
                                    pathOnServer += @"\" + Path.GetFileName(x.PathOnServer);
                                    File.Move(x.PathOnServer, pathOnServer);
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
                        }
                        );

                        var companyActivity = new CompanyActivity
                        {
                            PrimaryActivityOfCompany = "",//TextBox_PrimaryActivityOfCompany.Text.Trim(),
                            SecondaryActivityOfCompany = !string.IsNullOrWhiteSpace(TextBox_SecondaryActivityOfCompany.Text) ? TextBox_SecondaryActivityOfCompany.Text : null
                        };


                        foreach (var item in MechanismHangarsViewState)
                        {
                            var x = new MechanismHangar
                            {
                                // CodeMechanismActivity = item.CodeMechanismActivity,
                                SerialNumber = item.SerialNumber,
                                DailyProductionCapacity__tons_ = item.DailyProductionCapacity__tons_
                            };

                            var mechanismActivity = MechanismActivitiesViewState.FirstOrDefault(a => a.Id == item.CodeMechanismActivity);
                            if (mechanismActivity == null)
                                x.CodeMechanismActivity = item.CodeMechanismActivity;
                            else
                            {
                                if (!mechanismActivity.IsFromUi)
                                    x.CodeMechanismActivity = mechanismActivity.Id;
                                else
                                {
                                    var p = new MechanismActivity { Name = mechanismActivity.Name, ArabicName = mechanismActivity.ArabicName, IsActif = false };
                                    u.AddMechanismActivity(p);
                                    x.CodeMechanismActivity = p.Id;
                                }
                            }

                            x.Factory = legalInformation.Factories.First(a => a.Uiid == item.CodeFactory);

                            companyActivity.MechanismHangars.Add(x);
                        }

                        u.AddMaterials(MaterialsViewState.Where(a => a.Id == 0).ToList());

                        var materialsIds = MaterialsViewState.Select(x => x.Id).ToList();
                        var materials = u.GetMaterialsByIds(materialsIds);

                        foreach (var item in ManufacturedProductsViewState)
                        {

                            var x = new ManufacturedProduct { Description = item.Description };

                            var product = ProductsViewState.FirstOrDefault(a => a.Id == item.CodeProduct);
                            if (product == null)
                                x.CodeProduct = item.CodeProduct;
                            else
                            {
                                if (!product.IsFromUi)
                                    x.CodeProduct = product.Id;
                                else
                                {
                                    var p = new Product { Name = product.Name, ArabicName = product.ArabicName, IsActif = false, OfTransformers = true };
                                    u.AddProduct(p);
                                    x.CodeProduct = p.Id;
                                }
                            }

                            var materialsToAdd = MaterialsViewState.Where(a => item.Materials.Select(b => b.Uiid).Contains(a.Uiid)).ToList();
                            x.Materials = materials.Where(z => materialsToAdd.Select(v => v.Id).Contains(z.Id)).ToList();

                            x.Factory = legalInformation.Factories.First(a => a.Uiid == item.CodeFactory);

                            companyActivity.ManufacturedProducts.Add(x);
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
                                MeteData = new Dictionary<string, object> { }
                            };

                            u.DoActionByActionName("System", ap);
                        }
                        tr.Complete();

                        try
                        {
                            u.SendNotificationRequiresValidation(ConnectedUser.FullName, Enumerations.OperatorTypes.RawMaterialTransformers, legalInformation.CompanyName, legalInformation.UnifiedIdentificationNumberOfCompany);
                        }
                        catch (Exception exMail)
                        {
                            Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                        }
                    }
                }
                ((MasterPage2)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessage,
                    Helpers.Enumerations.PopupImage.Success, "OK", "/../Search.aspx");
                //Response.Redirect("~/Search.aspx", true);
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
                Response.Redirect("~/Search.aspx", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Cancel_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_AddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("AddProduct");
                if (Page.IsValid)
                {
                    var product = new Product
                    {
                        Id = ProductsViewState.Select(x => x.Id).Max() + 1,
                        Name = TextBox_FrName.Text.Trim(),
                        ArabicName = TextBox_ArName.Text.Trim(),
                        IsFromUi = true
                    };

                    ProductsViewState.Add(product);
                    RefreshProducts();
                    UpdatePanel_ManufacturedProduct.Update();

                    var id = "tab_1_1_3";
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddProductModal();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddBagType_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void CustomValidatorProduct_Uniqueness_ServerValidate(object source, ServerValidateEventArgs args)
        {
            var name = TextBox_FrName.Text;

            var item = ProductsViewState.FirstOrDefault(x => x.Name.Trim().ToUpper().Equals(name.Trim().ToUpper()));
            args.IsValid = item == null;
        }

        protected void CustomValidator_MechanismActivity_ServerValidate(object source, ServerValidateEventArgs args)
        {
            var name = TextBox_MechanismActivityFrName.Text;

            var item = MechanismActivitiesViewState.FirstOrDefault(x => x.Name.Trim().ToUpper().Equals(name.Trim().ToUpper()));
            args.IsValid = item == null;
        }

        protected void LinkButton_AddMechanismActivity_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("AddMechanismActivity");
                if (Page.IsValid)
                {
                    var mechanismActivity = new MechanismActivity
                    {
                        Id = MechanismActivitiesViewState.Select(x => x.Id).Max() + 1,
                        Name = TextBox_MechanismActivityFrName.Text.Trim(),
                        ArabicName = TextBox_MechanismActivityArName.Text.Trim(),
                        IsFromUi = true
                    };

                    MechanismActivitiesViewState.Add(mechanismActivity);
                    RefreshMechanismActivities();
                    UpdatePanel_MechanismHangar.Update();

                    var id = "tab_1_1_2";
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddMechanismActivityModal();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddMechanismActivity_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_AddMaterialType_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("AddMaterialType");
                if (Page.IsValid)
                {
                    var material = new Material
                    {
                        // Id = MaterialsViewState.Select(x => x.Id).Max() + 1,
                        Uiid = MaterialsViewState == null || MaterialsViewState.Count == 0 ? 1 : MaterialsViewState.Select(x => x.Uiid).DefaultIfEmpty().Max() + 1,
                        Name = TextBox_TypeNameFr.Text.Trim(),
                        ArabicName = TextBox_TypeNameAr.Text.Trim(),
                        IsActif = false,
                        OfTransformers = true,
                        IsFromUi = true
                    };

                    MaterialsViewState.Add(material);
                    RefreshMaterialsUsed();
                    UpdatePanel_ManufacturedProduct.Update();

                    var id = "tab_1_1_3";
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddModal2();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddMaterialType_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void CustomValidatorMaterial_Uniqueness_ServerValidate(object source, ServerValidateEventArgs args)
        {
            var name = TextBox_TypeNameFr.Text;

            var item = MaterialsViewState.FirstOrDefault(x => x.Name.Trim().ToUpper().Equals(name.Trim().ToUpper()));
            args.IsValid = item == null;
        }

        public void RefreshMechanismHangar()
        {
            GridView_MechanismHangar.DataSource = MechanismHangarsViewState;
            GridView_MechanismHangar.DataBind();
        }

        public void RefreshManufacturedProduct()
        {
            GridView_ManufacturedProduct.DataSource = ManufacturedProductsViewState;
            GridView_ManufacturedProduct.DataBind();
        }

        public void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var sources = u.GetSourceSupplyOfRawMaterial();
                DropDownList_SourceSupplyOfRawMaterial.DataSource = sources;
                DropDownList_SourceSupplyOfRawMaterial.DataTextField = "CompoundName";
                DropDownList_SourceSupplyOfRawMaterial.DataValueField = "ID";
                DropDownList_SourceSupplyOfRawMaterial.DataBind();

                var materials = u.GetMaterials(ofTransformers: true);
                MaterialsViewState = materials;
                RefreshMaterialsUsed();
                // youssef 20042024 
                RefreshActivitesDeclarantes();
                //----------------------
                var products = u.GetProducts(ofTransformers: true);
                ProductsViewState = products;
                RefreshProducts();

                var mechanismActivities = u.GetMechanismActivities();
                MechanismActivitiesViewState = mechanismActivities;
                RefreshMechanismActivities();


                var rawMaterialSupplies = u.GetRawMaterialSupplies();
                DropDownList_RawMaterialSupply.DataSource = rawMaterialSupplies;
                DropDownList_RawMaterialSupply.DataTextField = "CompoundName";
                DropDownList_RawMaterialSupply.DataValueField = "Id";
                DropDownList_RawMaterialSupply.DataBind();

                var sourceOfRecycledRawMaterials = u.GetSourceOfRecycledRawMaterials();
                DropDownList_SourceOfRecycledRawMaterial.DataSource = sourceOfRecycledRawMaterials;
                DropDownList_SourceOfRecycledRawMaterial.DataTextField = "CompoundName";
                DropDownList_SourceOfRecycledRawMaterial.DataValueField = "Id";
                DropDownList_SourceOfRecycledRawMaterial.DataBind();

                RefreshListOfMechanismHangarFactories();
                RefreshListOfManufacturedProductFactories();


            }
        }

        public void RefreshProducts()
        {
            DropDownList_Product.Items.Clear();
            DropDownList_Product.DataSource = ProductsViewState;
            DropDownList_Product.DataTextField = "CompoundName";
            DropDownList_Product.DataValueField = "ID";
            DropDownList_Product.DataBind();
            DropDownList_Product.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));
        }

        public void RefreshMechanismActivities()
        {
            DropDownList_MechanismActivity.Items.Clear();
            DropDownList_MechanismActivity.DataSource = MechanismActivitiesViewState;
            DropDownList_MechanismActivity.DataTextField = "CompoundName";
            DropDownList_MechanismActivity.DataValueField = "ID";
            DropDownList_MechanismActivity.DataBind();
            DropDownList_MechanismActivity.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));
        }

        public void RefreshMaterialsUsed()
        {
            CheckBoxList_MaterialsUsed.Items.Clear();
            CheckBoxList_MaterialsUsed.DataSource = MaterialsViewState;
            CheckBoxList_MaterialsUsed.DataTextField = "Name";
            CheckBoxList_MaterialsUsed.DataValueField = "UIID";
            CheckBoxList_MaterialsUsed.DataBind();
        }
        public void RefreshActivitesDeclarantes()
        {
            using (var u = new UtilitiesClass())
            {
                CheckBoxList_ActivitesDeclarantes.Items.Clear();
                CheckBoxList_ActivitesDeclarantes.DataSource = u.GetActivitesDeclarantesByIdOperatorTypes(1);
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
                        CheckBoxList_ActivitesDeclarantes.Items.FindByValue(p.Id.ToString()).Selected = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "RefreshActivitesDeclarantes", ex);

            }
        }

        public void ClearFormMechanismHangar()
        {
            DropDownList_MechanismActivity.ClearSelection();
            TextBox_DailyProductionCapacity.Text = string.Empty;
            TextBox_SerialNumber.Text = string.Empty;
            DropDownList_MechanismHangarFactory.ClearSelection();
        }

        public void ClearFormManufacturedProduct()
        {
            DropDownList_Product.ClearSelection();
            TextBox_Description.Text = string.Empty;
            CheckBoxList_MaterialsUsed.ClearSelection();
            DropDownList_ManufacturedProductFactory.ClearSelection();
        }

        public void RefreshListOfMechanismHangarFactories()
        {
            DropDownList_MechanismHangarFactory.Items.Clear();
            DropDownList_MechanismHangarFactory.DataSource = ViewStateFactories;
            DropDownList_MechanismHangarFactory.DataTextField = "CompoundName";
            DropDownList_MechanismHangarFactory.DataValueField = "UIID";
            DropDownList_MechanismHangarFactory.DataBind();
            DropDownList_MechanismHangarFactory.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));
        }

        public void RefreshListOfManufacturedProductFactories()
        {
            DropDownList_ManufacturedProductFactory.Items.Clear();
            DropDownList_ManufacturedProductFactory.DataSource = ViewStateFactories;
            DropDownList_ManufacturedProductFactory.DataTextField = "CompoundName";
            DropDownList_ManufacturedProductFactory.DataValueField = "UIID";
            DropDownList_ManufacturedProductFactory.DataBind();
            DropDownList_ManufacturedProductFactory.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));
        }

        protected void CheckBox_IsCompany_CheckedChanged(object sender, EventArgs e)
        {
            DocumentsV2.IsCompany = true;
            DocumentsV2.Populate();
            DocumentsV2.RefreshFromPage();
        }

        protected void CheckBox_IsPhysicalPerson_CheckedChanged(object sender, EventArgs e)
        {
            DocumentsV2.IsCompany = false;
            DocumentsV2.Populate();
            DocumentsV2.RefreshFromPage();
        }

        protected void chk_infos_CheckedChanged(object sender, EventArgs e)
        {
            if (ForUpdate.HasValue && ForUpdate.Value)
            {
                if (chk_infos.Checked /*  && chk_consignes.Checked */)
                    LinkButton_SaveActivityDeclaration.Enabled = true;
                else
                    LinkButton_SaveActivityDeclaration.Enabled = false;
                updatePanel_Actions.Update();
            }
            else
            {
                if (/* /* chk_consignes.Checked && */  chk_infos.Checked)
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
                if (chk_infos.Checked /* && chk_consignes.Checked */)
                    LinkButton_SaveActivityDeclaration.Enabled = true;
                else
                    LinkButton_SaveActivityDeclaration.Enabled = false;
                updatePanel_Actions.Update();
            }
            else
            {
                if (/* chk_consignes.Checked && */ chk_infos.Checked)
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
                //// chk_consignes.Text = value;
           //     // //chk_consignes.Visible = true;
                LinkButton_SaveActivityDeclaration.Enabled = false;
            }
        }

        protected void LinkButton_SaveData_Click(object sender, EventArgs e)
        {
            try
            {
                using (var u = new UtilitiesClass())
                {
                    var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                    if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");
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
                    //        @operator.IsCompany = RadioButton_IsCompany.Checked;
                    var legalInformation = DeclarationLegalInformations.getDeclarationFromUserControl();

                    legalInformation.CodeSourceSupplyOfRawMaterial = null;
                    legalInformation.CodeRawMaterialSupply = null;
                    legalInformation.CodeSourceOfRecycledRawMaterial = null;

                    if (int.Parse(DropDownList_SourceSupplyOfRawMaterial.SelectedValue) > 0) legalInformation.CodeSourceSupplyOfRawMaterial = int.Parse(DropDownList_SourceSupplyOfRawMaterial.SelectedValue);
                    if (int.Parse(DropDownList_RawMaterialSupply.SelectedValue) > 0) legalInformation.CodeRawMaterialSupply = int.Parse(DropDownList_RawMaterialSupply.SelectedValue);
                    if (int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue) > 0) legalInformation.CodeSourceOfRecycledRawMaterial = int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue);

                    var dbLegalInformation = u.GetLegalInformationById(@operator.CodeLegalInformations);

                    PropertyCopier<LegalInformation, LegalInformation>.Copy(legalInformation, dbLegalInformation);

                    //---------------youssef 19062024
                    dbLegalInformation.CodeSourceSupplyOfRawMaterial = null;
                    dbLegalInformation.CodeRawMaterialSupply = null;
                    dbLegalInformation.CodeSourceOfRecycledRawMaterial = null;
                    if (int.Parse(DropDownList_SourceSupplyOfRawMaterial.SelectedValue) > 0) dbLegalInformation.CodeSourceSupplyOfRawMaterial = int.Parse(DropDownList_SourceSupplyOfRawMaterial.SelectedValue);
                    if (int.Parse(DropDownList_RawMaterialSupply.SelectedValue) > 0) dbLegalInformation.CodeRawMaterialSupply = int.Parse(DropDownList_RawMaterialSupply.SelectedValue);
                    if (int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue) > 0) dbLegalInformation.CodeSourceOfRecycledRawMaterial = int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue);
                    //--------------------------

                    var storesAdd = legalInformation.Stores.Where(x => !dbLegalInformation.Stores.Select(a => a.Id).Contains(x.Id)).ToList();
                    if (storesAdd.Count > 0) { storesAdd.ToList().ForEach(x => { x.CodeLegalInformation = dbLegalInformation.Id; u.AddStore(x); }); }

                    var FactoriesAdd = legalInformation.Factories.Where(x => !dbLegalInformation.Factories.Select(a => a.Id).Contains(x.Id)).ToList();
                    if (FactoriesAdd.Count > 0) { FactoriesAdd.ToList().ForEach(x => { x.CodeLegalInformation = dbLegalInformation.Id; u.AddFactory(x); }); }

                    u.UpdateLegalInformation(dbLegalInformation);

                    var companyActivity = u.GetCompanyActivityById(@operator.CodeCompanyActivity.Value);
                    if (companyActivity == null) throw new ArgumentException("No CompanyActivity was found in database with the supplied id !!");

                    var StoresToDelete = dbLegalInformation.Stores.Where(x => !legalInformation.Stores.Select(a => a.Id).Contains(x.Id)).ToList();
                    if (StoresToDelete.Count > 0) u.RemoveStores(StoresToDelete);

                    var mechanismHangarsToDelete = companyActivity.MechanismHangars.Where(x => !MechanismHangarsViewState.Select(a => a.Id).Contains(x.Id)).ToList();
                    mechanismHangarsToDelete.ForEach(x => companyActivity.MechanismHangars.Remove(x));
                    if (mechanismHangarsToDelete.Count > 0) u.RemoveMechanismHangars(mechanismHangarsToDelete);

                    var manufacturedProductsToDelete = companyActivity.ManufacturedProducts.Where(x => !ManufacturedProductsViewState.Select(a => a.Id).Contains(x.Id)).ToList();
                    manufacturedProductsToDelete.ForEach(x => companyActivity.ManufacturedProducts.Remove(x));
                    u.RemoveManufacturedProducts(manufacturedProductsToDelete);

                    var FactoriesToDelete = dbLegalInformation.Factories.Where(x => !legalInformation.Factories.Select(a => a.Id).Contains(x.Id)).ToList();
                    if (FactoriesToDelete.Count > 0) u.RemoveFactories(FactoriesToDelete);

                    var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
                    var documents = DocumentsV2.DocumentsViewState;

                    var documentsToDelete = @operator.Documents.Where(x => !documents.Select(a => a.ID).Contains(x.ID)).ToList();
                    var documentsToAdd = documents.Where(a => a.ID == 0).ToList();

                    documentsToDelete.ForEach(x => @operator.Documents.Remove(x));
                    if (documentsToDelete.Count > 0) u.RemoveDocuments(documentsToDelete);

                    documentsToAdd.ForEach(x =>
                    {
                        var pathOnServer = documentsRepositoryPath; pathOnServer += Guid.NewGuid(); System.IO.Directory.CreateDirectory(pathOnServer); pathOnServer += @"\" + Path.GetFileName(x.PathOnServer);
                        File.Move(x.PathOnServer, pathOnServer); x.PathOnServer = pathOnServer; x.CodeOperator = @operator.Id;
                        @operator.Documents.Add(x);
                    });

                    u.UpdateOperator(@operator);

                    companyActivity.PrimaryActivityOfCompany = "";
                    companyActivity.SecondaryActivityOfCompany = !string.IsNullOrWhiteSpace(TextBox_SecondaryActivityOfCompany.Text) ? TextBox_SecondaryActivityOfCompany.Text : null;

                    var mechanismHangarsToAdd = MechanismHangarsViewState.Where(a => a.Id == 0).ToList();
                    mechanismHangarsToAdd.ForEach(x => companyActivity.MechanismHangars.Add(new MechanismHangar
                    {
                        CodeMechanismActivity = x.CodeMechanismActivity,
                        SerialNumber = x.SerialNumber,
                        DailyProductionCapacity__tons_ = x.DailyProductionCapacity__tons_,
                        Factory = legalInformation.Factories.First(a => a.Uiid == x.CodeFactory)
                    }));

                    var manufacturedProductsToAdd = ManufacturedProductsViewState.Where(a => a.Id == 0).ToList();
                    var materialsIds = manufacturedProductsToAdd.SelectMany(x => x.Materials.Select(a => a.Id)).ToList();
                    var materials = u.GetMaterialsByIds(materialsIds);
                    foreach (var item in manufacturedProductsToAdd)
                    {
                        var x = new ManufacturedProduct { CodeProduct = item.CodeProduct, Description = item.Description };
                        var materialsToAdd = materials.Where(a => item.Materials.Select(b => b.Id).Contains(a.Id)).ToList();
                        x.Materials = materialsToAdd;
                        x.Factory = legalInformation.Factories.First(a => a.Uiid == item.CodeFactory);
                        companyActivity.ManufacturedProducts.Add(x);
                    }

                    u.UpdateCompanyActivity(companyActivity);

                    Response.Redirect("~/Accueil.aspx", true);
                }


            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_SaveData_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_RawMaterialSupply_SelectedIndexChanged(object sender, EventArgs e)
        {
            cacherDropdown();
        }

        void cacherDropdown()
        {
            DropDownList_SourceOfRecycledRawMaterial.Enabled = true;
            DropDownList_SourceSupplyOfRawMaterial.Enabled = true;

            RequiredFieldValidator_SourceOfRecycledRawMaterial.Enabled = true;
            RFV_SourceSupplyOfRawMaterial.Enabled = true;

            if (DropDownList_RawMaterialSupply.SelectedIndex == 1)
            {
                DropDownList_SourceOfRecycledRawMaterial.Enabled = false;
                DropDownList_SourceOfRecycledRawMaterial.SelectedIndex = 0;
                RequiredFieldValidator_SourceOfRecycledRawMaterial.Enabled = false;

            }
            if (DropDownList_RawMaterialSupply.SelectedIndex == 2)
            {
                DropDownList_SourceSupplyOfRawMaterial.Enabled = false;
                DropDownList_SourceSupplyOfRawMaterial.SelectedIndex = 0;
                RFV_SourceSupplyOfRawMaterial.Enabled = false;
            }
        }
    }
}