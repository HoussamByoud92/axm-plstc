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
using static DeclarantPortal.UserControls.DeclarationLegalInformations;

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
            set
            {
                ViewState["ViewStateFactories"] = value;
            }
        }

        public List<Store> ViewStateStores
        {
            get
            {
                if (ViewState["ViewStateStores"] == null) ViewState["ViewStateStores"] = new List<Store>();
                return ViewState["ViewStateStores"] as List<Store>;
            }
            set
            {
                ViewState["ViewStateStores"] = value;
            }
        }

        public bool? ForEdit
        {
            get
            {
                bool _forEdit;
                if (ViewState["ForEdit"] == null || !bool.TryParse(ViewState["ForEdit"].ToString(), out _forEdit))
                    return null;
                return _forEdit;
            }
            set
            {
                ViewState["ForEdit"] = value;
            }
        }

        public bool? ForView
        {
            get
            {
                bool _forView;
                if (ViewState["ForView"] == null || !bool.TryParse(ViewState["ForView"].ToString(), out _forView))
                    return null;
                return _forView;
            }
            set
            {
                ViewState["ForView"] = value;
            }
        }

        public LegalInformation CurrentLegalInformation {
            get
            {
                if (ViewState["CurrentLegalInformation"] == null)
                {
                    if (!ForEdit.HasValue || ForEdit == false) return null;
                    else throw new ArgumentException("The Control user is for edit but ViewState is null");
                }                    
                return ViewState["CurrentLegalInformation"] as LegalInformation;
            }
            set
            {
                ViewState["CurrentLegalInformation"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    if (ForEdit.HasValue && ForEdit.Value)
                        PopulateUserControl();
                    if (ForView.HasValue && ForView.Value)
                        MakeItReadOnly();

                    PopulateFactoryRegions();
                    PopulateStoreRegions();
                }
                
            }
            catch(Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void CustomValidator_Uniqueness_ServerValidate(object source, ServerValidateEventArgs args)
        {
            try
            {
                using (var u = new UtilitiesClass())
                {
                    int codeTypeOperator = 0;
                    if (Request.Url.AbsoluteUri.Contains("ImportersDistributorsOfPlasticRM"))
                        codeTypeOperator = (int)Enumerations.OperatorTypes.RawMaterialDistributors;
                    else if (Request.Url.AbsoluteUri.Contains("ImportersExportersOfPlasticBags"))
                        codeTypeOperator = (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags;
                    else if (Request.Url.AbsoluteUri.Contains("PlasticRecyclers"))
                        codeTypeOperator = (int)Enumerations.OperatorTypes.PlasticsRecyclers;
                    else if (Request.Url.AbsoluteUri.Contains("PlasticRMTransformers"))
                        codeTypeOperator = (int)Enumerations.OperatorTypes.RawMaterialTransformers;

                  
                    var _operator = (!ForEdit.HasValue || !ForEdit.Value) ?  u.GetOperatorByIdentifierForATypeOperator(codeTypeOperator, TextBox_UnifiedIdentificationNumberOfCompany.Text.Trim(),
                                                                                  TextBox_CompanyName.Text.Trim(), TextBox_AbbreviationCompanyName.Text.Trim()) 
                                                                           : u.GetOperatorByIdentifierForATypeOperatorExceptParrents(codeTypeOperator, CurrentLegalInformation.Id, TextBox_UnifiedIdentificationNumberOfCompany.Text.Trim(),
                                                                                  TextBox_CompanyName.Text.Trim(), TextBox_AbbreviationCompanyName.Text.Trim());

                    args.IsValid = (_operator == null);

                    if (!args.IsValid)
                    {                        
                        var id = (ForEdit.HasValue && ForEdit.Value) ? "tab_1_1_2" : "tab_1_1_1";
                        ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                    }
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "CustomValidator_Uniqueness_ServerValidate", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public LegalInformation getDeclarationFromUserControl()
        {
            int _code;
            DateTime _date;
            double _decimal;

            var culture = CultureInfo.CreateSpecificCulture("fr-FR");
            var styles = DateTimeStyles.None;

            var declaration = new LegalInformation()
            {
                CompanyName = TextBox_CompanyName.Text.Trim(),
                AbbreviationCompanyName = TextBox_AbbreviationCompanyName.Text.Trim(),
                Email = TextBox_Email.Text.Trim(),
                ResponsiblePerson=TextBox_ResponsiblePerson.Text.Trim(),
                LegalSystem= TextBox_LegalSystem.Text.Trim(),
                SocialHeadquarters= TextBox_SocialHeadquarters.Text.Trim(),
                NumTel= TextBox_NumTel.Text,
                NameOfCompanyOwner=TextBox_NameOfCompanyOwner.Text.Trim()
            };

            if (!int.TryParse(TextBox_UnifiedIdentificationNumberOfCompany.Text, out _code))
                throw new ArgumentException("Couldnt parse the text : TextBox_UnifiedIdentificationNumberOfCompany");
            declaration.UnifiedIdentificationNumberOfCompany = _code.ToString();

            if (!int.TryParse(TextBox_CommercialRegistrationNum.Text, out _code))
                throw new ArgumentException("Couldnt parse the text : TextBox_CommercialRegistrationNum");
            declaration.CommercialRegistrationNum = _code;

            if (!DateTime.TryParse(TextBox_CreationDateCompany.Text, culture, styles, out _date))
                throw new ArgumentException("Couldnt parse the text : TextBox_CreationDateCompany");
            declaration.CreationDateCompany = _date;

            if (!DateTime.TryParse(TextBox_DateOfStartActivity.Text, culture, styles, out _date))
                throw new ArgumentException("Couldnt parse the text : TextBox_DateOfStartActivity");
            declaration.DateOfStartActivity = _date;

            if (!int.TryParse(TextBox_NumberOfJobPositions.Text, out _code))
                throw new ArgumentException("Couldnt parse the text : TextBox_NumberOfJobPositions");
            declaration.NumberOfJobPositions = _code;

            if (!double.TryParse(TextBox_Capital.Text, out _decimal))
                throw new ArgumentException("Couldnt parse the text : TextBox_Capital");
            declaration.Capital = _decimal;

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
            TextBox_LegalSystem.Text = CurrentLegalInformation.LegalSystem;
            TextBox_SocialHeadquarters.Text = CurrentLegalInformation.SocialHeadquarters;
            TextBox_NumTel.Text = CurrentLegalInformation.NumTel;
            TextBox_NameOfCompanyOwner.Text = CurrentLegalInformation.NameOfCompanyOwner;
            TextBox_UnifiedIdentificationNumberOfCompany.Text = CurrentLegalInformation.UnifiedIdentificationNumberOfCompany;
            TextBox_CommercialRegistrationNum.Text = CurrentLegalInformation.CommercialRegistrationNum.ToString();
            TextBox_CreationDateCompany.Text = CurrentLegalInformation.CreationDateCompany.ToShortDateString().ToString(culture);
            TextBox_DateOfStartActivity.Text = CurrentLegalInformation.DateOfStartActivity.ToShortDateString().ToString(culture);
            TextBox_NumberOfJobPositions.Text = CurrentLegalInformation.NumberOfJobPositions.ToString();
            TextBox_Capital.Text = CurrentLegalInformation.Capital.ToString();
            CurrentLegalInformation.Factories.ToList().ForEach(x =>
                ViewStateFactories.Add(new Factory()
                {
                    UIID = x.Id,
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
            ViewStateFactories.OrderBy(x => x.Name);

            CurrentLegalInformation.Stores.ToList().ForEach(x =>
                ViewStateStores.Add(new Store()
                {
                    UIID = x.Id,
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
            TextBox_LegalSystem.ReadOnly = true;
            TextBox_SocialHeadquarters.ReadOnly = true;
            TextBox_NumTel.ReadOnly = true;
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
            //DropDownList_Region.Enabled = false;
            //DropDownList_Commune.Enabled = false;
            //DropDownList_Province.Enabled = false;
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
                    var factoryToEdit = ViewStateFactories.Where(x => x.UIID == rowIndex).FirstOrDefault();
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
            int uiid = 0;
            if (!int.TryParse(HiddenField_CodeFactoryToDelete.Value, out uiid)) throw new Exception("Couldn't parse HiddenField_CodeFactoryToDelete value");

            var factoryToDelete = ViewStateFactories.Where(x => x.UIID == uiid).FirstOrDefault();
            ViewStateFactories = ViewStateFactories.Where(x => x.UIID != uiid).ToList();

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
                float _float;
                float _float2;

                var factory = new Factory()
                {
                    UIID = (ViewStateFactories == null || ViewStateFactories.Count == 0) ? 1 : ViewStateFactories.Select(x => x.UIID).DefaultIfEmpty().Max() + 1,
                    Name = TextBox_FactoryName.Text.Trim(),
                    Headquarters = TextBox_FactoryHeadquarters.Text.Trim(),
                    CodeRegion = int.Parse(DropDownList_FactoryRegion.SelectedValue),
                    CodeProvince = int.Parse(DropDownList_FactoryProvince.SelectedValue),
                    CodeCommune = int.Parse(DropDownList_FactoryCommune.SelectedValue),
                };

                var region = new Region()
                {
                    Id = int.Parse(DropDownList_FactoryRegion.SelectedValue),
                    CompoundName = DropDownList_FactoryRegion.SelectedItem.Text,
                    Name = DropDownList_FactoryRegion.SelectedItem.Text.Split('|')[0]
                };
                factory.Region = region;

                var province = new Province()
                {
                    Id = int.Parse(DropDownList_FactoryProvince.SelectedValue),
                    CompoundName = DropDownList_FactoryProvince.SelectedItem.ToString(),
                    Name = DropDownList_FactoryProvince.SelectedItem.Text.Split('|')[0]
                };
                factory.Province = province;

                var commune = new Commune()
                {
                    Id = int.Parse(DropDownList_FactoryCommune.SelectedValue),
                    CompoundName = DropDownList_FactoryCommune.SelectedItem.ToString(),
                    Name = DropDownList_FactoryCommune.SelectedItem.Text.Split('|')[0]
                };
                factory.Commune = commune;

                factory.CompoundName = factory.Name + " [ " + region.Name + " | " + province.Name + " | " + commune.Name + " ]";

                if (!float.TryParse(TextBox_FactoryLatitude.Text, out _float))
                    throw new ArgumentException("Couldnt parse the text : TextBox_FactoryLatitude");
                factory.Latitude = _float;

                if (!float.TryParse(TextBox_FactoryLongitude.Text, out _float2))
                    throw new ArgumentException("Couldnt parse the text : TextBox_FactoryLongitude");
                factory.Longitude = _float2;
                factory.isPrincipal = CheckBox_FactoryIsPrincipal.Checked;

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
                float _float;
                float _float2;

                var factory = new Factory()
                {
                    UIID = int.Parse(HiddenField_codeFactory.Value),
                    Id = 0, // Id = int.Parse(HiddenField_codeFactory.Value),
                    Name = TextBox_FactoryName.Text.Trim(),
                    Headquarters = TextBox_FactoryHeadquarters.Text.Trim(),
                    CodeRegion = int.Parse(DropDownList_FactoryRegion.SelectedValue),
                    CodeProvince = int.Parse(DropDownList_FactoryProvince.SelectedValue),
                    CodeCommune = int.Parse(DropDownList_FactoryCommune.SelectedValue),
                };

                var region = new Region()
                {
                    Id = int.Parse(DropDownList_FactoryRegion.SelectedValue),
                    CompoundName = DropDownList_FactoryRegion.SelectedItem.Text,
                    Name = DropDownList_FactoryRegion.SelectedItem.Text.Split('|')[0]
                };
                factory.Region = region;

                var province = new Province()
                {
                    Id = int.Parse(DropDownList_FactoryProvince.SelectedValue),
                    CompoundName = DropDownList_FactoryProvince.SelectedItem.ToString(),
                    Name = DropDownList_FactoryProvince.SelectedItem.Text.Split('|')[0]
                };
                factory.Province = province;

                var commune = new Commune()
                {
                    Id = int.Parse(DropDownList_FactoryCommune.SelectedValue),
                    CompoundName = DropDownList_FactoryCommune.SelectedItem.ToString(),
                    Name = DropDownList_FactoryCommune.SelectedItem.Text.Split('|')[0]
                };
                factory.Commune = commune;

                factory.CompoundName = factory.Name + " [ " + region.Name + " | " + province.Name + " | " + commune.Name + " ]";

                if (!float.TryParse(TextBox_FactoryLatitude.Text, out _float))
                    throw new ArgumentException("Couldnt parse the text : TextBox_FactoryLatitude");
                factory.Latitude = _float;

                if (!float.TryParse(TextBox_FactoryLongitude.Text, out _float2))
                    throw new ArgumentException("Couldnt parse the text : TextBox_FactoryLongitude");
                factory.Longitude = _float2;
                factory.isPrincipal = CheckBox_FactoryIsPrincipal.Checked;


                if (factory.isPrincipal)
                {
                    ViewStateFactories.ToList().ForEach(x => { x.isPrincipal = false; });
                }

                ViewStateFactories.First(x => x.UIID == factory.UIID).UIID = factory.UIID;
                ViewStateFactories.First(x => x.UIID == factory.UIID).Id = factory.Id;
                ViewStateFactories.First(x => x.UIID == factory.UIID).Name = factory.Name;
                ViewStateFactories.First(x => x.UIID == factory.UIID).Headquarters = factory.Headquarters;
                ViewStateFactories.First(x => x.UIID == factory.UIID).isPrincipal = factory.isPrincipal;
                ViewStateFactories.First(x => x.UIID == factory.UIID).Latitude = factory.Latitude;
                ViewStateFactories.First(x => x.UIID == factory.UIID).Longitude = factory.Longitude;
                ViewStateFactories.First(x => x.UIID == factory.UIID).CodeRegion = factory.CodeRegion;
                ViewStateFactories.First(x => x.UIID == factory.UIID).CodeProvince = factory.CodeProvince;
                ViewStateFactories.First(x => x.UIID == factory.UIID).CodeCommune = factory.CodeCommune;
                ViewStateFactories.First(x => x.UIID == factory.UIID).CodeLegalInformation = factory.CodeLegalInformation;
                ViewStateFactories.First(x => x.UIID == factory.UIID).CompoundName = factory.CompoundName;
                ViewStateFactories.First(x => x.UIID == factory.UIID).Region = factory.Region;
                ViewStateFactories.First(x => x.UIID == factory.UIID).Province = factory.Province;
                ViewStateFactories.First(x => x.UIID == factory.UIID).Commune = factory.Commune;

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
                    int code;
                    if (!int.TryParse(DropDownList_FactoryRegion.SelectedValue, out code))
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
                    int code;
                    if (!int.TryParse(DropDownList_FactoryProvince.SelectedValue, out code))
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
            HiddenField_codeFactory.Value = factory.UIID.ToString();
            TextBox_FactoryName.Text = factory.Name;
            TextBox_FactoryHeadquarters.Text = factory.Headquarters;
            DropDownList_FactoryRegion.SelectedValue = factory.CodeRegion.ToString();
            PopulateFactoryProvinceByRegion(factory.CodeRegion);
            DropDownList_FactoryProvince.SelectedValue = factory.CodeProvince.ToString();
            PopulateFactoryCommunesByProvince(factory.CodeProvince);
            DropDownList_FactoryCommune.SelectedValue = factory.CodeCommune.ToString();
            TextBox_FactoryLatitude.Text = (factory.Latitude.HasValue) ? factory.Latitude.ToString() : string.Empty;
            TextBox_FactoryLongitude.Text = (factory.Longitude.HasValue) ? factory.Longitude.ToString() : string.Empty;
            CheckBox_FactoryIsPrincipal.Checked = factory.isPrincipal;
        }

        public void PopulateFactoryRegions()
        {
            using (var u = new UtilitiesClass())
            {
                var regions = u.GetRegions();
                DropDownList_FactoryRegion.DataSource = regions;
                DropDownList_FactoryRegion.DataTextField = "CompoundName";
                DropDownList_FactoryRegion.DataValueField = "Id";
                DropDownList_FactoryRegion.DataBind();

            }
        }

        public void PopulateFactoryProvinceByRegion(int code)
        {
            using (var u = new UtilitiesClass())
            {
                var provinces = u.GetProvincesByRegion(code);
                DropDownList_FactoryProvince.Items.Clear();
                DropDownList_FactoryProvince.DataSource = provinces;
                DropDownList_FactoryProvince.DataTextField = "CompoundName";
                DropDownList_FactoryProvince.DataValueField = "Id";
                DropDownList_FactoryProvince.DataBind();
                DropDownList_FactoryProvince.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));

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
                DropDownList_FactoryCommune.DataTextField = "CompoundName";
                DropDownList_FactoryCommune.DataValueField = "Id";
                DropDownList_FactoryCommune.DataBind();
                DropDownList_FactoryCommune.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));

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
            CheckBox_FactoryIsPrincipal.Checked = false;
        }

        protected void CustomValidatorFactory_Uniqueness_ServerValidate(object source, ServerValidateEventArgs args)
        {
            var nameFactory = TextBox_FactoryName.Text;
            int _code;

            if (!int.TryParse(HiddenField_codeFactory.Value, out _code))
                _code = 0;

            var item = ViewStateFactories.FirstOrDefault(x => x.Name.Equals(nameFactory));
            args.IsValid = (item == null || item.UIID == _code);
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
                    var factoryToEdit = ViewStateStores.Where(x => x.UIID == rowIndex).FirstOrDefault();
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
            int uiid = 0;
            if (!int.TryParse(HiddenField_CodeStoreToDelete.Value, out uiid)) throw new Exception("Couldn't parse HiddenField_CodeStoreToDelete value");

            var factoryToDelete = ViewStateStores.Where(x => x.UIID == uiid).FirstOrDefault();
            ViewStateStores = ViewStateStores.Where(x => x.UIID != uiid).ToList();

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
                float _float;
                float _float2;

                var store = new Store()
                {
                    UIID = (ViewStateStores == null || ViewStateStores.Count == 0) ? 1 : ViewStateStores.Select(x => x.UIID).DefaultIfEmpty().Max() + 1,
                    Name = TextBox_StoreName.Text.Trim(),
                    Headquarters = TextBox_StoreHeadquarters.Text.Trim(),
                    CodeRegion = int.Parse(DropDownList_StoreRegion.SelectedValue),
                    CodeProvince = int.Parse(DropDownList_StoreProvince.SelectedValue),
                    CodeCommune = int.Parse(DropDownList_StoreCommune.SelectedValue),
                };

                var region = new Region()
                {
                    Id = int.Parse(DropDownList_StoreRegion.SelectedValue),
                    CompoundName = DropDownList_StoreRegion.SelectedItem.Text,
                    Name = DropDownList_StoreRegion.SelectedItem.Text.Split('|')[0]
                };
                store.Region = region;

                var province = new Province()
                {
                    Id = int.Parse(DropDownList_StoreProvince.SelectedValue),
                    CompoundName = DropDownList_StoreProvince.SelectedItem.ToString(),
                    Name = DropDownList_StoreProvince.SelectedItem.Text.Split('|')[0]
                };
                store.Province = province;

                var commune = new Commune()
                {
                    Id = int.Parse(DropDownList_StoreCommune.SelectedValue),
                    CompoundName = DropDownList_StoreCommune.SelectedItem.ToString(),
                    Name = DropDownList_StoreCommune.SelectedItem.Text.Split('|')[0]
                };
                store.Commune = commune;

                store.CompoundName = store.Name + " [ " + region.Name + " | " + province.Name + " | " + commune.Name + " ]";

                if (!float.TryParse(TextBox_StoreLatitude.Text, out _float))
                    throw new ArgumentException("Couldnt parse the text : TextBox_StoreLatitude");
                store.Latitude = _float;

                if (!float.TryParse(TextBox_StoreLongitude.Text, out _float2))
                    throw new ArgumentException("Couldnt parse the text : TextBox_StoreLongitude");
                store.Longitude = _float2;
                store.isPrincipal = CheckBox_StoreIsPrincipal.Checked;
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
                float _float;
                float _float2;

                var store = new Store()
                {
                    UIID = int.Parse(HiddenField_codeStore.Value),
                    Id = 0, // Id = int.Parse(HiddenField_codeStore.Value),
                    Name = TextBox_StoreName.Text.Trim(),
                    Headquarters = TextBox_StoreHeadquarters.Text.Trim(),
                    CodeRegion = int.Parse(DropDownList_StoreRegion.SelectedValue),
                    CodeProvince = int.Parse(DropDownList_StoreProvince.SelectedValue),
                    CodeCommune = int.Parse(DropDownList_StoreCommune.SelectedValue),
                };

                var region = new Region()
                {
                    Id = int.Parse(DropDownList_StoreRegion.SelectedValue),
                    CompoundName = DropDownList_StoreRegion.SelectedItem.Text,
                    Name = DropDownList_StoreRegion.SelectedItem.Text.Split('|')[0]
                };
                store.Region = region;

                var province = new Province()
                {
                    Id = int.Parse(DropDownList_StoreProvince.SelectedValue),
                    CompoundName = DropDownList_StoreProvince.SelectedItem.ToString(),
                    Name = DropDownList_StoreProvince.SelectedItem.Text.Split('|')[0]
                };
                store.Province = province;

                var commune = new Commune()
                {
                    Id = int.Parse(DropDownList_StoreCommune.SelectedValue),
                    CompoundName = DropDownList_StoreCommune.SelectedItem.ToString(),
                    Name = DropDownList_StoreCommune.SelectedItem.Text.Split('|')[0]
                };
                store.Commune = commune;

                store.CompoundName = store.Name + " [ " + region.Name + " | " + province.Name + " | " + commune.Name + " ]";

                if (!float.TryParse(TextBox_StoreLatitude.Text, out _float))
                    throw new ArgumentException("Couldnt parse the text : TextBox_StoreLatitude");
                store.Latitude = _float;

                if (!float.TryParse(TextBox_StoreLongitude.Text, out _float2))
                    throw new ArgumentException("Couldnt parse the text : TextBox_StoreLongitude");
                store.Longitude = _float2;
                store.isPrincipal = CheckBox_StoreIsPrincipal.Checked;
                store.IsAdded = false;

                if (store.isPrincipal)
                {
                    ViewStateStores.ToList().ForEach(x => { x.isPrincipal = false; });
                }

                ViewStateStores.First(x => x.UIID == store.UIID).UIID = store.UIID;
                ViewStateStores.First(x => x.UIID == store.UIID).Id = store.Id;
                ViewStateStores.First(x => x.UIID == store.UIID).Name = store.Name;
                ViewStateStores.First(x => x.UIID == store.UIID).Headquarters = store.Headquarters;
                ViewStateStores.First(x => x.UIID == store.UIID).isPrincipal = store.isPrincipal;
                ViewStateStores.First(x => x.UIID == store.UIID).Latitude = store.Latitude;
                ViewStateStores.First(x => x.UIID == store.UIID).Longitude = store.Longitude;
                ViewStateStores.First(x => x.UIID == store.UIID).CodeRegion = store.CodeRegion;
                ViewStateStores.First(x => x.UIID == store.UIID).CodeProvince = store.CodeProvince;
                ViewStateStores.First(x => x.UIID == store.UIID).CodeCommune = store.CodeCommune;
                ViewStateStores.First(x => x.UIID == store.UIID).CodeLegalInformation = store.CodeLegalInformation;
                ViewStateStores.First(x => x.UIID == store.UIID).CompoundName = store.CompoundName;
                ViewStateStores.First(x => x.UIID == store.UIID).Region = store.Region;
                ViewStateStores.First(x => x.UIID == store.UIID).Province = store.Province;
                ViewStateStores.First(x => x.UIID == store.UIID).Commune = store.Commune;
                ViewStateStores.First(x => x.UIID == store.UIID).IsAdded = store.IsAdded;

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
                    int code;
                    if (!int.TryParse(DropDownList_StoreRegion.SelectedValue, out code))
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
                    int code;
                    if (!int.TryParse(DropDownList_StoreProvince.SelectedValue, out code))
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

        public void GetFormStore(Store factory)
        {
            HiddenField_codeStore.Value = factory.UIID.ToString();
            TextBox_StoreName.Text = factory.Name;
            TextBox_StoreHeadquarters.Text = factory.Headquarters;
            DropDownList_StoreRegion.SelectedValue = factory.CodeRegion.ToString();
            PopulateStoreProvinceByRegion(factory.CodeRegion);
            DropDownList_StoreProvince.SelectedValue = factory.CodeProvince.ToString();
            PopulateStoreCommunesByProvince(factory.CodeProvince);
            DropDownList_StoreCommune.SelectedValue = factory.CodeCommune.ToString();
            TextBox_StoreLatitude.Text = (factory.Latitude.HasValue) ? factory.Latitude.ToString() : string.Empty;
            TextBox_StoreLongitude.Text = (factory.Longitude.HasValue) ? factory.Longitude.ToString() : string.Empty;
            CheckBox_StoreIsPrincipal.Checked = factory.isPrincipal;
        }

        public void PopulateStoreRegions()
        {
            using (var u = new UtilitiesClass())
            {
                var regions = u.GetRegions();
                DropDownList_StoreRegion.DataSource = regions;
                DropDownList_StoreRegion.DataTextField = "CompoundName";
                DropDownList_StoreRegion.DataValueField = "Id";
                DropDownList_StoreRegion.DataBind();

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
                DropDownList_StoreProvince.DataTextField = "CompoundName";
                DropDownList_StoreProvince.DataValueField = "Id";
                DropDownList_StoreProvince.DataBind();
                DropDownList_StoreProvince.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));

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
                DropDownList_StoreCommune.DataTextField = "CompoundName";
                DropDownList_StoreCommune.DataValueField = "Id";
                DropDownList_StoreCommune.DataBind();
                DropDownList_StoreCommune.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));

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
            CheckBox_StoreIsPrincipal.Checked = false;
        }

        protected void CustomValidatorStore_Uniqueness_ServerValidate(object source, ServerValidateEventArgs args)
        {
            var nameStore = TextBox_StoreName.Text;
            int _code;

            if (!int.TryParse(HiddenField_codeStore.Value, out _code))
                _code = 0;

            var item = ViewStateStores.FirstOrDefault(x => x.Name.Equals(nameStore));
            args.IsValid = (item == null || item.UIID == _code);
        }

        #endregion


    }
}