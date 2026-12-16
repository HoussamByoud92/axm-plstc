<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MonthlyDeclarationsForRawMaterials.ascx.cs" Inherits="DeclarantPortal.UserControls.PlasticTransformers.MonthlyDeclarationsForRawMaterials" %>
<style>
    .removeRightPadding {
        padding-right: 0px !important;
    }
</style>
<div class="note note-info" style="background-color: #d9eaf445;">
    <div class="row">
        <div class="col-md-12">
            <div class="row">
                <div class="col-md-6">
                    <asp:DropDownList runat="server" ID="DropDownList_Year" placeholder="Années" OnSelectedIndexChanged="DropDownList_Year_SelectedIndexChanged" AutoPostBack="True" CssClass="form-control" meta:resourcekey="DropDownList_YearResource1">
                    </asp:DropDownList>
                </div>
                <div class="col-md-5">
                    <asp:DropDownList runat="server" ID="DropDownList_Operator" placeholder="Déclarations" OnSelectedIndexChanged="DropDownList_Operator_SelectedIndexChanged" AutoPostBack="True" AppendDataBoundItems="True" CssClass="form-control" meta:resourcekey="DropDownList_OperatorResource1">
                        <asp:ListItem Value="-1" meta:resourcekey="ListItemResource1">--Déclaration concerné | التصريح المعني--</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="clearfix">
                    <asp:LinkButton ID="LinkButton_Search" Visible="False" runat="server" OnClick="LinkButton_Search_Click" ToolTip="Rechercher | بحث" CssClass="btn btn-icon-only grey-cascade" meta:resourcekey="LinkButton_SearchResource1">
                         <i class="fa fa-search"></i>
                    </asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
