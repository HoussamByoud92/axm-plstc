<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MonitoringManufacturesForPlasticBags.ascx.cs" Inherits="InternalPortal.UserControls.Registers.Search.ManufacturersAndImportersOfIndustrialBags.MonitoringManufacturesForPlasticBags" %>
<asp:UpdatePanel ID="UpdatePanel_Global" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
    <Triggers>
        <%--<asp:PostBackTrigger ControlID="LinkButton_Save" />--%>
    </Triggers>
    <ContentTemplate>
        <asp:GridView runat="server" ID="GridView_Declarations" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
            CssClass="table table-striped table-bordered table-advance table-hover" OnRowCommand="GridView_Declarations_RowCommand" DataKeyNames="Id" BackColor="White" AllowPaging="true">
            <Columns>
                <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Désignation des sacs industriels fabriqués | نوع الأكياس البلاستيكية ذات الإستعمال الصناعي">
                    <ItemTemplate>
                        <%#Eval("PBagDesignation") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Type de la matière première utilisée pour la fabrication | نوع المادة الأولية المستهلكة من أجل التصنيع" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Material.CompoundName") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Quantité de la matière première consommée ( Tonnes ) | كمية المادة الأولية المستهلكة بالطن" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("AmountOfRawMaterialConsumed_T") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Quantité Fabriquée en tonnes | الكمية بالطن" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Quantity_T") %>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <PagerStyle CssClass="pagination-ys" />
        </asp:GridView>
        <div id="collapse_3_3" class="panel-collapse collapse">
            <div class="portlet light bordered">
                <div class="portlet-title">
                    <div class="caption">
                        <span class="caption-subject font-red-sunglo bold uppercase">Ajouter une opération de fabrication</span>
                    </div>
                    <div class="caption" style="float: right; direction: rtl;">
                        <span class="caption-subject font-red-sunglo bold uppercase">أضف عملية تصنيع منجزة</span>
                    </div>
                </div>
                <div class="portlet-body form">
                    <asp:UpdatePanel ID="UpdatePanel_AddClient" runat="server" UpdateMode="Conditional">
                        <Triggers>
                        </Triggers>
                        <ContentTemplate>
                            <div class="form-horizontal">
                                <div class="form-body">
                                    <asp:HiddenField runat="server" ID="HiddenField_CodeDeclarationToUpdate" />
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Désignation des sacs industriels fabriqués</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_PBagDesignation" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                                    <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_PBagDesignation" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">نوع الأكياس البلاستيكية ذات الإستعمال الصناعي</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Quantité de la MP consommée (T)</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_AmountOfRawMaterialConsumed_T" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                                    <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_AmountOfRawMaterialConsumed_T" SetFocusOnError="true" ValidationExpression="\d+(\,\d+)?">
                                                    <i class="fa fa-warning tooltips"></i> Entrez un décimal valide (exp: 14,123)
                                                </asp:RegularExpressionValidator>
                                                <div class="input-icon input-icon-md right">
                                                    <i style="margin-top: 5px;">T</i>
                                                    <asp:TextBox ID="TextBox_AmountOfRawMaterialConsumed_T" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">كمية المادة الأولية المستهلكة بالطن</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Type de la MP utilisée pour la fabrication</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="DropDownList_Material" ValidationGroup="AddImportOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red">
                                                    <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:DropDownList ID="DropDownList_Material" AppendDataBoundItems="true" runat="server" CssClass="form-control">
                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">نوع المادة الأولية المستهلكة من أجل التصنيع</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Quantité Fabriquée (T)</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_Quantity_T" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                                    <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_Quantity_T" SetFocusOnError="true" ValidationExpression="\d+(\,\d+)?">
                                                    <i class="fa fa-warning tooltips"></i> Entrez un décimal valide (exp: 14,123)
                                                </asp:RegularExpressionValidator>
                                                <div class="input-icon input-icon-md right">
                                                    <i style="margin-top: 5px;">T</i>
                                                    <asp:TextBox ID="TextBox_Quantity_T" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">الكمية بالطن</label>
                                        </div>
                                    </div>
                                    <div class="form-group last">
                                    </div>
                                </div>
                                <div class="form-actions">
                                    <div class="row">
                                        <div class="col-md-offset-3 col-md-9">
                                            <asp:LinkButton runat="server" CssClass="btn default" OnClientClick="$('#collapse_3_3').collapse('hide'); return false;">Annuler | إلغاء</asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
        <script>
            function ShowAddUpdateModal() {
                $('#collapse_3_3').collapse('show');
                return false;
            }

            function HideAddUpdateModal() {
                $('#collapse_3_3').collapse('hide');
                return false;
            }
        </script>
    </ContentTemplate>
</asp:UpdatePanel>
