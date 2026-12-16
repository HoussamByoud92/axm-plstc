using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Helpers;
using DataAccess;
using Utilities;

namespace DeclarantPortal.UserControls
{
    public partial class ConAcquisitionProcesses : System.Web.UI.UserControl
    {
        public Declarant ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Populate();
                    Refresh();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_Operator_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LinkButton_AddNew.Visible = DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue);
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Operator_SelectedIndexChanged", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_Year_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LinkButton_AddNew.Visible = DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue);
                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_Year_SelectedIndexChanged", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void GridView_Declarations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                var commandName = e.CommandName;
                if (commandName.Equals("UpdateLigne", StringComparison.InvariantCultureIgnoreCase))
                {
                    if (!int.TryParse(e.CommandArgument.ToString(), out var codeDeclarationToUpdate))
                        throw new ArgumentException("Couldn't parse the element", "e.CommandArgument");

                    HiddenField_CodeDeclarationToUpdate.Value = codeDeclarationToUpdate.ToString();

                    using (var u = new UtilitiesClass())
                    {
                        var declaration = u.GetPbUsersDeclarationPBagsAcquisitionProcessessDetailById(codeDeclarationToUpdate);
                        PopulateForm(declaration);
                    }
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateModal();", true);
                }

                else if (commandName.Equals("DeleteLigne", StringComparison.InvariantCultureIgnoreCase))
                {
                    HiddenField_CodeDeclarationTypeToDelete.Value = e.CommandArgument.ToString();
                    UpdatePanel_Global.Update();
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowConfirmModal();", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "GridView_Declarations_RowCommand", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_AddNew_Click(object sender, EventArgs e)
        {
            try
            {
                ClearForm();
                UpdatePanel_AddClient.Update();
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateModal();", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_AddNew_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void DropDownList_ClientICE_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (DropDownList_ClientICE.SelectedValue != "-1")
                {
                    using (var u = new UtilitiesClass())
                    {
                        var client = u.GetSupplierById(int.Parse(DropDownList_ClientICE.SelectedValue));
                        if (client == null) throw new Exception("Couldn't find client with selected ICE in database !!");
                        TextBox_ClientName.Text = client.Name;
                        TextBox_ClientActivity.Text = client.Activity;
                    }
                }
                else
                {
                    TextBox_ClientName.Text = string.Empty;
                    TextBox_ClientActivity.Text = string.Empty;
                }
                UpdatePanel_AddClient.Update();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DropDownList_ClientICE_SelectedIndexChanged", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Save_Click(object sender, EventArgs e)
        {
            Page.Validate("AddOperation");
            if (!Page.IsValid)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateModal();", true);
                return;
            }
            try
            {
                var declaration = GetDeclarationDetailsFromForm();

                if (string.IsNullOrWhiteSpace(HiddenField_CodeDeclarationToUpdate.Value))
                {
                    using (var u = new UtilitiesClass())
                        u.AddPbUsersDeclarationPBagsAcquisitionProcessessDetail(int.Parse(DropDownList_Year.SelectedValue),
                            int.Parse(DropDownList_Operator.SelectedValue), declaration);
                }
                else
                {
                    var codeDeclarationToUpdate = int.Parse(HiddenField_CodeDeclarationToUpdate.Value);
                    using (var u = new UtilitiesClass())
                        u.UpdatePbUsersDeclarationPBagsAcquisitionProcessesDetail(codeDeclarationToUpdate, declaration);
                }

                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "HideAddUpdateModal();", true);
                Refresh();
                ClearForm();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Save_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_ConfirmDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(HiddenField_CodeDeclarationTypeToDelete.Value, out var codeDeclaration)) throw new Exception("Couldn't parse HiddenField_CodeDeclarationTypeToDelete value");
                using (var u = new UtilitiesClass())
                {
                    u.DeletePbUsersDeclarationPBagsAcquisitionProcessesDetail(codeDeclaration);
                }

                Refresh();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ConfirmDelete_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }

        }