</div>
<br />
<asp:GridView runat="server" ID="GridView_Declarations" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
    CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" BackColor="White" AllowPaging="True" OnRowCommand="GridView_Declarations_RowCommand" meta:resourcekey="GridView_DeclarationsResource1">
    <Columns>
        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Type de la matière première | نوعية المادة الأولية" meta:resourcekey="TemplateFieldResource1" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("FirstColumn") %>
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="UpdateType" ToolTip="Modifier le type | عدل النوع" CommandArgument='<%# Eval("FirstColumn") %>' CssClass="btn btn-xs blue" meta:resourcekey="LinkButtonResource1"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>

            <ItemStyle CssClass="removeRightPadding"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Janvier | يناير" ItemStyle-CssClass="removeRightPadding" meta:resourcekey="TemplateFieldResource2" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("JanuaryValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.January %>' Visible='<%# (Eval("JanuaryValue") == null) %>' CssClass="btn btn-xs green" meta:resourcekey="LinkButtonResource2"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.January +";"+Eval("JanuaryValue") %>' Visible='<%# (Eval("JanuaryValue") != null) %>' CssClass="btn btn-xs blue" meta:resourcekey="LinkButtonResource3"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>

            <ItemStyle CssClass="removeRightPadding"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Février | فبراير" ItemStyle-CssClass="removeRightPadding" meta:resourcekey="TemplateFieldResource3" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("FebruaryValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.February %>' Visible='<%# (Eval("FebruaryValue") == null) %>' CssClass="btn btn-xs green" meta:resourcekey="LinkButtonResource4"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.February +";"+Eval("FebruaryValue") %>' Visible='<%# (Eval("FebruaryValue") != null) %>' CssClass="btn btn-xs blue" meta:resourcekey="LinkButtonResource5"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>

            <ItemStyle CssClass="removeRightPadding"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Mars | مارس" ItemStyle-CssClass="removeRightPadding" meta:resourcekey="TemplateFieldResource4" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("MarchValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.March %>' Visible='<%# (Eval("MarchValue") == null) %>' CssClass="btn btn-xs green" meta:resourcekey="LinkButtonResource6"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.March +";"+Eval("MarchValue") %>' Visible='<%# (Eval("MarchValue") != null) %>' CssClass="btn btn-xs blue" meta:resourcekey="LinkButtonResource7"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>

            <ItemStyle CssClass="removeRightPadding"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Avril | أبريل" ItemStyle-CssClass="removeRightPadding" meta:resourcekey="TemplateFieldResource5" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("AprilValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.April %>' Visible='<%# (Eval("AprilValue") == null) %>' CssClass="btn btn-xs green" meta:resourcekey="LinkButtonResource8"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.April +";"+Eval("AprilValue") %>' Visible='<%# (Eval("AprilValue") != null) %>' CssClass="btn btn-xs blue" meta:resourcekey="LinkButtonResource9"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>

            <ItemStyle CssClass="removeRightPadding"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Mai | ماي" ItemStyle-CssClass="removeRightPadding" meta:resourcekey="TemplateFieldResource6" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("MayValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.May %>' Visible='<%# (Eval("MayValue") == null) %>' CssClass="btn btn-xs green" meta:resourcekey="LinkButtonResource10"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.May +";"+Eval("MayValue") %>' Visible='<%# (Eval("MayValue") != null) %>' CssClass="btn btn-xs blue" meta:resourcekey="LinkButtonResource11"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>

            <ItemStyle CssClass="removeRightPadding"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Juin | يونيو" ItemStyle-CssClass="removeRightPadding" meta:resourcekey="TemplateFieldResource7" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("JuneValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.June %>' Visible='<%# (Eval("JuneValue") == null) %>' CssClass="btn btn-xs green" meta:resourcekey="LinkButtonResource12"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.June +";"+Eval("JuneValue") %>' Visible='<%# (Eval("JuneValue") != null) %>' CssClass="btn btn-xs blue" meta:resourcekey="LinkButtonResource13"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>

            <ItemStyle CssClass="removeRightPadding"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Juillet | يوليوز" ItemStyle-CssClass="removeRightPadding" meta:resourcekey="TemplateFieldResource8" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("JulyValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.July %>' Visible='<%# (Eval("JulyValue") == null) %>' CssClass="btn btn-xs green" meta:resourcekey="LinkButtonResource14"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.July +";"+Eval("JulyValue") %>' Visible='<%# (Eval("JulyValue") != null) %>' CssClass="btn btn-xs blue" meta:resourcekey="LinkButtonResource15"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>

            <ItemStyle CssClass="removeRightPadding"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Août | غشت" ItemStyle-CssClass="removeRightPadding" meta:resourcekey="TemplateFieldResource9" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("AugustValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.August %>' Visible='<%# (Eval("AugustValue") == null) %>' CssClass="btn btn-xs green" meta:resourcekey="LinkButtonResource16"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.August +";"+Eval("AugustValue") %>' Visible='<%# (Eval("AugustValue") != null) %>' CssClass="btn btn-xs blue" meta:resourcekey="LinkButtonResource17"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>

            <ItemStyle CssClass="removeRightPadding"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Septembre | شتنبر" ItemStyle-CssClass="removeRightPadding" meta:resourcekey="TemplateFieldResource10" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("SeptemberValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.September %>' Visible='<%# (Eval("SeptemberValue") == null) %>' CssClass="btn btn-xs green" meta:resourcekey="LinkButtonResource18"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.September +";"+Eval("SeptemberValue") %>' Visible='<%# (Eval("SeptemberValue") != null) %>' CssClass="btn btn-xs blue" meta:resourcekey="LinkButtonResource19"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>

            <ItemStyle CssClass="removeRightPadding"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Octobre | اكتوبر" ItemStyle-CssClass="removeRightPadding" meta:resourcekey="TemplateFieldResource11" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("OctoberValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.October %>' Visible='<%# (Eval("OctoberValue") == null) %>' CssClass="btn btn-xs green" meta:resourcekey="LinkButtonResource20"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.October +";"+Eval("OctoberValue") %>' Visible='<%# (Eval("OctoberValue") != null) %>' CssClass="btn btn-xs blue" meta:resourcekey="LinkButtonResource21"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>

            <ItemStyle CssClass="removeRightPadding"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Novembre | نونبر" ItemStyle-CssClass="removeRightPadding" meta:resourcekey="TemplateFieldResource12" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("NovemberValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.November %>' Visible='<%# (Eval("NovemberValue") == null) %>' CssClass="btn btn-xs green" meta:resourcekey="LinkButtonResource22"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.November +";"+Eval("NovemberValue") %>' Visible='<%# (Eval("NovemberValue") != null) %>' CssClass="btn btn-xs blue" meta:resourcekey="LinkButtonResource23"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>

            <ItemStyle CssClass="removeRightPadding"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Décembre | دجنبر" ItemStyle-CssClass="removeRightPadding" meta:resourcekey="TemplateFieldResource13" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <%#Eval("DecemberValue") %>
                <br />
                <div style="text-align: right; margin-right: 0px">
                    <asp:LinkButton runat="server" CommandName="AddValue" ToolTip="Ajouter la valeur | أضف القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.December %>' Visible='<%# (Eval("DecemberValue") == null) %>' CssClass="btn btn-xs green" meta:resourcekey="LinkButtonResource24"><i class="fa fa-plus"></i></asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="EditValue" ToolTip="Modifier la valeur | عدل القيمة" CommandArgument='<%# (int)Helpers.Enumerations.Months.December +";"+Eval("DecemberValue") %>' Visible='<%# (Eval("DecemberValue") != null) %>' CssClass="btn btn-xs blue" meta:resourcekey="LinkButtonResource25"><i class="fa fa-edit"></i></asp:LinkButton>
                </div>
            </ItemTemplate>

            <ItemStyle CssClass="removeRightPadding"></ItemStyle>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Actions | إجراءات" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right" meta:resourcekey="TemplateFieldResource14" HeaderStyle-CssClass="text-center">
            <ItemTemplate>
                <br />
                <asp:LinkButton ID="LinkButton_DeleteLigne" OnClientClick="ShowConfirmModal();" runat="server" ToolTip="Supprimer la ligne | إحذف الصف" CssClass="btn btn-xs red" CommandName="DeleteLigne" CommandArgument='<%# Eval("Id") %>' meta:resourcekey="LinkButton_DeleteLigneResource1">
                     <i class="fa fa-trash"></i>
                </asp:LinkButton>
            </ItemTemplate>

            <HeaderStyle HorizontalAlign="Center"></HeaderStyle>

            <ItemStyle HorizontalAlign="Right"></ItemStyle>
        </asp:TemplateField>
    </Columns>

    <EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>

    <PagerStyle CssClass="pagination-ys" />
