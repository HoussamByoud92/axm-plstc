<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ValidatedLocalPurchaseAutorizations.ascx.cs" Inherits="InternalPortal.UserControls.LocalPurchaseAuthorization.ValidatedLocalPurchaseAutorizations" %>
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
<asp:GridView runat="server" ID="GridView_Authorizations" PageSize="5" OnPageIndexChanging="GridView_Authorizations_PageIndexChanging" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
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
         <asp:BoundField DataField="AbbreviationCompanyName" HeaderText="La société | الشركة" />
        <asp:BoundField DataField="RequestDate" HeaderText="Date de demande | تاريخ الطلب" DataFormatString="{0:dd/MM/yyyy}"/>
        <asp:BoundField DataField="CompanyName" HeaderText="M/Mme | نحن السيد" />
        <asp:BoundField DataField="UnifiedIdentificationNumberOfCompany" HeaderText="Numéro d'ICE | رقم التعريف الموحد" />
        <asp:BoundField DataField="CommercialRegistrationNum" HeaderText="Numéro du RC | رقم السجل التجاري" />
        <asp:TemplateField HeaderText="Date de validation de la demande | تاريخ المصادقة على الطلب " ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("ValidationDate", "{0:dd/MM/yyyy}") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Statut" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <span class="label label-sm label-success"><%# GetStatus(Eval("StepName").ToString())%> </span>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Actions | إجراءات" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="116" HeaderStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:LinkButton ID="LinkButton_Update" runat="server" ToolTip="Modifier | تعديل" CssClass="btn btn-icon-only blue">
                          <i class="fa fa-edit"></i>
                </asp:LinkButton>
                <%--<asp:LinkButton ID="LinkButton_View" runat="server" ToolTip="Voir le détail | راجع التفاصيل" CssClass="btn btn-icon-only default" CommandName="ViewAuthorization" CommandArgument='<%#Eval("IdLPA") %>'>
                         <i class="fa fa-eye"></i>
                </asp:LinkButton> --%>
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
</asp:GridView>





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
            case "AuthorizationSignature":
                status = "En cours de signature";
                break;
            case "DemandeValidated":
                status = "Demande validée";
                break;
             case "validated":
                status = "Demande validée";
                break;
            default:
                break;
        }
        return status;
    }

</script>
