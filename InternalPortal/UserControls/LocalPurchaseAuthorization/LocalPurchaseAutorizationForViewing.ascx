<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LocalPurchaseAutorizationForViewing.ascx.cs" Inherits="InternalPortal.UserControls.LocalPurchaseAuthorization.LocalPurchaseAutorizationForViewing" %>
<div class="note note-info" style="background-color: #d9eaf445;">
    <div class="row">
        <div class="col-md-12">
            <div class="row">
                <div class="col-md-6">
                    <asp:TextBox runat="server" ID="TextBox_KeyWord" OnTextChanged="TextBox_KeyWord_TextChanged" AutoPostBack="true" placeholder="Mot clé : Nom société, propriétaire, RC, ICE ... | ... كلمة مفتاحية : نحن السيد ، اسم المالك , السجل التجاري , التعريف الموحد للشركة" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-md-5">
                    <div class="input-group input-large date-picker input-daterange" lang="fr" data-date="10/11/2012" data-date-format="dd/mm/yyyy">
                        <asp:TextBox runat="server" ID="TextBox_FirstDate" CssClass="form-control" ToolTip="Créée après | تمت إضافته بعد" placeholder="Aprés | بعد"></asp:TextBox>
                        <span class="input-group-addon">à | إلى</span>
                        <asp:TextBox runat="server" ID="TextBox_EndDate" CssClass="form-control" ToolTip="Créée avant | تمت إضافته قبل" placeholder="Avant | قبل"></asp:TextBox>
                    </div>
                </div>
                <div class="clearfix">
                    <asp:LinkButton ID="LinkButton_Search" runat="server" OnClick="LinkButton_Search_Click" ToolTip="Rechercher | بحث" CssClass="btn btn-icon-only grey-cascade">
                         <i class="fa fa-search"></i>
                    </asp:LinkButton>
                    <asp:LinkButton ID="LinkButton_Refresh" runat="server" OnClick="LinkButton_Refresh_Click" ToolTip="Rafraîchir | تحديث" CssClass="btn btn-icon-only default">
                         <i class="fa fa-refresh"></i>
                    </asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
</div>
<br />
<%--<asp:GridView runat="server" ID="GridView_Authorizations" PageSize="5" OnPageIndexChanging="GridView_Authorizations_PageIndexChanging" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
    CssClass="table table-striped table-bordered table-advance table-hover" BackColor="White" DataKeyNames="IdLPA" AllowPaging="true" OnRowDataBound="GridView_Authorizations_RowDataBound">
    <Columns>
        <asp:TemplateField HeaderStyle-Width="12px">
            <ItemTemplate>
                <asp:ImageButton ID="ImageButton_MaterialsAndPEGrades" runat="server" OnClick="ImageButton_MaterialsAndPEGrades_Click" ImageUrl="~/images/plus.gif" CommandArgument="Show" />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Type déclaration | نوع التصريح">
            <ItemTemplate>
                <%#Eval("TypeOperatorName") %>
                <br />
                <%#Eval("TypeOperatorArabicName") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="RequestDate" HeaderText="Date de demande | تاريخ الطلب" DataFormatString="{0:dd/MM/yyyy}" />
        <asp:BoundField DataField="CompanyName" HeaderText="M/Mme | نحن السيد" />
        <asp:BoundField DataField="UnifiedIdentificationNumberOfCompany" HeaderText="Numéro d'ICE | رقم التعريف الموحد" />
        <asp:BoundField DataField="CommercialRegistrationNum" HeaderText="Numéro du RC | رقم السجل التجاري" />
        <asp:TemplateField HeaderText="Statut" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <span class="label label-sm label-success"><%# GetStatus(Eval("StepName").ToString())%> </span>
            </ItemTemplate>
        </asp:TemplateField>
         <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="0" HeaderStyle-HorizontalAlign="Center">
             <ItemTemplate>
                <tr visible="false" runat="server" id="trImages">
                    <td visible="false" runat="server" id="tdImages2"></td>
                    <td colspan="9" visible="false" runat="server" id="tdImages">
                        <asp:GridView ID="gridViewMaterialsAndPEGrades" runat="server" CssClass="table table-striped table-bordered table-hover"
                            AutoGenerateColumns="false" EmptyDataText="Aucune matière ou grade de polyéthylène à afficher">
                            <Columns>
                                <asp:BoundField DataField="Name" HeaderText="Matière(s) / Grade(s) de polyéthylène" />
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <PagerStyle CssClass="pagination-ys" />
</asp:GridView>--%>


