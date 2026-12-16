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
using System.Resources;
using System.Globalization;
using System.Threading;
using System.Reflection;
using System.Web.Services.Description;

namespace DeclarantPortal.ActivityDeclaration
{
    public partial class PlasticRmTransformers : System.Web.UI.Page
    {
        ResourceManager rm;
        CultureInfo ci;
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
                if (!IsPostBack)
                {
                    DocumentsV2.CodeOperatorType = (int)Enumerations.OperatorTypes.PlasticsRecyclers;

                    //var value = HelperClass.getConsignesGenerales();
                    //if (!string.IsNullOrEmpty(value))
                    //{
                    //   // chk_consignes.Text = value;
                    //    //chk_consignes.Visible = true;
                    //    LinkButton_SaveActivityDeclaration.Enabled = false;
                    //}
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

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    LoadString(Master.Language);
                    //Populate();
                    RefreshMechanismHangar();
                    RefreshManufacturedProduct();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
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
                    Factory = new Factory
                    {
                        Uiid = int.Parse(DropDownList_MechanismHangarFactory.SelectedValue),
                        CompoundName = DropDownList_MechanismHangarFactory.SelectedItem.ToString(),
                    }
                };

                if (!double.TryParse(TextBox_DailyProductionCapacity.Text, out var @decimal))
                    throw new ArgumentException("Couldnt parse the text : TextBox_DailyProductionCapacity");
                mechanismHangar.DailyProductionCapacity__tons_ = @decimal;

                var code = TextBox_SerialNumber.Text;
                mechanismHangar.SerialNumber = code;

                mechanismHangar.MechanismActivity = new MechanismActivity { CompoundName = DropDownList_MechanismActivity.SelectedItem.Text };
                MechanismHangarsViewState.Add(mechanismHangar);
                RefreshMechanismHangar();
                ClearFormMechanismHangar();

                var id = "tab_1_1_2";
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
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

                var id = "tab_1_1_2";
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

                var receiptPath = string.Empty;
                using (var u = new UtilitiesClass())
                {
                    var legalInformation = DeclarationLegalInformations.getDeclarationFromUserControl();

                    //-------------------- verifier les deux dates
                    if (legalInformation.CreationDateCompany>DateTime.Now)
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

                    var @operator = new Operator
                    {
                        CodeOperatorType = (int)Enumerations.OperatorTypes.RawMaterialTransformers,
                        CodeDeclarant = ConnectedUser.Id,
                        CreatedDate = DateTime.Now,
                        Version = 0,
                     //   IsCompany = RadioButton_IsCompany.Checked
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

                    legalInformation.CodeSourceSupplyOfRawMaterial = null;
                    legalInformation.CodeRawMaterialSupply = null;
                    legalInformation.CodeSourceOfRecycledRawMaterial = null;

                    legalInformation.CodeSourceSupplyOfRawMaterial = int.Parse(DropDownList_SourceSupplyOfRawMaterial.SelectedValue);
                    legalInformation.CodeRawMaterialSupply = int.Parse(DropDownList_RawMaterialSupply.SelectedValue);
                    if (int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue) > 0) legalInformation.CodeSourceOfRecycledRawMaterial = int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue);

                  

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

