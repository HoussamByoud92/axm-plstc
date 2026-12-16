<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DeclarationLegalInformationsForPBUsers.ascx.cs" Inherits="InternalPortal.UserControls.DeclarationLegalInformationsForPbUsers" %>
<div class="row">
    <div class="col-md-1"></div>
    <div class="col-md-10">
        <asp:CustomValidator ID="CustomValidator_Uniqueness" runat="server" ForeColor="Red" OnServerValidate="CustomValidator_Uniqueness_ServerValidate" ControlToValidate="TextBox_UnifiedIdentificationNumberOfCompany" Display="Dynamic" ValidationGroup="ActivityDeclarationValidate">
            <i class="fa fa-warning tooltips"></i> L'ICE, M/Mme ou le représentant légal de la société, doivent être uniques | رقم التعريف الموحد للمقاولة أو نحن السيد أو والممثل القانوني لشركة مكرر
        </asp:CustomValidator>
    </div>
</div>
<div class="row">
    <div class="col-md-1"></div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">M/Mme</label>
            <label class="control-label" style="direction: rtl; float: right">نحن السيد</label>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator_CompanyName" SetFocusOnError="true" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_CompanyName" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:TextBox ID="TextBox_CompanyName" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Et le représentant légal de la société</label>
            <label class="control-label" style="direction: rtl; float: right">والممثل القانوني لشركة</label>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator_AbbreviationCompanyName" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_AbbreviationCompanyName" ForeColor="Red">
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
            <label class="control-label">Titulaire de la Carte Nationale N</label>
            <label class="control-label" style="direction: rtl; float: right">الحامل للبطاقة الوطنية للتعريف الالكترونية رقم</label>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator_NameOfCompanyOwner" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_NameOfCompanyOwner" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:TextBox ID="TextBox_NameOfCompanyOwner" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Numéro d'ICE</label>
            <label class="control-label" style="direction: rtl; float: right">رقم التعريف الموحد للمقاولة</label>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator_UnifiedIdentificationNumberOfCompany" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_UnifiedIdentificationNumberOfCompany" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RegularExpressionValidator_UnifiedIdentificationNumberOfCompany" runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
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
            <asp:RequiredFieldValidator ID="RFV_CommercialRegistrationNum" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_CommercialRegistrationNum" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="REV_CommercialRegistrationNum" SetFocusOnError="true" runat="server" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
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
            <asp:RequiredFieldValidator ID="RFV__CreationDateCompany" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_CreationDateCompany" ForeColor="Red">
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
            <asp:RequiredFieldValidator ID="RFV_DateOfStartActivity" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_DateOfStartActivity" ForeColor="Red">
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
            <asp:RequiredFieldValidator ID="RFV_NumberOfJobPositions" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_NumberOfJobPositions" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="REV_NumberOfJobPositions" runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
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
            <asp:RequiredFieldValidator ID="RFV_Capital" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_Capital" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="REV_Capital" runat="server" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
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
            <asp:RequiredFieldValidator ID="RFV_LegalSystem" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_LegalSystem" ForeColor="Red">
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
            <asp:RequiredFieldValidator ID="RFV_SocialHeadquarters" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_SocialHeadquarters" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:TextBox ID="TextBox_SocialHeadquarters" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Adresse usine </label>
            <label class="control-label" style="direction: rtl; float: right">مقر المصنع أو الورشة</label>
            <%-- <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_headquartersOfFactoryOrWorkshop" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>--%>
            <asp:TextBox ID="TextBox_headquartersOfFactoryOrWorkshop" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
</div>
<div class="row">
    <div class="col-md-1"></div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Adresse dépôt </label>
            <label class="control-label" style="direction: rtl; float: right">مقر المستودع</label>
            <asp:TextBox ID="TextBox_headquartersOfStore" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Personne responsable</label>
            <label class="control-label" style="direction: rtl; float: right">إسم المسؤول</label>
            <asp:RequiredFieldValidator ID="RFV_ResponsiblePerson" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_ResponsiblePerson" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:TextBox ID="TextBox_ResponsiblePerson" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>

