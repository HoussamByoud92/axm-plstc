using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Helpers;
using DataAccess;
using Utilities;

namespace InternalPortal.UserControls
{
    public partial class DeclarationLegalInformationsForPbUsers : System.Web.UI.UserControl
    {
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

        public PBagConsumer CurrentLegalInformation
        {
            get
            {
                if (ViewState["CurrentLegalInformation"] == null)
                {
                    if (!ForEdit.HasValue || ForEdit == false) return null;
                    throw new ArgumentException("The Control user is for edit but ViewState is null");
                }
                return ViewState["CurrentLegalInformation"] as PBagConsumer;
            }
            set => ViewState["CurrentLegalInformation"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    Populate();
                    if (ForEdit.HasValue && ForEdit.Value)
                        PopulateUserControl();
                    if (ForView.HasValue && ForView.Value)
                        MakeItReadOnly();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_Region_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (DropDownList_Region.SelectedValue != "-1")
                {
                    if (!int.TryParse(DropDownList_Region.SelectedValue, out var code))
                        throw new ArgumentException("Couldn't parse the selected value : DropDownList_Region");
                    PopulateProvinceByRegion(code);
                }
                else
                {
                    DropDownList_Province.SelectedValue = "-1";
                    DropDownList_Province.Enabled = false;
                    DropDownList_Commune.SelectedValue = "-1";
                    DropDownList_Commune.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Region_SelectedIndexChanged", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_Province_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (DropDownList_Province.SelectedValue != "-1")
                {
                    if (!int.TryParse(DropDownList_Province.SelectedValue, out var code))
                        throw new ArgumentException("Couldn't parse the selected value : DropDownList_Province");
                    PopulateCommunesByProvince(code);
                }
                else
                {
                    DropDownList_Commune.SelectedValue = "-1";
                    DropDownList_Commune.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Province_SelectedIndexChanged", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public PBagConsumer getDeclarationFromUserControl()
        {
            var declaration = new PBagConsumer
            {
                CompanyName = TextBox_CompanyName.Text.Trim(),
                AbbreviationCompanyName = TextBox_AbbreviationCompanyName.Text.Trim(),
                Email = TextBox_Email.Text.Trim(),
                ResponsiblePersonName = TextBox_ResponsiblePerson.Text.Trim(),
           //     LegalSystem = TextBox_LegalSystem.Text.Trim(),
                SocialHeadquarters = TextBox_SocialHeadquarters.Text.Trim(),
                headquartersOfFactoryOrWorkshop = TextBox_headquartersOfFactoryOrWorkshop.Text.Trim(),
                headquartersOfStore = TextBox_headquartersOfStore.Text.Trim(),
                NumTel = TextBox_NumTel.Text,
                NameOfCompanyOwner = TextBox_NameOfCompanyOwner.Text.Trim(),
            };

            if (!int.TryParse(TextBox_UnifiedIdentificationNumberOfCompany.Text, out var _code))
                throw new ArgumentException("Couldnt parse the text : TextBox_UnifiedIdentificationNumberOfCompany");
            declaration.UnifiedIdentificationNumberOfCompany = _code.ToString();

            if (!int.TryParse(TextBox_CommercialRegistrationNum.Text, out _code))
                throw new ArgumentException("Couldnt parse the text : TextBox_CommercialRegistrationNum");
            declaration.CommercialRegistrationNum = _code;

            if (!DateTime.TryParse(TextBox_CreationDateCompany.Text, out var _date))
                throw new ArgumentException("Couldnt parse the text : TextBox_CreationDateCompany");
            declaration.CreationDateCompany = _date;

            if (!DateTime.TryParse(TextBox_DateOfStartActivity.Text, out _date))
                throw new ArgumentException("Couldnt parse the text : TextBox_DateOfStartActivity");
            declaration.DateOfStartActivity = _date;

            if (!int.TryParse(TextBox_NumberOfJobPositions.Text, out _code))
                throw new ArgumentException("Couldnt parse the text : TextBox_NumberOfJobPositions");
            declaration.NumberOfJobPositions = _code;

            if (!double.TryParse(TextBox_Capital.Text, out var _decimal))
                throw new ArgumentException("Couldnt parse the text : TextBox_Capital");
            declaration.Capital = _decimal;

            if (!int.TryParse(DropDownList_Region.SelectedValue, out _code))
                throw new ArgumentException("Couldnt parse the SelectedValue : DropDownList_Region");
            declaration.CodeRegion = _code;
            if (!int.TryParse(DropDownList_Province.SelectedValue, out _code))
                throw new ArgumentException("Couldnt parse the SelectedValue : DropDownList_Province");
            declaration.CodeProvinve = _code;
            if (!int.TryParse(DropDownList_Commune.SelectedValue, out _code))
                throw new ArgumentException("Couldnt parse the SelectedValue : DropDownList_Commune");
            declaration.CodeCommune = _code;

            return declaration;
        }

        public void PopulateUserControl()
        {
            TextBox_CompanyName.Text = CurrentLegalInformation.CompanyName;
            TextBox_AbbreviationCompanyName.Text = CurrentLegalInformation.AbbreviationCompanyName;
            TextBox_Email.Text = CurrentLegalInformation.Email;
            TextBox_ResponsiblePerson.Text = CurrentLegalInformation.ResponsiblePersonName;
            TextBox_LegalSystem.Text = CurrentLegalInformation.FormesJuridique?.ArabicName;
            TextBox_SocialHeadquarters.Text = CurrentLegalInformation.SocialHeadquarters;
            TextBox_NumTel.Text = CurrentLegalInformation.NumTel;
            TextBox_NameOfCompanyOwner.Text = CurrentLegalInformation.NameOfCompanyOwner;
            TextBox_UnifiedIdentificationNumberOfCompany.Text = CurrentLegalInformation.UnifiedIdentificationNumberOfCompany;
            TextBox_CommercialRegistrationNum.Text = CurrentLegalInformation.CommercialRegistrationNum.ToString();
            TextBox_CreationDateCompany.Text = CurrentLegalInformation.CreationDateCompany.ToShortDateString();
            TextBox_DateOfStartActivity.Text = CurrentLegalInformation.DateOfStartActivity.ToShortDateString();
            TextBox_NumberOfJobPositions.Text = CurrentLegalInformation.NumberOfJobPositions.ToString();
            TextBox_Capital.Text = CurrentLegalInformation.Capital.ToString();
            TextBox_headquartersOfFactoryOrWorkshop.Text = CurrentLegalInformation.headquartersOfFactoryOrWorkshop;
            TextBox_headquartersOfStore.Text = CurrentLegalInformation.headquartersOfStore;
            DropDownList_Region.SelectedValue = CurrentLegalInformation.CodeRegion.ToString();
            PopulateProvinceByRegion(CurrentLegalInformation.CodeRegion);
            PopulateCommunesByProvince(CurrentLegalInformation.CodeProvinve);
            DropDownList_Commune.SelectedValue = CurrentLegalInformation.CodeCommune.ToString();
            DropDownList_Province.SelectedValue = CurrentLegalInformation.CodeProvinve.ToString();
        }

        protected void CustomValidator_Uniqueness_ServerValidate(object source, ServerValidateEventArgs args)
        {
            try
            {
                using (var u = new UtilitiesClass())
                {
                    var consumer = u.GetBagConsumerByIdentifier(TextBox_UnifiedIdentificationNumberOfCompany.Text.Trim(),
                        TextBox_CompanyName.Text.Trim(), TextBox_AbbreviationCompanyName.Text.Trim());

                    if (!ForEdit.HasValue || !ForEdit.Value)
                        args.IsValid = consumer == null;
                    else
                        args.IsValid = consumer == null || consumer.Id == CurrentLegalInformation.Id;
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "CustomValidator_Uniqueness_ServerValidate", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var regions = u.GetRegions();
                DropDownList_Region.DataSource = regions;
                DropDownList_Region.DataTextField = "CompoundName";
                DropDownList_Region.DataValueField = "Id";
                DropDownList_Region.DataBind();
            }
        }

        public void PopulateProvinceByRegion(int code)
        {
            using (var u = new UtilitiesClass())
            {
                var provinces = u.GetProvincesByRegion(code);
                DropDownList_Province.Items.Clear();
                DropDownList_Province.DataSource = provinces;
                DropDownList_Province.DataTextField = "CompoundName";
                DropDownList_Province.DataValueField = "Id";
                DropDownList_Province.DataBind();
                DropDownList_Province.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));

                DropDownList_Province.Enabled = true;
            }
        }

        public void PopulateCommunesByProvince(int code)
        {
            using (var u = new UtilitiesClass())
            {
                var communes = u.GetCommunesByProvince(code);
                DropDownList_Commune.Items.Clear();
                DropDownList_Commune.DataSource = communes;
                DropDownList_Commune.DataTextField = "CompoundName";
                DropDownList_Commune.DataValueField = "Id";
                DropDownList_Commune.DataBind();
                DropDownList_Commune.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));

                DropDownList_Commune.Enabled = true;
            }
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
            TextBox_headquartersOfFactoryOrWorkshop.ReadOnly = true;
            TextBox_headquartersOfStore.ReadOnly = true;
            DropDownList_Region.Enabled = false;
            DropDownList_Commune.Enabled = false;
            DropDownList_Province.Enabled = false;
        }
    }
}
