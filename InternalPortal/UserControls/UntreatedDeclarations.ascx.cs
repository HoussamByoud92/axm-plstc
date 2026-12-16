using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataAccess;
using Helpers;
using Utilities;

namespace InternalPortal.UserControls
{
    public partial class UntreatedDeclarations : System.Web.UI.UserControl
    {
        public User ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        public string PreviousSortDirection
        {
            get
            {
                if (ViewState["SortDirection"] != null)
                    return ViewState["SortDirection"] as string;
                return string.Empty;
            }
            set => ViewState["SortDirection"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Refresh();
            }
        }

        protected void GridView_DeclarationsBeingProcessed_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView_DeclarationsBeingProcessed.PageIndex = e.NewPageIndex;
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "declarationsBeingProcessed_PageIndexChanging", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_DeclarationsBeingProcessed_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header || e.Row.RowType != DataControlRowType.DataRow) return;
            var item = (GetDeclarationsToTreat_Result)e.Row.DataItem;
            if (item == null) throw new Exception("Counldn't find element in DataItem");

            e.Row.Attributes.Add("style", "cursor:pointer;");
            var type = item.CodeOperatorType;
            switch (type)
            {
                case (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../ActivityDeclaration/ImportersExportersOfPlasticBagsDetail.aspx?Id=" + item.CodeOperator + "';");
                    break;
                case (int)Enumerations.OperatorTypes.PlasticsRecyclers:
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../ActivityDeclaration/PlasticRecyclersDetail.aspx?Id=" + item.CodeOperator + "';");
                    break;
                case (int)Enumerations.OperatorTypes.RawMaterialDistributors:
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../ActivityDeclaration/ImportersDistributorsOfPlasticRMDetail.aspx?Id=" + item.CodeOperator + "';");
                    break;
                case (int)Enumerations.OperatorTypes.RawMaterialTransformers:
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../ActivityDeclaration/PlasticRMTransformersDetail.aspx?Id=" + item.CodeOperator + "';");
                    break;
            }
        }

        protected void GridView_UntreatedDeclarations_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView_UntreatedDeclarations.PageIndex = e.NewPageIndex;
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_UntreatedDeclarations_PageIndexChanging", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_UntreatedDeclarations_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header || e.Row.RowType != DataControlRowType.DataRow) return;
            var item = (GetDeclarationsToTreat_Result)e.Row.DataItem;
            if (item == null) throw new Exception("Counldn't find element in DataItem");

            e.Row.Attributes.Add("style", "cursor:pointer;");
            var type = item.CodeOperatorType;
            switch (type)
            {
                case (int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../ActivityDeclaration/ImportersExportersOfPlasticBagsDetail.aspx?Id=" + item.CodeOperator + "';");
                    break;
                case (int)Enumerations.OperatorTypes.PlasticsRecyclers:
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../ActivityDeclaration/PlasticRecyclersDetail.aspx?Id=" + item.CodeOperator + "';");
                    break;
                case (int)Enumerations.OperatorTypes.RawMaterialDistributors:
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../ActivityDeclaration/ImportersDistributorsOfPlasticRMDetail.aspx?Id=" + item.CodeOperator + "';");
                    break;
                case (int)Enumerations.OperatorTypes.RawMaterialTransformers:
                    e.Row.Attributes.Add("ondblclick", "$(this).removeAttr('ondblclick'); window.location='../ActivityDeclaration/PlasticRMTransformersDetail.aspx?Id=" + item.CodeOperator + "';");
                    break;
            }
        }