</div>
<div class="row">
    <div class="col-md-1"></div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Adresse e-mail</label>
            <label class="control-label" style="direction: rtl; float: right">البريد الالكتروني</label>
            <asp:RequiredFieldValidator ID="RFV_Email" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_Email" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="REV_Email" runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                ControlToValidate="TextBox_Email"
                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">
                        <i class="fa fa-warning tooltips"></i> Email invalide
            </asp:RegularExpressionValidator>
            <asp:TextBox ID="TextBox_Email" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Télephone</label>
            <label class="control-label" style="direction: rtl; float: right">رقم الهاتف</label>
            <asp:RequiredFieldValidator ID="RFV_NumTel" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_NumTel" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="REV_NumTel" runat="server" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                ControlToValidate="TextBox_NumTel" SetFocusOnError="true" ValidationExpression="(0|\+212)[1-9]( *[0-9]{2}){4}">
                        <i class="fa fa-warning tooltips"></i> Numéro téléphone non valide !
            </asp:RegularExpressionValidator>
            <asp:TextBox ID="TextBox_NumTel" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
</div>
<asp:UpdatePanel ID="UpdatePanel_Region" runat="server" UpdateMode="Conditional">
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="DropDownList_Region" />
        <asp:AsyncPostBackTrigger ControlID="DropDownList_Province" />
    </Triggers>
    <ContentTemplate>
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Région</label>
                    <label class="control-label" style="direction: rtl; float: right">المنطقة</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="DropDownList_Region" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:DropDownList runat="server" ID="DropDownList_Region" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_Region_SelectedIndexChanged" CssClass="form-control">
                        <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Province/Préfecture</label>
                    <label class="control-label" style="direction: rtl; float: right">المقاطعة / المحافظة</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="DropDownList_Province" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:DropDownList runat="server" Enabled="false" ID="DropDownList_Province" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_Province_SelectedIndexChanged" CssClass="form-control">
                        <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-5">
                <div class="form-group">
                    <label class="control-label">Commune/Ville</label>
                    <label class="control-label" style="direction: rtl; float: right">البلدية / المدينة</label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="DropDownList_Commune" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:DropDownList runat="server" Enabled="false" ID="DropDownList_Commune" CssClass="form-control">
                        <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>

<script>
    function ValidateFirstTab() {

        for (i = 1; i < Page_Validators.length; i++) {
            ValidatorValidate(Page_Validators[i]);
        }

        validator1 = document.getElementById('<%= CustomValidator_Uniqueness.ClientID %>');
        validator2 = document.getElementById('<%= RequiredFieldValidator_CompanyName.ClientID %>');
        validator3 = document.getElementById('<%= RequiredFieldValidator_AbbreviationCompanyName.ClientID %>');
        validator4 = document.getElementById('<%= RequiredFieldValidator_NameOfCompanyOwner.ClientID %>');
        validator5 = document.getElementById('<%= RequiredFieldValidator_UnifiedIdentificationNumberOfCompany.ClientID %>');
        validator6 = document.getElementById('<%= RegularExpressionValidator_UnifiedIdentificationNumberOfCompany.ClientID %>');
        validator8 = document.getElementById('<%= RFV_CommercialRegistrationNum.ClientID %>');
        validator9 = document.getElementById('<%= REV_CommercialRegistrationNum.ClientID %>');
        validator10 = document.getElementById('<%= RFV__CreationDateCompany.ClientID %>');
        validator11 = document.getElementById('<%= RFV_DateOfStartActivity.ClientID %>');
        validator12 = document.getElementById('<%= RFV_NumberOfJobPositions.ClientID %>');
        validator13 = document.getElementById('<%= REV_NumberOfJobPositions.ClientID %>');
        validator14 = document.getElementById('<%= RFV_Capital.ClientID %>');
        validator15 = document.getElementById('<%= REV_Capital.ClientID %>');
        validator16 = document.getElementById('<%= RFV_LegalSystem.ClientID %>');
        validator17 = document.getElementById('<%= RFV_SocialHeadquarters.ClientID %>');
        validator18 = document.getElementById('<%= RFV_NumTel.ClientID %>');
        validator19 = document.getElementById('<%= REV_NumTel.ClientID %>');
        validator20 = document.getElementById('<%= RFV_ResponsiblePerson.ClientID %>');
        validator22 = document.getElementById('<%= RFV_Email.ClientID %>');
        validator23 = document.getElementById('<%= REV_Email.ClientID %>');

        return (validator1.isvalid && validator2.isvalid && validator3.isvalid && validator4.isvalid && validator5.isvalid && validator6.isvalid
            && validator8.isvalid && validator9.isvalid && validator10.isvalid && validator11.isvalid && validator12.isvalid
            && validator13.isvalid && validator14.isvalid && validator15.isvalid && validator16.isvalid && validator17.isvalid && validator18.isvalid
            && validator19.isvalid && validator20.isvalid && validator22.isvalid && validator23.isvalid);
        /*return false;*/
    }
</script>
