<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DeclarationLegalInformations.ascx.cs" Inherits="InternalPortal.UserControls.DeclarationLegalInformations" %>


<asp:UpdatePanel ID="UpdatePanel_LegalInformations" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
    <ContentTemplate>
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-10">
                <asp:CustomValidator ID="CustomValidator_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="true" OnServerValidate="CustomValidator_Uniqueness_ServerValidate" ControlToValidate="TextBox_UnifiedIdentificationNumberOfCompany" Display="Dynamic" ValidationGroup="ActivityDeclarationValidate">
                    <i class="fa fa-warning tooltips"></i> L'ICE, le nom de la société ou l'abréviation du nom de la société, doivent être uniques pour un type opérateur | رقم التعريف الموحد للمقاولة أو اسم الشركة أو اختصار اسم الشركة مكرر
                </asp:CustomValidator>
            </div>
        </div>
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Nom de la société</label>
                    <label class="control-label" style="direction: rtl; float: right">اسم الشركة</label>
                    <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_CompanyName" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:TextBox ID="TextBox_CompanyName" runat="server" CssClass="form-control"></asp:TextBox>
                    <%--<span class="help-block">This is inline help </span>--%>
                </div>
            </div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Abréviation de la société</label>
                    <label class="control-label" style="direction: rtl; float: right">اختصار اسم الشركة</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_AbbreviationCompanyName" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:TextBox ID="TextBox_AbbreviationCompanyName" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Nom complet du propriétaire</label>
                    <label class="control-label" style="direction: rtl; float: right">الاسم الكامل لصاحب الشركة</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_NameOfCompanyOwner" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:TextBox ID="TextBox_NameOfCompanyOwner" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Numéro d'ICE</label>
                    <label class="control-label" style="direction: rtl; float: right">رقم التعريف الموحد للمقاولة</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_UnifiedIdentificationNumberOfCompany" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                        ControlToValidate="TextBox_UnifiedIdentificationNumberOfCompany" ValidationExpression="[0-9]+">
                                <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                    </asp:RegularExpressionValidator>
                    <asp:TextBox ID="TextBox_UnifiedIdentificationNumberOfCompany" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Numéro du RC</label>
                    <label class="control-label" style="direction: rtl; float: right">رقم السجل التجاري</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_CommercialRegistrationNum" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator SetFocusOnError="true" runat="server" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                        ControlToValidate="TextBox_CommercialRegistrationNum" ValidationExpression="[0-9]+">
                                <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                    </asp:RegularExpressionValidator>
                    <asp:TextBox ID="TextBox_CommercialRegistrationNum" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Date de création</label>
                    <label class="control-label" style="direction: rtl; float: right">تاريخ الإحداث</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_CreationDateCompany" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                        <asp:TextBox ID="TextBox_CreationDateCompany" runat="server" CssClass="form-control"></asp:TextBox>
                        <span class="input-group-btn">
                            <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                        </span>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Date début d'activité</label>
                    <label class="control-label" style="direction: rtl; float: right">تاريخ بداية النشاط</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_DateOfStartActivity" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                        <asp:TextBox ID="TextBox_DateOfStartActivity" runat="server" CssClass="form-control"></asp:TextBox>
                        <span class="input-group-btn">
                            <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                        </span>
                    </div>
                </div>
            </div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Nombre d'emplois</label>
                    <label class="control-label" style="direction: rtl; float: right">عدد مناصب الشغل</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_NumberOfJobPositions" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                        ControlToValidate="TextBox_NumberOfJobPositions" ValidationExpression="[0-9]+">
                                <i class="fa fa-warning tooltips"></i> Chiffres uniquement !
                    </asp:RegularExpressionValidator>
                    <asp:TextBox ID="TextBox_NumberOfJobPositions" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Capital</label>
                    <label class="control-label" style="direction: rtl; float: right">رأس المال</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_Capital" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                        ControlToValidate="TextBox_Capital" SetFocusOnError="true" ValidationExpression="\d+(\,\d+)?">
                                <i class="fa fa-warning tooltips"></i> Entrez un décimal valide (exp: 14,123)
                    </asp:RegularExpressionValidator>
                    <asp:TextBox ID="TextBox_Capital" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Statut juridique</label>
                    <label class="control-label" style="direction: rtl; float: right">النظام القانوني</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_LegalSystem" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:TextBox ID="TextBox_LegalSystem" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Adresse siége social</label>
                    <label class="control-label" style="direction: rtl; float: right">المقر الاجتماعي</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_SocialHeadquarters" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:TextBox ID="TextBox_SocialHeadquarters" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Télephone</label>
                    <label class="control-label" style="direction: rtl; float: right">رقم الهاتف</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_NumTel" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                        ControlToValidate="TextBox_NumTel" SetFocusOnError="true" ValidationExpression="(0|\+212)[1-9]( *[0-9]{2}){4}">
                                <i class="fa fa-warning tooltips"></i> Numéro téléphone non valide !
                    </asp:RegularExpressionValidator>
                    <asp:TextBox ID="TextBox_NumTel" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Personne responsable</label>
                    <label class="control-label" style="direction: rtl; float: right">إسم المسؤول</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_ResponsiblePerson" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:TextBox ID="TextBox_ResponsiblePerson" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Adresse e-mail</label>
                    <label class="control-label" style="direction: rtl; float: right">البريد الالكتروني</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_Email" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                        ControlToValidate="TextBox_Email"
                        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">
                                <i class="fa fa-warning tooltips"></i> Email invalide
                    </asp:RegularExpressionValidator>
                    <asp:TextBox ID="TextBox_Email" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12" runat="server" id="div_StoreTitle">
                <h4>
                    <span>Position GPS du dépôt</span>
                    <span style="direction: rtl; float: right">موقع المستودع </span>
                </h4>
                <div class="col-md-12" runat="server" id="div_StoreAddress">

                    <asp:UpdatePanel ID="UpdatePanel_Stores" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="LinkButton_AddStore"/>
                            <asp:AsyncPostBackTrigger ControlID="LinkButton_UpdateStore"/>
                        </Triggers>
                        <ContentTemplate>
                            <div class="col-md-12">
                                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                    <br />
                                    <div class="row">
                                        <div class="col-md-12">
                                            <asp:GridView runat="server" ID="GridView_Stores" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
                                                CssClass="table table-striped table-bordered table-advance table-hover" OnRowCommand="GridView_Stores_RowCommand" DataKeyNames="Id" BackColor="White" AllowPaging="true">
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Nom du dépôt | اسم المستودع">
                                                        <ItemTemplate>
                                                            <%#Eval("Name") %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Région | المنطقة">
                                                        <ItemTemplate>
                                                            <%#Eval("Region.CompoundName") %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Province/Préfecture | المقاطعة / المحافظة">
                                                        <ItemTemplate>
                                                            <%#Eval("Province.CompoundName") %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Commune/Ville | البلدي  المدينة">
                                                        <ItemTemplate>
                                                            <%#Eval("Commune.CompoundName") %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                     <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Adresse | المقر">
                                                        <ItemTemplate>
                                                            <%#Eval("Headquarters") %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Latitude décimale | خط العرض" ItemStyle-CssClass="removeRightPadding">
                                                        <ItemTemplate>
                                                            <%#Eval("Latitude") %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Longitude décimale | خط الطول" ItemStyle-CssClass="removeRightPadding">
                                                        <ItemTemplate>
                                                            <%#Eval("Longitude") %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Usine pricipale? | المصنع الرئيسي؟" ItemStyle-CssClass="removeRightPadding" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <%# !bool.Parse(Eval("IsPrincipal").ToString()) ? "<div class='badge badge-danger'>Non</div>" :  "<div class='badge badge-success'>Oui</div>"  %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Actions | إجراءات" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ToolTip="Modifier" CssClass="btn btn btn-icon-only blue" CommandName="EditStore" CommandArgument='<%#Eval("UIID") %>'>
                                                                    <i class="fa fa-edit"></i>
                                                            </asp:LinkButton>
                                                            <asp:LinkButton runat="server" ToolTip="Supprimer" CssClass="btn red delete" CommandName="DeleteStore" CommandArgument='<%#Eval("UIID") %>'>
                                                                    <i class="fa fa-trash"></i>
                                                            </asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <PagerStyle CssClass="pagination-ys" />
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div style="margin-top: 20px; margin-bottom: 20px">
                                                <asp:LinkButton ID="LinkButton_AddNewStoreForm" runat="server" CausesValidation="false" ToolTip="Ajouter | أضف" CssClass="btn blue" OnClick="LinkButton_AddNewStoreForm_Click">
                                                    <i class="fa fa-plus" style="padding-right: 10px"></i>Ajouter un dépôt | أضف مستودعا
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div id="ModalStore" class="modal fade" tabindex="-1" aria-hidden="true">
                                        <div class="modal-dialog">
                                            <asp:UpdatePanel ID="UpdatePanel_AddStore" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                                    <Triggers>
                                                        <%--<asp:AsyncPostBackTrigger ControlID="LinkButton_AddStore" />--%>
                                                        <asp:AsyncPostBackTrigger ControlID="LinkButton_UpdateStore" />
                                                        <asp:AsyncPostBackTrigger ControlID="LinkButton_AddStore" />
                                                        <asp:AsyncPostBackTrigger ControlID="LinkButton_ConfirmDeleteStore" />
                                                        <asp:AsyncPostBackTrigger ControlID="DropDownList_StoreRegion" />
                                                        <asp:AsyncPostBackTrigger ControlID="DropDownList_StoreProvince" />
                                                    </Triggers>
                                                    <ContentTemplate>
                                                <div class="modal-content" style="width: 700px;left:-45px;top:80px;">
                                                    <div class="modal-header">
                                                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                        <h4 class="modal-title" runat="server"  id="H2">
                                                            <span id="Title_StoreFr">Confirmer la suppression</span>
                                                            <span style="direction: rtl; float: right" id="Title_StoreAr">تأكيد الحذف</span>
                                                        </h4>
                                                        <asp:HiddenField runat="server" ID="HiddenField2"/>
                                                    </div>
                                                    <div class="modal-body" style="height: auto">
                                                    
                                                
                                                            <div class="">
                                                                <div class="form-body">
                                                                    <asp:HiddenField ID="HiddenField_codeStore" runat="server" />
                                                                    <asp:HiddenField ID="HiddenField3" runat="server" />
                                                                    <div class="row">
                                                                        <div class="col-md-6">
                                                                            <div class="form-group">
                                                                                <label class="control-label">Nom du dépôt</label>
                                                                                <label class="control-label" style="direction: rtl; float: right">اسم المستودع</label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddStore" Display="Dynamic" ControlToValidate="TextBox_StoreName" ForeColor="Red">
                                                                                        <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:CustomValidator ID="StoreCustomValidator_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="true" AutoPostBack="false"  OnServerValidate="CustomValidatorStore_Uniqueness_ServerValidate" ControlToValidate="TextBox_StoreName" Display="Dynamic" ValidationGroup="AddStore">
                                                                                        <br /> <i class="fa fa-warning tooltips"></i> Ce nom existe déjà ! <span style="direction:rtl; float:right;">هذا الاسم موجود !</span>
                                                                                </asp:CustomValidator>
                                                                                <asp:TextBox ID="TextBox_StoreName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                            </div>
                                                                            <div class="form-group">
                                                                                <label class="control-label">Région</label>
                                                                                <label class="control-label" style="direction: rtl; float: right">المنطقة</label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="AddStore" Display="Dynamic" ControlToValidate="DropDownList_StoreRegion" ForeColor="Red">
                                                                                    <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:DropDownList ID="DropDownList_StoreRegion" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_StoreRegion_SelectedIndexChanged" runat="server" CssClass="form-control">
                                                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                                                </asp:DropDownList>
                                                                            </div>
                                                                            <div class="form-group">
                                                                                <label class="control-label">Province/Préfecture</label>
                                                                                <label class="control-label" style="direction: rtl; float: right">المقاطعة / المحافظة</label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="AddStore" Display="Dynamic" ControlToValidate="DropDownList_StoreProvince" ForeColor="Red">
                                                                                    <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:DropDownList ID="DropDownList_StoreProvince" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_StoreProvince_SelectedIndexChanged" runat="server" CssClass="form-control">
                                                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                                                </asp:DropDownList>
                                                                            </div>
                                                                            <div class="form-group">
                                                                                <label class="control-label">Commune/Ville</label>
                                                                                <label class="control-label" style="direction: rtl; float: right">البلدية / المدينة</label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="AddStore" Display="Dynamic" ControlToValidate="DropDownList_StoreCommune" ForeColor="Red">
                                                                                    <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:DropDownList ID="DropDownList_StoreCommune" Enabled="false" runat="server" CssClass="form-control">
                                                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                                                </asp:DropDownList>
                                                                            </div>
                                                                            <div class="form-group">
                                                                                <div class="custom-control custom-switch">
                                                                                    <asp:CheckBox runat="server" CssClass="custom-control-input" ID="CheckBox_StoreIsPrincipal"></asp:CheckBox>
                                                                                    <label class="custom-control-label">Dépôt pricipale?</label>
                                                                                    <label class="custom-control-label" style="direction: rtl; float: right">المستودع الرئيسي؟</label>
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-6">
                                                                            <div class="form-group">
                                                                                <label class="control-label">Adresse</label>
                                                                                <label class="control-label" style="direction: rtl; float: right">المقر</label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddStore" Display="Dynamic" ControlToValidate="TextBox_StoreHeadquarters" ForeColor="Red">
                                                                                        <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:TextBox ID="TextBox_StoreHeadquarters" TextMode="MultiLine" Rows="3" runat="server" CssClass="form-control"></asp:TextBox>
                                                                            </div>
                                                                            <div class="form-group">
                                                                                <label class="control-label">Latitude décimale</label>
                                                                                <label class="control-label" style="direction: rtl; float: right">خط العرض</label>
                                                                                <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddStore" Display="Dynamic"
                                                                                    ControlToValidate="TextBox_StoreLatitude" SetFocusOnError="true" ValidationExpression="([0-9])[0-9]*[.]?[0-9]*">
                                                                                        <i class="fa fa-warning tooltips"></i> Entrez un décimal valide (exp: 14,123)
                                                                                </asp:RegularExpressionValidator>
                                                                                <asp:TextBox ID="TextBox_StoreLatitude" runat="server" CssClass="form-control"></asp:TextBox>
                                                                                <span class="help-block">exp: 14,123 </span>
                                                                            </div>
                                                                            <div class="form-group">
                                                                                <label class="control-label">Longitude décimale</label>
                                                                                <label class="control-label" style="direction: rtl; float: right">خط الطول</label>
                                                                                <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddStore" Display="Dynamic"
                                                                                    ControlToValidate="TextBox_StoreLongitude" SetFocusOnError="true" ValidationExpression="([0-9])[0-9]*[.]?[0-9]*">
                                                                                        <i class="fa fa-warning tooltips"></i> Entrez un décimal valide (exp: 14,123)
                                                                                </asp:RegularExpressionValidator>
                                                                                <asp:TextBox ID="TextBox_StoreLongitude" runat="server" CssClass="form-control"></asp:TextBox>
                                                                                <span class="help-block">exp: 14,123 </span>
                                                                            </div>
                                                                        </div>
                                                                        <div class="form-group last">
                                                                        </div>
                                                                    </div>
                                                
                                                                </div>
                                                            </div>
                                                
                                                    </div>
                                                    <div class="modal-footer">
                                                        <asp:LinkButton ID="LinkButton_AddStore" runat="server" ValidationGroup="AddStore" ToolTip="Ajouter | أضف" CssClass="btn green" OnClick="LinkButton_AddStore_Click">
                                                            <i class="fa fa-plus" style="padding-right: 10px"></i>Sauvegarder | حفظ
                                                        </asp:LinkButton>
                                                        <asp:LinkButton ID="LinkButton_UpdateStore" runat="server" ValidationGroup="AddStore" ToolTip="Ajouter | أضف" CssClass="btn green" OnClick="LinkButton_UpdateStore_Click">
                                                            <i class="fa fa-plus" style="padding-right: 10px"></i>Sauvegarder | حفظ
                                                        </asp:LinkButton>
                                                        <button type="button" data-dismiss="modal" class="btn default">Annuler | إلغاء</button>
                                                    </div>
                                            
                                                </div>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>



                                    <div id="ModalStoreConfirmDelete" class="modal fade" tabindex="-1" aria-hidden="true">
                                        <div class="modal-dialog">
                                            <div class="modal-content">
                                                <div class="modal-header">
                                                    <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                    <h4 class="modal-title" runat="server"  id="H3">
                                                        <span>Confirmer la suppression</span>
                                                        <span style="direction: rtl; float: right">تأكيد الحذف</span>
                                                    </h4>
                                                    <asp:HiddenField runat="server" ID="HiddenField_CodeStoreToDelete"/>
                                                </div>
                                                <div class="modal-body" style="height: 250px">
                                                        <div class="row">
                                                            <div runat="server"  id="Div1" class="col-md-12">
                                                                <h3>Etes-vous sûr de vouloir supprimer ce dépôt? La suppression de cet élement supprierait aussi les lignes des Importation et exportations des sacs plastics correspondantes.
                                                                    <span style="direction: rtl; float: right">هل أنت متأكد أنك تريد حذف هذا المستودع؟ سيؤدي حذف هذا العنصر أيضًا إلى إزالة الأكياس البلاستيكية المصدرة والمستوردة المقابلة.</span></h3>
                                                            </div>
                                                        </div>
                                                </div>
                                                <div class="modal-footer">
                                                    <button type="button" data-dismiss="modal" class="btn default">Annuler | إلغاء</button>
                                                    <asp:LinkButton ID="LinkButton_ConfirmDeleteStore"  runat="server" CssClass="btn green" OnClick="LinkButton_ConfirmDeleteStore_Click">Oui | نعم</asp:LinkButton>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <script>
                                        function ShowAddUpdateStoreModal(edit) {
                                            if (!edit) {
                                                $('#Title_StoreFr').text("Ajouter un dépôt");
                                                $('#Title_StoreAr').text("أضف مستودعا");
                                            } else {
                                                $('#Title_StoreFr').text("Modifier le dépôt");
                                                $('#Title_StoreAr').text("تعديل المستودع");
                                            }
                            
                                            $('#ModalStore').modal();
                                            return false;
                                        }

                                        function HideAddUpdateStoreModal() {
                                            $('#collapse_Store').collapse('hide');
                                            return false;
                                        }
                                        function bootstrapStoreSwitch() {
                                            $("#<%=CheckBox_StoreIsPrincipal.ClientID%>").bootstrapSwitch();
                                        }

                                        function SearchCodeStore() {
                                            return jQuery.trim($("#<%=HiddenField_codeStore.ClientID %>").val());
                                        }

                                        function SearchCodeDeclarationLegalInformations() {
                                            return jQuery.trim($("#<%=HiddenField_codeDeclarationLegalInformations.ClientID %>").val());
                                        }



                                        function Store_Uniqueness_ServerValidate(src, args) {
                                            debugger;;
                                            var isValid;

                                            $.ajax({
                                                type: "POST",
                                                url: "PlasticRMTransformersDetail.aspx/StoreCustomValidator",
                                                data: "{'name': '" + args.Value + "', 'codeStore': '" + SearchCodeStore() + "', 'codeDeclarationLegalInformations': '" + SearchCodeDeclarationLegalInformations() + "'}",
                                                contentType: "application/json; charset=utf-8",
                                                dataType: 'json',
                                                async: false,
                                                success: function (msg) {
                                                    isValid = msg.d;
                                                }
                                            });
                                            args.IsValid = isValid;
                                        }
                                        function ShowStoreConfirmModal() {
                                            $('#ModalStoreConfirmDelete').modal();
                                            return false;
                                        }
                                    </script>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
            
                </div>
            </div>
            <div class="col-md-12" runat="server" id="div_FactoryTitle">
                <h4>
                    <span>Position GPS de l'usine</span>
                    <span style="direction: rtl; float: right">موقع المعمل</span>
                </h4>
                <div class="col-md-12" runat="server" id="div_FactoryAddress">
                    <asp:UpdatePanel ID="UpdatePanel_Factories" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="LinkButton_AddFactory"/>
                        <asp:AsyncPostBackTrigger ControlID="LinkButton_UpdateFactory"/>
                    </Triggers>
                    <ContentTemplate>
                        <div class="col-md-12">
                            <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                <br />
                                <div class="row">
                                    <div class="col-md-12">
                                        <asp:GridView runat="server" ID="GridView_Factories" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
                                            CssClass="table table-striped table-bordered table-advance table-hover" OnRowCommand="GridView_Factories_RowCommand" DataKeyNames="Id" BackColor="White" AllowPaging="true">
                                            <Columns>
                                                <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Nom de l'usine | اسم المصنع">
                                                    <ItemTemplate>
                                                        <%#Eval("Name") %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Région | المنطقة">
                                                    <ItemTemplate>
                                                        <%#Eval("Region.CompoundName") %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Province/Préfecture | المقاطعة / المحافظة">
                                                    <ItemTemplate>
                                                        <%#Eval("Province.CompoundName") %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Commune/Ville | البلدي  المدينة">
                                                    <ItemTemplate>
                                                        <%#Eval("Commune.CompoundName") %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Adresse | المقر">
                                                    <ItemTemplate>
                                                        <%#Eval("Headquarters") %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Latitude décimale | خط العرض" ItemStyle-CssClass="removeRightPadding">
                                                    <ItemTemplate>
                                                        <%#Eval("Latitude") %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Longitude décimale | خط الطول" ItemStyle-CssClass="removeRightPadding">
                                                    <ItemTemplate>
                                                        <%#Eval("Longitude") %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Usine pricipale? | المصنع الرئيسي؟" ItemStyle-CssClass="removeRightPadding" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <%# !bool.Parse(Eval("IsPrincipal").ToString()) ? "<div class='badge badge-danger'>Non</div>" :  "<div class='badge badge-success'>Oui</div>"  %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Actions | إجراءات" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ToolTip="Modifier" CssClass="btn btn btn-icon-only blue" CommandName="EditFactory" CommandArgument='<%#Eval("UIID") %>'>
                                                                <i class="fa fa-edit"></i>
                                                        </asp:LinkButton>
                                                        <asp:LinkButton runat="server" ToolTip="Supprimer" CssClass="btn red delete" CommandName="DeleteFactory" CommandArgument='<%#Eval("UIID") %>'>
                                                                <i class="fa fa-trash"></i>
                                                        </asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <PagerStyle CssClass="pagination-ys" />
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-12">
                                        <div style="margin-top: 20px; margin-bottom: 20px">
                                            <asp:LinkButton ID="LinkButton_AddNewFactoryForm" runat="server" CausesValidation="false" ToolTip="Ajouter | أضف" CssClass="btn blue" OnClick="LinkButton_AddNewFactoryForm_Click">
                                                <i class="fa fa-plus" style="padding-right: 10px"></i>Ajouter un usine | أضف مصنعا
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div id="ModalFactory" class="modal fade" tabindex="-1" aria-hidden="true">
                                    <div class="modal-dialog">
                                        <asp:UpdatePanel ID="UpdatePanel_AddFactory" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                                <Triggers>
                                                    <%--<asp:AsyncPostBackTrigger ControlID="LinkButton_AddFactory" />--%>
                                                    <asp:AsyncPostBackTrigger ControlID="LinkButton_UpdateFactory" />
                                                    <asp:AsyncPostBackTrigger ControlID="LinkButton_AddFactory" />
                                                    <asp:AsyncPostBackTrigger ControlID="LinkButton_ConfirmDeleteFactory" />
                                                    <asp:AsyncPostBackTrigger ControlID="DropDownList_FactoryRegion" />
                                                    <asp:AsyncPostBackTrigger ControlID="DropDownList_FactoryProvince" />
                                                </Triggers>
                                                <ContentTemplate>
                                            <div class="modal-content" style="width: 700px;left:-45px;top:80px;">
                                                <div class="modal-header">
                                                    <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                    <h4 class="modal-title" runat="server"  id="H1">
                                                        <span id="Title_FactoryFr">Confirmer la suppression</span>
                                                        <span style="direction: rtl; float: right" id="Title_FactoryAr">تأكيد الحذف</span>
                                                    </h4>
                                                    <asp:HiddenField runat="server" ID="HiddenField1"/>
                                                </div>
                                                <div class="modal-body" style="height: auto">
                                                    
                                                
                                                        <div class="">
                                                            <div class="form-body">
                                                                <asp:HiddenField ID="HiddenField_codeFactory" runat="server" />
                                                                <asp:HiddenField ID="HiddenField_codeDeclarationLegalInformations" runat="server" />
                                                                <div class="row">
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label">Nom de l'usine</label>
                                                                            <label class="control-label" style="direction: rtl; float: right">اسم المصنع</label>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddFactory" Display="Dynamic" ControlToValidate="TextBox_FactoryName" ForeColor="Red">
                                                                                    <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:CustomValidator ID="FactoryCustomValidator_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="true" AutoPostBack="false"  OnServerValidate="CustomValidatorFactory_Uniqueness_ServerValidate" ControlToValidate="TextBox_FactoryName" Display="Dynamic" ValidationGroup="AddFactory">
                                                                                    <br /> <i class="fa fa-warning tooltips"></i> Ce nom existe déjà ! <span style="direction:rtl; float:right;">هذا الاسم موجود !</span>
                                                                            </asp:CustomValidator>
                                                                            <asp:TextBox ID="TextBox_FactoryName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                        </div>
                                                                        <div class="form-group">
                                                                            <label class="control-label">Région</label>
                                                                            <label class="control-label" style="direction: rtl; float: right">المنطقة</label>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="AddFactory" Display="Dynamic" ControlToValidate="DropDownList_FactoryRegion" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:DropDownList ID="DropDownList_FactoryRegion" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_FactoryRegion_SelectedIndexChanged" runat="server" CssClass="form-control">
                                                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </div>
                                                                        <div class="form-group">
                                                                            <label class="control-label">Province/Préfecture</label>
                                                                            <label class="control-label" style="direction: rtl; float: right">المقاطعة / المحافظة</label>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="AddFactory" Display="Dynamic" ControlToValidate="DropDownList_FactoryProvince" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:DropDownList ID="DropDownList_FactoryProvince" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_FactoryProvince_SelectedIndexChanged" runat="server" CssClass="form-control">
                                                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </div>
                                                                        <div class="form-group">
                                                                            <label class="control-label">Commune/Ville</label>
                                                                            <label class="control-label" style="direction: rtl; float: right">البلدية / المدينة</label>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="AddFactory" Display="Dynamic" ControlToValidate="DropDownList_FactoryCommune" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:DropDownList ID="DropDownList_FactoryCommune" Enabled="false" runat="server" CssClass="form-control">
                                                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </div>
                                                                        <div class="form-group">
                                                                            <div class="custom-control custom-switch">
                                                                                <asp:CheckBox runat="server" CssClass="custom-control-input" ID="CheckBox_FactoryIsPrincipal"></asp:CheckBox>
                                                                                <label class="custom-control-label">Usine pricipale?</label>
                                                                                <label class="custom-control-label" style="direction: rtl; float: right">المصنع الرئيسي؟</label>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label">Adresse</label>
                                                                            <label class="control-label" style="direction: rtl; float: right">المقر</label>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddFactory" Display="Dynamic" ControlToValidate="TextBox_FactoryHeadquarters" ForeColor="Red">
                                                                                    <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:TextBox ID="TextBox_FactoryHeadquarters" TextMode="MultiLine" Rows="3" runat="server" CssClass="form-control"></asp:TextBox>
                                                                        </div>
                                                                        <div class="form-group">
                                                                            <label class="control-label">Latitude décimale</label>
                                                                            <label class="control-label" style="direction: rtl; float: right">خط العرض</label>
                                                                            <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddFactory" Display="Dynamic"
                                                                                ControlToValidate="TextBox_FactoryLatitude" SetFocusOnError="true" ValidationExpression="([0-9])[0-9]*[.]?[0-9]*">
                                                                                    <i class="fa fa-warning tooltips"></i> Entrez un décimal valide (exp: 14,123)
                                                                            </asp:RegularExpressionValidator>
                                                                            <asp:TextBox ID="TextBox_FactoryLatitude" runat="server" CssClass="form-control"></asp:TextBox>
                                                                            <span class="help-block">exp: 14,123 </span>
                                                                        </div>
                                                                        <div class="form-group">
                                                                            <label class="control-label">Longitude décimale</label>
                                                                            <label class="control-label" style="direction: rtl; float: right">خط الطول</label>
                                                                            <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddFactory" Display="Dynamic"
                                                                                ControlToValidate="TextBox_FactoryLongitude" SetFocusOnError="true" ValidationExpression="([0-9])[0-9]*[.]?[0-9]*">
                                                                                    <i class="fa fa-warning tooltips"></i> Entrez un décimal valide (exp: 14,123)
                                                                            </asp:RegularExpressionValidator>
                                                                            <asp:TextBox ID="TextBox_FactoryLongitude" runat="server" CssClass="form-control"></asp:TextBox>
                                                                            <span class="help-block">exp: 14,123 </span>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group last">
                                                                    </div>
                                                                </div>
                                                
                                                            </div>
                                                        </div>
                                                
                                                </div>
                                                <div class="modal-footer">
                                                    <asp:LinkButton ID="LinkButton_AddFactory" runat="server" ValidationGroup="AddFactory" ToolTip="Ajouter | أضف" CssClass="btn green" OnClick="LinkButton_AddFactory_Click">
                                                        <i class="fa fa-plus" style="padding-right: 10px"></i>Sauvegarder | حفظ
                                                    </asp:LinkButton>
                                                    <asp:LinkButton ID="LinkButton_UpdateFactory" runat="server" ValidationGroup="AddFactory" ToolTip="Ajouter | أضف" CssClass="btn green" OnClick="LinkButton_UpdateFactory_Click">
                                                        <i class="fa fa-plus" style="padding-right: 10px"></i>Sauvegarder | حفظ
                                                    </asp:LinkButton>
                                                    <button type="button" data-dismiss="modal" class="btn default">Annuler | إلغاء</button>
                                                </div>
                                            
                                            </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>



                                <div id="ModalFactoryConfirmDelete" class="modal fade" tabindex="-1" aria-hidden="true">
                                    <div class="modal-dialog">
                                        <div class="modal-content">
                                            <div class="modal-header">
                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                <h4 class="modal-title" runat="server"  id="TitleConfirmDelete">
                                                    <span>Confirmer la suppression</span>
                                                    <span style="direction: rtl; float: right">تأكيد الحذف</span>
                                                </h4>
                                                <asp:HiddenField runat="server" ID="HiddenField_CodeFactoryToDelete"/>
                                            </div>
                                            <div class="modal-body" style="height: 250px">
                                                    <div class="row">
                                                        <div runat="server"  id="Message_ConfirmDelete" class="col-md-12">
                                                            <h3>Etes-vous sûr de vouloir supprimer cette usine? La suppression de cet élement supprierait aussi les lignes des Parcs machines et celles des produits fabriqués correspondantes.
                                                                <span style="direction: rtl; float: right">هل أنت متأكد أنك تريد حذف هذا المصنع؟ سيؤدي حذف هذا العنصر أيضًا إلى إزالة حظيرة الآليات وتلك الخاصة بالمنتجات المصنعة المقابلة.</span></h3>
                                                        </div>
                                                    </div>
                                            </div>
                                            <div class="modal-footer">
                                                <button type="button" data-dismiss="modal" class="btn default">Annuler | إلغاء</button>
                                                <asp:LinkButton ID="LinkButton_ConfirmDeleteFactory"  runat="server" CssClass="btn green" OnClick="LinkButton_ConfirmDeleteFactory_Click">Oui | نعم</asp:LinkButton>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <script>
                                    function ShowAddUpdateFactoryModal(edit) {
                                        if (!edit) {
                                            $('#Title_FactoryFr').text("Ajouter un usine");
                                            $('#Title_FactoyAr').text("أضف مصنعا");
                                        } else {
                                            $('#Title_FactoryFr').text("Modifier l'usine");
                                            $('#Title_FactoyAr').text("تعديل المصنع");
                                        }
                            
                                        $('#ModalFactory').modal();
                                        return false;
                                    }

                                    function HideAddUpdateFactoryModal() {
                                        $('#collapse_Factory').collapse('hide');
                                        return false;
                                    }
                                    function bootstrapFactorySwitch() {
                                        $("#<%=CheckBox_FactoryIsPrincipal.ClientID%>").bootstrapSwitch();
                                    }

                                    function SearchCodeFactory() {
                                        return jQuery.trim($("#<%=HiddenField_codeFactory.ClientID %>").val());
                                    }

                                    function SearchCodeDeclarationLegalInformations() {
                                        return jQuery.trim($("#<%=HiddenField_codeDeclarationLegalInformations.ClientID %>").val());
                                    }



                                    function Factory_Uniqueness_ServerValidate(src, args) {
                                        debugger;;
                                        var isValid;

                                        $.ajax({
                                            type: "POST",
                                            url: "PlasticRMTransformersDetail.aspx/FactoryCustomValidator",
                                            data: "{'name': '" + args.Value + "', 'codeFactory': '" + SearchCodeFactory() + "', 'codeDeclarationLegalInformations': '" + SearchCodeDeclarationLegalInformations() + "'}",
                                            contentType: "application/json; charset=utf-8",
                                            dataType: 'json',
                                            async: false,
                                            success: function (msg) {
                                                isValid = msg.d;
                                            }
                                        });
                                        args.IsValid = isValid;
                                    }
                                    function ShowFactoryConfirmModal() {
                                        $('#ModalFactoryConfirmDelete').modal();
                                        return false;
                                    }
                                </script>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </ContentTemplate>

</asp:UpdatePanel>
