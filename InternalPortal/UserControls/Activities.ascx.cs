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
    public partial class Activities : System.Web.UI.UserControl
    {
        #region Members
        public bool? ForCompare
        {
            get
            {
                if (ViewState["ForCompare"] == null || !bool.TryParse(ViewState["ForCompare"].ToString(), out var forCompare))
                    return null;
                return forCompare;
            }
            set => ViewState["ForCompare"] = value;
        }
        public string PrimaryActivityOfCompany
        {
            get
            {
                if (ViewState["PrimaryActivityOfCompany"] != null)
                    return ViewState["PrimaryActivityOfCompany"] as string;
                return string.Empty;
            }
            set => ViewState["PrimaryActivityOfCompany"] = value;
        }
        public string SecondaryActivityOfCompany
        {
            get
            {
                if (ViewState["SecondaryActivityOfCompany"] != null)
                    return ViewState["SecondaryActivityOfCompany"] as string;
                return string.Empty;
            }
            set => ViewState["SecondaryActivityOfCompany"] = value;
        }
        public string PrimaryActivityOfCompanyCurrent
        {
            get
            {
                if (ViewState["PrimaryActivityOfCompanyCurrent"] != null)
                    return ViewState["PrimaryActivityOfCompanyCurrent"] as string;
                return string.Empty;
            }
            set => ViewState["PrimaryActivityOfCompanyCurrent"] = value;
        }
        public string SecondaryActivityOfCompanyCurrent
        {
            get
            {
                if (ViewState["SecondaryActivityOfCompanyCurrent"] != null)
                    return ViewState["SecondaryActivityOfCompanyCurrent"] as string;
                return string.Empty;
            }
            set => ViewState["SecondaryActivityOfCompanyCurrent"] = value;
        }
        public string PrimaryActivityOfCompanyCompare
        {
            get
            {
                if (ViewState["PrimaryActivityOfCompanyCompare"] != null)
                    return ViewState["PrimaryActivityOfCompanyCompare"] as string;
                return string.Empty;
            }
            set => ViewState["PrimaryActivityOfCompanyCompare"] = value;
        }
        public string SecondaryActivityOfCompanyCompare
        {
            get
            {
                if (ViewState["SecondaryActivityOfCompanyCompare"] != null)
                    return ViewState["SecondaryActivityOfCompanyCompare"] as string;
                return string.Empty;
            }
            set => ViewState["SecondaryActivityOfCompanyCompare"] = value;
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
        public Operator PreviousOperator
        {
            get
            {
                if (ViewState["PreviousOperator"] == null) ViewState["PreviousOperator"] = new Operator();
                return ViewState["PreviousOperator"] as Operator;
            }
            set => ViewState["PreviousOperator"] = value;
        }
        #endregion

        #region Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    SetComparingModeVisibility();
                    PopulateUserControl();
                    MakeItReadOnly();
                    if (ForCompare.HasValue && ForCompare.Value)
                        AddStylesToChangedProperties();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        public void RefreshActivitesDeclarantes()
        {
            using (var u = new UtilitiesClass())
            {
                CheckBoxList_ActivitesDeclarantes.Items.Clear();
                //  CheckBoxList_ActivitesDeclarantes.DataSource = u.GetActivitesDeclarantes();

                //-----11092024
                CheckBoxList_ActivitesDeclarantes.DataSource = u.GetActivitesDeclarantesByIdOperatorTypes(CurrentOperator.CodeOperatorType);       
                     //-------------------           
                CheckBoxList_ActivitesDeclarantes.DataTextField = "Name";
                CheckBoxList_ActivitesDeclarantes.DataValueField = "Id";
                CheckBoxList_ActivitesDeclarantes.DataBind();
            }

            if (CurrentOperator==null) throw new Exception("No Declaration was found in URL !");
            using (var u = new UtilitiesClass())
            {
                var @operator = u.GetOperatorById(CurrentOperator.Id);
                if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");
                @operator.ActivitesDeclarantes.ToList().ForEach(p =>
                {
                    if (CheckBoxList_ActivitesDeclarantes.Items.FindByValue(p.Id.ToString()) != null) 
                    {
                    CheckBoxList_ActivitesDeclarantes.Items.FindByValue(p.Id.ToString()).Selected = true;
                    }
                });
            }
        }
        public void PopulateUserControl()
        {
            //   TextBox_PrimaryActivityOfCompany.Text = PrimaryActivityOfCompany;
            RefreshActivitesDeclarantes();
            TextBox_SecondaryActivityOfCompany.Text = SecondaryActivityOfCompany;

            TextBox_PrimaryActivityOfCompanyCurrent.Text = PrimaryActivityOfCompanyCurrent;
          
            TextBox_SecondaryActivityOfCompanyCurrent.Text = SecondaryActivityOfCompanyCurrent;

            TextBox_PrimaryActivityOfCompanyCompare.Text = PrimaryActivityOfCompanyCompare;
            TextBox_SecondaryActivityOfCompanyCompare.Text = SecondaryActivityOfCompanyCompare;

            if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags))
            {
                if (ForCompare.HasValue && ForCompare.Value)
                {
                    RefreshCurrentImporterExporterActivity();
                    RefreshCompareImporterExporterActivity();
                }
                else
                {
                    RefreshImporterExporterActivity();
                }
            }

            else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.PlasticsRecyclers))
            {
                if (ForCompare.HasValue && ForCompare.Value)
                {
                    RefreshMechanismHangarCurrent();
                    RefreshManufacturedProductCurrent();
                    RefreshMechanismHangarCompare();
                    RefreshManufacturedProductCompare();

                }
                else
                {
                    RefreshManufacturedProduct();
                    RefreshManufacturedProduct();
                }
            }

            else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.RawMaterialTransformers))
            {
                if (ForCompare.HasValue && ForCompare.Value)
                {
                    RefreshMechanismHangarCurrentTransformer();
                    RefreshManufacturedProductCurrentTransformer();
                    RefreshMechanismHangarCompareTransformer();
                    RefreshManufacturedProductCompareTransformer();

                }
                else
                {
                    RefreshManufacturedProductTransformer();
                    RefreshManufacturedProductTransformer();
                }
            }
        }
        private void AddStylesToChangedProperties()
        {
            if (!PrimaryActivityOfCompanyCurrent.Equals(PrimaryActivityOfCompanyCompare))
                TextBox_PrimaryActivityOfCompanyCompare.Attributes.Add("style", "border: 3px solid red;");
            if (!SecondaryActivityOfCompanyCurrent.Equals(SecondaryActivityOfCompanyCompare))
                TextBox_SecondaryActivityOfCompanyCompare.Attributes.Add("style", "border: 3px solid red;");

            if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags))
            {
                if (CurrentOperator.CompanyActivity.PlasticBagImportersActivities != null && PreviousOperator.CompanyActivity.PlasticBagImportersActivities != null)
                {
                    if (CurrentOperator.CompanyActivity.PlasticBagImportersActivities.Count > PreviousOperator.CompanyActivity.PlasticBagImportersActivities.Count)
                    {
                        GridView_ImporterActivity_Compare.Attributes.Add("style", "border: 3px solid red;");
                    }
                }

                if (CurrentOperator.CompanyActivity.PlasticBagExportersActivities != null && PreviousOperator.CompanyActivity.PlasticBagExportersActivities != null)
                {
                    if (CurrentOperator.CompanyActivity.PlasticBagExportersActivities.Count > PreviousOperator.CompanyActivity.PlasticBagExportersActivities.Count)
                    {
                        GridView_ExporterActivity_Compare.Attributes.Add("style", "border: 3px solid red;");
                    }
                }
            }

            else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.PlasticsRecyclers))


            {
                if (CurrentOperator.CompanyActivity.MechanismHangars != null && PreviousOperator.CompanyActivity.MechanismHangars != null)
                {
                    if (CurrentOperator.CompanyActivity.MechanismHangars.Count > PreviousOperator.CompanyActivity.MechanismHangars.Count)
                    {
                        GridView_MechanismHangar_Compare.Attributes.Add("style", "border: 3px solid red;");
                    }
                }

                if (CurrentOperator.CompanyActivity.ManufacturedProducts != null && PreviousOperator.CompanyActivity.ManufacturedProducts != null)
                {
                    if (CurrentOperator.CompanyActivity.ManufacturedProducts.Count > PreviousOperator.CompanyActivity.ManufacturedProducts.Count)
                    {
                        GridView_ManufacturedProduct_Compare.Attributes.Add("style", "border: 3px solid red;");
                    }
                }
            }

            else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.RawMaterialTransformers))
            {
                if (CurrentOperator.CompanyActivity.MechanismHangars != null && PreviousOperator.CompanyActivity.MechanismHangars != null)
                {
                    if (CurrentOperator.CompanyActivity.MechanismHangars.Count > PreviousOperator.CompanyActivity.MechanismHangars.Count)
                    {
                        GridView_MechanismHangar_Transformer_Compare.Attributes.Add("style", "border: 3px solid red;");
                    }
                }

                if (CurrentOperator.CompanyActivity.ManufacturedProducts != null && PreviousOperator.CompanyActivity.ManufacturedProducts != null)
                {
                    if (CurrentOperator.CompanyActivity.ManufacturedProducts.Count > PreviousOperator.CompanyActivity.ManufacturedProducts.Count)
                    {
                        GridView_ManufacturedProduct_Transformer_Compare.Attributes.Add("style", "border: 3px solid red;");
                    }
                }
            }
        }
        public void SetComparingModeVisibility()
        {
            if (ForCompare.HasValue && ForCompare.Value)
            {
                div_activities.Visible = false;
                div_activitiesTabs.Visible = true;

                if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags))
                {
                    if (CurrentOperator.IsImporter.HasValue && CurrentOperator.IsImporter.Value)
                    {
                        div_specificActivity_ImporterExporter_Current.Visible = true;
                        div_ImporterActivity_Current.Visible = true;
                        div_ExporterActivity_Current.Visible = true;
                    }

                    if (PreviousOperator.IsExporter.HasValue && CurrentOperator.IsExporter.Value)
                    {
                        div_specificActivity_ImporterExporter_Compare.Visible = true;
                        div_ImporterActivity_Compare.Visible = true;
                        div_ExporterActivity_Compare.Visible = true;
                    }
                }

                else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.PlasticsRecyclers))
                {
                    div_specificActivityPlasticRecycler_Current.Visible = true;
                    div_specificActivityPlasticRecycler_Compare.Visible = true;
                }

                else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.RawMaterialTransformers))
                {
                    div_specificActivityPlasticTransformer_Current.Visible = true;
                    div_specificActivityPlasticTransformer_Compare.Visible = true;
                }
            }
            else
            {
                div_activities.Visible = true;
                div_activitiesTabs.Visible = false;

                if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags))
                {
                    if (CurrentOperator.IsImporter.HasValue && CurrentOperator.IsImporter.Value)
                    {
                        div_specificActivity_ImporterExporter.Visible = true;
                        div_ImporterActivity.Visible = true;
                    }
                    if (CurrentOperator.IsExporter.HasValue && CurrentOperator.IsExporter.Value)
                    {
                        div_specificActivity_ImporterExporter.Visible = true;
                        div_ExporterActivity.Visible = true;
                    }
                }

                else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.PlasticsRecyclers))
                {
                    div_specificActivityPlasticRecycler.Visible = true;
                }

                else if (CurrentOperator.CodeOperatorType == ((int)Enumerations.OperatorTypes.RawMaterialTransformers))
                {
                    div_specificActivityPlasticTransformer.Visible = true;
                }
            }
        }
        public void MakeItReadOnly()
        {
          //  TextBox_PrimaryActivityOfCompany.ReadOnly = true;
            TextBox_SecondaryActivityOfCompany.ReadOnly = true;

            TextBox_PrimaryActivityOfCompanyCompare.ReadOnly = true;
            TextBox_SecondaryActivityOfCompanyCompare.ReadOnly = true;

               TextBox_PrimaryActivityOfCompanyCurrent.ReadOnly = true;
            CheckBoxList_ActivitesDeclarantes.Enabled = false;
            TextBox_SecondaryActivityOfCompanyCurrent.ReadOnly = true;
        }
        #endregion

        #region SPECIFIC PART IMPORTERS EXPORTERS
        public void RefreshImporterExporterActivity()
        {
            GridView_ImporterActivity.DataSource = CurrentOperator.CompanyActivity.PlasticBagImportersActivities;
            GridView_ImporterActivity.DataBind();

            GridView_ExporterActivity.DataSource = CurrentOperator.CompanyActivity.PlasticBagImportersActivities;
            GridView_ExporterActivity.DataBind();
        }
        public void RefreshCurrentImporterExporterActivity()
        {
            GridView_ImporterActivity_Current.DataSource = CurrentOperator.CompanyActivity.PlasticBagImportersActivities;
            GridView_ImporterActivity_Current.DataBind();

            GridView_ExporterActivity_Current.DataSource = CurrentOperator.CompanyActivity.PlasticBagExportersActivities;
            GridView_ExporterActivity_Current.DataBind();
        }
        public void RefreshCompareImporterExporterActivity()
        {
            GridView_ImporterActivity_Compare.DataSource = PreviousOperator.CompanyActivity.PlasticBagImportersActivities;
            GridView_ImporterActivity_Compare.DataBind();

            GridView_ExporterActivity_Compare.DataSource = PreviousOperator.CompanyActivity.PlasticBagExportersActivities;
            GridView_ExporterActivity_Compare.DataBind();
        }
        #endregion

        #region SPECIFIC PART PLASTIC RECYCLERS & TRANSFORMERS
        public void RefreshMechanismHangar()
        {
            GridView_MechanismHangar.DataSource = CurrentOperator.CompanyActivity.MechanismHangars;
            GridView_MechanismHangar.DataBind();
        }
        public void RefreshManufacturedProduct()
        {
            GridView_ManufacturedProduct.DataSource = CurrentOperator.CompanyActivity.ManufacturedProducts;
            GridView_ManufacturedProduct.DataBind();
        }
        public void RefreshMechanismHangarCurrent()
        {
            GridView_MechanismHangar_Current.DataSource = CurrentOperator.CompanyActivity.MechanismHangars;
            GridView_MechanismHangar_Current.DataBind();
        }
        public void RefreshManufacturedProductCurrent()
        {
            GridView_ManufacturedProduct_Current.DataSource = CurrentOperator.CompanyActivity.ManufacturedProducts;
            GridView_ManufacturedProduct_Current.DataBind();
        }
        public void RefreshMechanismHangarCompare()
        {
            GridView_MechanismHangar_Compare.DataSource = PreviousOperator.CompanyActivity.MechanismHangars;
            GridView_MechanismHangar_Compare.DataBind();
        }
        public void RefreshManufacturedProductCompare()
        {
            GridView_ManufacturedProduct_Compare.DataSource = PreviousOperator.CompanyActivity.ManufacturedProducts;
            GridView_ManufacturedProduct_Compare.DataBind();
        }
        #endregion

        #region SPECIFIC PART PLASTIC TRANSFORMERS
        public void RefreshMechanismHangarTransformer()
        {
            GridView_MechanismHangar_Transformer.DataSource = CurrentOperator.CompanyActivity.MechanismHangars;
            GridView_MechanismHangar_Transformer.DataBind();
        }
        public void RefreshManufacturedProductTransformer()
        {
            GridView_ManufacturedProduct_Transformer.DataSource = CurrentOperator.CompanyActivity.ManufacturedProducts;
            GridView_ManufacturedProduct_Transformer.DataBind();
        }
        public void RefreshMechanismHangarCurrentTransformer()
        {
            GridView_MechanismHangar_Transformer_Current.DataSource = CurrentOperator.CompanyActivity.MechanismHangars;
            GridView_MechanismHangar_Transformer_Current.DataBind();
        }
        public void RefreshManufacturedProductCurrentTransformer()
        {
            GridView_ManufacturedProduct_Transformer_Current.DataSource = CurrentOperator.CompanyActivity.ManufacturedProducts;
            GridView_ManufacturedProduct_Transformer_Current.DataBind();
        }
        public void RefreshMechanismHangarCompareTransformer()
        {
            GridView_MechanismHangar_Transformer_Compare.DataSource = PreviousOperator.CompanyActivity.MechanismHangars;
            GridView_MechanismHangar_Transformer_Compare.DataBind();
        }
        public void RefreshManufacturedProductCompareTransformer()
        {
            GridView_ManufacturedProduct_Transformer_Compare.DataSource = PreviousOperator.CompanyActivity.ManufacturedProducts;
            GridView_ManufacturedProduct_Transformer_Compare.DataBind();
        }
        #endregion
    }
}