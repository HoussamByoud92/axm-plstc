<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SaleOperations.ascx.cs" Inherits="DeclarantPortal.UserControls.SaleOperations" %>
<asp:UpdatePanel ID="UpdatePanel_Global" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False">
    <Triggers>
        <asp:PostBackTrigger ControlID="LinkButton_Save" />
        <asp:PostBackTrigger ControlID="DropDownList_Year" />
        <asp:PostBackTrigger ControlID="DropDownList_Operator" />
        <asp:PostBackTrigger ControlID="LinkButton_ConfirmDelete" />
    </Triggers>
    <ContentTemplate>
        <style>
            .AddIcone {
                background: url(../assets/global/img/accordion-plusminus.png) no-repeat !important;
                background-position: right -19px;
                margin-right: 15px;
            }
        </style>
        <div class="note note-info" style="background-color: #d9eaf445;">
            <div class="row">
                <div class="col-md-12">
                    <div class="row">
                        <div class="col-md-6">
                            <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                            <asp:DropDownList runat="server" ID="DropDownList_Year" placeholder="Années" OnSelectedIndexChanged="DropDownList_Year_SelectedIndexChanged" AutoPostBack="True" CssClass="form-control" meta:resourcekey="DropDownList_YearResource1">
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-5">
                            <asp:DropDownList runat="server" ID="DropDownList_Operator" placeholder="Déclarations" OnSelectedIndexChanged="DropDownList_Operator_SelectedIndexChanged" AutoPostBack="True" AppendDataBoundItems="True" CssClass="form-control" meta:resourcekey="DropDownList_OperatorResource1">
                                <asp:ListItem Value="-1" meta:resourcekey="ListItemResource1">--Déclaration concerné | التصريح المعني--</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="clearfix">
                            <asp:LinkButton ID="LinkButton_Search" Visible="False" runat="server" ToolTip="Rechercher | بحث" CssClass="btn btn-icon-only grey-cascade" meta:resourcekey="LinkButton_SearchResource1">
                         <i class="fa fa-search"></i>                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <br />
        <asp:GridView runat="server" ID="GridView_Declarations" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض"
            CssClass="table table-striped table-bordered table-advance table-hover" OnRowCommand="GridView_Declarations_RowCommand" DataKeyNames="Id" BackColor="White" AllowPaging="True" meta:resourcekey="GridView_DeclarationsResource1">
            <Columns>
                <asp:TemplateField HeaderText="Désignation de sac | تسمية الكيس الصناعي" meta:resourcekey="TemplateFieldResource1" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("PBagDesignation") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ICE du client | رقم التعريف الموحد للزبون" meta:resourcekey="TemplateFieldResource2" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("Client.UnifiedSupplierIdentificationNumber") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Client | الزبون" meta:resourcekey="TemplateFieldResource3" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("Client.Name") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Activité du Client |  نشاط الزبون" meta:resourcekey="TemplateFieldResource4" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("Client.Activity") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Utilisation finale | الاستعمال" meta:resourcekey="TemplateFieldResource5" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("Usage.CompoundName") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° de lot | رقم الدفعة" meta:resourcekey="TemplateFieldResource6" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("LotNumber") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° de bon de commande | رقم وصل الطلبية" meta:resourcekey="TemplateFieldResource7" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("OrderReceiptNumber") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Quantité (T) | الكمية بالطن" meta:resourcekey="TemplateFieldResource8" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("Quantity") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° de la facture | رقم الفاتورة" meta:resourcekey="TemplateFieldResource9" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("InvoiceNumber") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° de bon de livraison | رقم وصل التسليم" meta:resourcekey="TemplateFieldResource10" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("DeliveryReceiptNumber") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Date de vente | تاريخ البيع" meta:resourcekey="TemplateFieldResource11" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("SaleDate") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Justificatif de paiement | سند الأداء" meta:resourcekey="TemplateFieldResource12" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("PerformanceBondType.Name") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° Justificatif de paiement | رقم سند الأداء" meta:resourcekey="TemplateFieldResource13" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("PerformanceBondNumber") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Date de paiement réalisée | تاريخ الأداء" meta:resourcekey="TemplateFieldResource14" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <%#Eval("PerformanceDate") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Actions | إجراءات" meta:resourcekey="TemplateFieldResource15" HeaderStyle-CssClass="text-center">
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton_UpdateLigne" runat="server" ToolTip="Modifier l'opération de vente | تغيير عملية البيع" CssClass="btn btn-xs yellow" CommandName="UpdateLigne" CommandArgument='<%# Eval("Id") %>' meta:resourcekey="LinkButton_UpdateLigneResource1">
                     <i class="fa fa-edit"></i>
                        </asp:LinkButton>
                        <asp:LinkButton ID="LinkButton_DeleteLigne" runat="server" ToolTip="Supprimer l'opération de vente | إحذف عملية البيع" CssClass="btn btn-xs red" CommandName="DeleteLigne" CommandArgument='<%# Eval("Id") %>' meta:resourcekey="LinkButton_DeleteLigneResource1">
                     <i class="fa fa-trash"></i>
                        </asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Right" />
                </asp:TemplateField>
            </Columns>
            <EmptyDataRowStyle HorizontalAlign="Center" />
            <PagerStyle CssClass="pagination-ys" />
        </asp:GridView>
        <div style="margin-top: 20px; margin-bottom: 20px">
            <asp:LinkButton ID="LinkButton_AddNew" Visible="False" OnClick="LinkButton_AddNew_Click" CausesValidation="False" runat="server" CssClass="btn blue" meta:resourcekey="LinkButton_AddNewResource1">
           <i class="fa fa-plus"></i>Ajouter une opération de vente | أضف عملية بيع منجزة
            </asp:LinkButton>
        </div>

        <div id="ModalTest" class="modal fade" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog modal-lg" style="width: 80%">
                <asp:UpdatePanel ID="UpdatePanel_AddClient" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="LinkButton_SaveClient" />
                        <asp:AsyncPostBackTrigger ControlID="DropDownList_ClientICE" />
                    </Triggers>
                    <ContentTemplate>
                        <div class="modal-content">
                            <div class="modal-body" style="height: 80%">
                                <asp:HiddenField runat="server" ID="HiddenField_CodeDeclarationToUpdate" />
                                <div class="row">
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal300" runat="server" Text="Désignation e des sacs industriels" meta:resourcekey="Literal300Resource"></asp:Literal></label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_PBagDesignation" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource1">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:TextBox ID="TextBox_PBagDesignation" runat="server" CssClass="form-control" meta:resourcekey="TextBox_PBagDesignationResource1"></asp:TextBox>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal4" runat="server" Text="تسمية الكيس الصناعي" meta:resourcekey="Literal4Resource"></asp:Literal></label>
                                    </div>
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal500" runat="server" Text="ICE du client" meta:resourcekey="Literal500Resource"></asp:Literal></label>
                                        <div class="col-md-6">
                                            <div class="input-group">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="DropDownList_ClientICE" ValidationGroup="AddOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource2">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:DropDownList ID="DropDownList_ClientICE" AutoPostBack="True" OnSelectedIndexChanged="DropDownList_ClientICE_SelectedIndexChanged" AppendDataBoundItems="True" runat="server" CssClass="form-control" meta:resourcekey="DropDownList_ClientICEResource1">
                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource2"></asp:ListItem>
                                                </asp:DropDownList>
                                                <div class="input-group-btn">
                                                    <asp:LinkButton runat="server" class="btn red-pink" OnClientClick=" $('#AddClientModal').modal(); return false;" ToolTip="Ajouter un élément si il n'existe pas dans la liste | أضف عنصرًا إذا لم يكن موجودًا في القائمة" meta:resourcekey="LinkButtonResource1">
                                                 <i class="fa fa-plus"></i>
                                                    </asp:LinkButton>
                                                </div>
                                            </div>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal60" runat="server" Text="رقم التعريف الموحد للزبون" meta:resourcekey="Literal60Resource"></asp:Literal></label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal70" runat="server" Text="Client" meta:resourcekey="Literal70Resource"></asp:Literal></label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_ClientName" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource3">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:TextBox ID="TextBox_ClientName" ReadOnly="True" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ClientNameResource1"></asp:TextBox>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal80" runat="server" Text="الزبون" meta:resourcekey="Literal80Resource"></asp:Literal></label>
                                    </div>
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal90" runat="server" Text="Activité du Client" meta:resourcekey="Literal90Resource"></asp:Literal></label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_ClientActivity" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource4">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:TextBox ID="TextBox_ClientActivity" ReadOnly="True" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ClientActivityResource1"></asp:TextBox>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal100" runat="server" Text="نشاط الزبون" meta:resourcekey="Literal100Resource"></asp:Literal></label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal110" runat="server" Text="Utilisation finale" meta:resourcekey="Literal110Resource"></asp:Literal></label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="DropDownList_Usage" ValidationGroup="AddOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource5">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:DropDownList ID="DropDownList_Usage" AppendDataBoundItems="True" runat="server" CssClass="form-control" meta:resourcekey="DropDownList_UsageResource1">
                                                <asp:ListItem Value="-1" Text="----" meta:resourcekey="ListItemResource3"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal120" runat="server" Text="الاستعمال" meta:resourcekey="Literal120Resource"></asp:Literal></label>
                                    </div>
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal130" runat="server" Text="N° de bon de commande" meta:resourcekey="Literal130Resource"></asp:Literal></label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_OrderReceiptNumber" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource6">
                                        <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="AddOperation" Display="Dynamic"
                                                ControlToValidate="TextBox_OrderReceiptNumber" ValidationExpression="[0-9]+" meta:resourcekey="RegularExpressionValidatorResource1">
                                                <i class="fa fa-warning tooltips"></i>
                                                <asp:Literal ID="Literal140" runat="server" Text="Chiffres uniquement ! | أرقام فقط!" meta:resourcekey="Literal140Resource"></asp:Literal>
                                            </asp:RegularExpressionValidator>
                                            <asp:TextBox ID="TextBox_OrderReceiptNumber" runat="server" CssClass="form-control" meta:resourcekey="TextBox_OrderReceiptNumberResource1"></asp:TextBox>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal150" runat="server" Text="رقم وصل الطلبية" meta:resourcekey="Literal150Resource"></asp:Literal></label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal160" runat="server" Text="Quantité (T)" meta:resourcekey="Literal160Resource"></asp:Literal></label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_Quantity" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource7">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddOperation" Display="Dynamic"
                                                ControlToValidate="TextBox_Quantity" SetFocusOnError="True" ValidationExpression="\d+(\,\d+)?" meta:resourcekey="RegularExpressionValidatorResource2">
                                                <i class="fa fa-warning tooltips"></i>
                                                <asp:Literal ID="Literal170" runat="server" Text="Entrez un décimal valide (exp: 14,123) | أدخل رقمًا عشريًا صالحًا (exp: 14.123)" meta:resourcekey="Literal17Resource"></asp:Literal>
                                            </asp:RegularExpressionValidator>
                                            <div class="input-icon input-icon-md right">
                                                <i style="margin-top: 5px;">T</i>
                                                <asp:TextBox ID="TextBox_Quantity" runat="server" CssClass="form-control" meta:resourcekey="TextBox_QuantityResource1"></asp:TextBox>
                                            </div>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal18" runat="server" Text="الكمية بالطن" meta:resourcekey="Literal18Resource"></asp:Literal></label>
                                    </div>
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal19" runat="server" Text="N° de la facture" meta:resourcekey="Literal19Resource"></asp:Literal></label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_InvoiceNumber" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource8">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="AddOperation" Display="Dynamic"
                                                ControlToValidate="TextBox_InvoiceNumber" ValidationExpression="[0-9]+" meta:resourcekey="RegularExpressionValidatorResource3">
                                                <i class="fa fa-warning tooltips"></i>
                                                <asp:Literal ID="Literal20" runat="server" Text="Chiffres uniquement ! | أرقام فقط!" meta:resourcekey="Literal20Resource"></asp:Literal>
                                            </asp:RegularExpressionValidator>
                                            <asp:TextBox ID="TextBox_InvoiceNumber" runat="server" CssClass="form-control" meta:resourcekey="TextBox_InvoiceNumberResource1"></asp:TextBox>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal21" runat="server" Text="رقم الفاتورة" meta:resourcekey="Literal21Resource"></asp:Literal></label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal22" runat="server" Text="N° de bon de livraison" meta:resourcekey="Literal22Resource"></asp:Literal></label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_DeliveryReceiptNumber" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource9">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="AddOperation" Display="Dynamic"
                                                ControlToValidate="TextBox_DeliveryReceiptNumber" ValidationExpression="[0-9]+" meta:resourcekey="RegularExpressionValidatorResource4">
                                        <i class="fa fa-warning tooltips"></i> Chiffres uniquement ! | أرقام فقط!
                                            </asp:RegularExpressionValidator>
                                            <asp:TextBox ID="TextBox_DeliveryReceiptNumber" runat="server" CssClass="form-control" meta:resourcekey="TextBox_DeliveryReceiptNumberResource1"></asp:TextBox>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal23" runat="server" Text="رقم وصل التسليم" meta:resourcekey="Literal23Resource"></asp:Literal></label>
                                    </div>
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal24" runat="server" Text="Date de vente" meta:resourcekey="Literal24Resource"></asp:Literal></label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_SaleDate" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource10">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                                                <asp:TextBox ID="TextBox_SaleDate" runat="server" CssClass="form-control" meta:resourcekey="TextBox_SaleDateResource1"></asp:TextBox>
                                                <span class="input-group-btn">
                                                    <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                                                </span>
                                            </div>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal25" runat="server" Text="تاريخ البيع" meta:resourcekey="Literal25Resource"></asp:Literal></label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal26" runat="server" Text="Justificatif de paiement" meta:resourcekey="Literal26Resource"></asp:Literal>
                                        </label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="DropDownList_PerformanceBondType" ValidationGroup="AddOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource11">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:DropDownList ID="DropDownList_PerformanceBondType" AppendDataBoundItems="True" runat="server" CssClass="form-control" meta:resourcekey="DropDownList_PerformanceBondTypeResource1">
                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource4"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal27" runat="server" Text="سند الأداء" meta:resourcekey="Literal27Resource"></asp:Literal></label>
                                    </div>
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal28" runat="server" Text="N° Justificatif de paiement" meta:resourcekey="Literal28Resource"></asp:Literal></label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_PerformanceBondNumber" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource12">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="AddOperation" Display="Dynamic"
                                                ControlToValidate="TextBox_PerformanceBondNumber" ValidationExpression="[0-9]+" meta:resourcekey="RegularExpressionValidatorResource5">
                                                <i class="fa fa-warning tooltips"></i>
                                                <asp:Literal ID="Literal29" runat="server" Text="Chiffres uniquement ! | أرقام فقط!" meta:resourcekey="Literal29Resource"></asp:Literal>
                                            </asp:RegularExpressionValidator>
                                            <asp:TextBox ID="TextBox_PerformanceBondNumber" runat="server" CssClass="form-control" meta:resourcekey="TextBox_PerformanceBondNumberResource1"></asp:TextBox>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal30" runat="server" Text="رقم سند الأداء" meta:resourcekey="Literal30Resource"></asp:Literal></label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal31" runat="server" Text="Date de paiement réalisé" meta:resourcekey="Literal31Resource"></asp:Literal></label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_PerformanceDate" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource13">
                                   <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                                                <asp:TextBox ID="TextBox_PerformanceDate" runat="server" CssClass="form-control" meta:resourcekey="TextBox_PerformanceDateResource1"></asp:TextBox>
                                                <span class="input-group-btn">
                                                    <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                                                </span>
                                            </div>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal32" runat="server" Text="تاريخ الأداء" meta:resourcekey="Literal32Resource"></asp:Literal></label>
                                    </div>
                                    <div class="form-group col-md-6">
                                        <label class="col-md-3 control-label">
                                            <asp:Literal ID="Literal33" runat="server" Text="Numéro de lot" meta:resourcekey="Literal33Resource"></asp:Literal></label>
                                        <div class="col-md-6">
                                            <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_LotNumber" ValidationGroup="AddOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource14">
                                                     <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:TextBox ID="TextBox_LotNumber" runat="server" CssClass="form-control" meta:resourcekey="TextBox_LotNumberResource1"></asp:TextBox>
                                        </div>
                                        <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                            <asp:Literal ID="Literal34" runat="server" Text="رقم الدفعة" meta:resourcekey="Literal34Resource"></asp:Literal></label>
                                    </div>
                                </div>
                                <div class="form-group last">
                                </div>
                            </div>
                             <div class="modal-footer">
                                <div class="row">
                                    <div class="col-md-offset-3 col-md-9">
                                        <asp:LinkButton ID="LinkButton_Save" runat="server" ValidationGroup="AddOperation" OnClick="LinkButton_Save_Click" CssClass="btn green" meta:resourcekey="LinkButton_SaveResource1">
                                 <i class="fa fa-save"></i> Sauvegarder | حفظ
                                        </asp:LinkButton>
                                        <asp:LinkButton runat="server" CssClass="btn default" data-dismiss="modal" meta:resourcekey="LinkButtonResource2">Annuler  </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                        </div>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>

        <div id="AddClientModal" class="modal fade" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog" style="width: 60%">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                        <h4 class="modal-title">
                            <span>
                                <asp:Literal ID="Literal35" runat="server" Text="Ajouter le client" meta:resourcekey="Literal35Resource"></asp:Literal></span>
                            <span style="direction: rtl; float: right">
                                <asp:Literal ID="Literal36" runat="server" Text="أضف الزبون" meta:resourcekey="Literal36Resource"></asp:Literal></span>
                        </h4>
                    </div>
                    <div class="modal-body" style="height: 350px">
                        <div class="row">
                            <div class="col-md-3"></div>
                            <div class="col-md-6">
                                <asp:CustomValidator ID="CustomValidator_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="True" OnServerValidate="CustomValidator_Uniqueness_ServerValidate" ControlToValidate="TextBox_ICEClient" Display="Dynamic" ValidationGroup="AddClient" meta:resourcekey="CustomValidator_UniquenessResource1">
                                    <i class="fa fa-warning tooltips"></i>
                                    <asp:Literal ID="Literal37" runat="server" Text="Ce client existe déjà dans la liste, l'ICE du client doit être unique | هذا الزبون موجود بمسبقا بالقائمة، يجب أن يكون رقم التعريف الموحد للزبون غير مكرر" meta:resourcekey="Literal37Resource"></asp:Literal>

                                </asp:CustomValidator>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-md-12">
                                <label class="col-md-3 control-label">
                                    <asp:Literal ID="Literal38" runat="server" Text="ICE du client" meta:resourcekey="Literal38Resource"></asp:Literal>
                                </label>
                                <div class="col-md-6">
                                    <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_ICEClient" ValidationGroup="AddClient" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource15">
                                                            <i class="fa fa-warning tooltips"></i>
                                    </asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="AddClient" Display="Dynamic"
                                        ControlToValidate="TextBox_ICEClient" ValidationExpression="[0-9]+" meta:resourcekey="RegularExpressionValidatorResource6">
                                        <i class="fa fa-warning tooltips"></i>
                                        <asp:Literal ID="Literal39" runat="server" Text="Chiffres uniquement ! | أرقام فقط!" meta:resourcekey="Literal39Resource"></asp:Literal>
                                    </asp:RegularExpressionValidator>
                                    <asp:TextBox ID="TextBox_ICEClient" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ICEClientResource1"></asp:TextBox>
                                </div>
                                <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                    <asp:Literal ID="Literal40" runat="server" Text="رقم التعريف الموحد للزبون" meta:resourcekey="Literal40Resource"></asp:Literal></label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-md-12">
                                <label class="col-md-3 control-label">
                                    <asp:Literal ID="Literal41" runat="server" Text="Nom du client" meta:resourcekey="Literal41Resource"></asp:Literal>
                                </label>
                                <div class="col-md-6">
                                    <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_ClientNameAdd" ValidationGroup="AddClient" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource16">
                                                            <i class="fa fa-warning tooltips"></i>
                                    </asp:RequiredFieldValidator>
                                    <asp:TextBox ID="TextBox_ClientNameAdd" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ClientNameAddResource1"></asp:TextBox>
                                </div>
                                <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                    <asp:Literal ID="Literal42" runat="server" Text="الزبون" meta:resourcekey="Literal42Resource"></asp:Literal></label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-md-12">
                                <label class="col-md-3 control-label">
                                    <asp:Literal ID="Literal43" runat="server" Text="Activité du client" meta:resourcekey="Literal43Resource"></asp:Literal>
                                </label>
                                <div class="col-md-6">
                                    <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_ICEClient" ValidationGroup="AddClient" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource17">
                                                            <i class="fa fa-warning tooltips"></i>
                                    </asp:RequiredFieldValidator>
                                    <asp:TextBox ID="TextBox_ClientActivityAdd" TextMode="MultiLine" Rows="3" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ClientActivityAddResource1"></asp:TextBox>
                                </div>
                                <label class="col-md-3 control-label" style="direction: rtl; text-align: left">
                                    <asp:Literal ID="Literal44" runat="server" Text="نشاط الزبون" meta:resourcekey="Literal44Resource"></asp:Literal></label>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" data-dismiss="modal" class="btn default">
                            <asp:Literal ID="Literal45" runat="server" Text="Annuler | إلغاء" meta:resourcekey="Literal45Resource"></asp:Literal></button>
                        <asp:LinkButton ID="LinkButton_SaveClient" Text="Sauvegarder | نعم" ValidationGroup="AddClient" OnClick="LinkButton_SaveClient_Click" runat="server" CssClass="btn green" meta:resourcekey="LinkButton_SaveClientResource1"></asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>

        <div id="ModalConfirmDelete" class="modal fade" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                        <h4 class="modal-title">
                            <span>
                                <asp:Literal ID="Literal46" runat="server" Text="Confirmer la suppression" meta:resourcekey="Literal46Resource"></asp:Literal></span>
                            <span style="direction: rtl; float: right">
                                <asp:Literal ID="Literal47" runat="server" Text="تأكيد الحذف" meta:resourcekey="Literal47Resource"></asp:Literal></span>
                        </h4>
                    </div>
                    <div class="modal-body" style="height: 150px">
                        <asp:HiddenField runat="server" ID="HiddenField_CodeDeclarationTypeToDelete" />
                        <div class="row">
                            <div class="col-md-12">
                                <h3>
                                    <asp:Literal ID="Literal48" runat="server" Text="Etes-vous sûr de vouloir supprimer l'opération?" meta:resourcekey="Literal48Resource"></asp:Literal>
                                    <span style="direction: rtl; float: right">
                                        <asp:Literal ID="Literal49" runat="server" Text=" هل أنت متأكد أنك تريد حذف عملية البيع ؟" meta:resourcekey="Literal49Resource"></asp:Literal>

                                    </span></h3>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" data-dismiss="modal" class="btn default">
                            <asp:Literal ID="Literal50" runat="server" Text="Annuler | إلغاء" meta:resourcekey="Literal50Resource"></asp:Literal></button>
                        <asp:LinkButton ID="LinkButton_ConfirmDelete" runat="server" CssClass="btn green" OnClick="LinkButton_ConfirmDelete_Click" meta:resourcekey="LinkButton_ConfirmDeleteResource1">Oui | نعم</asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>
        <script>
            function ShowAddUpdateModal() {
                $('#ModalTest').modal();
               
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

            function ShowAddClientModal() {
                $('#AddClientModal').modal();
                return false;
            }

        </script>
    </ContentTemplate>
</asp:UpdatePanel>
