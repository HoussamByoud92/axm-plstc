<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DeclarationsAwaitingValidation.ascx.cs" Inherits="DeclarantPortal.UserControls.DeclarationsAwaitingValidation" %>
<asp:UpdatePanel runat="server" ID="UpdatePanel_GridView_Declarations22" UpdateMode="Conditional">
    <Triggers>
       <asp:PostBackTrigger ControlID="GridView_Declarations" />
    </Triggers>
    <ContentTemplate>

<div class="note note-info" style="background-color: #d9eaf445;">
    <div class="row">
        <div class="col-md-12">
            <div class="row">
                <div class="col-md-6">
                    <asp:TextBox runat="server" ID="TextBox_KeyWord" OnTextChanged="TextBox_KeyWord_TextChanged" AutoPostBack="True" placeholder="Mot clé : M/Mme, Titulaire de la Carte Nationale N, RC, ICE ... | ... كلمة مفتاحية : نحن السيد ، الحامل للبطاقة الوطنية للتعريف الالكترونية رقم , السجل التجاري , التعريف الموحد للشركة" CssClass="form-control" meta:resourcekey="TextBox_KeyWordResource1"></asp:TextBox>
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
    </div></div>
<br />
<asp:GridView runat="server" ID="GridView_Declarations" PageSize="5" OnPageIndexChanging="GridView_Declarations_PageIndexChanging" AutoGenerateColumns="False" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
    CssClass="table table-striped table-bordered table-advance table-hover" BackColor="White" DataKeyNames="CodeOperator" AllowPaging="True" OnRowCommand="GridView_Declarations_RowCommand" meta:resourcekey="GridView_DeclarationsResource1">
    <Columns>
        <asp:TemplateField HeaderText="Type déclaration | نوع التصريح" meta:resourcekey="TemplateFieldResource1" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("TypeOperatorName") %>
                <br />
                <%#Eval("TypeOperatorArabicName") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="CreatedDate" HeaderText="Date de déclaration | تاريخ التصريح" meta:resourcekey="BoundFieldResource1" HeaderStyle-CssClass="text-center"/>
        <asp:BoundField DataField="CompanyName" HeaderText="Nom de la société | نحن السيد" meta:resourcekey="BoundFieldResource2" HeaderStyle-CssClass="text-center"/>
        <asp:BoundField DataField="UnifiedIdentificationNumberOfCompany" HeaderText="Numéro d'ICE | رقم التعريف الموحد" meta:resourcekey="BoundFieldResource3" HeaderStyle-CssClass="text-center"/>
        <asp:BoundField DataField="CommercialRegistrationNum" HeaderText="Numéro du RC | رقم السجل التجاري" meta:resourcekey="BoundFieldResource4" HeaderStyle-CssClass="text-center"/>
        <asp:TemplateField HeaderText="Statut" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" meta:resourcekey="TemplateFieldResource2" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <span class="label label-sm label-success"><%#Eval("StepName") %> </span>
            </ItemTemplate>

<HeaderStyle HorizontalAlign="Center"></HeaderStyle>

<ItemStyle HorizontalAlign="Center"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Actions | إجراءات" ItemStyle-Width="150"  HeaderStyle-HorizontalAlign="Center" meta:resourcekey="TemplateFieldResource3" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <asp:LinkButton ID="LinkButton_CancelDeclaration" Visible='<%# Eval("StepName").ToString() =="Validation" %>' runat="server" ToolTip="Annuler la demande | إلغاء الطلب" CssClass="btn btn-icon-only red" CommandName="CancelDeclaration" CommandArgument='<%# Eval("CodeOperatorType") %>' meta:resourcekey="LinkButton_CancelDeclarationResource1">
                          <i class="fa fa-eraser"></i>
                </asp:LinkButton>
                <asp:LinkButton ID="LinkButton_View" runat="server" ToolTip="Voir le détail | راجع التفاصيل" CssClass="btn btn-icon-only default" CommandName="ViewDeclaration" CommandArgument='<%# Eval("CodeOperatorType") %>' meta:resourcekey="LinkButton_ViewResource1">
                         <i class="fa fa-eye"></i>
                </asp:LinkButton>
       
                   <asp:LinkButton ID="LinkButton_downloaddeclaration" runat="server" ToolTip="Télécharger Reçu | تحميل" CssClass="btn btn-icon-only green" CommandName="downloaddeclaration" CommandArgument='<%# Eval("CodeOperatorType") %>' meta:resourcekey="LinkButton_ViewResource110">
                        <i class="fa fa-download"></i>
                </asp:LinkButton>
                
            </ItemTemplate>