        protected void LinkButton_Search_Click(object sender, EventArgs e)
        {
            try
            {
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Search_Click", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Refresh_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox_KeyWord.Text = string.Empty;
                TextBox_FirstDate.Text = string.Empty;
                TextBox_EndDate.Text = string.Empty;

                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Refresh_Click", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Refresh1_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox_KeyWord1.Text = string.Empty;
                TextBox_FirstDate1.Text = string.Empty;
                TextBox_EndDate1.Text = string.Empty;

                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Refresh_Click", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void ImageButton_Visits_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (!(sender is ImageButton imgShowHide)) return;
                var row = imgShowHide.NamingContainer as GridViewRow;

                if (imgShowHide.CommandArgument == "Show")
                {
                    imgShowHide.CommandArgument = "Hide";
                    imgShowHide.ImageUrl = "~/images/minus.gif";
                    if (row == null) return;
                    row.FindControl("trImages").Visible = true;
                    var tdImages = (HtmlTableCell)row.FindControl("tdImages");
                    var tdImages2 = (HtmlTableCell)row.FindControl("tdImages2");
                    tdImages2.Visible = true;
                    tdImages.Visible = true;
                    if (!int.TryParse(GridView_DeclarationsBeingProcessed.DataKeys[row.RowIndex]?.Values?[0].ToString(),
                        out var idDeclaration))
                        throw new ArgumentException("DataKeys", "Couldn't parse the element !");

                    RefreshGridViewVisits(row, idDeclaration);
                }
                else
                {
                    imgShowHide.CommandArgument = "Show";
                    imgShowHide.ImageUrl = "~/images/plus.gif";
                    var tdImages = (HtmlTableCell)row?.FindControl("tdImages");
                    var tdImages2 = (HtmlTableCell)row?.FindControl("tdImages2");
                    if (tdImages2 != null) tdImages2.Visible = false;
                    if (tdImages != null) tdImages.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "ImageButton_Visits_Click", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh()
        {
            using (var u = new UtilitiesClass())
            {
                var keyWord = TextBox_KeyWord.Text.Trim().ToLower();
                DateTime? startDate = null;
                DateTime? endDate = null;

                var keyWord1 = TextBox_KeyWord1.Text.Trim().ToLower();
                DateTime? startDate1 = null;
                DateTime? endDate1 = null;

                DateTime date;

                #region ParsingDate
                if (!string.IsNullOrWhiteSpace(TextBox_FirstDate.Text))
                {
                    if (!DateTime.TryParse(TextBox_FirstDate.Text, out date)) throw new ArgumentException("TextBox_FirstDate", "Couldn't parse the element !");
                    startDate = date;
                }
                if (!string.IsNullOrWhiteSpace(TextBox_EndDate.Text))
                {
                    if (!DateTime.TryParse(TextBox_EndDate.Text, out date)) throw new ArgumentException("TextBox_EndDate", "Couldn't parse the element !");
                    endDate = date;
                }
                if (startDate.HasValue) startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
                if (endDate.HasValue) endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

                if (!string.IsNullOrWhiteSpace(TextBox_FirstDate1.Text))
                {
                    if (!DateTime.TryParse(TextBox_FirstDate1.Text, out date)) throw new ArgumentException("TextBox_FirstDate1", "Couldn't parse the element !");
                    startDate1 = date;
                }
                if (!string.IsNullOrWhiteSpace(TextBox_EndDate1.Text))
                {
                    if (!DateTime.TryParse(TextBox_EndDate1.Text, out date)) throw new ArgumentException("TextBox_EndDate1", "Couldn't parse the element !");
                    endDate1 = date;
                }
                if (startDate1.HasValue) startDate1 = new DateTime(startDate1.Value.Year, startDate1.Value.Month, startDate1.Value.Day, 0, 0, 0);
                if (endDate1.HasValue) endDate1 = new DateTime(endDate1.Value.Year, endDate1.Value.Month, endDate1.Value.Day, 23, 59, 59);
                #endregion

                var declarations = u.GetDeclarationsToTreat();
                var visits = u.GetDeclarationsVisits(declarations.Select(x => x.CodeOperator).ToList());
                var IdsOfUntreatedDeclarations = declarations.Where(a => a.EngnineStepName == "Validation").Select(a => a.CodeOperator).ToList();
                IdsOfUntreatedDeclarations = IdsOfUntreatedDeclarations.Except(visits.Select(x => x.CodeOperator)).ToList();
                IdsOfUntreatedDeclarations = IdsOfUntreatedDeclarations.Except(u.GetIdsDeclarationHavingTreatedDocuments(IdsOfUntreatedDeclarations)).ToList();

                var untreatedDeclarations = declarations.Where(x =>
                                                            IdsOfUntreatedDeclarations.Contains(x.CodeOperator)
                                                            && (string.IsNullOrWhiteSpace(keyWord) || x.CompanyName.Contains(keyWord) || x.AbbreviationCompanyName.Contains(keyWord) || x.NameOfCompanyOwner.Contains(keyWord)
                                                            || x.CommercialRegistrationNum.ToString().Contains(keyWord) || x.UnifiedIdentificationNumberOfCompany.Contains(keyWord))
                                                            && (!startDate.HasValue || x.CreatedDate >= startDate)
                                                            && (!endDate.HasValue || x.CreatedDate <= endDate)
                                                            );

                var declarationsBeingProcessed = declarations.Where(x =>
                                                              !IdsOfUntreatedDeclarations.Contains(x.CodeOperator)
                                                              && (string.IsNullOrWhiteSpace(keyWord1) || x.CompanyName.Contains(keyWord1) || x.AbbreviationCompanyName.Contains(keyWord1) || x.NameOfCompanyOwner.Contains(keyWord1)
                                                              || x.CommercialRegistrationNum.ToString().Contains(keyWord1) || x.UnifiedIdentificationNumberOfCompany.Contains(keyWord1))
                                                              && (!startDate1.HasValue || x.CreatedDate >= startDate1)
                                                              && (!endDate1.HasValue || x.CreatedDate <= endDate1)
                                                             ).ToList();

                var bankHolidays = u.GetBankHolidaysForCurrentYear().Select(x => x.Date).ToList();
                var factories = u.GetFactoriesByLegalsInformationsIds(untreatedDeclarations.Select(a => a.CodeLegalInformation).ToList());
                var stores = u.GetStoresByLegalsInformationsIds(untreatedDeclarations.Select(a => a.CodeLegalInformation).ToList());

                foreach (var item in untreatedDeclarations)
                {
                    int numberWorkDay = 15;
                    item.MaxDateForSendingCI = CalculationOfDates.CalculateDueDateFromInitialDateAndDelay(item.CreatedDate, numberWorkDay, bankHolidays);

                    if (item.MaxDateForSendingCI.HasValue && (item.MaxDateForSendingCI <= DateTime.Now ||
                        CalculationOfDates.BusinessDaysUntil(DateTime.Now, item.MaxDateForSendingCI.Value, bankHolidays) < 3))
                    {
                        item.SendingCITimeout = true;
                    }
                    var itemfactories = factories.Where(x => x.CodeLegalInformation == item.CodeLegalInformation);
                    if (itemfactories != null)
                        item.FactoriesNumber = itemfactories.Count();
                    var itemStores = stores.Where(x => x.CodeLegalInformation == item.CodeLegalInformation);
                    if (itemStores != null)
                        item.StoresNumber = itemStores.Count();
                }

                foreach (var item in declarationsBeingProcessed)
                {
                    int numberWorkDay = 30;
                    if (item.CISendingDate.HasValue && !item.CIReceiptDate.HasValue)
                        item.DecisionMakingDate = null;
                    else if (item.CISendingDate.HasValue && item.CIReceiptDate.HasValue)
                    {
                        numberWorkDay = numberWorkDay + CalculationOfDates.BusinessDaysUntil(item.CISendingDate.Value, item.CIReceiptDate.Value, bankHolidays);
                        item.DecisionMakingDate = CalculationOfDates.CalculateDueDateFromInitialDateAndDelay(item.CreatedDate, numberWorkDay, bankHolidays);
                    }
                    else
                        item.DecisionMakingDate = CalculationOfDates.CalculateDueDateFromInitialDateAndDelay(item.CreatedDate, numberWorkDay, bankHolidays);
                    if (item.DecisionMakingDate.HasValue && (item.DecisionMakingDate <= DateTime.Now ||
                        CalculationOfDates.BusinessDaysUntil(DateTime.Now, item.DecisionMakingDate.Value, bankHolidays) < 3))
                    {
                        item.Timeout = true;
                    }
                }
                foreach (var item in declarationsBeingProcessed)
                {
                    var itemVisits = visits.Where(x => x.CodeOperator == item.CodeOperator).ToList();
                    if (itemVisits != null && itemVisits.Count > 0)
                    {
                        item.DeducedStatus = (itemVisits.All(a => a.IsClosed.HasValue && a.IsClosed.Value)) ? "En cours de prise de décision" : "En attente du rapport de visite";
                    }
                    else item.DeducedStatus = "En cours d’examen documentaire";
                }

                GridView_UntreatedDeclarations.DataSource = untreatedDeclarations.ToList();
                GridView_UntreatedDeclarations.DataBind();
                
                foreach(var item in declarationsBeingProcessed)
                {

                    item.NbreJours =( item.DecisionMakingDate.Value- DateTime.Now).Days+2;
                }
                
                GridView_DeclarationsBeingProcessed.DataSource = declarationsBeingProcessed;
                GridView_DeclarationsBeingProcessed.DataBind();
            }
        }

        public void RefreshGridViewVisits(GridViewRow row, int idDeclaration)
        {
            var gridViewVisits = row.FindControl("GridView_Visits") as GridView;

            using (var u = new UtilitiesClass())
            {
                gridViewVisits.DataSource = u.GetDeclarationVisits(idDeclaration); ;
                gridViewVisits.DataBind();
            }
        }

        protected void TextBox_KeyWord_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "TextBox_KeyWord_TextChanged", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_DeclarationsBeingProcessed_Sorting(object sender, GridViewSortEventArgs e)
        {
            var keyWord1 = TextBox_KeyWord1.Text.Trim().ToLower();
            DateTime? startDate1 = null;
            DateTime? endDate1 = null;
            using (var u = new UtilitiesClass())
            {


                var declarations = u.GetDeclarationsToTreat();
                var visits = u.GetDeclarationsVisits(declarations.Select(x => x.CodeOperator).ToList());
                var IdsOfUntreatedDeclarations = declarations.Where(a => a.EngnineStepName == "Validation").Select(a => a.CodeOperator).ToList();
                IdsOfUntreatedDeclarations = IdsOfUntreatedDeclarations.Except(visits.Select(x => x.CodeOperator)).ToList();
                IdsOfUntreatedDeclarations = IdsOfUntreatedDeclarations.Except(u.GetIdsDeclarationHavingTreatedDocuments(IdsOfUntreatedDeclarations)).ToList();
                var bankHolidays = u.GetBankHolidaysForCurrentYear().Select(x => x.Date).ToList();

                List<GetDeclarationsToTreat_Result> declarationsBeingProcessed = new List<GetDeclarationsToTreat_Result>();

                if (PreviousSortDirection == SortDirection.Ascending.ToString()) e.SortDirection = SortDirection.Descending;
                else e.SortDirection = SortDirection.Ascending;
                switch (e.SortExpression)
                {
                    case "CISendingDate":
                        if (e.SortDirection == SortDirection.Ascending)
                        {
                            declarationsBeingProcessed = declarations.Where(x =>
                                                              !IdsOfUntreatedDeclarations.Contains(x.CodeOperator)
                                                              && (string.IsNullOrWhiteSpace(keyWord1) || x.CompanyName.Contains(keyWord1) || x.AbbreviationCompanyName.Contains(keyWord1) || x.NameOfCompanyOwner.Contains(keyWord1)
                                                              || x.CommercialRegistrationNum.ToString().Contains(keyWord1) || x.UnifiedIdentificationNumberOfCompany.Contains(keyWord1))
                                                              && (!startDate1.HasValue || x.CreatedDate >= startDate1)
                                                              && (!endDate1.HasValue || x.CreatedDate <= endDate1)
                                                             ).OrderBy(x => x.CISendingDate).ToList();
                        }
                        else
                        {
                            declarationsBeingProcessed = declarations.Where(x =>
                                                             !IdsOfUntreatedDeclarations.Contains(x.CodeOperator)
                                                             && (string.IsNullOrWhiteSpace(keyWord1) || x.CompanyName.Contains(keyWord1) || x.AbbreviationCompanyName.Contains(keyWord1) || x.NameOfCompanyOwner.Contains(keyWord1)
                                                             || x.CommercialRegistrationNum.ToString().Contains(keyWord1) || x.UnifiedIdentificationNumberOfCompany.Contains(keyWord1))
                                                             && (!startDate1.HasValue || x.CreatedDate >= startDate1)
                                                             && (!endDate1.HasValue || x.CreatedDate <= endDate1)
                                                            ).OrderByDescending(x => x.CISendingDate).ToList();
                        }
                        break;
                    case "CIReceiptDate":
                        if (e.SortDirection == SortDirection.Ascending)
                        {
                            declarationsBeingProcessed = declarations.Where(x =>
                                                             !IdsOfUntreatedDeclarations.Contains(x.CodeOperator)
                                                             && (string.IsNullOrWhiteSpace(keyWord1) || x.CompanyName.Contains(keyWord1) || x.AbbreviationCompanyName.Contains(keyWord1) || x.NameOfCompanyOwner.Contains(keyWord1)
                                                             || x.CommercialRegistrationNum.ToString().Contains(keyWord1) || x.UnifiedIdentificationNumberOfCompany.Contains(keyWord1))
                                                             && (!startDate1.HasValue || x.CreatedDate >= startDate1)
                                                             && (!endDate1.HasValue || x.CreatedDate <= endDate1)
                                                            ).OrderBy(x => x.CIReceiptDate).ToList();
                        }
                        else
                        {
                            declarationsBeingProcessed = declarations.Where(x =>
                                                            !IdsOfUntreatedDeclarations.Contains(x.CodeOperator)
                                                            && (string.IsNullOrWhiteSpace(keyWord1) || x.CompanyName.Contains(keyWord1) || x.AbbreviationCompanyName.Contains(keyWord1) || x.NameOfCompanyOwner.Contains(keyWord1)
                                                            || x.CommercialRegistrationNum.ToString().Contains(keyWord1) || x.UnifiedIdentificationNumberOfCompany.Contains(keyWord1))
                                                            && (!startDate1.HasValue || x.CreatedDate >= startDate1)
                                                            && (!endDate1.HasValue || x.CreatedDate <= endDate1)
                                                           ).OrderByDescending(x => x.CIReceiptDate).ToList();
                        }
                        break;
                    case "Statut":
                        if (e.SortDirection == SortDirection.Ascending)
                        {
                            declarationsBeingProcessed = declarations.Where(x =>
                                                             !IdsOfUntreatedDeclarations.Contains(x.CodeOperator)
                                                             && (string.IsNullOrWhiteSpace(keyWord1) || x.CompanyName.Contains(keyWord1) || x.AbbreviationCompanyName.Contains(keyWord1) || x.NameOfCompanyOwner.Contains(keyWord1)
                                                             || x.CommercialRegistrationNum.ToString().Contains(keyWord1) || x.UnifiedIdentificationNumberOfCompany.Contains(keyWord1))
                                                             && (!startDate1.HasValue || x.CreatedDate >= startDate1)
                                                             && (!endDate1.HasValue || x.CreatedDate <= endDate1)
                                                            ).OrderBy(x => x.DeducedStatus).ToList();
                        }
                        else
                        {
                            declarationsBeingProcessed = declarations.Where(x =>
                                                             !IdsOfUntreatedDeclarations.Contains(x.CodeOperator)
                                                             && (string.IsNullOrWhiteSpace(keyWord1) || x.CompanyName.Contains(keyWord1) || x.AbbreviationCompanyName.Contains(keyWord1) || x.NameOfCompanyOwner.Contains(keyWord1)
                                                             || x.CommercialRegistrationNum.ToString().Contains(keyWord1) || x.UnifiedIdentificationNumberOfCompany.Contains(keyWord1))
                                                             && (!startDate1.HasValue || x.CreatedDate >= startDate1)
                                                             && (!endDate1.HasValue || x.CreatedDate <= endDate1)
                                                            ).OrderByDescending(x => x.DeducedStatus).ToList();
                        }
                        break;
                    default:
                        break;
                }

                PreviousSortDirection = e.SortDirection.ToString();

                foreach (var item in declarationsBeingProcessed)
                {
                    int numberWorkDay = 30;
                    if (item.CISendingDate.HasValue && !item.CIReceiptDate.HasValue)
                        item.DecisionMakingDate = null;
                    else if (item.CISendingDate.HasValue && item.CIReceiptDate.HasValue)
                    {
                        numberWorkDay = numberWorkDay + CalculationOfDates.BusinessDaysUntil(item.CISendingDate.Value, item.CIReceiptDate.Value, bankHolidays);
                        item.DecisionMakingDate = CalculationOfDates.CalculateDueDateFromInitialDateAndDelay(item.CreatedDate, numberWorkDay, bankHolidays);
                    }
                    else
                        item.DecisionMakingDate = CalculationOfDates.CalculateDueDateFromInitialDateAndDelay(item.CreatedDate, numberWorkDay, bankHolidays);
                    if (item.DecisionMakingDate.HasValue && (item.DecisionMakingDate <= DateTime.Now ||
                        CalculationOfDates.BusinessDaysUntil(DateTime.Now, item.DecisionMakingDate.Value, bankHolidays) < 3))
                    {
                        item.Timeout = true;
                    }
                }
                foreach (var item in declarationsBeingProcessed)
                {
                    var itemVisits = visits.Where(x => x.CodeOperator == item.CodeOperator).ToList();
                    if (itemVisits != null && itemVisits.Count > 0)
                    {
                        item.DeducedStatus = (itemVisits.All(a => a.IsClosed.HasValue && a.IsClosed.Value)) ? "En cours de prise de décision" : "En attente du rapport de visite";
                    }
                    else item.DeducedStatus = "En cours d’examen documentaire";
                }

                GridView_DeclarationsBeingProcessed.DataSource = declarationsBeingProcessed;
                GridView_DeclarationsBeingProcessed.DataBind();
            }
        }
    }
}