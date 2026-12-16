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
    public partial class BilanMatiere : System.Web.UI.UserControl
    {
        public User ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        public Operator CurrentOperator
        {
            get
            {
                if (ViewState["CurrentOperator"] == null) ViewState["CurrentOperator"] = new Operator();
                return ViewState["CurrentOperator"] as Operator;
            }
            set => ViewState["CurrentOperator"] = value;
        }

        public List<Bilan> BilanImportersAndExportersOfPlasticBags
        {
            get
            {
                if (ViewState["BilanImportersAndExportersOfPlasticBags"] == null) ViewState["BilanImportersAndExportersOfPlasticBags"] = new List<Bilan>();
                return ViewState["BilanImportersAndExportersOfPlasticBags"] as List<Bilan>;
            }
            set => ViewState["BilanImportersAndExportersOfPlasticBags"] = value;
        }

        public List<Bilan> BilanPlasticsRecyclers
        {
            get
            {
                if (ViewState["BilanPlasticsRecyclers"] == null) ViewState["BilanPlasticsRecyclers"] = new List<Bilan>();
                return ViewState["BilanPlasticsRecyclers"] as List<Bilan>;
            }
            set => ViewState["BilanPlasticsRecyclers"] = value;
        }

        public List<Bilan> BilanRawMaterialTransformers
        {
            get
            {
                if (ViewState["BilanRawMaterialTransformers"] == null) ViewState["BilanRawMaterialTransformers"] = new List<Bilan>();
                return ViewState["BilanRawMaterialTransformers"] as List<Bilan>;
            }
            set => ViewState["BilanRawMaterialTransformers"] = value;
        }

        public List<Bilan> BilanRawMaterialDistributors
        {
            get
            {
                if (ViewState["BilanRawMaterialDistributors"] == null) ViewState["BilanRawMaterialDistributors"] = new List<Bilan>();
                return ViewState["BilanRawMaterialDistributors"] as List<Bilan>;
            }
            set => ViewState["BilanRawMaterialDistributors"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    ChooseOperator();
                    Populate();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        private void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var years = u.GetYears();
                DropDownList_Year.DataSource = years;
                DropDownList_Year.DataTextField = "Name";
                DropDownList_Year.DataValueField = "Id";
                DropDownList_Year.DataBind();
            }

            RefreshBilanMatire();
        }


        private void RefreshBilanMatire()
        {
            if (DropDownList_Year.SelectedItem != null)
            {

                if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags))
                {
                    BilanImportersAndExportersOfPlasticBags.Clear();
                    DataAccess.BilanMatiere bm = new DataAccess.BilanMatiere();
                    using (var u = new UtilitiesClass())
                    {
                        u.GetImportersExportersBilanMatiere(CurrentOperator.Id, Convert.ToInt32(DropDownList_Year.SelectedItem.Text));
                        bm = u.GetBilanMatiereValues(CurrentOperator.Id, Convert.ToInt32(DropDownList_Year.SelectedItem.Value));
                    }

                    if (bm != null)
                    {
                        BilanImportersAndExportersOfPlasticBags.Add(new Bilan("Stock final théorique MP", bm.StockFinalTheoriqueMP));
                        BilanImportersAndExportersOfPlasticBags.Add(new Bilan("Ecart sacs", bm.EcartSacs));
                        BilanImportersAndExportersOfPlasticBags.Add(new Bilan("% Sacs", bm.PourcentageSacs));
                    }
                    else
                    {
                        BilanImportersAndExportersOfPlasticBags.Add(new Bilan("Stock final théorique MP", 0));
                        BilanImportersAndExportersOfPlasticBags.Add(new Bilan("Ecart sacs", 0));
                        BilanImportersAndExportersOfPlasticBags.Add(new Bilan("% Sacs", 0));
                    }

                    GridView_ImportersAndExportersOfPlasticBags.DataSource = BilanImportersAndExportersOfPlasticBags;
                    GridView_ImportersAndExportersOfPlasticBags.DataBind();
                }

                else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.PlasticsRecyclers))
                {
                    BilanPlasticsRecyclers.Clear();
                    DataAccess.BilanMatiere bm = new DataAccess.BilanMatiere();
                    using (var u = new UtilitiesClass())
                    {
                        u.GetRecycleursBilanMatiere(CurrentOperator.Id, Convert.ToInt32(DropDownList_Year.SelectedItem.Text));
                        bm = u.GetBilanMatiereValues(CurrentOperator.Id, Convert.ToInt32(DropDownList_Year.SelectedItem.Value));
                    }

                    if (bm != null)
                    {
                        BilanPlasticsRecyclers.Add(new Bilan("Ratio KW/Kg", bm.RatioKwKg));
                        BilanPlasticsRecyclers.Add(new Bilan("Stock final théorique MP", bm.StockFinalTheoriqueMP));
                        BilanPlasticsRecyclers.Add(new Bilan("Ecart MP", bm.EcartMP));
                        BilanPlasticsRecyclers.Add(new Bilan("Stock Final Théorique PF", bm.StockFinalTheoriquePF));
                        BilanPlasticsRecyclers.Add(new Bilan("Ecart PF", bm.EcartPF));
                        BilanPlasticsRecyclers.Add(new Bilan("% MP", bm.PourcentageMP));
                        BilanPlasticsRecyclers.Add(new Bilan("% PF", bm.PourcentagePF));
                    }
                    else
                    {
                        BilanPlasticsRecyclers.Add(new Bilan("Ratio KW/Kg", 0));
                        BilanPlasticsRecyclers.Add(new Bilan("Stock final théorique MP", 0));
                        BilanPlasticsRecyclers.Add(new Bilan("Ecart MP", 0));
                        BilanPlasticsRecyclers.Add(new Bilan("Stock Final Théorique PF", 0));
                        BilanPlasticsRecyclers.Add(new Bilan("Ecart PF", 0));
                        BilanPlasticsRecyclers.Add(new Bilan("% MP", 0));
                        BilanPlasticsRecyclers.Add(new Bilan("% PF", 0));
                    }

                    GridView_PlasticsRecyclers.DataSource = BilanPlasticsRecyclers;
                    GridView_PlasticsRecyclers.DataBind();
                }

                else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.RawMaterialTransformers))
                {
                    BilanRawMaterialTransformers.Clear();
                    DataAccess.BilanMatiere bm = new DataAccess.BilanMatiere();
                    using (var u = new UtilitiesClass())
                    {
                        u.GetTransformateursBilanMatiere(CurrentOperator.Id, Convert.ToInt32(DropDownList_Year.SelectedItem.Text));
                        bm = u.GetBilanMatiereValues(CurrentOperator.Id, Convert.ToInt32(DropDownList_Year.SelectedItem.Value));
                    }

                    if (bm != null)
                    {
                        BilanRawMaterialTransformers.Add(new Bilan("Ratio KW/Kg", bm.RatioKwKg));
                        BilanRawMaterialTransformers.Add(new Bilan("Stock final théorique MP", bm.StockFinalTheoriqueMP));
                        BilanRawMaterialTransformers.Add(new Bilan("Ecart MP", bm.EcartMP));
                        BilanRawMaterialTransformers.Add(new Bilan("Stock Final Théorique PF", bm.StockFinalTheoriquePF));
                        BilanRawMaterialTransformers.Add(new Bilan("Ecart PF", bm.EcartPF));
                        BilanRawMaterialTransformers.Add(new Bilan("% MP", bm.PourcentageMP));
                        BilanRawMaterialTransformers.Add(new Bilan("% PF", bm.PourcentagePF));
                    }
                    else
                    {
                        BilanRawMaterialTransformers.Add(new Bilan("Ratio KW/Kg", 0));
                        BilanRawMaterialTransformers.Add(new Bilan("Stock final théorique MP", 0));
                        BilanRawMaterialTransformers.Add(new Bilan("Ecart MP", 0));
                        BilanRawMaterialTransformers.Add(new Bilan("Stock Final Théorique PF", 0));
                        BilanRawMaterialTransformers.Add(new Bilan("Ecart PF", 0));
                        BilanRawMaterialTransformers.Add(new Bilan("% MP", 0));
                        BilanRawMaterialTransformers.Add(new Bilan("% PF", 0));
                    }

                    GridView_RawMaterialTransformers.DataSource = BilanRawMaterialTransformers;
                    GridView_RawMaterialTransformers.DataBind();
                }

                else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.RawMaterialDistributors))
                {
                    BilanRawMaterialDistributors.Clear();
                    DataAccess.BilanMatiere bm = new DataAccess.BilanMatiere();
                    using (var u = new UtilitiesClass())
                    {
                        u.GetDistributeursBilanMatiere(CurrentOperator.Id, Convert.ToInt32(DropDownList_Year.SelectedItem.Text));
                        bm = u.GetBilanMatiereValues(CurrentOperator.Id, Convert.ToInt32(DropDownList_Year.SelectedItem.Value));
                    }
                    if (bm != null)
                    {
                        BilanRawMaterialDistributors.Add(new Bilan("Stock final théorique MP", bm.StockFinalTheoriqueMP));
                        BilanRawMaterialDistributors.Add(new Bilan("Ecart MP", bm.EcartMP));
                        BilanRawMaterialDistributors.Add(new Bilan("% MP", bm.EcartMP));
                    }
                    else
                    {
                        BilanRawMaterialDistributors.Add(new Bilan("Stock final théorique MP", 0));
                        BilanRawMaterialDistributors.Add(new Bilan("Ecart MP", 0));
                        BilanRawMaterialDistributors.Add(new Bilan("% MP", 0));
                    }
                    GridView_RawMaterialDistributors.DataSource = BilanRawMaterialDistributors;
                    GridView_RawMaterialDistributors.DataBind();

                }
            }
        }


        private void ChooseOperator()
        {
            div_ImportersAndExportersOfPlasticBags.Visible = false;
            div_PlasticsRecyclers.Visible = false;
            div_RawMaterialTransformers.Visible = false;
            div_RawMaterialDistributors.Visible = false;


            if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags))
            {
                div_ImportersAndExportersOfPlasticBags.Visible = true;
            }

            else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.PlasticsRecyclers))
            {
                div_PlasticsRecyclers.Visible = true;
            }

            else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.RawMaterialTransformers))
            {
                div_RawMaterialTransformers.Visible = true;
            }

            else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.RawMaterialDistributors))
            {
                div_RawMaterialDistributors.Visible = true;
            }


        }

        public void Refresh(int codeOperator, int codeYear)
        {
            using (var u = new UtilitiesClass())
            {
                var op = u.GetOperatorById(codeOperator);
                CurrentOperator = op;
            }
            ChooseOperator();
            Populate();
            UpdatePanel_BilanMatiere.Update();

        }

        protected void DropDownList_Year_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshBilanMatire();
        }
    }
}