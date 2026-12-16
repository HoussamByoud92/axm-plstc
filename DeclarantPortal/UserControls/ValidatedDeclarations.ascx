<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ValidatedDeclarations.ascx.cs" Inherits="DeclarantPortal.UserControls.ValidatedDeclarations" %>
<div class="note note-info" style="background-color: #d9eaf445;">
    <div class="row">
        <div class="col-md-12">
            <div class="row">
                <div class="col-md-6">
                    <asp:TextBox runat="server" ID="TextBox_KeyWord" OnTextChanged="TextBox_KeyWord_TextChanged" AutoPostBack="True" placeholder="Mot clé : M/Mme, Titulaire de la Carte Nationale N, RC, ICE ... | ... كلمة مفتاحية : نحن السيد ، الحامل للبطاقة الوطنية للتعريف الالكترونية رقم , السجل التجاري , التعريف الموحد للشركة" CssClass="form-control" meta:resourcekey="TextBox_KeyWordResource1"></asp:TextBox>
                    <%--                    <span class="help-block">Mot clé : M/Mme, Titulaire de la Carte Nationale N ...| كلمة مفتاحية (نحن السيد ، الحامل للبطاقة الوطنية للتعريف الالكترونية رقم ...)</span>--%>
                </div>
                <div class="col-md-5">
                    <div class="input-group input-large date-picker input-daterange" lang="fr" data-date="10/11/2012" data-date-format="dd/mm/yyyy">
                        <asp:TextBox runat="server" ID="TextBox_FirstDate" CssClass="form-control" ToolTip="Créée après | تمت إضافته بعد" placeholder="Aprés | بعد" meta:resourcekey="TextBox_FirstDateResource1"></asp:TextBox>
                        <span class="input-group-addon"><asp:Literal ID="Literal1" runat="server" Text="à | إلى" meta:resourcekey="Literal1Resource1"></asp:Literal></span>
                        <asp:TextBox runat="server" ID="TextBox_EndDate" CssClass="form-control" ToolTip="Créée avant | تمت إضافته قبل" placeholder="Avant | قبل" meta:resourcekey="TextBox_EndDateResource1"></asp:TextBox>
                    </div>
                </div>
                <div class="clearfix">
                    <asp:LinkButton ID="LinkButton_Search" runat="server" OnClick="LinkButton_Search_Click" ToolTip="Rechercher | بحث" CssClass="btn btn-icon-only grey-cascade" meta:resourcekey="LinkButton_SearchResource1">
                         <i class="fa fa-search"></i>
                    </asp:LinkButton>
                    <asp:LinkButton ID="LinkButton_Refresh" runat="server" OnClick="LinkButton_Refresh_Click" ToolTip="Rafraîchir | تحديث" CssClass="btn btn-icon-only default" meta:resourcekey="LinkButton_RefreshResource1">
                         <i class="fa fa-refresh"></i>
                    </asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
</div><br />
   <asp:UpdatePanel runat="server">          
               <ContentTemplate>
<asp:GridView runat="server" ID="GridView_Declarations" PageSize="5" OnPageIndexChanging="GridView_Declarations_PageIndexChanging" AutoGenerateColumns="False" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض"
    CssClass="table table-striped table-bordered table-advance table-hover" BackColor="White" DataKeyNames="Id" AllowPaging="True" OnRowCommand="GridView_Declarations_RowCommand" EmptyDataRowStyle-HorizontalAlign="Center" meta:resourcekey="GridView_DeclarationsResource1">
    <Columns>
        <asp:TemplateField HeaderText="Type déclaration | نوع التصريح" meta:resourcekey="TemplateFieldResource1" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("OperatorType.Name") %>
                <br />
                <%#Eval("OperatorType.ArabicName") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="CreatedDate" HeaderText="Date de déclaration | تاريخ التصريح" meta:resourcekey="BoundFieldResource1" HeaderStyle-CssClass="text-center"/>
        <asp:BoundField DataField="LegalInformation.CompanyName" HeaderText="Nom de la société | نحن السيد" meta:resourcekey="BoundFieldResource2" HeaderStyle-CssClass="text-center"/>
        <asp:BoundField DataField="LegalInformation.UnifiedIdentificationNumberOfCompany" HeaderText="Numéro d'ICE | رقم التعريف الموحد" meta:resourcekey="BoundFieldResource3" HeaderStyle-CssClass="text-center"/>
        <asp:BoundField DataField="LegalInformation.CommercialRegistrationNum" HeaderText="Numéro du RC | رقم السجل التجاري" meta:resourcekey="BoundFieldResource4" HeaderStyle-CssClass="text-center"/>
         <asp:TemplateField HeaderText="Statut" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" meta:resourcekey="TemplateFieldResource2" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <span class="label label-sm label-success">Validée </span>
            </ItemTemplate>

<HeaderStyle HorizontalAlign="Center"></HeaderStyle>

<ItemStyle HorizontalAlign="Center"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Actions | إجراءات" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="150" HeaderStyle-HorizontalAlign="Center" meta:resourcekey="TemplateFieldResource3" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <asp:LinkButton ID="LinkButton_Update" runat="server" ToolTip="Modifier | تعديل" CssClass="btn btn-icon-only blue" CommandName="UpdateDeclaration" CommandArgument='<%# Eval("OperatorType.Id") %>' meta:resourcekey="LinkButton_UpdateResource1">
                          <i class="fa fa-edit"></i>
                </asp:LinkButton>
                <asp:LinkButton ID="LinkButton_View" runat="server" ToolTip="Voir le détail | راجع التفاصيل" CssClass="btn btn-icon-only default" CommandName="ViewDeclaration" CommandArgument='<%# Eval("OperatorType.Id") %>' meta:resourcekey="LinkButton_ViewResource1">
                         <i class="fa fa-eye"></i>
                </asp:LinkButton>
                     
                 <asp:LinkButton ID="LinkButton_Download" runat="server" ToolTip="Télécharger le certificat | تحميل الشهادة " CssClass="btn btn-icon-only green" CommandName="DownloadCertificate" CommandArgument='<%# Eval("Id") %>' meta:resourcekey="LinkButton_DownloadResource1">
                         <i class="fa fa-download"></i>
                </asp:LinkButton>
                    
               
            </ItemTemplate>

<HeaderStyle HorizontalAlign="Center"></HeaderStyle>

<ItemStyle HorizontalAlign="Center" Width="150px"></ItemStyle>
        </asp:TemplateField>
    </Columns>

<EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>

    <PagerStyle CssClass="pagination-ys" />
</asp:GridView>   </ContentTemplate>     
                      <Triggers>
                      <asp:PostBackTrigger ControlID="GridView_Declarations" />
               </Triggers>
            </asp:UpdatePanel>
