using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using Utilities;
using Helpers;
using System.Globalization;
using System.Resources;
using System.Threading;
using System.Reflection;

namespace DeclarantPortal.UserControls
{
    public partial class DeclarationLegalInformations : System.Web.UI.UserControl
    {

        public delegate void addedFactoryControlDelegate(Factory factory);
        public event addedFactoryControlDelegate GetAddedFactoryFromLegalInformations_UC;

        public delegate void updatedFactoryControlDelegate(Factory factory);
        public event updatedFactoryControlDelegate GetUpdatedFactoryFromLegalInformations_UC;

        public delegate void deletedFactoryControlDelegate(Factory factory);
        public event deletedFactoryControlDelegate GetDeletedFactoryFromLegalInformations_UC;

        public delegate void addedStoreControlDelegate(Store store);
        public event addedStoreControlDelegate GetAddedStoreFromLegalInformations_UC;

        public delegate void updatedStoreControlDelegate(Store store);
        public event updatedStoreControlDelegate GetUpdatedStoreFromLegalInformations_UC;

        public delegate void deletedStoreControlDelegate(Store store);
        public event deletedStoreControlDelegate GetDeletedStoreFromLegalInformations_UC;

        public List<Factory> ViewStateFactories
        {
            get
            {
                if (ViewState["ViewStateFactories"] == null) ViewState["ViewStateFactories"] = new List<Factory>();
                return ViewState["ViewStateFactories"] as List<Factory>;
            }
            set => ViewState["ViewStateFactories"] = value;
        }
        public List<Store> ViewStateStores
        {
            get
            {
                if (ViewState["ViewStateStores"] == null) ViewState["ViewStateStores"] = new List<Store>();
                return ViewState["ViewStateStores"] as List<Store>;
            }
            set => ViewState["ViewStateStores"] = value;
        }

        public bool? ForEdit
        {
            get
            {
                if (ViewState["ForEdit"] == null || !bool.TryParse(ViewState["ForEdit"].ToString(), out var _forEdit))
                    return null;
                return _forEdit;
            }
            set => ViewState["ForEdit"] = value;
        }

        public bool? ForCorrection
        {
            get
            {
                if (ViewState["ForCorrection"] == null || !bool.TryParse(ViewState["ForCorrection"].ToString(), out var _forCorrection))
                    return null;
                return _forCorrection;
            }
            set => ViewState["ForCorrection"] = value;
        }

        public bool? ForView
        {
            get
            {
                if (ViewState["ForView"] == null || !bool.TryParse(ViewState["ForView"].ToString(), out var _forView))
                    return null;
                return _forView;
            }
            set => ViewState["ForView"] = value;
        }

        public string lang
        {
            get
            {
                return Session["Lang"] as string;
            }

        }

        public LegalInformation CurrentLegalInformation
        {
            get
            {
                if (ViewState["CurrentLegalInformation"] == null)
                {
                    if (!ForEdit.HasValue || ForEdit == false) return null;
                    throw new ArgumentException("The Control user is for edit but ViewState is null");
                }
                return ViewState["CurrentLegalInformation"] as LegalInformation;
            }
            set => ViewState["CurrentLegalInformation"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
              
                if (!Page.IsPostBack)
                {
                    //CompareEndTodayValidator.ValueToCompare = DateTime.Now.ToString("dd/MM/yyyy");
                    //CompareEndTodayValidator2.ValueToCompare = DateTime.Now.ToString("dd/MM/yyyy");
                    //----youssef 19042024 
                    PopulateFormesJuridique();

                    if (ForEdit.HasValue && ForEdit.Value)
                    {
                        PopulateUserControl();
                    }

                    if (ForView.HasValue && ForView.Value)
                    {
                        MakeItReadOnly();
                    }


                    //PopulateFactoryRegions();
                    //PopulateStoreRegions();
                    //PopulateClassificationDemande();

                }

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }


        private void PopulateClassificationDemande()
        {
            using (var u = new UtilitiesClass())
            {
                RBL_ClassificationDemande.DataSource = u.GetClassifications();
                RBL_ClassificationDemande.DataValueField = "Id";
                RBL_ClassificationDemande.DataTextField = (lang == "fr-FR") ? "Name" : "ArabicName"; // "Name";
                RBL_ClassificationDemande.DataBind();
            }

            if (RBL_ClassificationDemande != null && RBL_ClassificationDemande.Items.Count > 0)
            {

                // Declaration Mode
                if (!ForEdit.HasValue && !ForView.HasValue)
                {
                    div_ClassificationDemande.Visible = true;
                    RBL_ClassificationDemande.SelectedIndex = 0;
                    RBL_ClassificationDemande.Enabled = false;
                    RFV_ClassificationDemande.ValidationGroup = "";
                    RefreshMotifDemande();
                }

                // Edit Mode
                if (ForEdit.HasValue && ForEdit.Value)
                {
                    div_ClassificationDemande.Visible = true;
                    RFV_ClassificationDemande.ValidationGroup = "ActivityDeclarationValidate";
                    RBL_ClassificationDemande.Items[0].Enabled = false;
                }

                // View Mode
                if (ForView.HasValue && ForView.Value)
                {
                    RFV_ClassificationDemande.ValidationGroup = "";
                    div_motifDemande.Visible = false;
                    div_ClassificationDemande.Visible = false;
                }

                if (ForCorrection.HasValue && ForCorrection.Value)
                {
                    RFV_ClassificationDemande.ValidationGroup = "";
                    div_motifDemande.Visible = false;
                    div_ClassificationDemande.Visible = false;
                }

            }

        }

        protected void CustomValidator_Uniqueness_ServerValidate(object source, ServerValidateEventArgs args)
        {
            //try
            //{
            //    using (var u = new UtilitiesClass())
            //    {
            //        var codeTypeOperator = 0;
            //        if (Request.Url.AbsoluteUri.Contains("ImportersDistributorsOfPlasticRM"))
            //            codeTypeOperator = (int)Enumerations.OperatorTypes.RawMaterialDistributors;
            //        else if (Request.Url.AbsoluteUri.Contains("ImportersExportersOfPlasticBags"))
            //            codeTypeOperator = (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags;
            //        else if (Request.Url.AbsoluteUri.Contains("PlasticRecyclers"))
            //            codeTypeOperator = (int)Enumerations.OperatorTypes.PlasticsRecyclers;
            //        else if (Request.Url.AbsoluteUri.Contains("PlasticRMTransformers"))
            //            codeTypeOperator = (int)Enumerations.OperatorTypes.RawMaterialTransformers;


            //        var _operator = !ForEdit.HasValue || !ForEdit.Value ? u.GetOperatorByIdentifierForATypeOperator(codeTypeOperator, TextBox_UnifiedIdentificationNumberOfCompany.Text.Trim(),
            //                                                                      TextBox_CompanyName.Text.Trim(), TextBox_AbbreviationCompanyName.Text.Trim())
            //                                                               : u.GetOperatorByIdentifierForATypeOperatorExceptParrents(codeTypeOperator, CurrentLegalInformation.Id, TextBox_UnifiedIdentificationNumberOfCompany.Text.Trim(),
            //                                                                      TextBox_CompanyName.Text.Trim(), TextBox_AbbreviationCompanyName.Text.Trim());

            //        args.IsValid = _operator == null;

            //        if (!args.IsValid)
            //        {
            //            var id = ForEdit.HasValue && ForEdit.Value ? "tab_1_1_2" : "tab_1_1_1";
            //            ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "CustomValidator_Uniqueness_ServerValidate", ex);
            //    ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            //}
        }

        public LegalInformation getDeclarationFromUserControl()
        {
            var culture = CultureInfo.CreateSpecificCulture("fr-FR");
            var styles = DateTimeStyles.None;

            var declaration = new LegalInformation
            {
                CompanyName = TextBox_CompanyName.Text.Trim(),
                AbbreviationCompanyName = TextBox_AbbreviationCompanyName.Text.Trim(),
                Email = TextBox_Email.Text.Trim(),
                ResponsiblePerson = TextBox_ResponsiblePerson.Text.Trim(),          
                SocialHeadquarters = TextBox_SocialHeadquarters.Text.Trim(),
                NumTel = TextBox_NumTel.Text,
                NumTelResponsiblePerson = TextBox_NumTelResponsiblePerson.Text,
                NameOfCompanyOwner = TextBox_NameOfCompanyOwner.Text.Trim()
            };

            if (int.Parse(DropDownList_LegalSystem.SelectedValue) > 0) declaration.IdFormeJuridique = int.Parse(DropDownList_LegalSystem.SelectedValue);

            if (string.IsNullOrEmpty(TextBox_UnifiedIdentificationNumberOfCompany.Text) == false)
            {
                //--youssef 24052024
                //if (!int.TryParse(TextBox_UnifiedIdentificationNumberOfCompany.Text, out var _code))
                //    throw new ArgumentException("Couldnt parse the text : TextBox_UnifiedIdentificationNumberOfCompany");
                declaration.UnifiedIdentificationNumberOfCompany = TextBox_UnifiedIdentificationNumberOfCompany.Text;//_code.ToString();
            }
            if (string.IsNullOrEmpty(TextBox_CommercialRegistrationNum.Text) == false)
            {
                //if (!int.TryParse(TextBox_CommercialRegistrationNum.Text, out var _code))
                //    throw new ArgumentException("Numéro du RC non valide : TextBox_CommercialRegistrationNum");
                declaration.CommercialRegistrationNum = TextBox_CommercialRegistrationNum.Text;// _code;
            }
            if (string.IsNullOrEmpty(TextBox_CreationDateCompany.Text) == false)
            {
                if (!DateTime.TryParse(TextBox_CreationDateCompany.Text, culture, styles, out var _date))
                    throw new ArgumentException("Date début d'activité non valide : TextBox_CreationDateCompany");
                declaration.CreationDateCompany = _date; // DateTime.Parse(_date.ToShortDateString(), culture);
            }
            if (string.IsNullOrEmpty(TextBox_DateOfStartActivity.Text) == false)
            {
                if (!DateTime.TryParse(TextBox_DateOfStartActivity.Text, culture, styles, out var _date))
                    throw new ArgumentException("Date de création non valide : TextBox_DateOfStartActivity");
                declaration.DateOfStartActivity = _date;// DateTime.Parse(_date.ToShortDateString(), culture);
            }

            if (string.IsNullOrEmpty(TextBox_NumberOfJobPositions.Text) == false)
            {
                //if (!int.TryParse(TextBox_NumberOfJobPositions.Text, out var _code))
                //    throw new ArgumentException("Nombre d'emplois non valide : TextBox_NumberOfJobPositions");
                declaration.NumberOfJobPositions = TextBox_NumberOfJobPositions.Text;// _code;
            }
            if (string.IsNullOrEmpty(TextBox_Capital.Text) == false)
            {
                //if (!double.TryParse(TextBox_Capital.Text, out var _decimal))
                //    throw new ArgumentException("Capital non valide : TextBox_Capital");
                declaration.Capital = TextBox_Capital.Text;// _decimal;
            }


            declaration.Factories = ViewStateFactories;

            declaration.Factories.ToList().ForEach(x => { x.Region = null; x.Province = null; x.Commune = null; });

            declaration.Stores = ViewStateStores;

            declaration.Stores.ToList().ForEach(x => { x.Region = null; x.Province = null; x.Commune = null; });

            return declaration;
        }


        public void PopulateUserControl()
        {
            var culture = CultureInfo.CreateSpecificCulture("fr-FR");

            TextBox_CompanyName.Text = CurrentLegalInformation.CompanyName;
            TextBox_AbbreviationCompanyName.Text = CurrentLegalInformation.AbbreviationCompanyName;
            TextBox_Email.Text = CurrentLegalInformation.Email;
            TextBox_ResponsiblePerson.Text = CurrentLegalInformation.ResponsiblePerson;
            DropDownList_LegalSystem.SelectedValue = CurrentLegalInformation.IdFormeJuridique.ToString();
            TextBox_SocialHeadquarters.Text = CurrentLegalInformation.SocialHeadquarters;
            TextBox_NumTel.Text = CurrentLegalInformation.NumTel;
            TextBox_NumTelResponsiblePerson.Text = CurrentLegalInformation.NumTelResponsiblePerson;
            TextBox_NameOfCompanyOwner.Text = CurrentLegalInformation.NameOfCompanyOwner;
            TextBox_UnifiedIdentificationNumberOfCompany.Text = CurrentLegalInformation.UnifiedIdentificationNumberOfCompany;
            TextBox_CommercialRegistrationNum.Text = CurrentLegalInformation.CommercialRegistrationNum;
            if (CurrentLegalInformation.CreationDateCompany != null) TextBox_CreationDateCompany.Text = CurrentLegalInformation.CreationDateCompany.Value.ToString("dd/MM/yyyy").ToString(culture);
            if (CurrentLegalInformation.DateOfStartActivity != null) TextBox_DateOfStartActivity.Text = CurrentLegalInformation.DateOfStartActivity.Value.ToString("dd/MM/yyyy").ToString(culture);
            TextBox_NumberOfJobPositions.Text = CurrentLegalInformation.NumberOfJobPositions;
            TextBox_Capital.Text = CurrentLegalInformation.Capital;

            //--------24042024
            DropDownList_LegalSystem.SelectedValue = CurrentLegalInformation.IdFormeJuridique.ToString();


            CurrentLegalInformation.Factories.ToList().ForEach(x =>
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
                    DeclaredActivity = x.DeclaredActivity,
                    Id = x.Id,

                })
                );
            ViewStateFactories.OrderBy(x => x.Name);