        protected void LinkButton_SaveClient_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("AddClient");
                if (!Page.IsValid)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateModal();", true);
                    ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddClientModal();", true);
                    return;
                }
                using (var u = new UtilitiesClass())
                {
                    if (!int.TryParse(TextBox_ICEClient.Text, out var code))
                        throw new ArgumentException("Couldn't parse the text : TextBox_ICEClient");

                    var client = new Supplier
                    {
                        UnifiedSupplierIdentificationNumber = code,
                        Name = TextBox_ClientNameAdd.Text.Trim(),
                        Activity = TextBox_ClientActivityAdd.Text.Trim()
                    };
                    client = u.AddSupplier(client);
                    DropDownList_ClientICE.Items.Add(new ListItem(client.UnifiedSupplierIdentificationNumber.ToString(), client.Id.ToString()));
                    DropDownList_ClientICE.SelectedValue = client.Id.ToString();
                    TextBox_ClientName.Text = client.Name;
                    TextBox_ClientActivity.Text = client.Activity;
                }
                UpdatePanel_AddClient.Update();
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "ShowAddUpdateModal();", true);
                ClearAddClientModal();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_SaveClient_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void TextBox_ICEClient_TextChanged(object sender, EventArgs e)
        {
            using (var u = new UtilitiesClass())
            {
                var @operator = u.GetOperatorByIce(TextBox_ICEClient.Text.Trim());
                if(@operator != null)
                {
                    TextBox_ClientNameAdd.Text = @operator.LegalInformation.CompanyName;
                    TextBox_ClientActivityAdd.Text = @operator.CompanyActivity.PrimaryActivityOfCompany;
                    UpdatePanel_AddSupplier.Update();
                }
               
            }
                
        }

        protected void CustomValidator_Uniqueness_ServerValidate(object source, ServerValidateEventArgs args)
        {
            try
            {
                using (var u = new UtilitiesClass())
                {
                    if (!int.TryParse(TextBox_ICEClient.Text, out var code))
                        throw new ArgumentException("Couldn't parse the text : TextBox_ICEClient");
                    var client = u.GetSupplierByIce(code);
                    args.IsValid = client == null;
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "CustomValidator_Uniqueness_ServerValidate", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void Refresh()
        {
            using (var u = new UtilitiesClass())
            {
                var declarations = new List<PBUsersDeclarationPBagsAcquisitionProcessesDetail>();

                if (DropDownList_Operator.SelectedValue != "-1" && !string.IsNullOrWhiteSpace(DropDownList_Year.SelectedValue))
                {
                    var acquisitionTracking = u.GetPbUsersDeclarationPBagsAcquisitionProcessByYearAndOperrator(int.Parse(DropDownList_Year.SelectedValue), int.Parse(DropDownList_Operator.SelectedValue));
                    if (acquisitionTracking != null)
                        declarations = acquisitionTracking.PBUsersDeclarationPBagsAcquisitionProcessesDetails.Where(x => !x.DeletedByDeclarant).ToList();
                }

                GridView_Declarations.DataSource = declarations;
                GridView_Declarations.DataBind();
            }
        }

        protected void Populate()
        {
            using (var u = new UtilitiesClass())
            {
                var @operator = u.GetConsumersByDeclarant(ConnectedUser.Id);
                DropDownList_Operator.DataSource = @operator;
                DropDownList_Operator.DataTextField = "ICE";
                DropDownList_Operator.DataValueField = "Id";
                DropDownList_Operator.DataBind();

                var years = u.GetYears();
                DropDownList_Year.DataSource = years;
                DropDownList_Year.DataTextField = "Name";
                DropDownList_Year.DataValueField = "Id";
                DropDownList_Year.DataBind();

                //var usages = u.GetUsages();
                //DropDownList_Usage.DataSource = usages;
                //DropDownList_Usage.DataTextField = "CompoundName";
                //DropDownList_Usage.DataValueField = "ID";
                //DropDownList_Usage.DataBind();

                var clients = u.GetSuppliers();
                DropDownList_ClientICE.DataSource = clients;
                DropDownList_ClientICE.DataTextField = "UnifiedSupplierIdentificationNumber";
                DropDownList_ClientICE.DataValueField = "Id";
                DropDownList_ClientICE.DataBind();

                var performanceTypes = u.GetPerformanceBondTypes();
                DropDownList_PerformanceBondType.DataSource = performanceTypes;
                DropDownList_PerformanceBondType.DataTextField = "CompoundName";
                DropDownList_PerformanceBondType.DataValueField = "Id";
                DropDownList_PerformanceBondType.DataBind();

            }
        }

        protected PBUsersDeclarationPBagsAcquisitionProcessesDetail GetDeclarationDetailsFromForm()
        {
            var declaration = new PBUsersDeclarationPBagsAcquisitionProcessesDetail
            {
                PBagDesignation = TextBox_PBagDesignation.Text.Trim()
            };

            if (!int.TryParse(DropDownList_ClientICE.SelectedValue, out var code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_ClientICE");
            declaration.CodeSuppplier = code;

            if (!int.TryParse(DropDownList_PerformanceBondType.SelectedValue, out code))
                throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_PerformanceBondType");
            declaration.CodePerformanceBondType = code;

            //if (!int.TryParse(DropDownList_Usage.SelectedValue, out code))
            //    throw new ArgumentException("Couldn't parse the SelectedValue", "DropDownList_Usage");
            //declaration.CodeUsage = code;

            declaration.Usage = TextBox_Usage.Text.Trim();

            declaration.DateFirstEntry = DateTime.Now;

            if (!int.TryParse(TextBox_DeliveryReceiptNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_DeliveryReceiptNumber");
            declaration.DeliveryReceiptNumber = code;

            if (!int.TryParse(TextBox_InvoiceNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_InvoiceNumber");
            declaration.InvoiceNumber = code;

            if (!int.TryParse(TextBox_OrderReceiptNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_OrderReceiptNumber");
            declaration.OrderReceiptNumber = code;

            if (!int.TryParse(TextBox_PerformanceBondNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_PerformanceBondNumber");
            declaration.PerformanceBondNumber = code;

            if (!DateTime.TryParse(TextBox_PerformanceDate.Text, out var date))
                throw new ArgumentException("Couldn't parse the text", "TextBox_PerformanceDate");
            declaration.PerformanceDate = date;

            if (!int.TryParse(TextBox_LotNumber.Text, out code))
                throw new ArgumentException("Couldn't parse the text", "TextBox_LotNumber");
            declaration.LotNumber = code;

            if (!Double.TryParse(TextBox_Quantity.Text, out var x))
                throw new ArgumentException("Couldn't parse the text", "TextBox_Quantity");
            declaration.Quantity_Kg_ = x;

            if (!DateTime.TryParse(TextBox_SaleDate.Text, out date))
                throw new ArgumentException("Couldn't parse the text", "TextBox_SaleDate");
            declaration.PurchaseDate = date;

            return declaration;
        }

        protected void ClearForm()
        {
            HiddenField_CodeDeclarationToUpdate.Value = string.Empty;
            TextBox_PBagDesignation.Text = string.Empty;
            TextBox_DeliveryReceiptNumber.Text = string.Empty;
            TextBox_InvoiceNumber.Text = string.Empty;
            TextBox_OrderReceiptNumber.Text = string.Empty;
            TextBox_PerformanceBondNumber.Text = string.Empty;
            TextBox_PerformanceDate.Text = string.Empty;
            TextBox_LotNumber.Text = string.Empty;
            TextBox_Quantity.Text = string.Empty;
            TextBox_Usage.Text = string.Empty;
            TextBox_SaleDate.Text = string.Empty;
            DropDownList_ClientICE.SelectedValue = "-1";
            DropDownList_PerformanceBondType.SelectedValue = "-1";
            TextBox_ClientName.Text = string.Empty;
            TextBox_ClientActivity.Text = string.Empty;
        }

        protected void PopulateForm(PBUsersDeclarationPBagsAcquisitionProcessesDetail declaration)
        {
            TextBox_PBagDesignation.Text = declaration.PBagDesignation;
            TextBox_DeliveryReceiptNumber.Text = declaration.DeliveryReceiptNumber.ToString();
            TextBox_InvoiceNumber.Text = declaration.InvoiceNumber.ToString();
            TextBox_OrderReceiptNumber.Text = declaration.OrderReceiptNumber.ToString();
            TextBox_PerformanceBondNumber.Text = declaration.PerformanceBondNumber.ToString();
            TextBox_PerformanceDate.Text = declaration.PerformanceDate.ToString("dd/MM/yyyy");
            TextBox_LotNumber.Text = declaration.LotNumber.ToString();
            TextBox_Quantity.Text = declaration.Quantity_Kg_.ToString();
            TextBox_Usage.Text = declaration.Usage;
            TextBox_SaleDate.Text = declaration.PurchaseDate.ToString("dd/MM/yyyy");
            DropDownList_ClientICE.SelectedValue = declaration.CodeSuppplier.ToString();
            TextBox_ClientName.Text = declaration.Supplier.Name;
            TextBox_ClientActivity.Text = declaration.Supplier.Activity;
            DropDownList_PerformanceBondType.SelectedValue = declaration.CodePerformanceBondType.ToString();
            UpdatePanel_AddClient.Update();
        }

        private void ClearAddClientModal()
        {
            TextBox_ICEClient.Text = string.Empty;
            TextBox_ClientNameAdd.Text = string.Empty;
            TextBox_ClientActivityAdd.Text = string.Empty;
        }
        
    }
}