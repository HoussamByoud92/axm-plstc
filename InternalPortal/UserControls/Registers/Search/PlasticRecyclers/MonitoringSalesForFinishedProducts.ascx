<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MonitoringSalesForFinishedProducts.ascx.cs" Inherits="InternalPortal.UserControls.Registers.Search.PlasticRecyclers.MonitoringSalesForFinishedProducts" %>


<asp:UpdatePanel ID="UpdatePanel_Global" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
    <Triggers>
    </Triggers>
    <ContentTemplate>
        <style>
            .AddIcone {
                background: url(../assets/global/img/accordion-plusminus.png) no-repeat !important;
                background-position: right -19px;
                margin-right: 15px;
            }
        </style>
        <asp:GridView runat="server" ID="GridView_Declarations" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
            CssClass="table table-striped table-bordered table-advance table-hover" OnRowCommand="GridView_Declarations_RowCommand" DataKeyNames="Id" BackColor="White" AllowPaging="true">
            <Columns>
                <asp:TemplateField HeaderText="Type de produit fini vendu | نوع المنتوج النهائي المبيع" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Product.CompoundName") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Client | الزبون" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Client.Name") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Activité de client |  نشاط الزبون" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Client.Activity") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° Reçu de commande | رقم وصل الطلبية" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("OrderReceiptNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° Facture | رقم الفاتورة" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("InvoiceNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° Reçu de livraison | رقم وصل التسليم" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("DeliveryReceiptNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Date de vente | تاريخ البيع" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("SaleDate", "{0:d}") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Référence | المرجع" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Reference") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Moyen de paiement | سند الأداء" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("PerformanceBondType.CompoundName") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° de moyen de paiement | رقم سند الأداء" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("PerformanceBondNumber") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Date de paiement | تاريخ االأداء" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("PerformanceDate", "{0:d}") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Quantité (T) | الكمية بالطن" ItemStyle-CssClass="removeRightPadding">
                    <ItemTemplate>
                        <%#Eval("Quantity_T_") %>
                    </ItemTemplate>
                </asp:TemplateField>
                
            </Columns>
            <PagerStyle CssClass="pagination-ys" />
        </asp:GridView>
        <div id="collapse_3_3" class="panel-collapse collapse">
            <div class="portlet light bordered">
                <div class="portlet-title">
                    <div class="caption">
                        <span class="caption-subject font-red-sunglo bold uppercase">Ajouter une opération de vente</span>
                    </div>
                    <div class="caption" style="float: right; direction: rtl;">
                        <span class="caption-subject font-red-sunglo bold uppercase">أضف عملية بيع المنتوج النهائي</span>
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
                                   
                                   
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">Type de produit fini vendu</label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="DropDownList_Products" ValidationGroup="AddImportOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red">
                                            <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:DropDownList ID="DropDownList_Products" AppendDataBoundItems="true" runat="server" CssClass="form-control">
                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">نوع المنتوج النهائي المبيع</label>
                                    </div>

                                     <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">Client</label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="DropDownList_Clients" ValidationGroup="AddImportOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red">
                                            <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:DropDownList ID="DropDownList_Clients" AppendDataBoundItems="true" runat="server" CssClass="form-control">
                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">الزبون</label>
                                    </div>
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">N° Reçu de commande</label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_OrderReceiptNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                ControlToValidate="TextBox_OrderReceiptNumber" ValidationExpression="[0-9]+">
                                 <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                                            </asp:RegularExpressionValidator>
                                            <asp:TextBox ID="TextBox_OrderReceiptNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم وصل الطلبية</label>
                                    </div>
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">N° Facture</label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_InvoiceNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                ControlToValidate="TextBox_InvoiceNumber" ValidationExpression="[0-9]+">
                                 <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                                            </asp:RegularExpressionValidator>
                                            <asp:TextBox ID="TextBox_InvoiceNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم الفاتورة</label>
                                    </div>
                                     <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">N° Reçu de livraison</label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_DeliveryReceiptNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                ControlToValidate="TextBox_DeliveryReceiptNumber" ValidationExpression="[0-9]+">
                                 <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                                            </asp:RegularExpressionValidator>
                                            <asp:TextBox ID="TextBox_DeliveryReceiptNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم وصل التسليم</label>
                                    </div>
                                     <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">Date de vente</label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" SetFocusOnError="true" ValidationGroup="AddImportOperation" Display="Dynamic" ControlToValidate="TextBox_SaleDate" ForeColor="Red">
                                            <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                                                <asp:TextBox ID="TextBox_SaleDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                <span class="input-group-btn">
                                                    <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                                                </span>
                                            </div>
                                        </div>
                                        <label class="col-md-2 control-label" style="direction: rtl; float: left">تاريخ البيع</label>
                                    </div>
                                     <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">Référence</label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_Reference" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                ControlToValidate="TextBox_Reference" ValidationExpression="[a-zA-Z0-9]+">
                                 <i class="fa fa-warning tooltips"></i> Chiffres et lettres uniquement !
                                            </asp:RegularExpressionValidator>
                                            <asp:TextBox ID="TextBox_Reference" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">المرجع</label>
                                    </div>
                                    
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">Moyen de paiment</label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="DropDownList_PerformanceBondType" ValidationGroup="AddImportOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red">
                                            <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:DropDownList ID="DropDownList_PerformanceBondType" AppendDataBoundItems="true" runat="server" CssClass="form-control">
                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">سند الأداء</label>
                                    </div>
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">N° de moyen de paiement</label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ControlToValidate="TextBox_PerformanceBondNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                ControlToValidate="TextBox_PerformanceBondNumber" ValidationExpression="[0-9]+">
                                 <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                                            </asp:RegularExpressionValidator>
                                            <asp:TextBox ID="TextBox_PerformanceBondNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">رقم سند الأداء</label>
                                    </div>
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">Date de paiement</label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator ID="RFV_PerformanceDate" runat="server" SetFocusOnError="true" ValidationGroup="AddImportOperation" Display="Dynamic" ControlToValidate="TextBox_PerformanceDate" ForeColor="Red">
                                            <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                                                <asp:TextBox ID="TextBox_PerformanceDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                <span class="input-group-btn">
                                                    <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                                                </span>
                                            </div>
                                        </div>
                                        <label class="col-md-2 control-label" style="direction: rtl; float: left">تاريخ االأداء</label>
                                    </div>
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
                                    <div class="form-group last">
                                    </div>
                                </div>
                                <div class="form-actions left">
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

            function ShowModalAddUpdateType() {

                $('#ModalAddUpdateType').collapse();
                return false;
            }

            function ShowConfirmModal() {
                $('#ModalConfirmDelete').modal();
                return false;
            }

        </script>
    </ContentTemplate>
</asp:UpdatePanel>
