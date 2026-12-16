<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MonthlyDeclarations.ascx.cs" Inherits="InternalPortal.UserControls.Registers.Search.ManufacturersAndImportersOfIndustrialBags.MonthlyDeclarations" %>
<style>
    .removeRightPadding {
        padding-right: 0px !important;
    }
</style>

<asp:GridView runat="server" ID="GridView_Declarations" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
    CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" BackColor="White" AllowPaging="true" OnRowCommand="GridView_Declarations_RowCommand">
    <Columns>
        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Type des sacs industriels | نوع  الأكياس البلاستيكية ذات الإستعمال الصناعي">
            <ItemTemplate>
                <%#Eval("FirstColumn") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Janvier | يناير" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("JanuaryValue") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Février | فبراير" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("FebruaryValue") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Mars | مارس" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("MarchValue") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Avril | أبريل" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("AprilValue") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Mai | ماي" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("MayValue") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Juin | يونيو" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("JuneValue") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Juillet | يوليوز" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("JulyValue") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Août | غشت" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("AugustValue") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Septembre | شتنبر" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("SeptemberValue") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Octobre | اكتوبر" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("OctoberValue") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Novembre | نونبر" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("NovemberValue") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Décembre | دجنبر" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("DecemberValue") %>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <PagerStyle CssClass="pagination-ys" />
</asp:GridView>

<div id="ModalAddUpdateValue" class="modal fade" tabindex="-1" aria-hidden="true">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                <h4 class="modal-title">
                    <span runat="server" id="Span_FrTitle"></span>
                    <span runat="server" id="Span_ArTitle" style="direction: rtl; float: right"></span>
                </h4>
            </div>
            <div class="modal-body">
                <div class="" data-always-visible="1" data-rail-visible1="1">
                    <asp:HiddenField runat="server" ID="HiddenField_CodeDeclarationTypePBags" />
                    <asp:HiddenField runat="server" ID="HiddenField_CodeMonth" />
                    <div class="row">
                        <div class="col-md-6" runat="server" id="div_OldValue">
                            <div class="form-group">
                                <label class="control-label">Ancienne valeur</label>
                                <label class="control-label" style="direction: rtl; float: right">القيمة القديمة</label>
                                <asp:TextBox ID="TextBox_OldValue" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-6" runat="server" id="div_NewValue">
                            <div class="form-group">
                                <label class="control-label">Nouvelle valeur</label>
                                <label class="control-label" style="direction: rtl; float: right">القيمة الجديدة</label>
                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddUpdateValue" Display="Dynamic" ControlToValidate="TextBox_NewValue" ForeColor="Red">
                                     <i class="fa fa-warning tooltips"></i>
                                </asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddUpdateValue" Display="Dynamic"
                                    ControlToValidate="TextBox_NewValue" SetFocusOnError="true" ValidationExpression="\d+(\,\d+)?">
                                     <br /> <i class="fa fa-warning tooltips"></i> Entrez un décimal valide (exp: 14,123) | أدخل رقمًا عشريًا صالحًا (مثال : 14,123)
                                </asp:RegularExpressionValidator>
                                <asp:TextBox ID="TextBox_NewValue" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" data-dismiss="modal" class="btn default">Annuler | إلغاء</button>
                <%--<asp:LinkButton ID="LinkButton_UpdateValue" ValidationGroup="AddUpdateValue" runat="server" CssClass="btn green" OnClick="LinkButton_UpdateValue_Click">Sauvegarder | حفظ</asp:LinkButton>
                <asp:LinkButton ID="LinkButton_AddValue" ValidationGroup="AddUpdateValue" runat="server" CssClass="btn green" OnClick="LinkButton_AddValue_Click">Sauvegarder | حفظ</asp:LinkButton>--%>
            </div>
        </div>
    </div>
</div>
<script>
    function ShowAddUpdateValueModal() {
        $('#ModalAddUpdateValue').modal();
        return false;
    }

    function ShowModalAddUpdateType() {
        $('#ModalAddUpdateType').modal();
        return false;
    }

    function ShowConfirmModal() {
        $('#ModalConfirmDelete').modal();
        return false;
    }

  

</script>