            CurrentLegalInformation.Stores.ToList().ForEach(x =>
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
                    Commune = x.Commune,
                    Id= x.Id,
                })
            );
            ViewStateStores.OrderBy(x => x.Name);
            HiddenField_codeDeclarationLegalInformations.Value = CurrentLegalInformation.Id.ToString();

            RefreshFactories();
            RefreshStores();
            PopulateFactoryRegions();
            PopulateStoreRegions();


        }

        public void MakeItReadOnly()
        {
            TextBox_AbbreviationCompanyName.ReadOnly = true;
            TextBox_CompanyName.ReadOnly = true;
            TextBox_AbbreviationCompanyName.ReadOnly = true;
            TextBox_Email.ReadOnly = true;
            TextBox_ResponsiblePerson.ReadOnly = true;
            DropDownList_LegalSystem.Enabled = false;
            TextBox_SocialHeadquarters.ReadOnly = true;
            TextBox_NumTel.ReadOnly = true;
            TextBox_NumTelResponsiblePerson.ReadOnly = true;
            TextBox_NameOfCompanyOwner.ReadOnly = true;
            TextBox_UnifiedIdentificationNumberOfCompany.ReadOnly = true;
            TextBox_CommercialRegistrationNum.ReadOnly = true;
            TextBox_CreationDateCompany.ReadOnly = true;
            TextBox_DateOfStartActivity.ReadOnly = true;
            TextBox_NumberOfJobPositions.ReadOnly = true;
            TextBox_Capital.ReadOnly = true;

            //TextBox_StoreHeadquarters.ReadOnly = true;
            //TextBox_FactoryHeadquarters.ReadOnly = true;
            //TextBox_FactoryLatitude.ReadOnly = true;
            //TextBox_FactoryLongitude.ReadOnly = true;
            //TextBox_StoreLatitude.ReadOnly = true;
            //TextBox_StoreLongitude.ReadOnly = true;
            //DropDownList_FactoryRegion.Enabled = false;
            //DropDownList_FactoryCommune.Enabled = false;
            //DropDownList_FactoryProvince.Enabled = false;
            //DropDownList_StoreRegion.Enabled = false;
            //DropDownList_StoreCommune.Enabled = false;
            //DropDownList_StoreProvince.Enabled = false;

            GridView_Stores.Enabled = false;
            GridView_Stores.Columns[8].Visible = false;
            GridView_Factories.Enabled = false;
            GridView_Factories.Columns[8].Visible = false;
            LinkButton_AddNewFactoryForm.Enabled = false;
            LinkButton_AddNewStoreForm.Enabled = false;
            div_StoreTitle.Disabled = true;
            div_StoreAddress.Disabled = true;
            div_FactoryTitle.Disabled = true;
            div_FactoryAddress.Disabled = true;

            //TextBox_MotifDemande.Enabled = false;
            //ClassificationDemande.Enabled = false;
        }

        public void ShowFactories()
        {
            div_FactoryTitle.Visible = true;
            div_FactoryAddress.Visible = true;
        }

        public void HideFactories()
        {
            div_FactoryTitle.Visible = false;
            div_FactoryAddress.Visible = false;
        }

        public void ShowStores()
        {
            div_StoreTitle.Visible = true;
            div_StoreAddress.Visible = true;
        }

        public void HideStores()
        {
            div_StoreTitle.Visible = false;
            div_StoreAddress.Visible = false;
        }


        #region Factories

        protected void GridView_Factories_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteFactory", StringComparison.InvariantCultureIgnoreCase))
                {

                    HiddenField_CodeFactoryToDelete.Value = e.CommandArgument.ToString();
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowFactoryConfirmModal();", true);
                    UpdatePanel_Factories.Update();
                }
                else if (e.CommandName.Equals("EditFactory", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rowIndex = Convert.ToInt32(e.CommandArgument);
                    var factoryToEdit = ViewStateFactories.Where(x => x.Uiid == rowIndex).FirstOrDefault();
                    GetFormFactory(factoryToEdit);

                    LinkButton_AddFactory.Visible = false;
                    LinkButton_UpdateFactory.Visible = true;

                    UpdatePanel_AddFactory.Update();
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateFactoryModal(true);bootstrapFactorySwitch();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Factories_RowCommand", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_ConfirmDeleteFactory_Click(object sender, EventArgs e)
        {
            var uiid = 0;
            if (!int.TryParse(HiddenField_CodeFactoryToDelete.Value, out uiid)) throw new Exception("Couldn't parse HiddenField_CodeFactoryToDelete value");

            var factoryToDelete = ViewStateFactories.Where(x => x.Uiid == uiid).FirstOrDefault();
            ViewStateFactories = ViewStateFactories.Where(x => x.Uiid != uiid).ToList();

            GetDeletedFactoryFromLegalInformations_UC(factoryToDelete);
            RefreshFactories();
        }

        protected void LinkButton_AddNewFactoryForm_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFormFactory();
                LinkButton_AddFactory.Visible = true;
                LinkButton_UpdateFactory.Visible = false;
                UpdatePanel_AddFactory.Update();
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateFactoryModal(false);bootstrapFactorySwitch();", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddNewFactoryForm_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_AddFactory_Click(object sender, EventArgs e)
        {
            Page.Validate("AddFactory");
            if (!Page.IsValid)
            {
                UpdatePanel_Factories.Update();
                UpdatePanel_AddFactory.Update();

                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateFactoryModal(false);bootstrapFactorySwitch();", true);

                return;
            }
            try
            {

                var factory = new Factory
                {
                    Uiid = ViewStateFactories == null || ViewStateFactories.Count == 0 ? 1 : ViewStateFactories.Select(x => x.Uiid).DefaultIfEmpty().Max() + 1,
                    Name = TextBox_FactoryName.Text.Trim(),
                    Headquarters = TextBox_FactoryHeadquarters.Text.Trim(),
                    CodeRegion = int.Parse(DropDownList_FactoryRegion.SelectedValue),
                    CodeProvince = int.Parse(DropDownList_FactoryProvince.SelectedValue),
                    CodeCommune = int.Parse(DropDownList_FactoryCommune.SelectedValue),
                    ContactName = TextBox_ContactName.Text.Trim(),
                    ContactPhone = TextBox_ContactPhone.Text.Trim(),
                    DeclaredActivity = TextBox_DeclaredActivity.Text.Trim()
                };

                var region = new Region
                {
                    Id = int.Parse(DropDownList_FactoryRegion.SelectedValue),
                    //CompoundName = DropDownList_FactoryRegion.SelectedItem.Text,
                    //Name = DropDownList_FactoryRegion.SelectedItem.Text.Split('|')[0]
                };
                if (Session["Lang"].ToString() == "fr-FR")
                    region.Name = DropDownList_FactoryRegion.SelectedItem.Text;
                else
                    region.ArabicName = DropDownList_FactoryRegion.SelectedItem.Text;
                factory.Region = region;

                var province = new Province
                {
                    Id = int.Parse(DropDownList_FactoryProvince.SelectedValue),
                    //CompoundName = DropDownList_FactoryProvince.SelectedItem.ToString(),
                    //Name = DropDownList_FactoryProvince.SelectedItem.Text.Split('|')[0]
                };
                if (Session["Lang"].ToString() == "fr-FR")
                    province.Name = DropDownList_FactoryProvince.SelectedItem.Text;
                else
                    province.ArabicName = DropDownList_FactoryProvince.SelectedItem.Text;
                factory.Province = province;

                var commune = new Commune
                {
                    Id = int.Parse(DropDownList_FactoryCommune.SelectedValue),
                    //CompoundName = DropDownList_FactoryCommune.SelectedItem.ToString(),
                    //Name = DropDownList_FactoryCommune.SelectedItem.Text.Split('|')[0]
                };
                if (Session["Lang"].ToString() == "fr-FR")
                    commune.Name = DropDownList_FactoryCommune.SelectedItem.Text;
                else
                    commune.ArabicName = DropDownList_FactoryCommune.SelectedItem.Text;
                factory.Commune = commune;

                factory.CompoundName = (Session["Lang"].ToString() == "fr-FR") ?
                    factory.Name + " [ " + region.Name + " | " + province.Name + " | " + commune.Name + " ]" :
                    factory.Name + " [ " + region.ArabicName + " | " + province.ArabicName + " | " + commune.ArabicName + " ]";

                //if (!double.TryParse(TextBox_FactoryLatitude.Text, out double _double)) //.Replace(',', '.') 
                //    throw new ArgumentException("Couldnt parse the text : TextBox_FactoryLatitude");
                factory.Latitude = TextBox_FactoryLatitude.Text;// _double;

                //if (!double.TryParse(TextBox_FactoryLongitude.Text, out _double))  //.Replace(',', '.') 
                //    throw new ArgumentException("Couldnt parse the text : TextBox_FactoryLongitude");
                factory.Longitude = TextBox_FactoryLongitude.Text;// _double;

            //    factory.isPrincipal = CheckBox_FactoryIsPrincipal.Checked;
                factory.isPrincipal =bool.Parse(DropDownList_FactoryIsPrincipal.SelectedValue); 

                if (factory.isPrincipal)
                {
                    ViewStateFactories.ToList().ForEach(x => { x.isPrincipal = false; });
                }

                ViewStateFactories.Add(factory);

                GetAddedFactoryFromLegalInformations_UC(factory);
                RefreshFactories();
                ClearFormFactory();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddFactory_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_UpdateFactory_Click(object sender, EventArgs e)
        {
            Page.Validate("AddFactory");
            if (!Page.IsValid)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateFactoryModal(true);bootstrapFactorySwitch();", true);
                return;
            }
            try
            {

                var factory = new Factory
                {
                    Uiid = int.Parse(HiddenField_codeFactory.Value),
                    Id = 0, // Id = int.Parse(HiddenField_codeFactory.Value),
                    Name = TextBox_FactoryName.Text.Trim(),
                    Headquarters = TextBox_FactoryHeadquarters.Text.Trim(),
                    CodeRegion = int.Parse(DropDownList_FactoryRegion.SelectedValue),
                    CodeProvince = int.Parse(DropDownList_FactoryProvince.SelectedValue),
                    CodeCommune = int.Parse(DropDownList_FactoryCommune.SelectedValue),
                    ContactName = TextBox_ContactName.Text.Trim(),
                    ContactPhone = TextBox_ContactPhone.Text.Trim(),
                    DeclaredActivity = TextBox_DeclaredActivity.Text.Trim()
                };

                var region = new Region
                {
                    Id = int.Parse(DropDownList_FactoryRegion.SelectedValue),
                    //CompoundName = DropDownList_FactoryRegion.SelectedItem.Text,
                    //Name = DropDownList_FactoryRegion.SelectedItem.Text.Split('|')[0]
                };
                if (Session["Lang"].ToString() == "fr-FR")
                    region.Name = DropDownList_FactoryRegion.SelectedItem.Text;
                else
                    region.ArabicName = DropDownList_FactoryRegion.SelectedItem.Text;
                factory.Region = region;

                var province = new Province
                {
                    Id = int.Parse(DropDownList_FactoryProvince.SelectedValue),
                    //CompoundName = DropDownList_FactoryProvince.SelectedItem.ToString(),
                    //Name = DropDownList_FactoryProvince.SelectedItem.Text.Split('|')[0]
                };
                if (Session["Lang"].ToString() == "fr-FR")
                    province.Name = DropDownList_FactoryProvince.SelectedItem.Text;
                else
                    province.ArabicName = DropDownList_FactoryProvince.SelectedItem.Text;
                factory.Province = province;

                var commune = new Commune
                {
                    Id = int.Parse(DropDownList_FactoryCommune.SelectedValue),
                    //CompoundName = DropDownList_FactoryCommune.SelectedItem.ToString(),
                    //Name = DropDownList_FactoryCommune.SelectedItem.Text.Split('|')[0]
                };
                if (Session["Lang"].ToString() == "fr-FR")
                    commune.Name = DropDownList_FactoryCommune.SelectedItem.Text;
                else
                    commune.ArabicName = DropDownList_FactoryCommune.SelectedItem.Text;
                factory.Commune = commune;

                factory.CompoundName = (Session["Lang"].ToString() == "fr-FR") ?
                    factory.Name + " [ " + region.Name + " | " + province.Name + " | " + commune.Name + " ]" :
                    factory.Name + " [ " + region.ArabicName + " | " + province.ArabicName + " | " + commune.ArabicName + " ]";


                //if (!double.TryParse(TextBox_FactoryLatitude.Text, out double _double)) //.Replace(',', '.') 
                //    throw new ArgumentException("Couldnt parse the text : TextBox_FactoryLatitude");
                factory.Latitude = TextBox_FactoryLatitude.Text;// _double;
                 
                //if (!double.TryParse(TextBox_FactoryLongitude.Text, out _double))  //.Replace(',', '.') 
                //    throw new ArgumentException("Couldnt parse the text : TextBox_FactoryLongitude");
                factory.Longitude = TextBox_FactoryLongitude.Text;// _double;

                factory.isPrincipal = bool.Parse(DropDownList_FactoryIsPrincipal.SelectedValue); //CheckBox_FactoryIsPrincipal.Checked;


                if (factory.isPrincipal)
                {
                    ViewStateFactories.ToList().ForEach(x => { x.isPrincipal = false; });
                }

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

                GetUpdatedFactoryFromLegalInformations_UC(factory);
                RefreshFactories();
                UpdatePanel_AddFactory.Update();
                ClearFormFactory();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddFactory_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_FactoryRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (DropDownList_FactoryRegion.SelectedValue != "-1")
                {
                    if (!int.TryParse(DropDownList_FactoryRegion.SelectedValue, out var code))
                        throw new ArgumentException("Couldn't parse the selected value : DropDownList_Region");
                    PopulateFactoryProvinceByRegion(code);
                }
                else
                {
                    DropDownList_FactoryProvince.SelectedValue = "-1";
                    DropDownList_FactoryProvince.Enabled = false;
                    DropDownList_FactoryCommune.SelectedValue = "-1";
                    DropDownList_FactoryCommune.Enabled = false;
                }
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "bootstrapFactorySwitch();", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Region_SelectedIndexChanged", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_FactoryProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (DropDownList_FactoryProvince.SelectedValue != "-1")
                {
                    if (!int.TryParse(DropDownList_FactoryProvince.SelectedValue, out var code))
                        throw new ArgumentException("Couldn't parse the selected value : DropDownList_Province");
                    PopulateFactoryCommunesByProvince(code);
                }
                else
                {
                    DropDownList_FactoryCommune.SelectedValue = "-1";
                    DropDownList_FactoryCommune.Enabled = false;
                }
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "bootstrapFactorySwitch();", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Province_SelectedIndexChanged", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void RefreshFactories()
        {
            GridView_Factories.DataSource = ViewStateFactories;
            GridView_Factories.DataBind();
            UpdatePanel_Factories.Update();
        }

        public void GetFormFactory(Factory factory)
        {
            HiddenField_codeFactory.Value = factory.Uiid.ToString();
            TextBox_FactoryName.Text = factory.Name;
            TextBox_FactoryHeadquarters.Text = factory.Headquarters;
            DropDownList_FactoryRegion.SelectedValue = factory.CodeRegion.ToString();
            PopulateFactoryProvinceByRegion(factory.CodeRegion);
            DropDownList_FactoryProvince.SelectedValue = factory.CodeProvince.ToString();
            PopulateFactoryCommunesByProvince(factory.CodeProvince);
            DropDownList_FactoryCommune.SelectedValue = factory.CodeCommune.ToString();
            TextBox_FactoryLatitude.Text = factory.Latitude;//.HasValue ? factory.Latitude.ToString() : string.Empty; //.Replace(',', '.')
            TextBox_FactoryLongitude.Text = factory.Longitude;//.HasValue ? factory.Longitude.ToString()    : string.Empty;  //.Replace(',', '.')
            //   CheckBox_FactoryIsPrincipal.Checked = factory.isPrincipal;
            DropDownList_FactoryIsPrincipal.SelectedValue=factory.isPrincipal.ToString();

            TextBox_ContactName.Text = factory.ContactName;
            TextBox_ContactPhone.Text = factory.ContactPhone;
            TextBox_DeclaredActivity.Text = factory.DeclaredActivity;
        }

        public void PopulateFactoryRegions()
        {
            using (var u = new UtilitiesClass())
            {
                var regions = u.GetRegions();
                //var temp = DropDownList_FactoryRegion.SelectedValue;
                DropDownList_FactoryRegion.Items.Clear();
                DropDownList_FactoryRegion.DataSource = regions;
                DropDownList_FactoryRegion.DataTextField = (lang == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
                DropDownList_FactoryRegion.DataValueField = "Id";
                DropDownList_FactoryRegion.DataBind();
                if ((lang == "fr-FR"))
                    DropDownList_FactoryRegion.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
                else
                    DropDownList_FactoryRegion.Items.Insert(0, new ListItem("--إختر--", "-1"));

                //if (!string.IsNullOrEmpty(temp) && temp != "-1") DropDownList_FactoryRegion.SelectedValue = temp;

            }
        }

        public void PopulateFactoryProvinceByRegion(int code)
        {
            using (var u = new UtilitiesClass())
            {
                var provinces = u.GetProvincesByRegion(code);
                DropDownList_FactoryProvince.Items.Clear();
                DropDownList_FactoryProvince.DataSource = provinces;
                DropDownList_FactoryProvince.DataTextField = (lang == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
                DropDownList_FactoryProvince.DataValueField = "Id";
                DropDownList_FactoryProvince.DataBind();
                if ((lang == "fr-FR"))
                    DropDownList_FactoryProvince.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
                else
                    DropDownList_FactoryProvince.Items.Insert(0, new ListItem("--إختر--", "-1"));

                DropDownList_FactoryProvince.Enabled = true;
            }
        }

        public void PopulateFactoryCommunesByProvince(int code)
        {
            using (var u = new UtilitiesClass())
            {
                var communes = u.GetCommunesByProvince(code);
                DropDownList_FactoryCommune.Items.Clear();
                DropDownList_FactoryCommune.DataSource = communes;
                DropDownList_FactoryCommune.DataTextField = (lang == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
                DropDownList_FactoryCommune.DataValueField = "Id";
                DropDownList_FactoryCommune.DataBind();
                if ((lang == "fr-FR"))
                    DropDownList_FactoryCommune.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
                else
                    DropDownList_FactoryCommune.Items.Insert(0, new ListItem("--إختر--", "-1"));

                DropDownList_FactoryCommune.Enabled = true;
            }
        }

        protected void ClearFormFactory()
        {
            TextBox_FactoryName.Text = string.Empty;
            TextBox_FactoryHeadquarters.Text = string.Empty;
            TextBox_FactoryLatitude.Text = string.Empty;
            TextBox_FactoryLongitude.Text = string.Empty;
            DropDownList_FactoryRegion.SelectedValue = "-1";
            DropDownList_FactoryProvince.Items.Clear();
            DropDownList_FactoryProvince.Enabled = false;
            DropDownList_FactoryCommune.Items.Clear();
            DropDownList_FactoryCommune.Enabled = false;
         //   CheckBox_FactoryIsPrincipal.Checked = false;
            TextBox_ContactName.Text = string.Empty;
            TextBox_ContactPhone.Text = string.Empty;
            TextBox_DeclaredActivity.Text = string.Empty;
            DropDownList_FactoryIsPrincipal.SelectedIndex = 0;
        }

        protected void CustomValidatorFactory_Uniqueness_ServerValidate(object source, ServerValidateEventArgs args)
        {
            var nameFactory = TextBox_FactoryName.Text;

            if (!int.TryParse(HiddenField_codeFactory.Value, out var _code))
                _code = 0;

            var item = ViewStateFactories.FirstOrDefault(x => x.Name.Equals(nameFactory));
            args.IsValid = item == null || item.Uiid == _code;
        }

        #endregion

        #region Stores

        protected void GridView_Stores_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteStore", StringComparison.InvariantCultureIgnoreCase))
                {

                    HiddenField_CodeStoreToDelete.Value = e.CommandArgument.ToString();
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowStoreConfirmModal();", true);
                    UpdatePanel_Stores.Update();
                }
                else if (e.CommandName.Equals("EditStore", StringComparison.InvariantCultureIgnoreCase))
                {
                    var rowIndex = Convert.ToInt32(e.CommandArgument);
                    var factoryToEdit = ViewStateStores.Where(x => x.Uiid == rowIndex).FirstOrDefault();
                    GetFormStore(factoryToEdit);

                    LinkButton_AddStore.Visible = false;
                    LinkButton_UpdateStore.Visible = true;

                    UpdatePanel_AddStore.Update();
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateStoreModal(true);bootstrapStoreSwitch();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Stores_RowCommand", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_ConfirmDeleteStore_Click(object sender, EventArgs e)
        {
            var uiid = 0;
            if (!int.TryParse(HiddenField_CodeStoreToDelete.Value, out uiid)) throw new Exception("Couldn't parse HiddenField_CodeStoreToDelete value");

            var factoryToDelete = ViewStateStores.Where(x => x.Uiid == uiid).FirstOrDefault();
            ViewStateStores = ViewStateStores.Where(x => x.Uiid != uiid).ToList();

            GetDeletedStoreFromLegalInformations_UC(factoryToDelete);
            RefreshStores();
        }

        protected void LinkButton_AddNewStoreForm_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFormStore();
                LinkButton_AddStore.Visible = true;
                LinkButton_UpdateStore.Visible = false;
                UpdatePanel_AddStore.Update();
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateStoreModal(false);bootstrapStoreSwitch();", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddNewStoreForm_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_AddStore_Click(object sender, EventArgs e)
        {
            Page.Validate("AddStore");
            if (!Page.IsValid)
            {
                UpdatePanel_Stores.Update();
                UpdatePanel_AddStore.Update();

                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateStoreModal(false);bootstrapStoreSwitch();", true);

                return;
            }
            try
            {
                var store = new Store
                {
                    Uiid = ViewStateStores == null || ViewStateStores.Count == 0 ? 1 : ViewStateStores.Select(x => x.Uiid).DefaultIfEmpty().Max() + 1,
                    Name = TextBox_StoreName.Text.Trim(),
                    Headquarters = TextBox_StoreHeadquarters.Text.Trim(),
                    CodeRegion = int.Parse(DropDownList_StoreRegion.SelectedValue),
                    CodeProvince = int.Parse(DropDownList_StoreProvince.SelectedValue),
                    CodeCommune = int.Parse(DropDownList_StoreCommune.SelectedValue)
                };

                var region = new Region
                {
                    Id = int.Parse(DropDownList_StoreRegion.SelectedValue),
                    //CompoundName = DropDownList_StoreRegion.SelectedItem.Text,
                    //Name = DropDownList_StoreRegion.SelectedItem.Text.Split('|')[0]
                };
                if (Session["Lang"].ToString() == "fr-FR")
                    region.Name = DropDownList_StoreRegion.SelectedItem.Text;
                else
                    region.ArabicName = DropDownList_StoreRegion.SelectedItem.Text;
                store.Region = region;

                var province = new Province
                {
                    Id = int.Parse(DropDownList_StoreProvince.SelectedValue),
                    //CompoundName = DropDownList_StoreProvince.SelectedItem.ToString(),
                    //Name = DropDownList_StoreProvince.SelectedItem.Text.Split('|')[0]
                };
                if (Session["Lang"].ToString() == "fr-FR")
                    province.Name = DropDownList_StoreProvince.SelectedItem.Text;
                else
                    province.ArabicName = DropDownList_StoreProvince.SelectedItem.Text;
                store.Province = province;

                var commune = new Commune
                {
                    Id = int.Parse(DropDownList_StoreCommune.SelectedValue),
                    //CompoundName = DropDownList_StoreCommune.SelectedItem.ToString(),
                    //Name = DropDownList_StoreCommune.SelectedItem.Text.Split('|')[0]
                };
                if (Session["Lang"].ToString() == "fr-FR")
                    commune.Name = DropDownList_StoreCommune.SelectedItem.Text;
                else
                    commune.ArabicName = DropDownList_StoreCommune.SelectedItem.Text;
                store.Commune = commune;

                store.CompoundName = (Session["Lang"].ToString() == "fr-FR") ?
                    store.Name + " [ " + region.Name + " | " + province.Name + " | " + commune.Name + " ]" :
                    store.Name + " [ " + region.ArabicName + " | " + province.ArabicName + " | " + commune.ArabicName + " ]";

                //if (!double.TryParse(TextBox_StoreLatitude.Text, out double _double)) //.Replace('.', ',')
                //    throw new ArgumentException("Couldnt parse the text : TextBox_StoreLatitude");
                store.Latitude = TextBox_StoreLatitude.Text;

                //if (!double.TryParse(TextBox_StoreLongitude.Text, out double _double2)) //.Replace('.', ',')
                //    throw new ArgumentException("Couldnt parse the text : TextBox_StoreLongitude");
                store.Longitude = TextBox_StoreLongitude.Text;// _double2;
                store.isPrincipal =bool.Parse( DropDownList_StoreIsPrincipal.SelectedValue); //CheckBox_StoreIsPrincipal.Checked;
                store.IsAdded = false;

                if (store.isPrincipal)
                {
                    ViewStateStores.ToList().ForEach(x => { x.isPrincipal = false; });
                }

                ViewStateStores.Add(store);

                ViewStateFactories.ToList().OrderBy(x => x.Name);

                GetAddedStoreFromLegalInformations_UC(store);
                RefreshStores();
                ClearFormStore();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddStore_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_UpdateStore_Click(object sender, EventArgs e)
        {
            Page.Validate("AddStore");
            if (!Page.IsValid)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateStoreModal(true);bootstrapStoreSwitch();", true);
                return;
            }
            try
            {
                var store = new Store
                {
                    Uiid = int.Parse(HiddenField_codeStore.Value),
                    Id = 0, // Id = int.Parse(HiddenField_codeStore.Value),
                    Name = TextBox_StoreName.Text.Trim(),
                    Headquarters = TextBox_StoreHeadquarters.Text.Trim(),
                    CodeRegion = int.Parse(DropDownList_StoreRegion.SelectedValue),
                    CodeProvince = int.Parse(DropDownList_StoreProvince.SelectedValue),
                    CodeCommune = int.Parse(DropDownList_StoreCommune.SelectedValue),
                };

                var region = new Region
                {
                    Id = int.Parse(DropDownList_StoreRegion.SelectedValue),
                    //CompoundName = DropDownList_StoreRegion.SelectedItem.Text,
                    //Name = DropDownList_StoreRegion.SelectedItem.Text.Split('|')[0]
                };
                if (Session["Lang"].ToString() == "fr-FR")
                    region.Name = DropDownList_StoreRegion.SelectedItem.Text;
                else
                    region.ArabicName = DropDownList_StoreRegion.SelectedItem.Text;
                store.Region = region;

                var province = new Province
                {
                    Id = int.Parse(DropDownList_StoreProvince.SelectedValue),
                    //CompoundName = DropDownList_StoreProvince.SelectedItem.ToString(),
                    //Name = DropDownList_StoreProvince.SelectedItem.Text.Split('|')[0]
                };
                if (Session["Lang"].ToString() == "fr-FR")
                    province.Name = DropDownList_StoreProvince.SelectedItem.Text;
                else
                    province.ArabicName = DropDownList_StoreProvince.SelectedItem.Text;
                store.Province = province;

                var commune = new Commune
                {
                    Id = int.Parse(DropDownList_StoreCommune.SelectedValue),
                    //CompoundName = DropDownList_StoreCommune.SelectedItem.ToString(),
                    //Name = DropDownList_StoreCommune.SelectedItem.Text.Split('|')[0]
                };
                if (Session["Lang"].ToString() == "fr-FR")
                    commune.Name = DropDownList_StoreCommune.SelectedItem.Text;
                else
                    commune.ArabicName = DropDownList_StoreCommune.SelectedItem.Text;
                store.Commune = commune;

                store.CompoundName = (Session["Lang"].ToString() == "fr-FR") ?
                    store.Name + " [ " + region.Name + " | " + province.Name + " | " + commune.Name + " ]" :
                    store.Name + " [ " + region.ArabicName + " | " + province.ArabicName + " | " + commune.ArabicName + " ]";

                //if (!double.TryParse(TextBox_StoreLatitude.Text, out double _double)) //.Replace('.', ',')
                //    throw new ArgumentException("Couldnt parse the text : TextBox_StoreLatitude");
                store.Latitude = TextBox_StoreLatitude.Text;// _double;

                //if (!double.TryParse(TextBox_StoreLongitude.Text, out double _double2))  //.Replace('.', ',')
                //    throw new ArgumentException("Couldnt parse the text : TextBox_StoreLongitude");
                store.Longitude = TextBox_StoreLongitude.Text;// _double2;
                store.isPrincipal = bool.Parse(DropDownList_StoreIsPrincipal.SelectedValue); //CheckBox_StoreIsPrincipal.Checked;
                store.IsAdded = false;

                if (store.isPrincipal)
                {
                    ViewStateStores.ToList().ForEach(x => { x.isPrincipal = false; });
                }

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
                ViewStateStores.First(x => x.Uiid == store.Uiid).IsAdded = store.IsAdded;

                ViewStateStores.ToList().OrderBy(x => x.Name);

                GetUpdatedStoreFromLegalInformations_UC(store);
                RefreshStores();
                ClearFormStore();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddStore_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_StoreRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (DropDownList_StoreRegion.SelectedValue != "-1")
                {
                    if (!int.TryParse(DropDownList_StoreRegion.SelectedValue, out var code))
                        throw new ArgumentException("Couldn't parse the selected value : DropDownList_Region");
                    PopulateStoreProvinceByRegion(code);
                }
                else
                {
                    DropDownList_StoreProvince.SelectedValue = "-1";
                    DropDownList_StoreProvince.Enabled = false;
                    DropDownList_StoreCommune.SelectedValue = "-1";
                    DropDownList_StoreCommune.Enabled = false;
                }
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "bootstrapStoreSwitch();", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Region_SelectedIndexChanged", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_StoreProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (DropDownList_StoreProvince.SelectedValue != "-1")
                {
                    if (!int.TryParse(DropDownList_StoreProvince.SelectedValue, out var code))
                        throw new ArgumentException("Couldn't parse the selected value : DropDownList_Province");
                    PopulateStoreCommunesByProvince(code);
                }
                else
                {
                    DropDownList_StoreCommune.SelectedValue = "-1";
                    DropDownList_StoreCommune.Enabled = false;
                }
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "bootstrapStoreSwitch();", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Province_SelectedIndexChanged", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void GetFormStore(Store store)
        {
            HiddenField_codeStore.Value = store.Uiid.ToString();
            TextBox_StoreName.Text = store.Name;
            TextBox_StoreHeadquarters.Text = store.Headquarters;
            DropDownList_StoreRegion.SelectedValue = store.CodeRegion.ToString();
            PopulateStoreProvinceByRegion(store.CodeRegion);
            DropDownList_StoreProvince.SelectedValue = store.CodeProvince.ToString();
            PopulateStoreCommunesByProvince(store.CodeProvince);
            DropDownList_StoreCommune.SelectedValue = store.CodeCommune.ToString();
            TextBox_StoreLatitude.Text = store.Latitude;//.HasValue ? store.Latitude.ToString() : string.Empty; //.Replace(',', '.')
            TextBox_StoreLongitude.Text = store.Longitude; //.HasValue ? store.Longitude.ToString() : string.Empty; //.Replace(',', '.') 
            // CheckBox_StoreIsPrincipal.Checked = store.isPrincipal;
            DropDownList_StoreIsPrincipal.SelectedValue = store.isPrincipal.ToString();
        }

        public void PopulateStoreRegions()
        {
            using (var u = new UtilitiesClass())
            {
                //var temp = DropDownList_StoreRegion.SelectedValue;
                var regions = u.GetRegions();
                DropDownList_StoreRegion.Items.Clear();
                DropDownList_StoreRegion.DataSource = regions;
                DropDownList_StoreRegion.DataTextField = (lang == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
                DropDownList_StoreRegion.DataValueField = "Id";
                DropDownList_StoreRegion.DataBind();
                if ((lang == "fr-FR"))
                    DropDownList_StoreRegion.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
                else
                    DropDownList_StoreRegion.Items.Insert(0, new ListItem("--إختر--", "-1"));

                //if (!string.IsNullOrEmpty(temp) && temp != "-1") DropDownList_StoreRegion.SelectedValue = temp;
            }
        }

        public void RefreshStores()
        {
            GridView_Stores.DataSource = ViewStateStores;
            GridView_Stores.DataBind();
            UpdatePanel_Stores.Update();
        }

        public void PopulateStoreProvinceByRegion(int code)
        {
            using (var u = new UtilitiesClass())
            {
                var provinces = u.GetProvincesByRegion(code);
                DropDownList_StoreProvince.Items.Clear();
                DropDownList_StoreProvince.DataSource = provinces;
                DropDownList_StoreProvince.DataTextField = (lang == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
                DropDownList_StoreProvince.DataValueField = "Id";
                DropDownList_StoreProvince.DataBind();
                if ((lang == "fr-FR"))
                    DropDownList_StoreProvince.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
                else
                    DropDownList_StoreProvince.Items.Insert(0, new ListItem("--إختر--", "-1"));

                DropDownList_StoreProvince.Enabled = true;
            }
        }

        public void PopulateStoreCommunesByProvince(int code)
        {
            using (var u = new UtilitiesClass())
            {
                var communes = u.GetCommunesByProvince(code);
                DropDownList_StoreCommune.Items.Clear();
                DropDownList_StoreCommune.DataSource = communes;
                DropDownList_StoreCommune.DataTextField = (lang == "fr-FR") ? "Name" : "ArabicName"; // "CompoundName";
                DropDownList_StoreCommune.DataValueField = "Id";
                DropDownList_StoreCommune.DataBind();
                if ((lang == "fr-FR"))
                    DropDownList_StoreCommune.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
                else
                    DropDownList_StoreCommune.Items.Insert(0, new ListItem("--إختر--", "-1"));

                DropDownList_StoreCommune.Enabled = true;
            }
        }

        protected void ClearFormStore()
        {
            TextBox_StoreName.Text = string.Empty;
            TextBox_StoreHeadquarters.Text = string.Empty;
            TextBox_StoreLatitude.Text = string.Empty;
            TextBox_StoreLongitude.Text = string.Empty;
            DropDownList_StoreRegion.SelectedValue = "-1";
            DropDownList_StoreProvince.Items.Clear();
            DropDownList_StoreProvince.Enabled = false;
            DropDownList_StoreCommune.Items.Clear();
            DropDownList_StoreCommune.Enabled = false;
            //    CheckBox_StoreIsPrincipal.Checked = false;
            DropDownList_StoreIsPrincipal.SelectedIndex = 0;
        }

        protected void CustomValidatorStore_Uniqueness_ServerValidate(object source, ServerValidateEventArgs args)
        {
            var nameStore = TextBox_StoreName.Text;

            if (!int.TryParse(HiddenField_codeStore.Value, out var _code))
                _code = 0;

            var item = ViewStateStores.FirstOrDefault(x => x.Name.Equals(nameStore));
            args.IsValid = item == null || item.Uiid == _code;
        }


        #endregion

        #region ClassificationDemande
        protected void ClassificationDemande_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshMotifDemande();
        }

        private void RefreshMotifDemande()
        {
            //if (RBL_ClassificationDemande.SelectedItem.Text.ToLower().Contains("modification"))
            if (RBL_ClassificationDemande.SelectedValue == "2" || RBL_ClassificationDemande.SelectedValue == "4")
            {
                div_motifDemande.Visible = true;
                RFV_MotifDemande.ValidationGroup = "ActivityDeclarationValidate";
            }
            else
            {
                div_motifDemande.Visible = false;
                RFV_MotifDemande.ValidationGroup = "";
            }
            UpdatePanel_motifDemande.Update();
        }

        public ClassificationDemande GetClassificationDemande(out string motifdemande)
        {
            ClassificationDemande classification = null;

            if (string.IsNullOrWhiteSpace(TextBox_MotifDemande.Text))
                motifdemande = null;
            else
                motifdemande = TextBox_MotifDemande.Text;

            if (RBL_ClassificationDemande.SelectedItem != null)
            {
                classification = new ClassificationDemande
                {
                    Id = int.Parse(RBL_ClassificationDemande.SelectedValue)
                };
            }

            return classification;
        }

        public void LoadString(ResourceManager rm, CultureInfo ci, string lang)
        {
            PopulateFactoryRegions();
            PopulateStoreRegions();
       //     S_CustomValidator_Uniqueness.InnerText = rm.GetString("S_CustomValidator_Uniqueness", ci); youssef 13062024
            L11.InnerText = rm.GetString("L11", ci);
            L12.InnerText = rm.GetString("L12", ci);
            L13.InnerText = rm.GetString("L13", ci);
            L14.InnerText = rm.GetString("L14", ci);
            L15.InnerText = rm.GetString("L15", ci);
            L16.InnerText = rm.GetString("L16", ci);
            S3.InnerText = rm.GetString("S3", ci);
            L17.InnerText = rm.GetString("L17", ci);
            S4.InnerText = rm.GetString("S3", ci);
            S5.InnerText = rm.GetString("S3", ci);
            S6.InnerText = rm.GetString("S6", ci);
            S7.InnerText = rm.GetString("S7", ci);
            S8.InnerText = rm.GetString("S7", ci);
            S9.InnerText = rm.GetString("S9", ci);
            S10.InnerText = rm.GetString("S10", ci);
            L18.InnerText = rm.GetString("L18", ci);
            L19.InnerText = rm.GetString("L19", ci);
            L20.InnerText = rm.GetString("L20", ci);
            L21.InnerText = rm.GetString("L21", ci);
            L22.InnerText = rm.GetString("L22", ci);
            L23.InnerText = rm.GetString("L23", ci);
            L24.InnerText = rm.GetString("L24", ci);
            L25.InnerText = rm.GetString("L25", ci);
            L26.InnerText = rm.GetString("L26", ci);
            L27.InnerText = rm.GetString("L27", ci);

            LinkButton_AddStore.Attributes.Add("title", rm.GetString("LinkButton_AddStore", ci));
            LinkButton_UpdateStore.Attributes.Add("title", rm.GetString("LinkButton_AddStore", ci));

            LinkButton_AddStore.Text = rm.GetString("LinkButton_AddStore", ci);
            LinkButton_UpdateStore.Text = rm.GetString("LinkButton_AddStore", ci);


            GridView_Stores.EmptyDataText = rm.GetString("G1", ci);
            GridView_Stores.Columns[0].HeaderText = rm.GetString("C19", ci);
            GridView_Stores.Columns[1].HeaderText = rm.GetString("C20", ci);
            GridView_Stores.Columns[2].HeaderText = rm.GetString("C21", ci);
            GridView_Stores.Columns[3].HeaderText = rm.GetString("C22", ci);
            GridView_Stores.Columns[4].HeaderText = rm.GetString("C23", ci);
            GridView_Stores.Columns[5].HeaderText = rm.GetString("C24", ci);
            GridView_Stores.Columns[6].HeaderText = rm.GetString("C25", ci);
            GridView_Stores.Columns[7].HeaderText = rm.GetString("C26", ci);
            GridView_Stores.Columns[8].HeaderText = rm.GetString("C11", ci);
            for (var i = 0; i < GridView_Stores.Rows.Count; i++)
            {
                var l = GridView_Stores.Rows[i].FindControl("LinkButton_Edit") as LinkButton;
                var l2 = GridView_Stores.Rows[i].FindControl("LinkButton_Delete") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("LinkButton_Edit", ci));
                }
                if (l2 != null)
                {
                    l2.Attributes.Add("title", rm.GetString("LinkButton_Delete", ci));
                }
            }

            S11.InnerText = rm.GetString("S11", ci);
            Title_StoreFr.InnerText = rm.GetString("Title_StoreFr", ci);
            L28.InnerText = rm.GetString("L28", ci);
            S12.InnerText = rm.GetString("S12", ci);
            L29.InnerText = rm.GetString("L29", ci);
            L30.InnerText = rm.GetString("L30", ci);
            L31.InnerText = rm.GetString("L31", ci);
            L32.InnerText = rm.GetString("L32", ci);
            L33.InnerText = rm.GetString("L33", ci);
            L34.InnerText = rm.GetString("L34", ci);
            L35.InnerText = rm.GetString("L35", ci);
            S13.InnerText = rm.GetString("S13", ci);
            S14.InnerText = rm.GetString("S13", ci);
            S15.InnerText = rm.GetString("S15", ci);
            S16.InnerText = rm.GetString("S15", ci);
            S17.InnerText = rm.GetString("S17", ci);
            S18.InnerText = rm.GetString("S17", ci);
            S19.InnerText = rm.GetString("S19", ci);
            S20.InnerText = rm.GetString("S20", ci);
            H4.InnerText = rm.GetString("H4", ci);
            buttonCancel.InnerText = rm.GetString("buttonCancel", ci);
            LinkButton_ConfirmDeleteStore.Text = rm.GetString("LinkButton_ConfirmDeleteStore", ci);
            S21.InnerText = rm.GetString("S21", ci);
            S22.InnerText = rm.GetString("S22", ci);

            GridView_Factories.EmptyDataText = rm.GetString("G1", ci);
            GridView_Factories.Columns[0].HeaderText = rm.GetString("C27", ci);
            GridView_Factories.Columns[1].HeaderText = rm.GetString("C28", ci);
            GridView_Factories.Columns[2].HeaderText = rm.GetString("C29", ci);
            GridView_Factories.Columns[3].HeaderText = rm.GetString("C30", ci);
            GridView_Factories.Columns[4].HeaderText = rm.GetString("C31", ci);
            GridView_Factories.Columns[5].HeaderText = rm.GetString("C32", ci);
            GridView_Factories.Columns[6].HeaderText = rm.GetString("C33", ci);
            GridView_Factories.Columns[7].HeaderText = rm.GetString("C34", ci);
            GridView_Factories.Columns[8].HeaderText = rm.GetString("C35", ci);
            for (var i = 0; i < GridView_Factories.Rows.Count; i++)
            {
                var l = GridView_Factories.Rows[i].FindControl("LinkButton_Edit") as LinkButton;
                var l2 = GridView_Factories.Rows[i].FindControl("LinkButton_Delete") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("LinkButton_Edit", ci));
                }
                if (l2 != null)
                {
                    l2.Attributes.Add("title", rm.GetString("LinkButton_Delete", ci));
                }
            }

            Title_FactoryFr.InnerText = rm.GetString("Title_FactoryFr", ci);
            L36.InnerText = rm.GetString("L36", ci);
            S23.InnerText = rm.GetString("S23", ci);
            L37.InnerText = rm.GetString("L37", ci);
            L38.InnerText = rm.GetString("L38", ci);
            L39.InnerText = rm.GetString("L39", ci);
            L40.InnerText = rm.GetString("L40", ci);
            L41.InnerText = rm.GetString("L41", ci);
            L42.InnerText = rm.GetString("L42", ci);
            L43.InnerText = rm.GetString("L43", ci);
            S24.InnerText = rm.GetString("S24", ci);
            S25.InnerText = rm.GetString("S24", ci);
            S26.InnerText = rm.GetString("S26", ci);
            S27.InnerText = rm.GetString("S25", ci);
            L44.InnerText = rm.GetString("L44", ci);
            L45.InnerText = rm.GetString("L45", ci);
            L46.InnerText = rm.GetString("L46", ci);
            S28.InnerText = rm.GetString("S28", ci);

            LinkButton_AddFactory.Attributes.Add("title", rm.GetString("LinkButton_AddStore", ci));
            LinkButton_UpdateFactory.Attributes.Add("title", rm.GetString("LinkButton_AddStore", ci));

            LinkButton_AddFactory.Text = rm.GetString("LinkButton_AddStore", ci);
            LinkButton_UpdateFactory.Text = rm.GetString("LinkButton_AddStore", ci);


            S29.InnerText = rm.GetString("S17", ci);
            S30.InnerText = rm.GetString("S17", ci);
            buttonCancel2.InnerText = rm.GetString("buttonCancel", ci);
            S31.InnerText = rm.GetString("S31", ci);
            H5.InnerText = rm.GetString("H5", ci);
            buttonCancel3.InnerText = rm.GetString("buttonCancel", ci);
            LinkButton_ConfirmDeleteFactory.Text = rm.GetString("LinkButton_ConfirmDeleteFactory", ci);

            //--y20042024 
            //YErr1.InnerText = rm.GetString("YErr1", ci);
            //YErr2.InnerText = rm.GetString("YErr2", ci);
            YErr3.InnerText = rm.GetString("YErr3", ci);
            //---------------------------------------


            var lang1 = lang.Split('-');
            if (lang1[0] == "ar")
            {
                LegalInfoForm.Style.Add("direction", "rtl");
                LegalInfoFormRight.Style.Add("float", "right");
                LegalInfoFormLeft.Style.Add("float", "left");
                LegalInfoFormRight2.Style.Add("float", "right");
                LegalInfoFormLeft2.Style.Add("float", "left");

                // ----youssef 04072024
                DropDownList_StoreIsPrincipal.Items.Insert(0, new ListItem("نعم", "True"));
                DropDownList_StoreIsPrincipal.Items.Insert(1, new ListItem("لا", "False"));
                DropDownList_FactoryIsPrincipal.Items.Insert(0, new ListItem("نعم", "True"));
                DropDownList_FactoryIsPrincipal.Items.Insert(1, new ListItem("لا", "False"));

                //L12.Style.Add("direction", "rtl");
                //L12.Style.Add("float", "right");
                //L13.Style.Add("direction", "rtl");
                //L13.Style.Add("float", "right");
                //L14.Style.Add("direction", "rtl");
                //L14.Style.Add("float", "right");
                //L15.Style.Add("direction", "rtl");
                //L15.Style.Add("float", "right");
                //L16.Style.Add("direction", "rtl");
                //L16.Style.Add("float", "right");
                //L17.Style.Add("direction", "rtl");
                //L17.Style.Add("float", "right");
                //L18.Style.Add("direction", "rtl");
                //L18.Style.Add("float", "right");
                //L18.Style.Add("width", "100%");
                //L19.Style.Add("direction", "rtl");
                //L19.Style.Add("float", "right");
                //L19.Style.Add("width", "100%");
                //L20.Style.Add("direction", "rtl");
                //L20.Style.Add("float", "right");
                //L21.Style.Add("direction", "rtl");
                //L21.Style.Add("float", "right");
                //L22.Style.Add("direction", "rtl");
                //L22.Style.Add("float", "right");
                //L23.Style.Add("direction", "rtl");
                //L23.Style.Add("float", "right");
                //L24.Style.Add("direction", "rtl");
                //L24.Style.Add("float", "right");
                //L25.Style.Add("direction", "rtl");
                //L25.Style.Add("float", "right");
                //L26.Style.Add("direction", "rtl");
                //L26.Style.Add("float", "right");
                //L27.Style.Add("direction", "rtl");
                //L27.Style.Add("float", "right");
                //S10.Style.Add("direction", "rtl");
                //S10.Style.Add("float", "right");
                //S11.Style.Add("direction", "rtl");
                //S11.Style.Add("float", "right");
                //Title_StoreFr.Style.Add("direction", "rtl");
                //Title_StoreFr.Style.Add("float", "right");
                //L28.Style.Add("direction", "rtl");
                //L28.Style.Add("float", "right");
                //S12.Style.Add("direction", "rtl");
                //S12.Style.Add("float", "right");
                //L29.Style.Add("direction", "rtl");
                //L29.Style.Add("float", "right");
                //L30.Style.Add("direction", "rtl");
                //L30.Style.Add("float", "right");
                //L31.Style.Add("direction", "rtl");
                //L31.Style.Add("float", "right");
                //L32.Style.Add("direction", "rtl");
                //L32.Style.Add("float", "right");
                //L33.Style.Add("direction", "rtl");
                //L33.Style.Add("float", "right");
                //L34.Style.Add("direction", "rtl");
                //L34.Style.Add("float", "right");
                //L35.Style.Add("direction", "rtl");
                //L35.Style.Add("float", "right");
                //S20.Style.Add("direction", "rtl");
                //S20.Style.Add("float", "right");
                //H4.Style.Add("direction", "rtl");
                //H4.Style.Add("float", "right");
                //S21.Style.Add("direction", "rtl");
                //S21.Style.Add("float", "right");
                //S22.Style.Add("direction", "rtl");
                //S22.Style.Add("float", "right");
                //Title_FactoryFr.Style.Add("direction", "rtl");
                //Title_FactoryFr.Style.Add("float", "right");
                //L36.Style.Add("direction", "rtl");
                //L36.Style.Add("float", "right");
                //S23.Style.Add("direction", "rtl");
                //S23.Style.Add("float", "right");
                //L37.Style.Add("direction", "rtl");
                //L37.Style.Add("float", "right");
                //L38.Style.Add("direction", "rtl");
                //L38.Style.Add("float", "right");
                //L39.Style.Add("direction", "rtl");
                //L39.Style.Add("float", "right");
                //L40.Style.Add("direction", "rtl");
                //L40.Style.Add("float", "right");
                //L41.Style.Add("direction", "rtl");
                //L41.Style.Add("float", "right");
                //L42.Style.Add("direction", "rtl");
                //L42.Style.Add("float", "right");
                //L43.Style.Add("direction", "rtl");
                //L43.Style.Add("float", "right");
                //S24.Style.Add("direction", "rtl");
                //S24.Style.Add("float", "right");
                //L44.Style.Add("direction", "rtl");
                //L44.Style.Add("float", "right");
                //L45.Style.Add("direction", "rtl");
                //L45.Style.Add("float", "right");
                //L46.Style.Add("direction", "rtl");
                //L46.Style.Add("float", "right");
                //H5.Style.Add("direction", "rtl");
                //H5.Style.Add("float", "right");
            }
            else
            {

                LegalInfoFormRight.Style.Add("float", "left");
                LegalInfoFormLeft.Style.Add("float", "right");
                LegalInfoFormRight2.Style.Add("float", "left");
                LegalInfoFormLeft2.Style.Add("float", "right");


                // ----youssef 04072024
                DropDownList_StoreIsPrincipal.Items.Insert(0, new ListItem("Oui", "True"));
                DropDownList_StoreIsPrincipal.Items.Insert(1, new ListItem("Non", "False"));
                DropDownList_FactoryIsPrincipal.Items.Insert(0, new ListItem("Oui", "True"));
                DropDownList_FactoryIsPrincipal.Items.Insert(1, new ListItem("Non", "False"));
                
                //LegalInfoForm.Style.Add("direction", "");
                //LegalInfoFormRight.Style.Add("float", "");
                //LegalInfoFormLeft.Style.Add("float", "");
                //LegalInfoFormRight2.Style.Add("float", "");
                //LegalInfoFormLeft2.Style.Add("float", "");

                //L12.Style.Add("direction", "");
                //L12.Style.Add("float", "");
                //L13.Style.Add("direction", "");
                //L13.Style.Add("float", "");
                //L14.Style.Add("direction", "");
                //L14.Style.Add("float", "");
                //L15.Style.Add("direction", "");
                //L15.Style.Add("float", "");
                //L16.Style.Add("direction", "");
                //L16.Style.Add("float", "");
                //L17.Style.Add("direction", "");
                //L17.Style.Add("float", "");
                //L18.Style.Add("direction", "");
                //L18.Style.Add("float", "");
                //L19.Style.Add("direction", "");
                //L19.Style.Add("float", "");
                //L20.Style.Add("direction", "");
                //L20.Style.Add("float", "");
                //L21.Style.Add("direction", "");
                //L21.Style.Add("float", "");
                //L22.Style.Add("direction", "");
                //L22.Style.Add("float", "");
                //L23.Style.Add("direction", "");
                //L23.Style.Add("float", "");
                //L24.Style.Add("direction", "");
                //L24.Style.Add("float", "");
                //L25.Style.Add("direction", "");
                //L25.Style.Add("float", "");
                //L26.Style.Add("direction", "");
                //L26.Style.Add("float", "");
                //L27.Style.Add("direction", "");
                //L27.Style.Add("float", "");
                //S10.Style.Add("direction", "");
                //S10.Style.Add("float", "");
                //Title_StoreFr.Style.Add("direction", "");
                //Title_StoreFr.Style.Add("float", "");
                //L28.Style.Add("float", "");
                //L28.Style.Add("direction", "");
                //S12.Style.Add("direction", "");
                //S12.Style.Add("float", "");
                //L29.Style.Add("float", "");
                //L29.Style.Add("direction", "");
                //L30.Style.Add("direction", "");
                //L30.Style.Add("float", "");
                //L31.Style.Add("direction", "");
                //L31.Style.Add("float", "");
                //L32.Style.Add("direction", "");
                //L32.Style.Add("float", "");
                //L33.Style.Add("direction", "");
                //L33.Style.Add("float", "");
                //L34.Style.Add("direction", "");
                //L34.Style.Add("float", "");
                //L35.Style.Add("direction", "");
                //L35.Style.Add("float", "");
                //S20.Style.Add("direction", "");
                //S20.Style.Add("float", "");
                //H4.Style.Add("direction", "");
                //H4.Style.Add("float", "");
                //S21.Style.Add("direction", "");
                //S21.Style.Add("float", "");
                //S22.Style.Add("direction", "");
                //S22.Style.Add("float", "");
                //Title_FactoryFr.Style.Add("direction", "");
                //Title_FactoryFr.Style.Add("float", "");
                //L36.Style.Add("direction", "");
                //L36.Style.Add("float", "");
                //S23.Style.Add("direction", "");
                //S23.Style.Add("float", "");
                //L37.Style.Add("direction", "");
                //L37.Style.Add("float", "");
                //L38.Style.Add("direction", "");
                //L38.Style.Add("float", "");
                //L39.Style.Add("direction", "");
                //L39.Style.Add("float", "");
                //L40.Style.Add("direction", "");
                //L40.Style.Add("float", "");
                //L41.Style.Add("direction", "");
                //L41.Style.Add("float", "");
                //L42.Style.Add("direction", "");
                //L42.Style.Add("float", "");
                //L43.Style.Add("direction", "");
                //L43.Style.Add("float", "");
                //S24.Style.Add("direction", "");
                //S24.Style.Add("float", "");
                //L44.Style.Add("direction", "");
                //L44.Style.Add("float", "");
                //L45.Style.Add("direction", "");
                //L45.Style.Add("float", "");
                //L46.Style.Add("direction", "");
                //L46.Style.Add("float", "");
                //H5.Style.Add("direction", "");
                //H5.Style.Add("float", "");
            }
            //UpdatePanel_Stores.Update();
            RefreshStores();
            RefreshFactories();
            PopulateClassificationDemande();

            //----youssef 19042024 
            PopulateFormesJuridique();
        }

        #endregion

        protected void GridView_Factories_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo(lang);
                var rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
                var ci = Thread.CurrentThread.CurrentCulture;
                var l = e.Row.FindControl("LinkButton_Edit") as LinkButton;
                var l2 = e.Row.FindControl("LinkButton_Delete") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("LinkButton_Edit", ci));
                }
                if (l2 != null)
                {
                    l2.Attributes.Add("title", rm.GetString("LinkButton_Delete", ci));
                }
            }
        }

        protected void GridView_Stores_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType == DataControlRowType.DataRow)
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo(lang);
                var rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
                var ci = Thread.CurrentThread.CurrentCulture;
                var l = e.Row.FindControl("LinkButton_Edit") as LinkButton;
                var l2 = e.Row.FindControl("LinkButton_Delete") as LinkButton;
                if (l != null)
                {
                    l.Attributes.Add("title", rm.GetString("LinkButton_Edit", ci));
                }
                if (l2 != null)
                {
                    l2.Attributes.Add("title", rm.GetString("LinkButton_Delete", ci));
                }
            }
        }
        //----youssef 19042024 
        public void PopulateFormesJuridique()
        {
            using (var u = new UtilitiesClass())
            {
                var regions = u.GetFormesJuridique();
                DropDownList_LegalSystem.Items.Clear();
                DropDownList_LegalSystem.DataSource = regions;
                DropDownList_LegalSystem.DataTextField = (lang == "fr-FR") ? "Name" : "ArabicName";
                DropDownList_LegalSystem.DataValueField = "Id";
                DropDownList_LegalSystem.DataBind();

                if ((lang == "fr-FR"))
                    DropDownList_LegalSystem.Items.Insert(0, new ListItem("--Sélectionner--", "-1"));
                else
                    DropDownList_LegalSystem.Items.Insert(0, new ListItem("--إختر--", "-1"));
            }
        }
    }
}