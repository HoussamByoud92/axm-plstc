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

namespace InternalPortal.UserControls.Registers.Search.PolyethyleneDistributors
{
    public partial class MonitoringSalesForPlastic : System.Web.UI.UserControl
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
               
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_RowCommand", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        public void Refresh(int codeYear , int codeOperator)
        {
            using (var u = new UtilitiesClass())
            {
                var declarations = new List<Register_PD_MonitoringSalesForRawMaterialsDetail>();

                if (codeYear != -1 && codeOperator != -1)
                {
                    var ImportsTracking = u.GetRegister_PD_MonitoringSalesForRawMaterialsByYearAndOperrator(codeYear, codeOperator);

                    if (ImportsTracking != null)
                        declarations = ImportsTracking.Register_PD_MonitoringSalesForRawMaterialsDetail.Where(x => !x.DeletedByDeclarant).ToList();
                }

                GridView_Declarations.DataSource = declarations;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {
              
                var technicalApplications = u.GetTechnicalApplications();
                DropDownList_TechnicalApplication.DataSource = technicalApplications;
                DropDownList_TechnicalApplication.DataTextField = "CompoundName";
                DropDownList_TechnicalApplication.DataValueField = "ID";
                DropDownList_TechnicalApplication.DataBind();

                var performanceBondType = u.GetPerformanceBondTypes();
                DropDownList_PerformanceBondType.DataSource = performanceBondType;
                DropDownList_PerformanceBondType.DataTextField = "CompoundName";
                DropDownList_PerformanceBondType.DataValueField = "ID";
                DropDownList_PerformanceBondType.DataBind();

                var materials = u.GetMaterials();
                DropDownList_Material.DataSource = materials;
                DropDownList_Material.DataTextField = "CompoundName";
                DropDownList_Material.DataValueField = "ID";
                DropDownList_Material.DataBind();

                var pEGrades = u.GetPEGrades();
                DropDownList_PEGrade.DataSource = pEGrades;
                DropDownList_PEGrade.DataTextField = "CompoundName";
                DropDownList_PEGrade.DataValueField = "ID";
                DropDownList_PEGrade.DataBind();

                var clients = u.GetClients();
                DropDownList_Clients.DataSource = clients;
                DropDownList_Clients.DataTextField = "Name";
                DropDownList_Clients.DataValueField = "ID";
                DropDownList_Clients.DataBind();

            }
        }

        protected Register_PD_MonitoringSalesForRawMaterialsDetail GetDeclarationDetailsForm()
        {
            int code;
            double x;
            long a;

            var culture = CultureInfo.CreateSpecificCulture("fr-FR");
            var styles = DateTimeStyles.None;

            var declaration = new Register_PD_MonitoringSalesForRawMaterialsDetail();

            if (!int.TryParse(TextBox_DeliveryNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_DeliveryNumber");
            declaration.DeliveryNumber = code;

            declaration.Mark = TextBox_Mark.Text.Trim();
            declaration.Reference = TextBox_Reference.Text.Trim();

            if (!int.TryParse(DropDownList_Material.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_Material");
            declaration.CodeMaterial = code;

            if (!int.TryParse(DropDownList_PEGrade.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_PEGrade");
            declaration.CodePEGrade = code;

            if (!int.TryParse(DropDownList_Clients.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_Clients");
            declaration.CodeClient = code;

            if (!int.TryParse(DropDownList_TechnicalApplication.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_TechnicalApplication");
            declaration.CodeTechnicalApplication = code;

            if (!int.TryParse(TextBox_InvoiceNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_InvoiceNumber");
            declaration.InvoiceNumber = code;

            if (!int.TryParse(TextBox_DeliveryReceiptNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_DeliveryReceiptNumber");
            declaration.DeliveryReceiptNumber = code;

            if (!DateTime.TryParse(TextBox_SaleDate.Text, culture, styles, out var saleDate))
                throw new ArgumentException("Couldnt parse the text : SaleDate");
            declaration.SaleDate = saleDate;

            if (!int.TryParse(DropDownList_PerformanceBondType.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_PerformanceBondType");
            declaration.CodePerformanceBondType = code;

            if (!int.TryParse(TextBox_PerformanceBondNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_PerformanceBondNumber");
            declaration.PerformanceBondNumber = code;

            if (!DateTime.TryParse(TextBox_PerformanceDate.Text, culture, styles, out var performanceDate))
                throw new ArgumentException("Couldnt parse the text : PerformanceDate");
            declaration.PerformanceDate = performanceDate;

            if (!double.TryParse(TextBox_Quantity_KG.Text, out x))
                throw new ArgumentException("Couldn't parse the text", "TextBox_Quantity_KG");
            declaration.Quantity_KG_ = x;

            declaration.DateFirstEntry = DateTime.Now.Date;

            return declaration;
        }

        protected void ClearForm()
        {
            HiddenField_CodeDeclarationToUpdate.Value = string.Empty;
            TextBox_DeliveryNumber.Text = string.Empty;
            DropDownList_Clients.SelectedValue = "-1";
            TextBox_Mark.Text = string.Empty;
            TextBox_Reference.Text = string.Empty;
            DropDownList_Material.SelectedValue = "-1";
            DropDownList_PEGrade.SelectedValue = "-1";
            DropDownList_TechnicalApplication.SelectedValue = "-1";
            TextBox_InvoiceNumber.Text = string.Empty;
            TextBox_DeliveryReceiptNumber.Text = string.Empty;
            TextBox_SaleDate.Text = string.Empty;
            DropDownList_PerformanceBondType.SelectedValue = "-1";
            TextBox_PerformanceBondNumber.Text = string.Empty;
            TextBox_PerformanceDate.Text = string.Empty;
            TextBox_Quantity_KG.Text = string.Empty;
        }

        protected void PopulateForm(Register_PD_MonitoringSalesForRawMaterialsDetail declaration)
        {
            TextBox_DeliveryNumber.Text = declaration.DeliveryNumber.ToString();
            DropDownList_Clients.SelectedValue = declaration.CodeClient.ToString();
            TextBox_Mark.Text = declaration.Mark;
            TextBox_Reference.Text = declaration.Reference;
            DropDownList_Material.SelectedValue = declaration.CodeMaterial.ToString();
            DropDownList_PEGrade.SelectedValue = declaration.CodePEGrade.ToString();
            DropDownList_TechnicalApplication.SelectedValue = declaration.CodeTechnicalApplication.ToString();
            TextBox_InvoiceNumber.Text = declaration.InvoiceNumber.ToString();
            TextBox_DeliveryReceiptNumber.Text = declaration.DeliveryReceiptNumber.ToString();
            TextBox_SaleDate.Text = declaration.SaleDate.ToShortDateString();
            DropDownList_PerformanceBondType.SelectedValue = declaration.CodePerformanceBondType.ToString();
            TextBox_PerformanceBondNumber.Text = declaration.PerformanceBondNumber.ToString();
            TextBox_PerformanceDate.Text = declaration.PerformanceDate.ToShortDateString();
            TextBox_Quantity_KG.Text = declaration.Quantity_KG_.ToString();

            UpdatePanel_AddClient.Update();
        }

    }

}