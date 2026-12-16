<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MonitoringImportsForIndustrialBags.ascx.cs" Inherits="InternalPortal.UserControls.Registers.Search.IndustrialBagUsers.MonitoringImportsForIndustrialBags" %>

<asp:UpdatePanel ID="UpdatePanel_Global" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
    <Triggers>
        <%--<asp:PostBackTrigger ControlID="DropDownList_Year" />--%>
    </Triggers>
    <ContentTemplate>
        <asp:GridView runat="server" ID="GridView_Declarations" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
            CssClass="table table-striped table-bordered table-advance table-hover" OnRowCommand="GridView_Declarations_RowCommand" DataKeyNames="Id" BackColor="White" AllowPaging="true">
            <Columns>
                <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="N° DUM | رقم السجل الجمركي">
                    <ItemTemplate>
                        <%#Eval("CustomsRegistryNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° Titre | رقم رخصة الإستيراد" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("ImportLicenseNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° lot | رقم الشحنة" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("DeliveryNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Fournisseur | المزود" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Supplier") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Marque | الماركة" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Mark") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Référence | المرجع" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Reference") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Pays d'importation | البلد المصدر" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Country.Name") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Utilisation | الاستعمال" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Usage.CompoundName") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° Facture pro forma | رقم الفاتورة الأولية" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("ProformaInvoiceNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° Facture définitive | رقم الفاتورة النهائية" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("FinalInvoiceNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Quantité (T) | الكمية بالطن" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Quantity_T_") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Montant de la facture ($ ou €) | مبلغ الفاتورة (الأورو أو الدولار)" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("InvoiceAmount") %>  <%#Eval("Currency.Name") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Date | التاريخ" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Date") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° Avis permanent MICEVN | رقم الرأي التقني الدائم" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("NPermanentMICEVNNotice") %>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <PagerStyle CssClass="pagination-ys" />
        </asp:GridView>
        <div id="collapse_3_3" class="panel-collapse collapse">
            <div class="portlet light bordered">
                <div class="portlet-title">
                    <div class="caption">
                        <span class="caption-subject font-red-sunglo bold uppercase">Ajouter une opération d'importation</span>
                    </div>
                    <div class="caption" style="float: right; direction: rtl;">
                        <span class="caption-subject font-red-sunglo bold uppercase">أضف عملية إستيراد منجزة</span>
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
                                            <label class="col-md-3 control-label">N° DUM</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_CustomsRegistryNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_CustomsRegistryNumber" ValidationExpression="[0-9]+">
                        <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_CustomsRegistryNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم السجل الجمركي</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">N° Titre</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_ImportLicenseNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_ImportLicenseNumber" ValidationExpression="[0-9]+">
                        <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_ImportLicenseNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم رخصة الإستيراد</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">N° lot</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_DeliveryNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_DeliveryNumber" ValidationExpression="[0-9]+">
                        <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_DeliveryNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم الشحنة</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Fournisseur</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_Supplier" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_Supplier" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">المزود</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Marque</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_Mark" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_Mark" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">الماركة</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Référence</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_Reference" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_Reference" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">المرجع</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Pays d'importation</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="DropDownList_SourceCountry" ValidationGroup="AddImportOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:DropDownList ID="DropDownList_SourceCountry" AppendDataBoundItems="true" runat="server" CssClass="form-control">
                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">البلد المصدر</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Utilisation</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="DropDownList_Usage" ValidationGroup="AddImportOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:DropDownList ID="DropDownList_Usage" AppendDataBoundItems="true" runat="server" CssClass="form-control">
                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">الاستعمال</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">N° Facture pro forma</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_ProformaInvoiceNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_ProformaInvoiceNumber" ValidationExpression="[0-9]+">
                        <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_ProformaInvoiceNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم الفاتورة الأولية</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">N° Facture définitive</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_FinalInvoiceNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_FinalInvoiceNumber" ValidationExpression="[0-9]+">
                                 <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_FinalInvoiceNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم الفاتورة النهائية</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Quantité (T)</label>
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
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Montant de la facture ($ ou €)</label>
                                            <div class="col-md-6">
                                                <div class="input-group" style="text-align: left">
                                                    <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_InvoiceAmount" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                    </asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                        ControlToValidate="TextBox_InvoiceAmount" SetFocusOnError="true" ValidationExpression="\d+(\,\d+)?">
                        <i class="fa fa-warning tooltips"></i> Entrez un décimal valide (exp: 14,123)
                                                    </asp:RegularExpressionValidator>
                                                    <asp:TextBox ID="TextBox_InvoiceAmount" runat="server" CssClass="form-control"></asp:TextBox>
                                                    <span class="input-group-btn" style="width: 40%">
                                                        <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" InitialValue="-1" ControlToValidate="DropDownList_Devise" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                        </asp:RequiredFieldValidator>
                                                        <asp:DropDownList ID="DropDownList_Devise" runat="server" AppendDataBoundItems="true" CssClass="form-control">
                                                            <asp:ListItem Selected="True" Value="-1">--Devise | العملة--</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </span>
                                                </div>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">مبلغ الفاتورة ($ أو €)</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Date</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_Date" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                                                    <asp:TextBox ID="TextBox_Date" runat="server" CssClass="form-control"></asp:TextBox>
                                                    <span class="input-group-btn">
                                                        <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                                                    </span>
                                                </div>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">التاريخ</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">N° Avis permanent MICEVN</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_NPermanentMICEVNNotice" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_NPermanentMICEVNNotice" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم الرأي التقني الدائم</label>
                                        </div>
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