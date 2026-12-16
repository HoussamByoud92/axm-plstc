using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;

namespace InternalPortal.UserControls.Registers.Search.General
{
    public partial class MonthlyDeclarationsForElectricityConsumption : System.Web.UI.UserControl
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

        public Enumerations.MonthlyDeclarationsForElectricityConsumptionRegister MonthlyDeclarationsForElectricityConsumptionRegister
        {
            get
            {
                Enumerations.MonthlyDeclarationsForElectricityConsumptionRegister _MonthlyDeclarationsForWasteRecyclersRegister;
                if (ViewState["MonthlyDeclarationsForElectricityConsumptionRegister"] == null || !Enum.TryParse(ViewState["MonthlyDeclarationsForElectricityConsumptionRegister"].ToString(), out _MonthlyDeclarationsForWasteRecyclersRegister))
                    throw new Exception("Couldn't parse the value : MonthlyDeclarationsForElectricityConsumptionRegister");
                return _MonthlyDeclarationsForWasteRecyclersRegister;
            }
            set
            {
                ViewState["MonthlyDeclarationsForElectricityConsumptionRegister"] = value;
            }
        }

        public List<ElectricityConsumption> ViewStateElectricityConsumptions
        {
            get
            {
                if (ViewState["ElectricityConsumptions"] == null)
                    ViewState["ElectricityConsumptions"] = new List<ElectricityConsumption>();
                return (List<ElectricityConsumption>)ViewState["ElectricityConsumptions"];
            }
            set
            {
                ViewState["ElectricityConsumptions"] = value;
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
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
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



        public void Refresh(int codeYear, int codeOperator)
        {
            var list = new List<MonthlyDeclarationsModel>();
            var itemsToDeleteFromDopDownList = new List<string>();

            using (var u = new UtilitiesClass())
            {
                if (codeYear != -1 && codeOperator != -1)
                {
                    switch (MonthlyDeclarationsForElectricityConsumptionRegister)
                    {
                        case Enumerations.MonthlyDeclarationsForElectricityConsumptionRegister.ElectricityConsumptionForRecyclers:

                            var declaration = u.GetRegister_PWR_ElectricityConsumptionByYearAndImporter(codeYear, codeOperator);
                            if (declaration != null)
                            {
                                var declarationTypes = declaration.Register_PWR_ElectricityConsumptionTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in declarationTypes)
                                {
                                    var AllValues = item.Register_PWR_ElectricityConsumptionDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.ElectricityConsumption.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.ElectricityConsumption.Name);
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
                        case Enumerations.MonthlyDeclarationsForElectricityConsumptionRegister.ElectricityConsumptionForTransformers:
                            var declarations2 = u.GetRegister_PT_ElectricityConsumptionByYearAndImporter(codeYear, codeOperator);
                            if (declarations2 != null)
                            {
                                var types2 = declarations2.Register_PT_ElectricityConsumptionTypes.Where(x => !x.DeletedByDeclarant).ToList();
                                foreach (var item in types2)
                                {
                                    var AllValues = item.Register_PT_ElectricityConsumptionDetail.ToList();
                                    var ligne = new MonthlyDeclarationsModel();
                                    ligne.FirstColumn = item.ElectricityConsumption.Name;
                                    ligne.Id = item.Id;
                                    itemsToDeleteFromDopDownList.Add(item.ElectricityConsumption.Name);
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
                GetelEctricityConsumptions(itemsToDeleteFromDopDownList);
                GridView_Declarations.DataSource = list;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
            //using (var u = new UtilitiesClass())
            //{
            //    var @operator = new List<dynamic>();

            //    switch (MonthlyDeclarationsForElectricityConsumptionRegister)
            //    {
            //        case Enumerations.MonthlyDeclarationsForElectricityConsumptionRegister.ElectricityConsumptionForRecyclers:
            //            @operator = u.GetRecyclerOperators(ConnectedUser.Id);
            //            break;
            //        case Enumerations.MonthlyDeclarationsForElectricityConsumptionRegister.ElectricityConsumptionForTransformers:
            //            @operator = u.GetTransformerOperators(ConnectedUser.Id);
            //            break;
            //    }
            //}
        }

       
        protected void GetelEctricityConsumptions(List<string> names = null)
        {
            var u = new UtilitiesClass();
            var wastes = u.GetElectricityConsumptions();

            ViewStateElectricityConsumptions = wastes;

            if (names != null)
            {
                var electricityConsumptionsGridViewNames = new List<ElectricityConsumption>();

                foreach (var name in names)
                {
                    electricityConsumptionsGridViewNames.Add(wastes.Where(x => x.Name.Equals(name)).FirstOrDefault());
                }

                ViewStateElectricityConsumptions = wastes.Except(electricityConsumptionsGridViewNames).ToList();
            }

            //DropDownList_EctricityConsumption.Items.Clear();
            //DropDownList_EctricityConsumption.DataSource = ViewStateElectricityConsumptions;
            //DropDownList_EctricityConsumption.DataTextField = "CompoundName";
            //DropDownList_EctricityConsumption.DataValueField = "Id";
            //DropDownList_EctricityConsumption.DataBind();
            //DropDownList_EctricityConsumption.Items.Insert(0, new ListItem("--Sélectionner | إختر--", "-1"));
        }
    }
}