<asp:UpdatePanel ID="UpdatePanel_authorisations" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <asp:GridView runat="server" ID="GridView_Authorizations" PageSize="5" OnPageIndexChanging="GridView_Authorizations_PageIndexChanging" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
            CssClass="table table-striped table-bordered table-advance table-hover" BackColor="White" DataKeyNames="IdLPA" AllowPaging="true" OnRowDataBound="GridView_Authorizations_RowDataBound" OnRowCommand="GridView_Authorizations_RowCommand">
            <Columns>

                <asp:TemplateField HeaderStyle-Width="12px">
                    <ItemTemplate>
                        <asp:ImageButton ID="ImageButton_MaterialsAndPEGrades" runat="server" OnClick="ImageButton_MaterialsAndPEGrades_Click" ImageUrl="~/images/plus.gif" CommandArgument="Show" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="IdLPA" HeaderText="ID" />
                <asp:TemplateField HeaderText="Type déclaration | نوع التصريح">
                    <ItemTemplate>
                        <%#Eval("TypeOperatorName") %>
                        <br />
                        <%#Eval("TypeOperatorArabicName") %>
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:BoundField DataField="AbbreviationCompanyName" HeaderText="La société" />
                <asp:BoundField DataField="RequestDate" HeaderText="Date de demande | تاريخ الطلب" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="CompanyName" HeaderText="M/Mme | نحن السيد" />
                <asp:BoundField DataField="UnifiedIdentificationNumberOfCompany" HeaderText="Numéro d'ICE | رقم التعريف الموحد" />
                <asp:BoundField DataField="CommercialRegistrationNum" HeaderText="Numéro du RC | رقم السجل التجاري" />
                <asp:TemplateField HeaderText="Statut" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <span class="label label-sm label-success"><%# GetStatus(Eval("StepName").ToString())%> </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="0" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <tr visible="false" runat="server" id="trImages">
                            <td visible="false" runat="server" id="tdImages2"></td>
                            <td colspan="9" visible="false" runat="server" id="tdImages">

                                <div class="row">
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">Matière première</label>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">نوعية المادة</label>
                                        <br />
                                        <br />
                                        <br />
                                        <div class="col-md-6">
                                            <asp:CheckBoxList ID="CheckBoxList_Materials" runat="server"></asp:CheckBoxList>
                                            <asp:CustomValidator ID="CustomValidator_Materials" runat="server" Display="Dynamic" ValidateEmptyText="true" ForeColor="Red" ErrorMessage="Veuillez sélectionner au moins un élément."
                                                ValidationGroup="validation" ClientValidationFunction="ValidateChkMaterials" SetFocusOnError="true"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                        </div>

                                    </div>
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">Grade de la matière</label>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">درجة البولي إثيلين</label>
                                        <br />
                                        <br />
                                        <br />
                                        <div class="col-md-6">
                                            <asp:CheckBoxList ID="CheckBoxList_PEGrades" runat="server"></asp:CheckBoxList>
                                            <asp:CustomValidator ID="CustomValidator_PEGrades" runat="server" Display="Dynamic" ValidateEmptyText="true" ForeColor="Red" ErrorMessage="Veuillez sélectionner au moins un élément."
                                                ValidationGroup="validation" ClientValidationFunction="ValidateChkPEGrades" SetFocusOnError="true"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                        </div>

                                    </div>
                                </div>
                                <div class="form-actions">
                                    <div class="row">
                                        <div class="col-md-offset-3 col-md-9">
                                            <asp:LinkButton ID="LinkButton_Save" runat="server" CommandName="SaveNewMaterialsAndPEGrades" CommandArgument='<%# Eval("IdLPA") %>' CssClass="btn green">
                                                    <i class="fa fa-save"></i> Enregistrer les modifications | حفظ التغييرات
                                            </asp:LinkButton>
                                            <asp:LinkButton runat="server" CssClass="btn default" CommandName="Annuler" CommandArgument='<%# Eval("IdLPA") %>'>Annuler | إلغاء</asp:LinkButton>

                                        </div>
                                    </div>
                                </div>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <PagerStyle CssClass="pagination-ys" />
        </asp:GridView>
        <asp:HiddenField runat="server" ID="HF_IdAuthorization" />
        <asp:HiddenField runat="server" ID="HF_Row" />

    </ContentTemplate>
</asp:UpdatePanel>




<script runat="server">
    protected String GetStatus(string stat)
    {

        var status = String.Empty;
        switch (stat)
        {
            case "DocumentsControl":
                status = "Contrôle des documents";
                break;
            case "DocumentCompletion":
                status = "Complément des documents";
                break;
            case "DemandRejected":
                status = "Demande rejetée";
                break;
            case "ReportValidation":
                status = "En cours de validation";
                break;
            case "authorizationSignature":
                status = "En cours de signature";
                break;
            case "DemandeValidated":
                status = "Demande validée";
                break;
            default:
                break;
        }
        return status;
    }

</script>
