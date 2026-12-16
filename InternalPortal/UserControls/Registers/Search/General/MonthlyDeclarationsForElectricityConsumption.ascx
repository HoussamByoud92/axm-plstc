<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MonthlyDeclarationsForElectricityConsumption.ascx.cs" Inherits="InternalPortal.UserControls.Registers.Search.General.MonthlyDeclarationsForElectricityConsumption" %>

<style>
    .removeRightPadding {
        padding-right: 0px !important;
    }
</style>
<asp:GridView runat="server" ID="GridView_Declarations" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
    CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" BackColor="White" AllowPaging="true" OnRowCommand="GridView_Declarations_RowCommand">
    <Columns>
        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Type de consommation de l'électricité | نوع إستهلاك الكهرباء">
            <ItemTemplate>
                <%#Eval("FirstColumn") %>
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="UpdateType" ToolTip="Modifier le type | عدل النوع" CommandArgument='<%# Eval("FirstColumn") %>' CssClass="btn btn-xs blue"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Janvier | يناير" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("JanuaryValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%#(int)Helpers.Enumerations.Months.January %>' Visible='<%#(Eval("JanuaryValue") == null) %>' CssClass="btn btn-xs green"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.January +";"+Eval("JanuaryValue") %>' Visible='<%#(Eval("JanuaryValue") != null) %>' CssClass="btn btn-xs blue"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Février | فبراير" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("FebruaryValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%#(int)Helpers.Enumerations.Months.February %>' Visible='<%#(Eval("FebruaryValue") == null) %>' CssClass="btn btn-xs green"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.February +";"+Eval("FebruaryValue") %>' Visible='<%#(Eval("FebruaryValue") != null) %>' CssClass="btn btn-xs blue"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Mars | مارس" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("MarchValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%#(int)Helpers.Enumerations.Months.March %>' Visible='<%#(Eval("MarchValue") == null) %>' CssClass="btn btn-xs green"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.March +";"+Eval("MarchValue") %>' Visible='<%#(Eval("MarchValue") != null) %>' CssClass="btn btn-xs blue"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Avril | أبريل" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("AprilValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%#(int)Helpers.Enumerations.Months.April %>' Visible='<%#(Eval("AprilValue") == null) %>' CssClass="btn btn-xs green"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.April +";"+Eval("AprilValue") %>' Visible='<%#(Eval("AprilValue") != null) %>' CssClass="btn btn-xs blue"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Mai | ماي" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("MayValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%#(int)Helpers.Enumerations.Months.May %>' Visible='<%#(Eval("MayValue") == null) %>' CssClass="btn btn-xs green"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.May +";"+Eval("MayValue") %>' Visible='<%#(Eval("MayValue") != null) %>' CssClass="btn btn-xs blue"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Juin | يونيو" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("JuneValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%#(int)Helpers.Enumerations.Months.June %>' Visible='<%#(Eval("JuneValue") == null) %>' CssClass="btn btn-xs green"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.June +";"+Eval("JuneValue") %>' Visible='<%#(Eval("JuneValue") != null) %>' CssClass="btn btn-xs blue"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Juillet | يوليوز" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("JulyValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%#(int)Helpers.Enumerations.Months.July %>' Visible='<%#(Eval("JulyValue") == null) %>' CssClass="btn btn-xs green"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.July +";"+Eval("JulyValue") %>' Visible='<%#(Eval("JulyValue") != null) %>' CssClass="btn btn-xs blue"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Août | غشت" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("AugustValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%#(int)Helpers.Enumerations.Months.August %>' Visible='<%#(Eval("AugustValue") == null) %>' CssClass="btn btn-xs green"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.August +";"+Eval("AugustValue") %>' Visible='<%#(Eval("AugustValue") != null) %>' CssClass="btn btn-xs blue"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Septembre | شتنبر" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("SeptemberValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%#(int)Helpers.Enumerations.Months.September %>' Visible='<%#(Eval("SeptemberValue") == null) %>' CssClass="btn btn-xs green"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.September +";"+Eval("SeptemberValue") %>' Visible='<%#(Eval("SeptemberValue") != null) %>' CssClass="btn btn-xs blue"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Octobre | اكتوبر" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("OctoberValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%#(int)Helpers.Enumerations.Months.October %>' Visible='<%#(Eval("OctoberValue") == null) %>' CssClass="btn btn-xs green"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.October +";"+Eval("OctoberValue") %>' Visible='<%#(Eval("OctoberValue") != null) %>' CssClass="btn btn-xs blue"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Novembre | نونبر" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("NovemberValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%#(int)Helpers.Enumerations.Months.November %>' Visible='<%#(Eval("NovemberValue") == null) %>' CssClass="btn btn-xs green"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.November +";"+Eval("NovemberValue") %>' Visible='<%#(Eval("NovemberValue") != null) %>' CssClass="btn btn-xs blue"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Décembre | دجنبر" ItemStyle-CssClass="removeRightPadding">
            <ItemTemplate>
                <%#Eval("DecemberValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%#(int)Helpers.Enumerations.Months.December %>' Visible='<%#(Eval("DecemberValue") == null) %>' CssClass="btn btn-xs green"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.December +";"+Eval("DecemberValue") %>' Visible='<%#(Eval("DecemberValue") != null) %>' CssClass="btn btn-xs blue"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Actions | إجراءات" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right">
            <ItemTemplate>
                <br />
                <asp:LinkButton ID="LinkButton_DeleteLigne" OnClientClick="ShowConfirmModal();" runat="server" ToolTip="Supprimer la ligne | إحذف الصف" CssClass="btn btn-xs red" CommandName="DeleteLigne" CommandArgument='<%#Eval("Id") %>'>
                     <i class="fa fa-trash"></i>
                </asp:LinkButton>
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