<HeaderStyle HorizontalAlign="Center"></HeaderStyle>

<ItemStyle HorizontalAlign="Center" Width="150px"></ItemStyle>
        </asp:TemplateField>
    </Columns>

<EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>

    <PagerStyle CssClass="pagination-ys" />
</asp:GridView>
<div id="ModalConfirmCancel" class="modal fade" tabindex="-1" aria-hidden="true">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                <h4 class="modal-title">
                    <span><asp:Literal ID="Literal" runat="server" Text="Confirmer l'annulation" meta:resourcekey="LiteralResource"></asp:Literal></span>
                    <span style="direction: rtl; float: right"><asp:Literal ID="Literal2" runat="server" Text="تأكيد الالغاء" meta:resourcekey="Literal2Resource"></asp:Literal></span>
                </h4>
            </div>
            <div class="modal-body" >
                <div class="scroller" data-always-visible="1" data-rail-visible1="1">
                    <asp:HiddenField runat="server" ID="HiddenField_CodeOperator" />
                    <div class="row">
                        <div class="col-md-12">
                            <h3><asp:Literal ID="Literal3" runat="server" Text="Etes-vous sûr de vouloir annuler la déclaration de l'activité?" meta:resourcekey="Literal3Resource"></asp:Literal>
                                <span style="direction: rtl; float: right"><asp:Literal ID="Literal4" runat="server" Text="هل أنت متأكد أنك تريد إلغاءالتصريح بالنشاط؟" meta:resourcekey="Literal4Resource"></asp:Literal></span></h3>
                        </div>
                    </div>
                    <div class="row" style="margin-top:20px;">
                        <div class="col-md-1"></div>
                        <div class="col-md-10">
                             <div class="form-group">
                                    <label class="control-label"><asp:Literal ID="Literal5" runat="server" Text="Motif de l'annulation" meta:resourcekey="Literal5Resource"></asp:Literal></label>
                                    <label class="control-label" style="direction: rtl; float: right"><asp:Literal ID="Literal6" runat="server" Text="سبب الالغاء" meta:resourcekey="Literal6Resource"></asp:Literal></label>
                                    <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ValidationGroup="CancelDemande" Display="Dynamic" ControlToValidate="TextBox_Comment" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource1">
                                <i class="fa fa-warning tooltips"></i>
                                    </asp:RequiredFieldValidator>
                                    <asp:TextBox ID="TextBox_Comment" TextMode="MultiLine" Rows="3" runat="server" CssClass="form-control" meta:resourcekey="TextBox_CommentResource1"></asp:TextBox>
                                </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" data-dismiss="modal" class="btn default"><asp:Literal ID="Literal7" runat="server" Text="Annuler | إلغاء" meta:resourcekey="Literal7Resource"></asp:Literal></button>
                <asp:LinkButton ID="LinkButton_ConfirmCancel" ValidationGroup="CancelDemande" runat="server" CssClass="btn green" OnClick="LinkButton_ConfirmCancel_Click" meta:resourcekey="LinkButton_ConfirmCancelResource1">Oui | نعم</asp:LinkButton>
            </div>
        </div>
    </div>
</div>
         </ContentTemplate>
</asp:UpdatePanel>
<script>

    function ShowConfirmModal() {
        $('#ModalConfirmCancel').modal();
        return false;
    }

</script>