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
    public partial class DeclarationLegalInformations : System.Web.UI.UserControl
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

        public LegalInformation CurrentLegalInformation
        {
            get
            {
                if (ViewState["CurrentLegalInformation"] != null)
                    return ViewState["CurrentLegalInformation"] as LegalInformation;
                if (!ForEdit.HasValue || ForEdit == false) return null;
                throw new ArgumentException("The Control user is for edit but ViewState is null");
            }
            set => ViewState["CurrentLegalInformation"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    PopulateUserControl();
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
            using (var u = new UtilitiesClass())
            {
                var leginfo = u.GetLegalInformationById(CurrentLegalInformation.Id);

                TextBox_CompanyName.Text = CurrentLegalInformation.CompanyName;
                TextBox_AbbreviationCompanyName.Text = CurrentLegalInformation.AbbreviationCompanyName;
                TextBox_Email.Text = CurrentLegalInformation.Email;
          //      TextBox_ResponsiblePerson.Text = CurrentLegalInformation.ResponsiblePerson;
                TextBox_LegalSystem.Text = leginfo.FormesJuridique?.ArabicName;
                TextBox_SocialHeadquarters.Text = CurrentLegalInformation.SocialHeadquarters;
                TextBox_NumTel.Text = CurrentLegalInformation.NumTel;
                TextBox_NumTelResponsiblePerson.Text = CurrentLegalInformation.NumTelResponsiblePerson;
                TextBox_NameOfCompanyOwner.Text = CurrentLegalInformation.NameOfCompanyOwner;
                TextBox_UnifiedIdentificationNumberOfCompany.Text = CurrentLegalInformation.UnifiedIdentificationNumberOfCompany;
                TextBox_CommercialRegistrationNum.Text = CurrentLegalInformation.CommercialRegistrationNum.ToString();
             if(CurrentLegalInformation.CreationDateCompany!=null)   TextBox_CreationDateCompany.Text = CurrentLegalInformation.CreationDateCompany.Value.ToShortDateString();
                if (CurrentLegalInformation.DateOfStartActivity != null) TextBox_DateOfStartActivity.Text = CurrentLegalInformation.DateOfStartActivity.Value.ToShortDateString();
                TextBox_NumberOfJobPositions.Text = CurrentLegalInformation.NumberOfJobPositions.ToString();
                TextBox_Capital.Text = CurrentLegalInformation.Capital.ToString();
            }
            //TextBox_StoreHeadquarters.Text = (CurrentLegalInformation.Store != null) ? CurrentLegalInformation.Store.Headquarters : string.Empty;
            //TextBox_StoreLatitude.Text = (CurrentLegalInformation.Store != null && CurrentLegalInformation.Store.Latitude.HasValue) ?
            //    CurrentLegalInformation.Store.Latitude.ToString() : string.Empty;
            //TextBox_StoreLongitude.Text = (CurrentLegalInformation.Store != null && CurrentLegalInformation.Store.Longitude.HasValue) ?
            //    CurrentLegalInformation.Store.Longitude.ToString() : string.Empty;
            //TextBox_FactoryHeadquarters.Text = (CurrentLegalInformation.Factory != null) ? CurrentLegalInformation.Factory.Headquarters : string.Empty;
            //TextBox_FactoryLatitude.Text = (CurrentLegalInformation.Factory != null && CurrentLegalInformation.Factory.Latitude.HasValue) ?
            //    CurrentLegalInformation.Factory.Latitude.ToString() : string.Empty;
            //TextBox_FactoryLongitude.Text = (CurrentLegalInformation.Factory != null && CurrentLegalInformation.Factory.Longitude.HasValue) ?
            //    CurrentLegalInformation.Factory.Longitude.ToString() : string.Empty;
            //DropDownList_Region.SelectedValue = CurrentLegalInformation.CodeRegion.ToString();
            //PopulateProvinceByRegion(CurrentLegalInformation.CodeRegion);
            //PopulateCommunesByProvince(CurrentLegalInformation.CodeProvinve);
            //DropDownList_Commune.SelectedValue = CurrentLegalInformation.CodeCommune.ToString();
            //DropDownList_Province.SelectedValue = CurrentLegalInformation.CodeProvinve.ToString();
            if (CurrentLegalInformation.Factories != null && CurrentLegalInformation.Factories.Count > 0)
            {
                div_Factory.Visible = true;
                GridView_Factories.DataSource = CurrentLegalInformation.Factories.ToList();
                GridView_Factories.DataBind();
            }
            if (CurrentLegalInformation.Stores != null && CurrentLegalInformation.Stores.Count > 0)
            {
                div_Store.Visible = true;
                GridView_Stores.DataSource = CurrentLegalInformation.Stores;
                GridView_Stores.DataBind();
            }

        }

        //public void Populate()
        //{
        //    using (var u = new UtilitiesClass())
        //    {
        //        var regions = u.GetRegions();
        //        DropDownList_Region.DataSource = regions;
        //        DropDownList_Region.DataTextField = "Name";
        //        DropDownList_Region.DataValueField = "Id";
        //        DropDownList_Region.DataBind();
        //    }
        //}

        //public void PopulateProvinceByRegion(int code)
        //{
        //    using (var u = new UtilitiesClass())
        //    {
        //        var provinces = u.GetProvincesByRegion(code);
        //        DropDownList_Province.Items.Clear();
        //        DropDownList_Province.DataSource = provinces;
        //        DropDownList_Province.DataTextField = "Name";
        //        DropDownList_Province.DataValueField = "Id";
        //        DropDownList_Province.DataBind();
        //        DropDownList_Province.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));

        //        DropDownList_Province.Enabled = true;
        //    }
        //}

        //public void PopulateCommunesByProvince(int code)
        //{
        //    using (var u = new UtilitiesClass())
        //    {
        //        var communes = u.GetCommunesByProvince(code);
        //        DropDownList_Commune.Items.Clear();
        //        DropDownList_Commune.DataSource = communes;
        //        DropDownList_Commune.DataTextField = "Name";
        //        DropDownList_Commune.DataValueField = "Id";
        //        DropDownList_Commune.DataBind();
        //        DropDownList_Commune.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));

        //        DropDownList_Commune.Enabled = true;
        //    }
        //}

        //public void HideStore()
        //{
        //    div_StoreTitle.Visible = false;
        //    div_StoreAddress.Visible = false;
        //}

        public void MakeItReadOnly()
        {
            TextBox_AbbreviationCompanyName.ReadOnly = true;
            TextBox_CompanyName.ReadOnly = true;
            TextBox_AbbreviationCompanyName.ReadOnly = true;
            TextBox_Email.ReadOnly = true;
    //        TextBox_ResponsiblePerson.ReadOnly = true;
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