                   // @operator.LegalInformation = legalInformation;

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
                        //@operator.Documents.Add(x);
                    });
                                  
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

                  //  @operator.CompanyActivity = companyActivity;
                                  

                    Guid instanceId;
                    using (var xu = new ExternalAccessClass())
                        instanceId = xu.StartWorkflowValidationDeclaration(ConnectedUser.FullName, "", "", ConnectedUser.Id.ToString());
                    if (instanceId == null) throw new Exception("Workflow can't be started !!");
                    @operator.InstanceId = instanceId;

                    u.UpdateOperator(@operator);

                    receiptPath = GenerateDocuments.GenerateReceipt(@operator, Enumerations.OperatorTypes.RawMaterialTransformers);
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
                }
                Session[Enumerations.SessionKeywords.ReceiptPathToDownload.ToString()] = receiptPath;
                ((MasterPage2)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessageDemand,
                    Helpers.Enumerations.PopupImage.Success, "OK", "/../Accueil.aspx");
                //Response.Redirect("~/Accueil.aspx", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_SaveActivityDeclaration_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, ex.Message, Enumerations.PopupImage.Error);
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

                    var id = "tab_1_1_2";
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

                    var id = "tab_1_1_2";
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddMaterialModal();", true);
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
            // y 20042024
            CheckBoxList_ActivitesDeclarantes.ClearSelection();
            DropDownList_ManufacturedProductFactory.ClearSelection();
        }

        public void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var sources = u.GetSourceSupplyOfRawMaterial();
                DropDownList_SourceSupplyOfRawMaterial.Items.Clear();
                DropDownList_SourceSupplyOfRawMaterial.DataSource = sources;
                DropDownList_SourceSupplyOfRawMaterial.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
                DropDownList_SourceSupplyOfRawMaterial.DataValueField = "ID";
                DropDownList_SourceSupplyOfRawMaterial.DataBind();
                if ((Master.Language == "fr-FR"))
                    DropDownList_SourceSupplyOfRawMaterial.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
                else
                    DropDownList_SourceSupplyOfRawMaterial.Items.Insert(0, new ListItem("--إختر--", "-1"));

                var materials = u.GetMaterials(ofTransformers: true);
                MaterialsViewState = materials;
                RefreshMaterialsUsed();
                // youssef 20042024 
                RefreshActivitesDeclarantes();
                //----------------------
                var mechanismActivities = u.GetMechanismActivities();
                MechanismActivitiesViewState = mechanismActivities;
                RefreshMechanismActivities();

                var products = u.GetProducts(ofTransformers: true);
                ProductsViewState = products;
                RefreshProducts();

                var rawMaterialSupplies = u.GetRawMaterialSupplies();
                DropDownList_RawMaterialSupply.Items.Clear();
                DropDownList_RawMaterialSupply.DataSource = rawMaterialSupplies;
                DropDownList_RawMaterialSupply.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
                DropDownList_RawMaterialSupply.DataValueField = "Id";
                DropDownList_RawMaterialSupply.DataBind();
                if ((Master.Language == "fr-FR"))
                    DropDownList_RawMaterialSupply.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
                else
                    DropDownList_RawMaterialSupply.Items.Insert(0, new ListItem("--إختر--", "-1"));

                var sourceOfRecycledRawMaterials = u.GetSourceOfRecycledRawMaterials();
                DropDownList_SourceOfRecycledRawMaterial.Items.Clear();
                DropDownList_SourceOfRecycledRawMaterial.DataSource = sourceOfRecycledRawMaterials;
                DropDownList_SourceOfRecycledRawMaterial.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
                DropDownList_SourceOfRecycledRawMaterial.DataValueField = "Id";
                DropDownList_SourceOfRecycledRawMaterial.DataBind();
                if ((Master.Language == "fr-FR"))
                    DropDownList_SourceOfRecycledRawMaterial.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
                else
                    DropDownList_SourceOfRecycledRawMaterial.Items.Insert(0, new ListItem("--إختر--", "-1"));

                RefreshListOfMechanismHangarFactories();
                RefreshListOfManufacturedProductFactories();

            }
        }

        public void RefreshProducts()
        {
            DropDownList_Product.Items.Clear();
            DropDownList_Product.DataSource = ProductsViewState;
            DropDownList_Product.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
            DropDownList_Product.DataValueField = "ID";
            DropDownList_Product.DataBind();
            if ((Master.Language == "fr-FR"))
                DropDownList_Product.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
            else
                DropDownList_Product.Items.Insert(0, new ListItem("--إختر--", "-1"));
        }

        public void RefreshMechanismActivities()
        {
            DropDownList_MechanismActivity.Items.Clear();
            DropDownList_MechanismActivity.DataSource = MechanismActivitiesViewState;
            DropDownList_MechanismActivity.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
            DropDownList_MechanismActivity.DataValueField = "ID";
            DropDownList_MechanismActivity.DataBind();
            if ((Master.Language == "fr-FR"))
                DropDownList_MechanismActivity.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
            else
                DropDownList_MechanismActivity.Items.Insert(0, new ListItem("--إختر--", "-1"));
        }

        public void RefreshMaterialsUsed()
        {
            CheckBoxList_MaterialsUsed.Items.Clear();
            CheckBoxList_MaterialsUsed.DataSource = MaterialsViewState;
            CheckBoxList_MaterialsUsed.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName";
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
        }
        public void RefreshListOfMechanismHangarFactories()
        {
            DropDownList_MechanismHangarFactory.Items.Clear();
            DropDownList_MechanismHangarFactory.DataSource = ViewStateFactories;
            DropDownList_MechanismHangarFactory.DataTextField = "CompoundName";
            DropDownList_MechanismHangarFactory.DataValueField = "UIID";
            DropDownList_MechanismHangarFactory.DataBind();
            if ((Master.Language == "fr-FR"))
                DropDownList_MechanismHangarFactory.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
            else
                DropDownList_MechanismHangarFactory.Items.Insert(0, new ListItem("--إختر--", "-1"));
        }

        public void RefreshListOfManufacturedProductFactories()
        {
            DropDownList_ManufacturedProductFactory.Items.Clear();
            DropDownList_ManufacturedProductFactory.DataSource = ViewStateFactories;
            DropDownList_ManufacturedProductFactory.DataTextField = "CompoundName";
            DropDownList_ManufacturedProductFactory.DataValueField = "UIID";
            DropDownList_ManufacturedProductFactory.DataBind();
            if ((Master.Language == "fr-FR"))
                DropDownList_ManufacturedProductFactory.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
            else
                DropDownList_ManufacturedProductFactory.Items.Insert(0, new ListItem("--إختر--", "-1"));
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
            if (chk_infos.Checked /* && chk_consignes.Checked */) //if (chk_infos.Checked /* && chk_consignes.Checked */)
                {
                LinkButton_SaveActivityDeclaration.Enabled = true;
              //  LinkButton_Enregistrer.Enabled = true;
            }
            else
            {
                LinkButton_SaveActivityDeclaration.Enabled = false;
           //     LinkButton_Enregistrer.Enabled = false;
            }

            updatePanel_Actions.Update();

        }

        protected void chk_consignes_CheckedChanged(object sender, EventArgs e)
        {
            if (/* chk_consignes.Checked && */ chk_infos.Checked)
            {
                LinkButton_SaveActivityDeclaration.Enabled = true;
          //      LinkButton_Enregistrer.Enabled = true;
            }
            else
                {
                    LinkButton_SaveActivityDeclaration.Enabled = false;
              //  LinkButton_Enregistrer.Enabled = false;
            }
                updatePanel_Actions.Update();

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

            ViewStateStores.ToList().OrderBy(x => x.Name);
        }

        private void GetDeletedStoreFromDeclaration_UC(Store store)
        {
            var storeToDelete = ViewStateFactories.FirstOrDefault(x => x.Uiid == store.Uiid);
            ViewStateFactories.Remove(storeToDelete);
        }
        #endregion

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
            href3.InnerText = rm.GetString("Master_a53", ci);
            S2.InnerText = rm.GetString("Master_a53", ci);
            href_tab1.InnerText = rm.GetString("href_tab1", ci);
            href_tab2.InnerText = rm.GetString("href_tab2", ci);
            href_tab3.InnerText = rm.GetString("href_tab3", ci);
            L9.InnerText = rm.GetString("L9", ci);
            L10.InnerText = rm.GetString("L10", ci);

            //S_Company.InnerText = rm.GetString("S_Company", ci);
          //  S_PP.InnerText = rm.GetString("S_PP", ci);
            s_CV_CompanyPhysicalPerson.InnerText = rm.GetString("s_CV_CompanyPhysicalPerson", ci);
            S_SA.InnerText = rm.GetString("S_SA", ci);
            S_PM.InnerText = rm.GetString("S_PM", ci);
            L_AM.InnerText = rm.GetString("L_AM", ci);

            S_SaveActivityDeclaration.InnerText = rm.GetString("S_SaveActivityDeclaration", ci);
            //----------y 20042024
            S_EnregistrerActivityDeclaration.InnerText = rm.GetString("S_EnregistrerActivityDeclaration", ci);
            //----------y 20042024

            S_Cancel.InnerText = rm.GetString("S_Cancel", ci);
            chk_infos.Text = rm.GetString("chk_infos", ci);
            L_U.InnerText = rm.GetString("L_U", ci);
            S_AMP.InnerText = rm.GetString("S_AMP", ci);
            S_SAMP.InnerText = rm.GetString("S_SAMP", ci);
            GridView_MechanismHangar.EmptyDataText = rm.GetString("G1", ci);
            GridView_MechanismHangar.Columns[0].HeaderText = rm.GetString("GridView_MechanismHangar_0", ci);
            GridView_MechanismHangar.Columns[1].HeaderText = rm.GetString("GridView_MechanismHangar_1", ci);
            GridView_MechanismHangar.Columns[2].HeaderText = rm.GetString("GridView_MechanismHangar_2", ci);
            GridView_MechanismHangar.Columns[3].HeaderText = rm.GetString("GridView_MechanismHangar_3", ci);
            GridView_MechanismHangar.Columns[4].HeaderText = rm.GetString("Actions", ci);
            for (var i = 0; i < GridView_MechanismHangar.Rows.Count; i++)
            {
                var l = GridView_MechanismHangar.Rows[i].FindControl("LinkButton_DeleteMechanism") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("LinkButton_Delete", ci));
                }
            }
            L_NS.InnerText = rm.GetString("L_NS", ci);
            L_CJ.InnerText = rm.GetString("L_CJ", ci);
            S_Decimal.InnerText = rm.GetString("S_Decimal", ci);
            LinkButton_AddBagTypes.Attributes.Add("title", rm.GetString("LinkButton_AddBagTypes", ci));
            S_AM.InnerText = rm.GetString("S_AM", ci);
            S_NF.InnerText = rm.GetString("S_NF", ci);
            S_NA.InnerText = rm.GetString("S_NA", ci);
            S29.InnerText = rm.GetString("S29", ci);
            CV_Existe.InnerText = rm.GetString("S33", ci);
            S_Cancel2.InnerText = rm.GetString("S_Cancel", ci);
            S_save.InnerText = rm.GetString("S17", ci);
            S_PF.InnerText = rm.GetString("S_PF", ci);
            GridView_ManufacturedProduct.EmptyDataText = rm.GetString("G1", ci);
            GridView_ManufacturedProduct.Columns[0].HeaderText = rm.GetString("GridView_ManufacturedProduct_0", ci);
            GridView_ManufacturedProduct.Columns[1].HeaderText = rm.GetString("GridView_ManufacturedProduct_1", ci);
            GridView_ManufacturedProduct.Columns[2].HeaderText = rm.GetString("GridView_ManufacturedProduct_2", ci);
            GridView_ManufacturedProduct.Columns[3].HeaderText = rm.GetString("GridView_ManufacturedProduct_3", ci);
            GridView_ManufacturedProduct.Columns[4].HeaderText = rm.GetString("Actions", ci);
            for (var i = 0; i < GridView_ManufacturedProduct.Rows.Count; i++)
            {
                var l = GridView_ManufacturedProduct.Rows[i].FindControl("LinkButton_DeleteProduct") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("LinkButton_Delete", ci));
                }
            }
            L_D.InnerText = rm.GetString("L_D", ci);  // y 18042024
            L_DP.InnerText = rm.GetString("L_DP", ci);
            L_U2.InnerText = rm.GetString("L_U", ci);
            L_TMU.InnerText = rm.GetString("L_TMU", ci);
            LinkButton_btn_red_pink.Attributes.Add("title", rm.GetString("btn_red_pink", ci));
            LinkButton_btn_red_pink2.Attributes.Add("title", rm.GetString("btn_red_pink", ci));
            LinkButton_AddManufacturedProduct.Attributes.Add("title", rm.GetString("LinkButton_ExporterActivity", ci));
            Span1.InnerText = rm.GetString("S_note", ci);
            Span2.InnerText = rm.GetString("s_ajouter", ci);
            Span3.InnerText = rm.GetString("s_BR", ci);
            LinkButton_AddMechanismHangar.Attributes.Add("title", rm.GetString("LinkButton_ExporterActivity", ci));
            S_DP.InnerText = rm.GetString("S_DP", ci);
            L_NF.InnerText = rm.GetString("L_NF", ci);
            L_NA.InnerText = rm.GetString("L_NA", ci);
            L_NF2.InnerText = rm.GetString("L_NF", ci);
            L_NA2.InnerText = rm.GetString("L_NA", ci);
            S_TMU.InnerText = rm.GetString("S_TMU", ci);
            S_Cancel3.InnerText = rm.GetString("S_Cancel", ci);
            S_save2.InnerText = rm.GetString("S17", ci);
            S_Cancel4.InnerText = rm.GetString("S_Cancel", ci);
            S_save3.InnerText = rm.GetString("S17", ci);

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

                // y 18062024
            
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

                // y 18062024
              
            }

            DeclarationLegalInformations.LoadString(rm, ci, lang);
            DocumentsV2.LoadString(rm, ci, lang);
            PopulateConsigne();
            Populate();
            RefreshManufacturedProduct();
            RefreshMechanismHangar();
        }

        private void PopulateConsigne()
        {
            var value = HelperClass.getConsignesGenerales(Master.Language);
            if (!string.IsNullOrEmpty(value))
            {
               // chk_consignes.Text = value;
                //chk_consignes.Visible = true;
                LinkButton_SaveActivityDeclaration.Enabled = false;
      //          LinkButton_Enregistrer.Enabled = false;
            }
        }

        protected void GridView_MechanismHangar_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo(Master.Language);
                var rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
                var ci = Thread.CurrentThread.CurrentCulture;
                var l = e.Row.FindControl("LinkButton_DeleteMechanism") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("LinkButton_Delete", ci));
                }
            }
        }

        protected void GridView_ManufacturedProduct_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo(Master.Language);
                var rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
                var ci = Thread.CurrentThread.CurrentCulture;
                var l = e.Row.FindControl("LinkButton_DeleteProduct") as LinkButton;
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
                        CodeOperatorType = (int)Enumerations.OperatorTypes.RawMaterialTransformers,
                        CodeDeclarant = ConnectedUser.Id,
                        CreatedDate = DateTime.Now,
                        Version = 0,
                     //   IsCompany = RadioButton_IsCompany.Checked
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

                    legalInformation.CodeSourceSupplyOfRawMaterial = null;
                    legalInformation.CodeRawMaterialSupply = null;
                    legalInformation.CodeSourceOfRecycledRawMaterial = null;
                    if (int.Parse(DropDownList_SourceSupplyOfRawMaterial.SelectedValue)>0)       legalInformation.CodeSourceSupplyOfRawMaterial = int.Parse(DropDownList_SourceSupplyOfRawMaterial.SelectedValue);
                    if (int.Parse(DropDownList_RawMaterialSupply.SelectedValue) > 0) legalInformation.CodeRawMaterialSupply = int.Parse(DropDownList_RawMaterialSupply.SelectedValue);
                    if (int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue) > 0) legalInformation.CodeSourceOfRecycledRawMaterial = int.Parse(DropDownList_SourceOfRecycledRawMaterial.SelectedValue);
                                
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

                    // @operator.LegalInformation = legalInformation;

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
                                     

                    Guid instanceId;
                    using (var xu = new ExternalAccessClass())
                        instanceId = xu.StartWorkflowEnregistrerDeclaration(ConnectedUser.FullName, "", "", ConnectedUser.Id.ToString());
                    if (instanceId == null) throw new Exception("Workflow can't be started !!");
                    @operator.InstanceId = instanceId;

                    u.UpdateOperator(@operator);
                   
                }
               

                Response.Redirect("~/Accueil.aspx", false);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Enregistrer_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_RawMaterialSupply_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList_SourceOfRecycledRawMaterial.Enabled = true;
            DropDownList_SourceSupplyOfRawMaterial.Enabled = true;    

            RequiredFieldValidator_SourceOfRecycledRawMaterial.Enabled = true;
            RFV_SourceSupplyOfRawMaterial.Enabled = true;

            if (DropDownList_RawMaterialSupply.SelectedIndex==1)
            {
                DropDownList_SourceOfRecycledRawMaterial.Enabled = false;
                DropDownList_SourceOfRecycledRawMaterial.SelectedIndex = 0;
                RequiredFieldValidator_SourceOfRecycledRawMaterial.Enabled=false;            
            }
            if (DropDownList_RawMaterialSupply.SelectedIndex == 2)
            {         
                DropDownList_SourceSupplyOfRawMaterial.Enabled = false;
                DropDownList_SourceSupplyOfRawMaterial.SelectedIndex = 0;
                RFV_SourceSupplyOfRawMaterial.Enabled =false ;
            }

        }
    }
}