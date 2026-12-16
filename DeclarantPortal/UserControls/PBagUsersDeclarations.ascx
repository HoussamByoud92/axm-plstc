<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PBagUsersDeclarations.ascx.cs" Inherits="DeclarantPortal.UserControls.PBagUsersDeclarations" %>
<div class="note note-info" style="background-color: #d9eaf445;">
    <div class="row">
        <div class="col-md-12">
            <div class="row">
                <div class="col-md-6">
                    <asp:TextBox runat="server" ID="TextBox_KeyWord" OnTextChanged="TextBox_KeyWord_TextChanged" AutoPostBack="true" placeholder="Mot clé : M/Mme, Titulaire de la Carte Nationale N, RC, ICE ... | ... كلمة مفتاحية : نحن السيد ، الحامل للبطاقة الوطنية للتعريف الالكترونية رقم , السجل التجاري , التعريف الموحد للشركة" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-md-5">
                    <div class="input-group input-large date-picker input-daterange" lang="fr" data-date="10/11/2012" data-date-format="dd/mm/yyyy">
                        <asp:TextBox runat="server" ID="TextBox_FirstDate" CssClass="form-control" ToolTip="Créée après | تمت إضافته بعد" placeholder="Aprés | بعد"></asp:TextBox>
                        <span class="input-group-addon" runat="server" id="s1">à | إلى</span>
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
</div><br />

<div  id="PBagUsersDeclarationscaption2" runat="server">
<asp:GridView runat="server" ID="GridView_Declarations" PageSize="5" OnPageIndexChanging="GridView_Declarations_PageIndexChanging" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض"
    CssClass="table table-striped table-bordered table-advance table-hover" OnRowDataBound="GridView_Declarations_RowDataBound" BackColor="White" DataKeyNames="Id" AllowPaging="true" OnRowCommand="GridView_Declarations_RowCommand" EmptyDataRowStyle-HorizontalAlign="Center">
    <Columns>
        <asp:BoundField DataField="CreatedDate" HeaderStyle-CssClass="text-center"/>
        <asp:BoundField DataField="CompanyName"  HeaderStyle-CssClass="text-center"/>
        <asp:BoundField DataField="NameOfCompanyOwner"   HeaderStyle-CssClass="text-center"/>
        <asp:BoundField DataField="UnifiedIdentificationNumberOfCompany"   HeaderStyle-CssClass="text-center"/>
        <asp:BoundField DataField="CommercialRegistrationNum"   HeaderStyle-CssClass="text-center"/>
        <asp:TemplateField ItemStyle-Width="116"   HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <asp:LinkButton ID="LinkButton_Update" runat="server"  CssClass="btn btn-icon-only blue" CommandName="UpdateDeclaration" CommandArgument='<%#Eval("Id") %>'>
                          <i class="fa fa-edit"></i>
                </asp:LinkButton>
                <asp:LinkButton ID="LinkButton_View" runat="server"  CssClass="btn btn-icon-only default" CommandName="ViewDeclaration" CommandArgument='<%#Eval("Id") %>'>
                         <i class="fa fa-eye"></i>
                </asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <PagerStyle CssClass="pagination-ys" />
</asp:GridView>
        </div>