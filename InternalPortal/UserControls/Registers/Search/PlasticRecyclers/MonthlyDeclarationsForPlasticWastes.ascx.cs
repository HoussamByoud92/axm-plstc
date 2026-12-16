using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.UserControls.Registers.Search.PlasticRecyclers
{
    public partial class MonthlyDeclarationsForPlasticWastes : System.Web.UI.UserControl
    {
        public Declarant ConnectedUser
        {
            get
            {
                return Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            }
            set
            {
                Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
            }
        }

        public Enumerations.MonthlyDeclarationsForWasteRecyclersRegister MonthlyDeclarationsForWasteRecyclersRegister
        {
            get
            {
                Enumerations.MonthlyDeclarationsForWasteRecyclersRegister _MonthlyDeclarationsForWasteRecyclersRegister;
                if (ViewState["MonthlyDeclarationsForWasteRecyclersRegister"] == null || !Enumerations.MonthlyDeclarationsForWasteRecyclersRegister.TryParse(ViewState["MonthlyDeclarationsForWasteRecyclersRegister"].ToString(), out _MonthlyDeclarationsForWasteRecyclersRegister))
                    throw new Exception("Couldn't parse the value : MonthlyDeclarationsForWasteRecyclersRegister");
                return _MonthlyDeclarationsForWasteRecyclersRegister;
            }
            set
            {
                ViewState["MonthlyDeclarationsForWasteRecyclersRegister"] = value;
            }
        }

        public List<PlasticWaste> ViewStatePlasticWastes
        {
            get
            {
                if (ViewState["PlasticWastes"] == null) ViewState["PlasticWastes"] = new List<PlasticWaste>();
                return ViewState["PlasticWastes"] as List<PlasticWaste>;
            }
            set => ViewState["PlasticWastes"] = value;
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Populate();
                    Refresh(-1, -1);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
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



        public void Refresh(int codeOperator, int codeYear)
        {
            var list = new List<MonthlyDeclarationsModel>();
            var itemsToDeleteFromDopDownList = new List<string>();

            using (var u = new UtilitiesClass())
            {
                if (codeYear != -1 && codeOperator != -1)
                {
                    switch (MonthlyDeclarationsForWasteRecyclersRegister)
                    {
                        case Enumerations.MonthlyDeclarationsForWasteRecyclersRegister.PlasticWastesInventory:

                            var declaration = u.GetRegister_PWR_PlasticWastesStockByYearAndImporter(codeYear, codeOperator);
                            if (declaration != null)
                            {
                                var declarationTypes = declaration.Register_PWR_PlasticWastesStockTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in declarationTypes)
                                {
                                    var AllValues = item.Register_PWR_PlasticWastesStockDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.PlasticWaste.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.PlasticWaste.Name);
                                    AllValues.ForEach(val =>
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
                        case Enumerations.MonthlyDeclarationsForWasteRecyclersRegister.QuantityImportedForPlasticWastes:
                            var declarations2 = u.GetRegister_PWR_PlasticWastesImportedByYearAndImporter(codeYear, codeOperator);
                            if (declarations2 != null)
                            {
                                var types2 = declarations2.Register_PWR_PlasticWastesImportedTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types2)
                                {
                                    var AllValues = item.Register_PWR_PlasticWastesImportedDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.PlasticWaste.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.PlasticWaste.Name);
                                    AllValues.ForEach(val =>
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
                        case Enumerations.MonthlyDeclarationsForWasteRecyclersRegister.LocalPurchasesForPlasticWastes:
                            var declarations3 = u.GetRegister_PWR_LocalPurchasesForPlasticWastesByYearAndImporter(codeYear, codeOperator);
                            if (declarations3 != null)
                            {
                                var types3 = declarations3.Register_PWR_LocalPurchasesForPlasticWastesTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types3)
                                {
                                    var AllValues = item.Register_PWR_LocalPurchasesForPlasticWastesDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.PlasticWaste.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.PlasticWaste.Name);
                                    AllValues.ForEach(val =>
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
                        case Enumerations.MonthlyDeclarationsForWasteRecyclersRegister.PlasticWastesConsumed:
                            var declarations4 = u.GetRegister_PWR_PlasticWastesConsumedByYearAndImporter(codeYear, codeOperator);
                            if (declarations4 != null)
                            {
                                var types4 = declarations4.Register_PWR_PlasticWastesConsumedTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types4)
                                {
                                    var AllValues = item.Register_PWR_PlasticWastesConsumedDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.PlasticWaste.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.PlasticWaste.Name);
                                    AllValues.ForEach(val =>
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
                GetWastes(itemsToDeleteFromDopDownList);
                GridView_Declarations.DataSource = list;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {
               
            }
        }

      
        protected void GetWastes(List<string> names = null)
        {
            using (var u = new UtilitiesClass())
            {
                var wastes = u.GetPlasticWastes();

                ViewStatePlasticWastes = wastes;

                if (names != null)
                {
                    var finishedProductsGridViewNames = new List<PlasticWaste>();

                    foreach (var name in names)
                    {
                        finishedProductsGridViewNames.Add(wastes.Where(x => x.Name.Equals(name)).FirstOrDefault());
                    }

                    ViewStatePlasticWastes = wastes.Except(finishedProductsGridViewNames).ToList();
                }
            }
        }
    }
}