</asp:GridView>
<div class="form-actions left">
    <asp:LinkButton ID="LinkButton_AddNewType" Visible="False" runat="server" OnClick="LinkButton_AddNewType_Click" CssClass="btn blue" meta:resourcekey="LinkButton_AddNewTypeResource1">
           <i class="fa fa-check"></i>Ajouter le type de la matière première | أضف نوع المادة الأولية
    </asp:LinkButton>
</div>
<div id="ModalAddUpdateValue" class="modal fade" tabindex="-1" aria-hidden="true">
    <div class="modal-dialog">
        <div class="modal-content" style="width: 700px; left: -45px; top: 50px;">
            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                <h4 class="modal-title">
                    <span runat="server" id="Span_FrTitle"></span>
                    <span runat="server" id="Span_ArTitle" style="direction: rtl; float: right"></span>
                </h4>
            </div>
            <div class="modal-body" style="height: 150px">
                <div class="" data-always-visible="1" data-rail-visible1="1">
                    <asp:HiddenField runat="server" ID="HiddenField_CodeDeclarationTypePBags" />
                    <asp:HiddenField runat="server" ID="HiddenField_CodeMonth" />
                    <div class="row">
                        <div class="col-md-6" runat="server" id="div_OldValue">
                            <div class="form-group">
                                <label class="control-label">
                                    <asp:Literal ID="Literal" runat="server" Text="Ancienne valeur" meta:resourcekey="LiteralResource"></asp:Literal></label>
                                <label class="control-label" style="direction: rtl; float: right"><asp:Literal ID="Literal1" runat="server" Text="القيمة القديمة" meta:resourcekey="Literal1Resource"></asp:Literal></label>
                                <asp:TextBox ID="TextBox_OldValue" ReadOnly="True" runat="server" CssClass="form-control" meta:resourcekey="TextBox_OldValueResource1"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-6" runat="server" id="div_NewValue">
                            <div class="form-group">
                                <label class="control-label">
                                    <asp:Literal ID="Literal2" runat="server" Text="Nouvelle valeur" meta:resourcekey="Literal2Resource"></asp:Literal></label>
                                <label class="control-label" style="direction: rtl; float: right">
                                    <asp:Literal ID="Literal3" runat="server" Text="القيمة الجديدة" meta:resourcekey="Literal3Resource"></asp:Literal></label>
                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddUpdateValue" Display="Dynamic" ControlToValidate="TextBox_NewValue" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource1">
                                     <i class="fa fa-warning tooltips"></i>
                                </asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddUpdateValue" Display="Dynamic"
                                    ControlToValidate="TextBox_NewValue" SetFocusOnError="True" ValidationExpression="\d+(\,\d+)?" meta:resourcekey="RegularExpressionValidatorResource1">
                                    <br />
                                    <i class="fa fa-warning tooltips"></i>
                                    <asp:Literal ID="Literal4" runat="server" Text=" Entrez un décimal valide (exp: 14,123) أدخل رقمًا عشريًا صالحًا (مثال : 14,123)" meta:resourcekey="Literal4Resource"></asp:Literal>
                                   
                                </asp:RegularExpressionValidator>
                                <asp:TextBox ID="TextBox_NewValue" runat="server" CssClass="form-control" meta:resourcekey="TextBox_NewValueResource1"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" data-dismiss="modal" class="btn default">
                    <asp:Literal ID="Literal5" runat="server" Text="Annuler | إلغاء" meta:resourcekey="Literal5Resource"></asp:Literal></button>
                <asp:LinkButton ID="LinkButton_UpdateValue" ValidationGroup="AddUpdateValue" runat="server" CssClass="btn green" OnClick="LinkButton_UpdateValue_Click" meta:resourcekey="LinkButton_UpdateValueResource1">Sauvegarder | حفظ</asp:LinkButton>
                <asp:LinkButton ID="LinkButton_AddValue" ValidationGroup="AddUpdateValue" runat="server" CssClass="btn green" OnClick="LinkButton_AddValue_Click" meta:resourcekey="LinkButton_AddValueResource1">Sauvegarder | حفظ</asp:LinkButton>
            </div>
        </div>
    </div>
