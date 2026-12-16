using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using Utilities;
using Helpers;

namespace InternalPortal.UserControls.Registers.Search.IndustrialBagUsers
{
    public partial class MonthlyDeclarations : System.Web.UI.UserControl
    {
        public Declarant ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        public Enumerations.MonthlyDeclarationsForRegisterOfPbUsers MonthlyDeclarationsForRegisterOfPbUsers
        {
            get
            {
                if (ViewState["MonthlyDeclarationsForRegisterOfPBUsers"] == null || !Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.TryParse(ViewState["MonthlyDeclarationsForRegisterOfPBUsers"].ToString(), out Enumerations.MonthlyDeclarationsForRegisterOfPbUsers monthlyDeclarationsForRegisterOfPbUsers))
                    throw new Exception("Couldn't parse the value : MonthlyDeclarationsForRegisterOfPBUsers");
                return monthlyDeclarationsForRegisterOfPbUsers;
            }
            set => ViewState["MonthlyDeclarationsForRegisterOfPBUsers"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Refresh(-1, -1);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Search_Click(object sender, EventArgs e)
        {
            try
            {
                Refresh(-1, -1);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Search_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_Declarations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_RowCommand", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_Declarations_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView_Declarations.PageIndex = e.NewPageIndex;
                // Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_PageIndexChanging", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh(int codeOperator, int codeYear)
        {
            var list = new List<MonthlyDeclarationsModel>();

            using (var u = new UtilitiesClass())
            {
                if (codeYear != -1 && codeOperator != -1)
                {
                    switch (MonthlyDeclarationsForRegisterOfPbUsers)
                    {
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.ImportedIndustrialBags:

                            var declaration = u.GetPbUsersImportedIBagByYearAndConsumer(codeOperator, codeYear);
                            if (declaration != null)
                            {
                                var typePBags = declaration.PBUsersImportedIBagsTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in typePBags)
                                {
                                    var allValues = item.PBUsersImportedIBagsDetails.ToList();
                                    var ligne = new MonthlyDeclarationsModel
                                    {
                                        FirstColumn = item.TypeOfPlasticBags,
                                        Id = item.Id
                                    };
                                    allValues.ForEach(val =>
                                    {
                                        switch (val.CodeMonth)
                                        {
                                            case (int)Enumerations.Months.January:
                                                ligne.JanuaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.February:
                                                ligne.FebruaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.March:
                                                ligne.MarchValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.April:
                                                ligne.AprilValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.May:
                                                ligne.MayValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.June:
                                                ligne.JuneValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.July:
                                                ligne.JulyValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.August:
                                                ligne.AugustValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.September:
                                                ligne.SeptemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.October:
                                                ligne.OctoberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.November:
                                                ligne.NovemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.December:
                                                ligne.DecemberValue = val.Total_T_;
                                                break;
                                        }
                                    });

                                    list.Add(ligne);
                                }
                            }
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedForPackaging:
                            var declarations2 = u.GetPbUsersIBagsConsumedForPackagingByYearAndConsumer(codeOperator, codeYear);
                            if (declarations2 != null)
                            {
                                var types2 = declarations2.PBUsersDeclarationIBagsConsumedForPackagingTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types2)
                                {
                                    var allValues = item.PBUsersDeclarationIBagsConsumedForPackagingDetails.ToList();
                                    var ligne = new MonthlyDeclarationsModel
                                    {
                                        FirstColumn = item.TypeOfPlasticBags,
                                        Id = item.Id
                                    };
                                    allValues.ForEach(val =>
                                    {
                                        switch (val.CodeMonth)
                                        {
                                            case (int)Enumerations.Months.January:
                                                ligne.JanuaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.February:
                                                ligne.FebruaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.March:
                                                ligne.MarchValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.April:
                                                ligne.AprilValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.May:
                                                ligne.MayValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.June:
                                                ligne.JuneValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.July:
                                                ligne.JulyValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.August:
                                                ligne.AugustValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.September:
                                                ligne.SeptemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.October:
                                                ligne.OctoberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.November:
                                                ligne.NovemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.December:
                                                ligne.DecemberValue = val.Total_T_;
                                                break;
                                        }
                                    });

                                    list.Add(ligne);
                                }
                            }
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.IndustrialBagsConsumedPerFinishedProductPackaged:
                            var declarations3 = u.GetPbUsersIBagsConsumedPerFinishedProductPackagedByYearAndConsumer(codeOperator, codeYear);
                            if (declarations3 != null)
                            {
                                var types3 = declarations3.PBUsersIBagsConsumedPerFinishedProductPackagedTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types3)
                                {
                                    var allValues = item.PBUsersIBagsConsumedPerFinishedProductPackagedDetails.ToList();
                                    var ligne = new MonthlyDeclarationsModel
                                    {
                                        FirstColumn = item.TypeOfPlasticBags,
                                        Id = item.Id
                                    };
                                    allValues.ForEach(val =>
                                    {
                                        switch (val.CodeMonth)
                                        {
                                            case (int)Enumerations.Months.January:
                                                ligne.JanuaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.February:
                                                ligne.FebruaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.March:
                                                ligne.MarchValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.April:
                                                ligne.AprilValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.May:
                                                ligne.MayValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.June:
                                                ligne.JuneValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.July:
                                                ligne.JulyValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.August:
                                                ligne.AugustValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.September:
                                                ligne.SeptemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.October:
                                                ligne.OctoberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.November:
                                                ligne.NovemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.December:
                                                ligne.DecemberValue = val.Total_T_;
                                                break;
                                        }
                                    });

                                    list.Add(ligne);
                                }
                            }
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.LocalPurchasesOfIndustrialBags:
                            var declarations4 = u.GetPbUsersDeclarationLocalPurchasesOfIBagByYearAndConsumer(codeOperator, codeYear);
                            if (declarations4 != null)
                            {
                                var types4 = declarations4.PBUsersDeclarationLocalPurchasesOfIBagsTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types4)
                                {
                                    var allValues = item.PBUsersDeclarationLocalPurchasesOfIBagsDetails.ToList();
                                    var ligne = new MonthlyDeclarationsModel
                                    {
                                        FirstColumn = item.TypeOfPlasticBags,
                                        Id = item.Id
                                    };
                                    allValues.ForEach(val =>
                                    {
                                        switch (val.CodeMonth)
                                        {
                                            case (int)Enumerations.Months.January:
                                                ligne.JanuaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.February:
                                                ligne.FebruaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.March:
                                                ligne.MarchValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.April:
                                                ligne.AprilValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.May:
                                                ligne.MayValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.June:
                                                ligne.JuneValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.July:
                                                ligne.JulyValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.August:
                                                ligne.AugustValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.September:
                                                ligne.SeptemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.October:
                                                ligne.OctoberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.November:
                                                ligne.NovemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.December:
                                                ligne.DecemberValue = val.Total_T_;
                                                break;
                                        }
                                    });

                                    list.Add(ligne);
                                }
                            }
                            break;
                        case Enumerations.MonthlyDeclarationsForRegisterOfPbUsers.StockOfIndustrialBags:
                            var declarations5 = u.GetPbUsersDeclarationStockOfIBagByYearAndConsumer(codeOperator, codeYear);
                            if (declarations5 != null)
                            {
                                var types5 = declarations5.PBUsersDeclarationStockOfIBagsTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types5)
                                {
                                    var allValues = item.PBUsersDeclarationStockOfIBagsDetails.ToList();
                                    var ligne = new MonthlyDeclarationsModel
                                    {
                                        FirstColumn = item.TypeOfPlasticBags,
                                        Id = item.Id
                                    };
                                    allValues.ForEach(val =>
                                    {
                                        switch (val.CodeMonth)
                                        {
                                            case (int)Enumerations.Months.January:
                                                ligne.JanuaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.February:
                                                ligne.FebruaryValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.March:
                                                ligne.MarchValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.April:
                                                ligne.AprilValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.May:
                                                ligne.MayValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.June:
                                                ligne.JuneValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.July:
                                                ligne.JulyValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.August:
                                                ligne.AugustValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.September:
                                                ligne.SeptemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.October:
                                                ligne.OctoberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.November:
                                                ligne.NovemberValue = val.Total_T_;
                                                break;
                                            case (int)Enumerations.Months.December:
                                                ligne.DecemberValue = val.Total_T_;
                                                break;
                                        }
                                    });

                                    list.Add(ligne);
                                }
                            }
                            break;
                    }
                }    

                GridView_Declarations.DataSource = list;
                GridView_Declarations.DataBind();
            }
        }
    }
}