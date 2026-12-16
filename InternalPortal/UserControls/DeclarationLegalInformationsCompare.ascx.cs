using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.UserControls
{
    public partial class DeclarationLegalInformationsCompare : System.Web.UI.UserControl
    {
        public bool? ForEdit
        {
            get
            {
                if (ViewState["ForEdit"] == null || !bool.TryParse(ViewState["ForEdit"].ToString(), out var forEdit))
                    return null;
                return forEdit;
            }
            set => ViewState["ForEdit"] = value;
        }

        public bool? ForView
        {
            get
            {
                if (ViewState["ForView"] == null || !bool.TryParse(ViewState["ForView"].ToString(), out var forView))
                    return null;
                return forView;
            }
            set => ViewState["ForView"] = value;
        }

        public LegalInformation PreviousLegalInformationCompare
        {
            get
            {
                if (ViewState["PreviousLegalInformationCompare"] != null)
                    return ViewState["PreviousLegalInformationCompare"] as LegalInformation;
                if (!ForEdit.HasValue || ForEdit == false) return null;
                throw new ArgumentException("The Control user is for edit but ViewState is null");
            }
            set => ViewState["PreviousLegalInformationCompare"] = value;
        }

        public LegalInformation CurrentLegalInformationCompare
        {
            get
            {
                if (ViewState["CurrentLegalInformationCompare"] != null)
                    return ViewState["CurrentLegalInformationCompare"] as LegalInformation;
                if (!ForEdit.HasValue || ForEdit == false) return null;
                throw new ArgumentException("The Control user is for edit but ViewState is null");
            }
            set => ViewState["CurrentLegalInformationCompare"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    PopulateUserControl();
                    AddStylesToChangedProperties();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void PopulateUserControl()
        {
            TextBox_LegalSystem.Text = "";

            TextBox_CompanyName.Text = PreviousLegalInformationCompare.CompanyName;
            TextBox_AbbreviationCompanyName.Text = PreviousLegalInformationCompare.AbbreviationCompanyName;
            TextBox_Email.Text = PreviousLegalInformationCompare.Email;
            TextBox_ResponsiblePerson.Text = PreviousLegalInformationCompare.ResponsiblePerson;
            if (PreviousLegalInformationCompare.IdFormeJuridique != null)
            {
                if (PreviousLegalInformationCompare.FormesJuridique != null) TextBox_LegalSystem.Text = PreviousLegalInformationCompare?.FormesJuridique?.ArabicName;
            }
            TextBox_SocialHeadquarters.Text = PreviousLegalInformationCompare.SocialHeadquarters;
            TextBox_NumTel.Text = PreviousLegalInformationCompare.NumTel;
            TextBox_NumTelResponsiblePerson.Text = PreviousLegalInformationCompare.NumTelResponsiblePerson;
            TextBox_NameOfCompanyOwner.Text = PreviousLegalInformationCompare.NameOfCompanyOwner;
            TextBox_UnifiedIdentificationNumberOfCompany.Text = PreviousLegalInformationCompare.UnifiedIdentificationNumberOfCompany;
            TextBox_CommercialRegistrationNum.Text = PreviousLegalInformationCompare.CommercialRegistrationNum.ToString();
            if (PreviousLegalInformationCompare.CreationDateCompany != null) TextBox_CreationDateCompany.Text = PreviousLegalInformationCompare.CreationDateCompany.Value.ToShortDateString();
            if (PreviousLegalInformationCompare.DateOfStartActivity != null) TextBox_DateOfStartActivity.Text = PreviousLegalInformationCompare.DateOfStartActivity.Value.ToShortDateString();
            TextBox_NumberOfJobPositions.Text = PreviousLegalInformationCompare.NumberOfJobPositions.ToString();
            TextBox_Capital.Text = PreviousLegalInformationCompare.Capital.ToString();

            if (PreviousLegalInformationCompare.Factories != null && PreviousLegalInformationCompare.Factories.Count > 0)
            {
                div_Factory.Visible = true;
                GridView_Factories.DataSource = PreviousLegalInformationCompare.Factories.ToList();
                GridView_Factories.DataBind();
            }
            if (PreviousLegalInformationCompare.Stores != null && PreviousLegalInformationCompare.Stores.Count > 0)
            {
                div_Store.Visible = true;
                GridView_Stores.DataSource = PreviousLegalInformationCompare.Stores;
                GridView_Stores.DataBind();
            }
        }

        private void AddStylesToChangedProperties()
        {
            if (!CurrentLegalInformationCompare.CompanyName.Equals(PreviousLegalInformationCompare.CompanyName))
                TextBox_CompanyName.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.AbbreviationCompanyName.Equals(PreviousLegalInformationCompare.AbbreviationCompanyName))
                TextBox_AbbreviationCompanyName.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.Email.Equals(PreviousLegalInformationCompare.Email))
                TextBox_Email.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.ResponsiblePerson.Equals(PreviousLegalInformationCompare.ResponsiblePerson))
                TextBox_ResponsiblePerson.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.IdFormeJuridique.Equals(PreviousLegalInformationCompare.IdFormeJuridique))
                TextBox_LegalSystem.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.SocialHeadquarters.Equals(PreviousLegalInformationCompare.SocialHeadquarters))
                TextBox_SocialHeadquarters.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.NumTel.Equals(PreviousLegalInformationCompare.NumTel))
                TextBox_NumTel.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.NumTelResponsiblePerson.Equals(PreviousLegalInformationCompare.NumTelResponsiblePerson))
                TextBox_NumTelResponsiblePerson.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.NameOfCompanyOwner.Equals(PreviousLegalInformationCompare.NameOfCompanyOwner))
                TextBox_NameOfCompanyOwner.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.UnifiedIdentificationNumberOfCompany.Equals(PreviousLegalInformationCompare.UnifiedIdentificationNumberOfCompany))
                TextBox_UnifiedIdentificationNumberOfCompany.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.CommercialRegistrationNum.Equals(PreviousLegalInformationCompare.CommercialRegistrationNum))
                TextBox_CommercialRegistrationNum.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.CreationDateCompany.Equals(PreviousLegalInformationCompare.CreationDateCompany))
                TextBox_CreationDateCompany.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.DateOfStartActivity.Equals(PreviousLegalInformationCompare.DateOfStartActivity))
                TextBox_DateOfStartActivity.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.NumberOfJobPositions.Equals(PreviousLegalInformationCompare.NumberOfJobPositions))
                TextBox_NumberOfJobPositions.Attributes.Add("style", "border: 3px solid red;");
            if (!CurrentLegalInformationCompare.Capital.Equals(PreviousLegalInformationCompare.Capital))
                TextBox_Capital.Attributes.Add("style", "border: 3px solid red;");

            if (CurrentLegalInformationCompare.Factories != null && PreviousLegalInformationCompare.Factories != null)
            {
                if (CurrentLegalInformationCompare.Factories.Count > PreviousLegalInformationCompare.Factories.Count)
                {
                    GridView_Factories.Attributes.Add("style", "border: 3px solid red;");
                }
            }

            if (CurrentLegalInformationCompare.Stores != null && PreviousLegalInformationCompare.Stores != null)
            {
                if (CurrentLegalInformationCompare.Stores.Count > PreviousLegalInformationCompare.Stores.Count)
                {
                    GridView_Stores.Attributes.Add("style", "border: 3px solid red;");
                }
            }

            if (CurrentLegalInformationCompare.Stores != null
                && CurrentLegalInformationCompare.Stores.Count > 0
                && PreviousLegalInformationCompare.Stores != null
                && PreviousLegalInformationCompare.Stores.Count > 0)
            {
                if (CurrentLegalInformationCompare.Stores.Count == PreviousLegalInformationCompare.Stores.Count)
                {
                    for (int i = 0; i < CurrentLegalInformationCompare.Stores.Count; i++)
                    {
                        for (int j = 0; j < PreviousLegalInformationCompare.Stores.Count; j++)
                        {
                            var row1 = CurrentLegalInformationCompare.Stores.ElementAt(i);
                            var row2 = PreviousLegalInformationCompare.Stores.ElementAt(j);
                            if (!row1.Equals(row2))
                            {
                                GridView_Stores.Rows[i].Attributes.Add("style", "border: 3px solid red;");
                            }
                        }

                    }
                }
            }


            if (CurrentLegalInformationCompare.Factories != null
                && CurrentLegalInformationCompare.Factories.Count > 0
                && PreviousLegalInformationCompare.Factories != null
                && PreviousLegalInformationCompare.Factories.Count > 0)
            {
                if (CurrentLegalInformationCompare.Factories.Count == PreviousLegalInformationCompare.Factories.Count)
                {
                    for (int i = 0; i < CurrentLegalInformationCompare.Factories.Count; i++)
                    {
                        for (int j = 0; j < PreviousLegalInformationCompare.Factories.Count; j++)
                        {
                            var row1 = CurrentLegalInformationCompare.Factories.ElementAt(i);
                            var row2 = PreviousLegalInformationCompare.Factories.ElementAt(j);
                            if (!row1.Equals(row2))
                            {
                                GridView_Factories.Rows[i].Attributes.Add("style", "border: 3px solid red;");
                            }
                        }

                    }
                }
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
            TextBox_NumTelResponsiblePerson.ReadOnly = true;
            TextBox_NameOfCompanyOwner.ReadOnly = true;
            TextBox_UnifiedIdentificationNumberOfCompany.ReadOnly = true;
            TextBox_CommercialRegistrationNum.ReadOnly = true;
            TextBox_CreationDateCompany.ReadOnly = true;
            TextBox_DateOfStartActivity.ReadOnly = true;
            TextBox_NumberOfJobPositions.ReadOnly = true;
            TextBox_Capital.ReadOnly = true;
        }
    }
}