</div>
<div id="ModalAddUpdateType" class="modal fade" tabindex="-1" aria-hidden="true">
    <div class="modal-dialog">
        <div class="modal-content" style="width: 700px; left: -45px; top: 50px;">
            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                <h4 class="modal-title">
                    <span runat="server" id="Span_FrForTitleType"></span>
                    <span runat="server" id="Span_ArForTitleType" style="direction: rtl; float: right"></span>
                </h4>
            </div>
            <div class="modal-body" style="height: 150px">
                <div class="scroller" data-always-visible="1" data-rail-visible1="1">
                    <asp:HiddenField runat="server" ID="HiddenField_CodeDeclarationType" />
                    <div class="row">
                        <div class="col-md-6" runat="server" id="div_OldValueType">
                            <div class="form-group">
                                <label class="control-label">
                                    <asp:Literal ID="Literal6" runat="server" Text="Ancienne catégorie" meta:resourcekey="Literal6Resource"></asp:Literal></label>
                                <label class="control-label" style="direction: rtl; float: right">
                                    <asp:Literal ID="Literal9" runat="server" Text="النوع القديم" meta:resourcekey="Literal9Resource"></asp:Literal></label>
                                <asp:TextBox ID="TextBox_TypeOldValue" ReadOnly="True" runat="server" CssClass="form-control" meta:resourcekey="TextBox_TypeOldValueResource1"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-6" runat="server" id="div_NewValueType">
                            <div class="form-group">
                                <label class="control-label">
                                    <asp:Literal ID="Literal7" runat="server" Text="Type de la matière première" meta:resourcekey="Literal7Resource"></asp:Literal></label>
                                <label class="control-label" style="direction: rtl; float: right">
                                    <asp:Literal ID="Literal8" runat="server" Text="نوعية المادة الأولية" meta:resourcekey="Literal8Resource"></asp:Literal></label>
                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddUpdateType" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_RawMaterial" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource2">
                                    <i class="fa fa-warning tooltips"></i>
                                </asp:RequiredFieldValidator>
                                <asp:CustomValidator ID="CustomValidator_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="True" OnServerValidate="CustomValidator_Uniqueness_ServerValidate" ControlToValidate="DropDownList_RawMaterial" Display="Dynamic" ValidationGroup="AddUpdateType" meta:resourcekey="CustomValidator_UniquenessResource1">
                                    <br />
                                    <i class="fa fa-warning tooltips"></i>
                                    <asp:Literal ID="Literal10" runat="server" Text="Ce type existe déjà !" meta:resourcekey="Literal10Resource"></asp:Literal>
                                    <span style="direction: rtl; float: right;">
                                        <asp:Literal ID="Literal11" runat="server" Text="هذا النوع موجود !" meta:resourcekey="Literal11Resource"></asp:Literal></span>
                                </asp:CustomValidator>
                                <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_RawMaterial" AppendDataBoundItems="True" meta:resourcekey="DropDownList_RawMaterialResource1">
                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" data-dismiss="modal" class="btn default">
                    <asp:Literal ID="Literal12" runat="server" Text="Annuler | إلغاء" meta:resourcekey="Literal12Resource"></asp:Literal></button>
                <asp:LinkButton ID="LinkButton_UpdateType" ValidationGroup="AddUpdateType" runat="server" CssClass="btn green" OnClick="LinkButton_UpdateType_Click" meta:resourcekey="LinkButton_UpdateTypeResource1">Sauvegarder | حفظ</asp:LinkButton>
                <asp:LinkButton ID="LinkButton_AddType" ValidationGroup="AddUpdateType" runat="server" CssClass="btn green" OnClick="LinkButton_AddType_Click" meta:resourcekey="LinkButton_AddTypeResource1">Sauvegarder | حفظ</asp:LinkButton>
            </div>
        </div>
    </div>
