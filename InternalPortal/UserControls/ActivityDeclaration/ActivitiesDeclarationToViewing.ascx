<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ActivitiesDeclarationToViewing.ascx.cs" Inherits="InternalPortal.UserControls.ActivityDeclaration.ActivitiesDeclarationToViewing" %>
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
<asp:GridView runat="server" ID="GridView_Declarations" PageSize="5" OnPageIndexChanging="GridView_Declarations_PageIndexChanging" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
    CssClass="table table-striped table-bordered table-advance table-hover" BackColor="White" DataKeyNames="CodeOperator" AllowPaging="true" OnRowDataBound="GridView_Declarations_RowDataBound" >
    <Columns>
      <asp:TemplateField HeaderText="Type déclaration | نوع التصريح">
            <ItemTemplate>
                <%#Eval("TypeOperatorName") %> <br />
                <%#Eval("TypeOperatorArabicName") %>
            </ItemTemplate>
        </asp:TemplateField>
         <asp:BoundField DataField="AbbreviationCompanyName" HeaderText="La société | الشركة" />
        <asp:BoundField DataField="CreatedDate" HeaderText="Date de déclaration | تاريخ التصريح" />
        <asp:BoundField DataField="CompanyName" HeaderText="M/Mme | نحن السيد" />
        <asp:BoundField DataField="UnifiedIdentificationNumberOfCompany" HeaderText="Numéro d'ICE | رقم التعريف الموحد" />
        <asp:BoundField DataField="CommercialRegistrationNum" HeaderText="Numéro du RC | رقم السجل التجاري" />
        <asp:TemplateField HeaderText="Statut" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <span class="label label-sm label-success"><%#Eval("StepName") %> </span>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Actions | إجراءات" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="116" HeaderStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:LinkButton ID="LinkButton_Update" runat="server" ToolTip="Modifier | تعديل" CssClass="btn btn-icon-only blue" CommandName="UpdateDeclaration" CommandArgument='<%#Eval("CodeOperatorType") %>'>
                          <i class="fa fa-edit"></i>
                </asp:LinkButton>
               <%-- <asp:LinkButton ID="LinkButton_View" runat="server" ToolTip="Voir le détail | راجع التفاصيل" CssClass="btn btn-icon-only default" CommandName="ViewDeclaration" CommandArgument='<%#Eval("CodeOperatorType") %>'>
                         <i class="fa fa-eye"></i>
                </asp:LinkButton>--%>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <PagerStyle CssClass="pagination-ys" />
</asp:GridView>