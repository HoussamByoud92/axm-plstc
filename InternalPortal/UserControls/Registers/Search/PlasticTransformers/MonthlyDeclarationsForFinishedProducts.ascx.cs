using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.UserControls.Registers.Search.PlasticTransformers
{
    public partial class MonthlyDeclarationsForFinishedProducts : System.Web.UI.UserControl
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

        public Enumerations.MonthlyDeclarationsForFinishedProductsTransformersRegister MonthlyDeclarationsForFinishedProductsTransformersRegister
        {
            get
            {
                Enumerations.MonthlyDeclarationsForFinishedProductsTransformersRegister _MonthlyDeclarationsForFinishedProductsRecyclersRegister;
                if (ViewState["MonthlyDeclarationsForFinishedProductsTransformersRegister"] == null || !Enumerations.MonthlyDeclarationsForFinishedProductsTransformersRegister.TryParse(ViewState["MonthlyDeclarationsForFinishedProductsTransformersRegister"].ToString(), out _MonthlyDeclarationsForFinishedProductsRecyclersRegister))
                    throw new Exception("Couldn't parse the value : MonthlyDeclarationsForFinishedProductsTransformersRegister");
                return _MonthlyDeclarationsForFinishedProductsRecyclersRegister;
            }
            set
            {
                ViewState["MonthlyDeclarationsForFinishedProductsTransformersRegister"] = value;
            }
        }
        public List<Product> ViewStateFinishedProducts
        {
            get
            {
                if (ViewState["FinishedProducts"] == null)
                    ViewState["FinishedProducts"] = new List<Material>();
                return (List<Product>)ViewState["FinishedProducts"];
            }
            set
            {
                ViewState["FinishedProducts"] = value;
            }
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

        protected void GridView_Declarations_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView_Declarations.PageIndex = e.NewPageIndex;
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_PageIndexChanging", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh(int codeYear, int codeOperator)
        {
            var list = new List<MonthlyDeclarationsModel>();
            var itemsToDeleteFromDopDownList = new List<string>();

            using (var u = new UtilitiesClass())
            {
                if (codeYear != -1 && codeOperator != -1)
                {
                    switch (MonthlyDeclarationsForFinishedProductsTransformersRegister)
                    {
                        case Enumerations.MonthlyDeclarationsForFinishedProductsTransformersRegister.FinishedProducts:

                            var declaration = u.GetRegister_PT_FinishedProductsManufacturedByYearAndImporter(codeYear, codeOperator);
                            if (declaration != null)
                            {
                                var declarationTypes = declaration.Register_PT_FinishedProductsManufacturedTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in declarationTypes)
                                {
                                    var AllValues = item.Register_PT_FinishedProductsManufacturedDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.Product.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.Product.Name);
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
                        case Enumerations.MonthlyDeclarationsForFinishedProductsTransformersRegister.TotalSalesFinishedProduct:
                            var declarations2 = u.GetRegister_PT_TotalSalesForFinishedProductsByYearAndImporter(codeYear, codeOperator);
                            if (declarations2 != null)
                            {
                                var types2 = declarations2.Register_PT_TotalSalesForFinishedProductsTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types2)
                                {
                                    var AllValues = item.Register_PT_TotalSalesForFinishedProductsDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.Product.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.Product.Name);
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
                        case Enumerations.MonthlyDeclarationsForFinishedProductsTransformersRegister.FinalStockFinishedProducts:
                            var declarations3 = u.GetRegister_PT_FinishedProductsStockByYearAndImporter(codeYear, codeOperator);
                            if (declarations3 != null)
                            {
                                var types3 = declarations3.Register_PT_FinishedProductsStockTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types3)
                                {
                                    var AllValues = item.Register_PT_FinishedProductsStockDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.Product.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.Product.Name);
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
                GridView_Declarations.DataSource = list;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
        }
        
    }
}