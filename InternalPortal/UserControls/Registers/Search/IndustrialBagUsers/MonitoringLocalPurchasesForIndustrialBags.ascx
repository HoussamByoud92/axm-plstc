<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MonitoringLocalPurchasesForIndustrialBags.ascx.cs" Inherits="InternalPortal.UserControls.Registers.Search.IndustrialBagUsers.MonitoringLocalPurchasesForIndustrialBags" %>
<asp:UpdatePanel ID="UpdatePanel_Global" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
    <Triggers>
        <%--<asp:PostBackTrigger ControlID="LinkButton_Save" />--%>
    </Triggers>
    <ContentTemplate>
        <asp:GridView runat="server" ID="GridView_Declarations" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
            CssClass="table table-striped table-bordered table-advance table-hover" OnRowCommand="GridView_Declarations_RowCommand" DataKeyNames="Id" BackColor="White" AllowPaging="true">
            <Columns>
                <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Désignation de sac | تسمية الكيس الصناعي">
                    <ItemTemplate>
                        <%#Eval("PBagDesignation") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Utilisation finale | الاستعمال" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Usage") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ICE du client | رقم التعريف الموحد للزبون" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Client.UnifiedSupplierIdentificationNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Client | الزبون" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Client.Name") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Activité du Client |  نشاط الزبون" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Client.Activity") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° de lot | رقم الدفعة" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("LotNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° de la facture | رقم الفاتورة" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("InvoiceNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° de bon de commande | رقم وصل الطلبية" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("OrderReceiptNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° de bon de livraison | رقم وصل التسليم" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("DeliveryReceiptNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Date d'achat | تاريخ الشراء" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("PurchaseDate") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Quantité (Kg) | الكمية بالكيلوغرام" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Quantity_Kg_") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Justificatif de paiement | سند الأداء" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("PerformanceBondType.Name") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° Justificatif de paiement | رقم سند الأداء" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("PerformanceBondNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Date de paiement réalisée | تاريخ الأداء" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("PerformanceDate") %>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <PagerStyle CssClass="pagination-ys" />
        </asp:GridView>
        <div id="collapse_3_3" class="panel-collapse collapse">
            <div class="portlet light bordered">
                <div class="portlet-title">
                    <div class="caption">
                        <span class="caption-subject font-red-sunglo bold uppercase">Ajouter une opération d'achat</span>
                    </div>
                    <div class="caption" style="float: right; direction: rtl;">
                        <span class="caption-subject font-red-sunglo bold uppercase">أضف عملية شراء منجزة</span>
                    </div>
                </div>
                <div class="portlet-body form">
                    <asp:UpdatePanel ID="UpdatePanel_AddClient" runat="server" UpdateMode="Conditional">
                        <Triggers>
                            <%--<asp:AsyncPostBackTrigger ControlID="LinkButton_SaveClient" />
                            <asp:AsyncPostBackTrigger ControlID="DropDownList_ClientICE" />--%>
                        </Triggers>
                        <ContentTemplate>
                            <div class="form-horizontal">
                                <div class="form-body">
                                    <asp:HiddenField runat="server" ID="HiddenField_CodeDeclarationToUpdate" />
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Désignation e des sacs industriels</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_PBagDesignation" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_PBagDesignation" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">تسمية الكيس الصناعي</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Utilisation finale</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_Usage" ValidationGroup="AddOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red">
                                                    <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox runat="server" ID="TextBox_Usage" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">الاستعمال</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">ICE du client</label>
                                            <div class="col-md-6">
                                                <div class="input-group">
                                                    <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="DropDownList_ClientICE" ValidationGroup="AddOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red">
                                                         <i class="fa fa-warning tooltips"></i>
                                                    </asp:RequiredFieldValidator>
                                                    <asp:DropDownList ID="DropDownList_ClientICE" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_ClientICE_SelectedIndexChanged" AppendDataBoundItems="true" runat="server" CssClass="form-control">
                                                        <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <div class="input-group-btn">
                                                        <asp:LinkButton runat="server" class="btn red-pink" OnClientClick=" $('#AddClientModal').modal(); return false;" ToolTip="Ajouter un élément si il n'existe pas dans la liste | أضف عنصرًا إذا لم يكن موجودًا في القائمة">
                                                             <i class="fa fa-plus"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم التعريف الموحد للزبون</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Client</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_ClientName" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_ClientName" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">الزبون</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Activité du Client</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_ClientActivity" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_ClientActivity" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">نشاط الزبون</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">N° de la facture</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_InvoiceNumber" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_InvoiceNumber" ValidationExpression="[0-9]+">
                                        <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_InvoiceNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم الفاتورة</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">N° de bon de commande</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_OrderReceiptNumber" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_OrderReceiptNumber" ValidationExpression="[0-9]+">
                                        <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_OrderReceiptNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم وصل الطلبية</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">N° de bon de livraison</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_DeliveryReceiptNumber" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_DeliveryReceiptNumber" ValidationExpression="[0-9]+">
                                        <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_DeliveryReceiptNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم وصل التسليم</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Date d'achat</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_SaleDate" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                                                    <asp:TextBox ID="TextBox_SaleDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                    <span class="input-group-btn">
                                                        <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                                                    </span>
                                                </div>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">تاريخ الشراء</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Quantité (Kg)</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_Quantity" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_Quantity" SetFocusOnError="true" ValidationExpression="\d+(\,\d+)?">
                        <i class="fa fa-warning tooltips"></i> Entrez un décimal valide (exp: 14,123)
                                                </asp:RegularExpressionValidator>
                                                <div class="input-icon input-icon-md right">
                                                    <i style="margin-top: 5px;">Kg</i>
                                                    <asp:TextBox ID="TextBox_Quantity" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">الكمية بالكيلوغرام</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Justificatif de paiement </label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="DropDownList_PerformanceBondType" ValidationGroup="AddOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red">
                                                     <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:DropDownList ID="DropDownList_PerformanceBondType" AppendDataBoundItems="true" runat="server" CssClass="form-control">
                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">سند الأداء</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">N° Justificatif de paiement</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_PerformanceBondNumber" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red">
                                                     <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_PerformanceBondNumber" ValidationExpression="[0-9]+">
                                                    <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_PerformanceBondNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم سند الأداء</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Date de paiement</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_PerformanceDate" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red">
                                                     <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                                                    <asp:TextBox ID="TextBox_PerformanceDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                    <span class="input-group-btn">
                                                        <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                                                    </span>
                                                </div>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">تاريخ الأداء</label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label">Numéro de lot</label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_LotNumber" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red">
                                                     <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_LotNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم الدفعة</label>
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
