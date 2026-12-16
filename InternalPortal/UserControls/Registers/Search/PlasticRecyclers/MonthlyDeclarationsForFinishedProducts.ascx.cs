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

        public Enumerations.MonthlyDeclarationsForFinishedProductsRecyclersRegister MonthlyDeclarationsForFinishedProductsRecyclersRegister
        {
            get
            {
                Enumerations.MonthlyDeclarationsForFinishedProductsRecyclersRegister _MonthlyDeclarationsForFinishedProductsRecyclersRegister;
                if (ViewState["MonthlyDeclarationsForFinishedProductsRecyclersRegister"] == null || !Enumerations.MonthlyDeclarationsForFinishedProductsRecyclersRegister.TryParse(ViewState["MonthlyDeclarationsForFinishedProductsRecyclersRegister"].ToString(), out _MonthlyDeclarationsForFinishedProductsRecyclersRegister))
                    throw new Exception("Couldn't parse the value : MonthlyDeclarationsForFinishedProductsRecyclersRegister");
                return _MonthlyDeclarationsForFinishedProductsRecyclersRegister;
            }
            set
            {
                ViewState["MonthlyDeclarationsForFinishedProductsRecyclersRegister"] = value;
            }
        }
        public List<ProductsOfRecycler> ViewStateFinishedProductsOfRecyclers
        {
            get
            {
                if (ViewState["FinishedProductsOfRecyclers"] == null)
                    ViewState["FinishedProductsOfRecyclers"] = new List<ProductsOfRecycler>();
                return (List<ProductsOfRecycler>)ViewState["FinishedProductsOfRecyclers"];
            }
            set
            {
                ViewState["FinishedProductsOfRecyclers"] = value;
            }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Populate();
                    Refresh(-1 , -1);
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
                //var commandName = e.CommandName;
                //if (commandName.Equals("EditValue", StringComparison.InvariantCultureIgnoreCase)
                //    || commandName.Equals("AddValue", StringComparison.InvariantCultureIgnoreCase))
                //{
                //    AdjustModalValue(commandName.Equals("EditValue", StringComparison.InvariantCultureIgnoreCase));
                //    LinkButton lnkBtn = (LinkButton)e.CommandSource;
                //    GridViewRow myRow = (GridViewRow)lnkBtn.Parent.Parent;
                //    string ID = GridView_Declarations.DataKeys[myRow.RowIndex].Value.ToString();
                //    int CodeDeclarationTypePBags;
                //    if (!int.TryParse(ID, out CodeDeclarationTypePBags)) throw new Exception("Couldn't parse DataKeys");
                //    HiddenField_CodeDeclarationTypePBags.Value = CodeDeclarationTypePBags.ToString();

                //    var arguments = e.CommandArgument.ToString();
                //    if (commandName.Equals("EditValue", StringComparison.InvariantCultureIgnoreCase))
                //    {
                //        HiddenField_CodeMonth.Value = arguments.Split(';')[0];
                //        TextBox_OldValue.Text = arguments.Split(';')[1];
                //    }
                //    else HiddenField_CodeMonth.Value = arguments;

                //    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateValueModal();", true);
                //}
                //else if (commandName.Equals("UpdateType", StringComparison.InvariantCultureIgnoreCase))
                //{
                //    AdjustModalType(true);
                //    LinkButton lnkBtn = (LinkButton)e.CommandSource;
                //    GridViewRow myRow = (GridViewRow)lnkBtn.Parent.Parent;
                //    string ID = GridView_Declarations.DataKeys[myRow.RowIndex].Value.ToString();
                //    int CodeDeclarationTypePBags;
                //    if (!int.TryParse(ID, out CodeDeclarationTypePBags)) throw new Exception("Couldn't parse DataKeys");
                //    HiddenField_CodeDeclarationType.Value = CodeDeclarationTypePBags.ToString();

                //    var argument = e.CommandArgument.ToString();
                //    TextBox_TypeOldValue.Text = argument;

                //    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowModalAddUpdateType();", true);
                //}
                //else if (commandName.Equals("DeleteLigne", StringComparison.InvariantCultureIgnoreCase))
                //{
                //    HiddenField_CodeDeclarationTypeToDelete.Value = e.CommandArgument.ToString();

                //    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowConfirmModal();", true);
                //}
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
                    switch (MonthlyDeclarationsForFinishedProductsRecyclersRegister)
                    {
                        case Enumerations.MonthlyDeclarationsForFinishedProductsRecyclersRegister.FinishedProductsManufactured:

                            var declaration = u.GetRegister_PWR_FinishedProductsManufacturedByYearAndImporter(codeYear, codeOperator);
                            if (declaration != null)
                            {
                                var declarationTypes = declaration.Register_PWR_FinishedProductsManufacturedTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in declarationTypes)
                                {
                                    var AllValues = item.Register_PWR_FinishedProductsManufacturedDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.ProductsOfRecycler.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.ProductsOfRecycler.Name);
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
                        case Enumerations.MonthlyDeclarationsForFinishedProductsRecyclersRegister.TotalSalesForFinishedProducts:
                            var declarations2 = u.GetRegister_PWR_TotalSalesForFinishedProductsByYearAndImporter(codeYear, codeOperator);
                            if (declarations2 != null)
                            {
                                var types2 = declarations2.Register_PWR_TotalSalesForFinishedProductsTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types2)
                                {
                                    var AllValues = item.Register_PWR_TotalSalesForFinishedProductsDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.ProductsOfRecycler.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.ProductsOfRecycler.Name);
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
                        case Enumerations.MonthlyDeclarationsForFinishedProductsRecyclersRegister.FinishedProductsStock:
                            var declarations3 = u.GetRegister_PWR_FinishedProductsStockByYearAndImporter(codeYear, codeOperator);
                            if (declarations3 != null)
                            {
                                var types3 = declarations3.Register_PWR_FinishedProductsStockTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types3)
                                {
                                    var AllValues = item.Register_PWR_FinishedProductsStockDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.ProductsOfRecycler.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.ProductsOfRecycler.Name);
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
                GetFinishedProductsOfRecyclers(itemsToDeleteFromDopDownList);
                GridView_Declarations.DataSource = list;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
            
        }

        protected void GetFinishedProductsOfRecyclers(List<string> names = null)
        {
            var u = new UtilitiesClass();
            var finishedProductsOfRecyclers = u.GetProductsOfRecyclers();

            ViewStateFinishedProductsOfRecyclers = finishedProductsOfRecyclers;

            if (names != null)
            {
                var finishedProductsGridViewNames = new List<ProductsOfRecycler>();

                foreach (var name in names)
                {
                    finishedProductsGridViewNames.Add(finishedProductsOfRecyclers.Where(x => x.Name.Equals(name)).FirstOrDefault());
                }

                ViewStateFinishedProductsOfRecyclers = finishedProductsOfRecyclers.Except(finishedProductsGridViewNames).ToList();
            }

        }
    }
}