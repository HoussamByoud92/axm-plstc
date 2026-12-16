<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MonthlyDeclarationsForRawMaterials.ascx.cs" Inherits="InternalPortal.UserControls.Registers.Search.PlasticTransformers.MonthlyDeclarationsForRawMaterials" %>
<style>
    .removeRightPadding {
        padding-right: 0px !important;
    }
</style>
<asp:GridView runat="server" ID="GridView_Declarations" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
    CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" BackColor="White" AllowPaging="true" OnRowCommand="GridView_Declarations_RowCommand">
    <Columns>
        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Type de la matière première | نوعية المادة الأولية">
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
