<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ConImportOperations.ascx.cs" Inherits="DeclarantPortal.UserControls.ConImportOperations" %>
<asp:UpdatePanel ID="UpdatePanel_Global" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False">
    <Triggers>        <asp:PostBackTrigger ControlID="LinkButton_Save" />
        <asp:PostBackTrigger ControlID="DropDownList_Year" />
        <asp:PostBackTrigger ControlID="DropDownList_Operator" />
        <asp:PostBackTrigger ControlID="LinkButton_ConfirmDelete" />
    </Triggers>
    <ContentTemplate>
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
                            <asp:LinkButton ID="LinkButton_Search" Visible="False" runat="server" ToolTip="Rechercher | بحث" CssClass="btn btn-icon-only grey-cascade" meta:resourcekey="LinkButton_SearchResource1">
                         <i class="fa fa-search"></i>
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <br />
        <asp:GridView runat="server" ID="GridView_Declarations" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض"
            CssClass="table table-striped table-bordered table-advance table-hover" OnRowCommand="GridView_Declarations_RowCommand" DataKeyNames="Id" BackColor="White" AllowPaging="True" meta:resourcekey="GridView_DeclarationsResource1">
            <Columns>
                <asp:TemplateField HeaderText="N° DUM | رقم السجل الجمركي" meta:resourcekey="TemplateFieldResource1">
                    <ItemTemplate>
                        <%#Eval("CustomsRegistryNumber") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° Titre | رقم رخصة الإستيراد" meta:resourcekey="TemplateFieldResource2">
                    <ItemTemplate>
                        <%#Eval("ImportLicenseNumber") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° lot | رقم الشحنة" meta:resourcekey="TemplateFieldResource3">
                    <ItemTemplate>
                        <%#Eval("DeliveryNumber") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Fournisseur | المزود" meta:resourcekey="TemplateFieldResource4">
                    <ItemTemplate>
                        <%#Eval("Supplier") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Marque | الماركة" meta:resourcekey="TemplateFieldResource5">
                    <ItemTemplate>
                        <%#Eval("Mark") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Référence | المرجع" meta:resourcekey="TemplateFieldResource6">
                    <ItemTemplate>
                        <%#Eval("Reference") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Pays d'importation | البلد المصدر" meta:resourcekey="TemplateFieldResource7">
                    <ItemTemplate>
                        <%#Eval("Country.Name") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Utilisation | الاستعمال" meta:resourcekey="TemplateFieldResource8">
                    <ItemTemplate>
                        <%#Eval("Usage.CompoundName") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° Facture pro forma | رقم الفاتورة الأولية" meta:resourcekey="TemplateFieldResource9">
                    <ItemTemplate>
                        <%#Eval("ProformaInvoiceNumber") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° Facture définitive | رقم الفاتورة النهائية" meta:resourcekey="TemplateFieldResource10">
                    <ItemTemplate>
                        <%#Eval("FinalInvoiceNumber") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Quantité (T) | الكمية بالطن" meta:resourcekey="TemplateFieldResource11">
                    <ItemTemplate>
                        <%#Eval("Quantity_T_") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Montant de la facture ($ ou €) | مبلغ الفاتورة (الأورو أو الدولار)" meta:resourcekey="TemplateFieldResource12">
                    <ItemTemplate>
                        <%#Eval("InvoiceAmount") %>  <%#Eval("Currency.Name") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Date | التاريخ" meta:resourcekey="TemplateFieldResource13">
                    <ItemTemplate>
                        <%#Eval("Date") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="N° Avis permanent MICEVN | رقم الرأي التقني الدائم" meta:resourcekey="TemplateFieldResource14">
                    <ItemTemplate>
                        <%#Eval("NPermanentMICEVNNotice") %>
                    </ItemTemplate>
                    <ItemStyle CssClass="removeRightPadding" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Actions | إجراءات" meta:resourcekey="TemplateFieldResource15">
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton_UpdateLigne" runat="server" ToolTip="Modifier l'opération | تغيير عملية الإستيراد" CssClass="btn btn-xs yellow" CommandName="UpdateLigne" CommandArgument='<%# Eval("Id") %>' meta:resourcekey="LinkButton_UpdateLigneResource1">
                     <i class="fa fa-edit"></i>
                        </asp:LinkButton>
                        <asp:LinkButton ID="LinkButton_DeleteLigne" runat="server" ToolTip="Supprimer l'opération | إحذف عملية الإستيراد" CssClass="btn btn-xs red" CommandName="DeleteLigne" CommandArgument='<%# Eval("Id") %>' meta:resourcekey="LinkButton_DeleteLigneResource1">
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
            <asp:LinkButton ID="LinkButton_AddNewBagType" Visible="False" OnClick="LinkButton_AddNewBagType_Click" CausesValidation="False" runat="server" CssClass="btn blue" meta:resourcekey="LinkButton_AddNewBagTypeResource1">
           <i class="fa fa-plus"></i>Ajouter une opération d'importation | أضف عملية إستيراد منجزة
            </asp:LinkButton>
        </div>
        <div class="row">
            <div class="col-md-12">
                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
               
                     <div class="row">
            <div class="col-md-12">
                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="clearfix margin-top-10" runat="server" id="DivFr" visible="false" meta:resourcekey="DivFrResource1">
                                <span class="label label-success">NOTE: </span>
                                &nbsp; Si vous n'avez pas encore déclaré votre activité, merci de saisir les données de votre activité <code>
                                    <a href="../ActivityDeclaration/IndustrialPlasticBagsUsers.aspx">ici</a>
                                </code>, avant de procéder au remplissage de registre                        
                            </div>
                             <div class="clearfix margin-top-10" style="float: right; direction: rtl;" runat="server" id="DivAr" visible="false" meta:resourcekey="DivArResource1">
                                <span class="label label-success">هام: </span>                           
                              &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                        إذا لم تعلن عن نشاطك بعد ، يرجى إدخال بيانات نشاطك   <code>
                            <a href="../ActivityDeclaration/IndustrialPlasticBagsUsers.aspx">هنا</a>
                        </code>&nbsp; قبل إكمال التسجيل    
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
                </div>
            </div>
        </div>
       <div id="ModalTest" class="modal fade" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog modal-lg" style="width:80%">
                    <asp:UpdatePanel ID="UpdatePanel_AddClient" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                             <div class="modal-content">
                            <div class="modal-body" style="height: 80%">
                                    <asp:HiddenField runat="server" ID="HiddenField_CodeDeclarationToUpdate" />
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal2" runat="server" Text="" meta:resourcekey="Literal2Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_CustomsRegistryNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource1">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_CustomsRegistryNumber" ValidationExpression="[0-9]+" meta:resourcekey="RegularExpressionValidatorResource1">
                        <i class="fa fa-warning tooltips"></i><asp:Literal ID="Literal3" runat="server" Text="" meta:resourcekey="Literal3Resource"></asp:Literal>
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_CustomsRegistryNumber" runat="server" CssClass="form-control" meta:resourcekey="TextBox_CustomsRegistryNumberResource1"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal4" runat="server" Text="" meta:resourcekey="Literal4Resource"></asp:Literal></label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal5" runat="server" Text="" meta:resourcekey="Literal5Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_ImportLicenseNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource2">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_ImportLicenseNumber" ValidationExpression="[0-9]+" meta:resourcekey="RegularExpressionValidatorResource2">
                        <i class="fa fa-warning tooltips"></i><asp:Literal ID="Literal6" runat="server" Text="" meta:resourcekey="Literal6Resource"></asp:Literal> 
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_ImportLicenseNumber" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ImportLicenseNumberResource1"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal7" runat="server" Text="رقم رخصة الإستيراد" meta:resourcekey="Literal7Resource"></asp:Literal></label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal8" runat="server" Text="N° lot" meta:resourcekey="Literal8Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_DeliveryNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource3">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_DeliveryNumber" ValidationExpression="[0-9]+" meta:resourcekey="RegularExpressionValidatorResource3">
                        <i class="fa fa-warning tooltips"></i> <asp:Literal ID="Literal9" runat="server" Text="Chiffres uniquement | أرقام فقط" meta:resourcekey="Literal9Resource"></asp:Literal>
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_DeliveryNumber" runat="server" CssClass="form-control" meta:resourcekey="TextBox_DeliveryNumberResource1"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal10" runat="server" Text="رقم الشحنة" meta:resourcekey="Literal10Resource"></asp:Literal></label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal11" runat="server" Text="Fournisseur" meta:resourcekey="Literal11Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_Supplier" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource4">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_Supplier" runat="server" CssClass="form-control" meta:resourcekey="TextBox_SupplierResource1"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal12" runat="server" Text="المزود" meta:resourcekey="Literal12Resource"></asp:Literal></label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal13" runat="server" Text="Marque" meta:resourcekey="Literal13Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_Mark" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource5">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_Mark" runat="server" CssClass="form-control" meta:resourcekey="TextBox_MarkResource1"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal14" runat="server" Text="الماركة" meta:resourcekey="Literal14Resource"></asp:Literal></label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal15" runat="server" Text="Référence" meta:resourcekey="Literal15Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_Reference" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource6">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_Reference" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ReferenceResource1"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal16" runat="server" Text="المرجع" meta:resourcekey="Literal16Resource"></asp:Literal></label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal17" runat="server" Text="Pays d'importation" meta:resourcekey="Literal17Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="DropDownList_SourceCountry" ValidationGroup="AddImportOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource7">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:DropDownList ID="DropDownList_SourceCountry" AppendDataBoundItems="True" runat="server" CssClass="form-control" meta:resourcekey="DropDownList_SourceCountryResource1">
                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal18" runat="server" Text="البلد المصدر" meta:resourcekey="Literal18Resource"></asp:Literal></label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal19" runat="server" Text="Utilisation" meta:resourcekey="Literal19Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="DropDownList_Usage" ValidationGroup="AddImportOperation" InitialValue="-1" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource8">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:DropDownList ID="DropDownList_Usage" AppendDataBoundItems="True" runat="server" CssClass="form-control" meta:resourcekey="DropDownList_UsageResource1">
                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource3"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal20" runat="server" Text="الاستعمال" meta:resourcekey="Literal20Resource"></asp:Literal></label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal21" runat="server" Text="N° Facture pro forma" meta:resourcekey="Literal21Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_ProformaInvoiceNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource9">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_ProformaInvoiceNumber" ValidationExpression="[0-9]+" meta:resourcekey="RegularExpressionValidatorResource4">
                        <i class="fa fa-warning tooltips"></i> <asp:Literal ID="Literal22" runat="server" Text="Chiffres uniquement | أرقام فقط" meta:resourcekey="Literal22Resource"></asp:Literal>
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_ProformaInvoiceNumber" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ProformaInvoiceNumberResource1"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal23" runat="server" Text="رقم الفاتورة الأولية" meta:resourcekey="Literal23Resource"></asp:Literal></label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal24" runat="server" Text="N° Facture définitive" meta:resourcekey="Literal24Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_FinalInvoiceNumber" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource10">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_FinalInvoiceNumber" ValidationExpression="[0-9]+" meta:resourcekey="RegularExpressionValidatorResource5">
                                 <i class="fa fa-warning tooltips"></i><asp:Literal ID="Literal25" runat="server" Text="Chiffres uniquement | أرقام فقط" meta:resourcekey="Literal25Resource"></asp:Literal> 
                                                </asp:RegularExpressionValidator>
                                                <asp:TextBox ID="TextBox_FinalInvoiceNumber" runat="server" CssClass="form-control" meta:resourcekey="TextBox_FinalInvoiceNumberResource1"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal26" runat="server" Text="رقم الفاتورة النهائية" meta:resourcekey="Literal26Resource"></asp:Literal></label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal27" runat="server" Text="Quantité (T)" meta:resourcekey="Literal27Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_Quantity_T" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource11">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                    ControlToValidate="TextBox_Quantity_T" SetFocusOnError="True" ValidationExpression="\d+(\,\d+)?" meta:resourcekey="RegularExpressionValidatorResource6">
                        <i class="fa fa-warning tooltips"></i> <asp:Literal ID="Literal28" runat="server" Text="Entrez un décimal valide (exp: 14,123) أدخل رقمًا عشريًا صالحًا (مثال : 14,123)" meta:resourcekey="Literal28Resource"></asp:Literal>
                                                </asp:RegularExpressionValidator>
                                                <div class="input-icon input-icon-md right">
                                                    <i style="margin-top: 5px;">T</i>
                                                    <asp:TextBox ID="TextBox_Quantity_T" runat="server" CssClass="form-control" meta:resourcekey="TextBox_Quantity_TResource1"></asp:TextBox>
                                                </div>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal29" runat="server" Text="الكمية بالطن" meta:resourcekey="Literal29Resource"></asp:Literal></label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal30" runat="server" Text="Montant de la facture ($ ou €)" meta:resourcekey="Literal30Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <div class="input-group" style="text-align: left">
                                                    <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_InvoiceAmount" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource12">
                                   <i class="fa fa-warning tooltips"></i>
                                                    </asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddImportOperation" Display="Dynamic"
                                                        ControlToValidate="TextBox_InvoiceAmount" SetFocusOnError="True" ValidationExpression="\d+(\,\d+)?" meta:resourcekey="RegularExpressionValidatorResource7">
                        <i class="fa fa-warning tooltips"></i><asp:Literal ID="Literal31" runat="server" Text="Entrez un décimal valide (exp: 14,123) أدخل رقمًا عشريًا صالحًا (مثال : 14,123)" meta:resourcekey="Literal31Resource"></asp:Literal> 
                                                    </asp:RegularExpressionValidator>
                                                    <asp:TextBox ID="TextBox_InvoiceAmount" runat="server" CssClass="form-control" meta:resourcekey="TextBox_InvoiceAmountResource1"></asp:TextBox>
                                                    <span class="input-group-btn" style="width: 40%">
                                                        <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" InitialValue="-1" ControlToValidate="DropDownList_Devise" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource13">
                                   <i class="fa fa-warning tooltips"></i>
                                                        </asp:RequiredFieldValidator>
                                                        <asp:DropDownList ID="DropDownList_Devise" runat="server" AppendDataBoundItems="True" CssClass="form-control" meta:resourcekey="DropDownList_DeviseResource1">
                                                            <asp:ListItem Selected="True" Value="-1" meta:resourcekey="ListItemResource4">--Devise | العملة--</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </span>
                                                </div>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal32" runat="server" Text="مبلغ الفاتورة ($ أو €)" meta:resourcekey="Literal32Resource"></asp:Literal></label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal33" runat="server" Text="Date" meta:resourcekey="Literal33Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_Date" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource14">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                                                    <asp:TextBox ID="TextBox_Date" runat="server" CssClass="form-control" meta:resourcekey="TextBox_DateResource1"></asp:TextBox>
                                                    <span class="input-group-btn">
                                                        <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                                                    </span>
                                                </div>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal34" runat="server" Text="التاريخ" meta:resourcekey="Literal34Resource"></asp:Literal></label>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal35" runat="server" Text="N° Avis permanent MICEVN" meta:resourcekey="Literal35Resource"></asp:Literal></label>
                                            <div class="col-md-6">
                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ControlToValidate="TextBox_NPermanentMICEVNNotice" ValidationGroup="AddImportOperation" Display="Dynamic" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource15">
                                   <i class="fa fa-warning tooltips"></i>
                                                </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_NPermanentMICEVNNotice" runat="server" CssClass="form-control" meta:resourcekey="TextBox_NPermanentMICEVNNoticeResource1"></asp:TextBox>
                                            </div>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal36" runat="server" Text="رقم الرأي التقني الدائم" meta:resourcekey="Literal36Resource"></asp:Literal></label>
                                        </div>
                                    </div>
                                </div>
                                 <div class="modal-footer">
                                    <div class="row">
                                        <div class="col-md-offset-3 col-md-9">
                                            <asp:LinkButton ID="LinkButton_Save" runat="server" ValidationGroup="AddImportOperation" OnClick="LinkButton_Save_Click" CssClass="btn green" meta:resourcekey="LinkButton_SaveResource1">
                                 <i class="fa fa-save"></i> Sauvegarder | حفظ
                                            </asp:LinkButton>
                                            <asp:LinkButton runat="server" CssClass="btn default" data-dismiss="modal" meta:resourcekey="LinkButtonResource1">Annuler | إلغاء</asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
      
        <div id="ModalConfirmDelete" class="modal fade" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                        <h4 class="modal-title">
                            <span><asp:Literal ID="Literal37" runat="server" Text="Confirmer la suppression" meta:resourcekey="Literal37Resource"></asp:Literal></span>
                            <span style="direction: rtl; float: right"><asp:Literal ID="Literal38" runat="server" Text="تأكيد الحذف" meta:resourcekey="Literal38Resource"></asp:Literal></span>
                        </h4>
                    </div>
                    <div class="modal-body" style="height: 150px">
                        <asp:HiddenField runat="server" ID="HiddenField_CodeDeclarationTypeToDelete" />
                        <div class="row">
                            <div class="col-md-12">
                                <h3><asp:Literal ID="Literal39" runat="server" Text="Etes-vous sûr de vouloir supprimer l'opération?" meta:resourcekey="Literal39Resource"></asp:Literal>
                                <span style="direction: rtl; float: right"><asp:Literal ID="Literal40" runat="server" Text="هل أنت متأكد أنك تريد حذف عملية الإستيراد ؟" meta:resourcekey="Literal40Resource"></asp:Literal></span></h3>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" data-dismiss="modal" class="btn default"><asp:Literal ID="Literal41" runat="server" Text="Annuler | إلغاء" meta:resourcekey="Literal41Resource"></asp:Literal></button>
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


            function ShowConfirmModal() {
                $('#ModalConfirmDelete').modal();
                return false;
            }

        </script>
    </ContentTemplate>
</asp:UpdatePanel>
