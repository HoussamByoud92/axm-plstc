using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.UserControls
{
    public partial class BankHolidayUC : System.Web.UI.UserControl
    {

        List<BankHoliday> BankHolidayList
        {
            get
            {
                if (ViewState["BankHolidayList"] == null) ViewState["BankHolidayList"] = new List<BankHoliday>();
                return ViewState["BankHolidayList"] as List<BankHoliday>;
            }
            set => ViewState["BankHolidayList"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    PopulateYears();
                    PopulateHolidays();
                    refreshLinkButtonsVisbility();

                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        private void refreshLinkButtonsVisbility()
        {
            if (BankHolidayList == null || BankHolidayList.Count <= 0)
            {
                LinkButton_SaveBankHolidays.Visible = true;
                LinkButton_AddBankHoliday.Visible = false;
            }

            else
            {
                LinkButton_SaveBankHolidays.Visible = false;
                LinkButton_AddBankHoliday.Visible = true;
            }
        }

        private void PopulateYears()
        {
            try
            {

                using (var u = new UtilitiesClass())
                {
                    DropDownList_Year.DataSource = u.GetYears();
                    DropDownList_Year.DataTextField = "Name";
                    DropDownList_Year.DataValueField = "Id";
                    DropDownList_Year.DataBind();
                }

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Populate", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        private void PopulateHolidays()
        {
            try
            {

                using (var u = new UtilitiesClass())
                {
                    BankHolidayList = u.GetBankHolidaysForCurrentYear();
                    if(BankHolidayList != null)
                    RefreshHolidays();
                }

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Populate", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        private void RefreshHolidays()
        {
            GridView_KnownHolidays.DataSource = BankHolidayList;
            GridView_KnownHolidays.DataBind();

            refreshLinkButtonsVisbility();
        }

        private List<BankHoliday> InitializeBankHolidays()
        {
            var BHList = new List<BankHoliday>();
            var culture = CultureInfo.CreateSpecificCulture("fr-FR");
            var year = DateTime.Today.Year;
            int codeYear;
            using (var u = new UtilitiesClass())
            {
                codeYear = u.GetYearByName(year).Id;
            }

            BHList.Add(new BankHoliday(codeYear, "Premier janvier", DateTime.Parse("01/01/" + year, culture)));
            BHList.Add(new BankHoliday(codeYear, "Commémoration de la présentation du manifeste de l'indépendance", DateTime.Parse("11/01/" + year, culture)));
            BHList.Add(new BankHoliday(codeYear, "Fête du travail", DateTime.Parse("01/05/" + year, culture)));
            BHList.Add(new BankHoliday(codeYear, "Fête du Trône", DateTime.Parse("30/07/" + year, culture)));
            BHList.Add(new BankHoliday(codeYear, "Journée de Oued Ed-Dahab", DateTime.Parse("14/08/" + year, culture)));
            BHList.Add(new BankHoliday(codeYear, "Commémoration de la révolution du Roi et du peuple", DateTime.Parse("20/08/" + year, culture)));
            BHList.Add(new BankHoliday(codeYear, "Fête de la jeunesse", DateTime.Parse("21/08/" + year, culture)));
            BHList.Add(new BankHoliday(codeYear, "Marche verte", DateTime.Parse("06/11/" + year, culture)));
            BHList.Add(new BankHoliday(codeYear, "Fête de l'indépendance", DateTime.Parse("18/11/" + year, culture)));

            return BHList;
        }

        protected void GridView_KnownHolidays_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView_KnownHolidays.PageIndex = e.NewPageIndex;
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_UntreatedDeclarations_PageIndexChanging", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_SaveBankHolidays_Click(object sender, EventArgs e)
        {
            try
            {
                var BHList = InitializeBankHolidays(); 
                using (var u = new UtilitiesClass())
                {
                    u.addKnownBankHolidays(BHList);
                }

                PopulateHolidays();
                UpdatePanel_KnownHoldays.Update();
                UpdatePanel_AddHoliday.Update();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Button_AddKnownHolidays_Click", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_AddBankHoliday_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowBankHolidayModal();", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddBankHoliday_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }

        }
        protected void LinkButton_SaveHoliday_Click(object sender, EventArgs e)
        {
            Page.Validate("AddHoliday");
            if (!Page.IsValid)
            {
                UpdatePanel_AddHoliday.Update();

                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowBankHolidayModal();", true);

                return;
            }
            try
            {
                var holiday = new BankHoliday
                {
                    Label = TextBox_HolidayLabel.Text.Trim(),
                    CodeYear = int.Parse(DropDownList_Year.SelectedValue)
                };

                var culture = CultureInfo.CreateSpecificCulture("fr-FR");
                var styles = DateTimeStyles.None;

                if (!DateTime.TryParse(TextBox_HolidayDate.Text, culture, styles, out var date))
                    throw new ArgumentException("Couldnt parse the text : TextBox_HolidayDate");
                holiday.Date = date;

                using (var u = new UtilitiesClass())
                {
                    u.addKnownBankHoliday(holiday);
                }

                PopulateHolidays();
                UpdatePanel_KnownHoldays.Update();
                UpdatePanel_AddHoliday.Update();
                ClearFormBankHoliday();
                Response.Redirect(Request.RawUrl);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddStore_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void ClearFormBankHoliday()
        {
            DropDownList_Year.SelectedValue = "-1";
            TextBox_HolidayLabel.Text = string.Empty;
            TextBox_HolidayDate.Text = string.Empty;
        }

        protected void GridView_KnownHolidays_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteHoliday", StringComparison.InvariantCultureIgnoreCase))
                {
                    using (var u = new UtilitiesClass())
                    {
                        u.removeKnownBankHoliday(Convert.ToInt32(e.CommandArgument));
                    }
                    PopulateHolidays();
                    UpdatePanel_KnownHoldays.Update();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_KnownHolidays_RowCommand", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
    }
}