</div>
<div id="ModalConfirmDelete" class="modal fade" tabindex="-1" aria-hidden="true">
    <div class="modal-dialog">
        <div class="modal-content" style="width: 700px; left: -45px; top: 50px;">
            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                <h4 class="modal-title">
                    <span>
                        <asp:Literal ID="Literal13" runat="server" Text="Confirmer la suppression" meta:resourcekey="Literal13Resource"></asp:Literal></span>
                    <span style="direction: rtl; float: right">
                        <asp:Literal ID="Literal14" runat="server" Text="تأكيد الحذف" meta:resourcekey="Literal14Resource"></asp:Literal></span>
                </h4>
            </div>
            <div class="modal-body" style="height: 150px">
                <div class="scroller" data-always-visible="1" data-rail-visible1="1">
                    <asp:HiddenField runat="server" ID="HiddenField_CodeDeclarationTypeToDelete" />
                    <div class="row">
                        <div class="col-md-12">
                            <h4>
                                <asp:Literal ID="Literal15" runat="server" Text="Etes-vous sûr de vouloir supprimer ce type de la matière première?" meta:resourcekey="Literal15Resource"></asp:Literal></h4>
                            <h3 style="direction: rtl; float: right">
                                <asp:Literal ID="Literal16" runat="server" Text="هل أنت متأكد أنك تريد حذف هذا النوع من المادة الأولية؟" meta:resourcekey="Literal16Resource"></asp:Literal></h3>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" data-dismiss="modal" class="btn default">
                    <asp:Literal ID="Literal17" runat="server" Text="Annuler | إلغاء" meta:resourcekey="Literal17Resource"></asp:Literal></button>
                <asp:LinkButton ID="LinkButton_ConfirmDelete" runat="server" CssClass="btn green" OnClick="LinkButton_ConfirmDelete_Click" meta:resourcekey="LinkButton_ConfirmDeleteResource1">Oui | نعم</asp:LinkButton>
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
