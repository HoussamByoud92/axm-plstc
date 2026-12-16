<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DeclarationLegalInformationsForPBUsers.ascx.cs" Inherits="DeclarantPortal.UserControls.DeclarationLegalInformationsForPbUsers" %>
<div class="row">
    <div class="col-md-1"></div>
    <div class="col-md-10">
     <%--   <asp:CustomValidator ID="CustomValidator_Uniqueness" runat="server" ForeColor="Red" OnServerValidate="CustomValidator_Uniqueness_ServerValidate" ControlToValidate="TextBox_UnifiedIdentificationNumberOfCompany" Display="Dynamic" ValidationGroup="ActivityDeclarationValidate" meta:resourcekey="CustomValidator_UniquenessResource1">
            <i class="fa fa-warning tooltips"></i> L'ICE, le nom de la société ou l'abréviation du nom de la société, doivent être uniques | رقم التعريف الموحد للمقاولة أو نحن السيد أو اختصار نحن السيد مكرر
        </asp:CustomValidator>--%>
    </div>
</div>
<div class="row">    
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal" Text="Nom de la société" meta:resourcekey="LiteralResource1"></asp:Literal> </label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal1" Text="نحن السيد" meta:resourcekey="Literal1Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator_CompanyName" SetFocusOnError="True" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_CompanyName" ForeColor="Red" meta:resourcekey="RequiredFieldValidator_CompanyNameResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:TextBox ID="TextBox_CompanyName" runat="server" CssClass="form-control" meta:resourcekey="TextBox_CompanyNameResource1"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal2" Text="Abréviation du nom de la société" meta:resourcekey="Literal2Resource1"></asp:Literal></label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal3" Text="اختصار نحن السيد" meta:resourcekey="Literal3Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator_AbbreviationCompanyName" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_AbbreviationCompanyName" ForeColor="Red" meta:resourcekey="RequiredFieldValidator_AbbreviationCompanyNameResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:TextBox ID="TextBox_AbbreviationCompanyName" runat="server" CssClass="form-control" meta:resourcekey="TextBox_AbbreviationCompanyNameResource1"></asp:TextBox>
        </div>
    </div> 
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal5" Text="Nom complet du Titulaire de la Carte Nationale N" meta:resourcekey="Literal5Resource1"></asp:Literal></label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal6" Text="الاسم الكامل لصاحب الشركة" meta:resourcekey="Literal6Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator_NameOfCompanyOwner" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_NameOfCompanyOwner" ForeColor="Red" meta:resourcekey="RequiredFieldValidator_NameOfCompanyOwnerResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:TextBox ID="TextBox_NameOfCompanyOwner" runat="server" CssClass="form-control" meta:resourcekey="TextBox_NameOfCompanyOwnerResource1"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal4" Text="Numéro d'ICE" meta:resourcekey="Literal4Resource1"></asp:Literal></label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal7" Text="رقم التعريف الموحد للمقاولة" meta:resourcekey="Literal7Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator_UnifiedIdentificationNumberOfCompany" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_UnifiedIdentificationNumberOfCompany" ForeColor="Red" meta:resourcekey="RequiredFieldValidator_UnifiedIdentificationNumberOfCompanyResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RegularExpressionValidator_UnifiedIdentificationNumberOfCompany" runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                ControlToValidate="TextBox_UnifiedIdentificationNumberOfCompany" ValidationExpression="[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]" meta:resourcekey="RegularExpressionValidator_UnifiedIdentificationNumberOfCompanyResource1">
                        <i class="fa fa-warning tooltips"></i> Chiffres uniquement (15 chiffres) | أرقام فقط(15 رقم)
            </asp:RegularExpressionValidator>
            <asp:TextBox ID="TextBox_UnifiedIdentificationNumberOfCompany" runat="server" CssClass="form-control"  MaxLength="15" meta:resourcekey="TextBox_UnifiedIdentificationNumberOfCompanyResource1"></asp:TextBox>
        </div>
    </div>
</div>
<div class="row">   
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal8" Text="Numéro du RC" meta:resourcekey="Literal8Resource1"></asp:Literal></label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal9" Text="رقم السجل التجاري" meta:resourcekey="Literal9Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RFV_CommercialRegistrationNum" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_CommercialRegistrationNum" ForeColor="Red" meta:resourcekey="RFV_CommercialRegistrationNumResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="REV_CommercialRegistrationNum" SetFocusOnError="True" runat="server" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                ControlToValidate="TextBox_CommercialRegistrationNum" ValidationExpression="[0-9]+" meta:resourcekey="REV_CommercialRegistrationNumResource1">
                        <i class="fa fa-warning tooltips"></i> Chiffres uniquement | أرقام فقط
            </asp:RegularExpressionValidator>
            <asp:TextBox ID="TextBox_CommercialRegistrationNum" runat="server" CssClass="form-control" meta:resourcekey="TextBox_CommercialRegistrationNumResource1"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal10" Text="Date de création" meta:resourcekey="Literal10Resource1"></asp:Literal></label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal11" Text="تاريخ الإحداث" meta:resourcekey="Literal11Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RFV__CreationDateCompany" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_CreationDateCompany" ForeColor="Red" meta:resourcekey="RFV__CreationDateCompanyResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
              <asp:CompareValidator
                                        ID="CompareEndTodayValidator"
                                        runat="server"
                                        ControlToValidate="TextBox_CreationDateCompany" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Operator="LessThanEqual" Type="Date"
                    meta:resourcekey="YErr1"    >
                                 <i class="fa fa-warning tooltips"></i> la date inférieure ou égale à la date du jour | التاريخ أقل أو يساوي تاريخ اليوم
                                    </asp:CompareValidator>
            <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                <asp:TextBox ID="TextBox_CreationDateCompany" runat="server" CssClass="form-control" meta:resourcekey="TextBox_CreationDateCompanyResource1"></asp:TextBox>
                <span class="input-group-btn">
                    <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                </span>
            </div>
        </div>
    </div>   
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal12" Text="Date début d'activité" meta:resourcekey="Literal12Resource1"></asp:Literal></label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal13" Text="تاريخ بداية النشاط المزاول" meta:resourcekey="Literal13Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RFV_DateOfStartActivity" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_DateOfStartActivity" ForeColor="Red" meta:resourcekey="RFV_DateOfStartActivityResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
              <asp:CompareValidator
                                        ID="CompareEndTodayValidator2"
                                        runat="server"
                                        ControlToValidate="TextBox_DateOfStartActivity" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Operator="LessThanEqual" Type="Date"
                                    meta:resourcekey="YErr1"       >
                               <i class="fa fa-warning tooltips"></i> la date inférieure ou égale à la date du jour | التاريخ أقل أو يساوي تاريخ اليوم
                                    </asp:CompareValidator>
            <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                <asp:TextBox ID="TextBox_DateOfStartActivity" runat="server" CssClass="form-control" meta:resourcekey="TextBox_DateOfStartActivityResource1"></asp:TextBox>
                <span class="input-group-btn">
                    <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                </span>
            </div>
        </div>
    </div>
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal14" Text="Nombre d'emplois" meta:resourcekey="Literal14Resource1"></asp:Literal></label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal15" Text="عدد مناصب الشغل" meta:resourcekey="Literal15Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RFV_NumberOfJobPositions" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_NumberOfJobPositions" ForeColor="Red" meta:resourcekey="RFV_NumberOfJobPositionsResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="REV_NumberOfJobPositions" runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                ControlToValidate="TextBox_NumberOfJobPositions" ValidationExpression="[0-9]+" meta:resourcekey="REV_NumberOfJobPositionsResource1">
                        <i class="fa fa-warning tooltips"></i> Chiffres uniquement | أرقام فقط
            </asp:RegularExpressionValidator>
            <asp:TextBox ID="TextBox_NumberOfJobPositions" runat="server" CssClass="form-control" meta:resourcekey="TextBox_NumberOfJobPositionsResource1"></asp:TextBox>
        </div>
    </div>
</div>
<div class="row">
   
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal16" Text="Capital" meta:resourcekey="Literal16Resource1"></asp:Literal></label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal17" Text="رأس المال" meta:resourcekey="Literal17Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RFV_Capital" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_Capital" ForeColor="Red" meta:resourcekey="RFV_CapitalResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="REV_Capital" runat="server" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                ControlToValidate="TextBox_Capital" SetFocusOnError="True" ValidationExpression="\d+(\,\d+)?" meta:resourcekey="REV_CapitalResource1">
                        <i class="fa fa-warning tooltips"></i> Entrez un décimal valide (exp: 14,123)
            </asp:RegularExpressionValidator>
            <asp:TextBox ID="TextBox_Capital" runat="server" CssClass="form-control" meta:resourcekey="TextBox_CapitalResource1"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal18" Text="Statut juridique" meta:resourcekey="Literal18Resource1"></asp:Literal></label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal19" Text="النظام القانوني" meta:resourcekey="Literal19Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RFV_LegalSystem" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_LegalSystem" ForeColor="Red" meta:resourcekey="RFV_LegalSystemResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:DropDownList ID="DropDownList_LegalSystem" runat="server" CssClass="form-control"></asp:DropDownList>  <%--meta:resourcekey="TextBox_LegalSystemResource1"--%>
        </div>
    </div>   
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal20" Text="Adresse siége social" meta:resourcekey="Literal20Resource1"></asp:Literal></label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal21" Text="المقر الاجتماعي" meta:resourcekey="Literal21Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RFV_SocialHeadquarters" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_SocialHeadquarters" ForeColor="Red" meta:resourcekey="RFV_SocialHeadquartersResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:TextBox ID="TextBox_SocialHeadquarters" runat="server" CssClass="form-control" meta:resourcekey="TextBox_SocialHeadquartersResource1"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal22" Text="Adresse usine" meta:resourcekey="Literal22Resource1"></asp:Literal> </label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal23" Text="مقر المصنع أو الورشة" meta:resourcekey="Literal23Resource1"></asp:Literal></label>
            <%-- <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_headquartersOfFactoryOrWorkshop" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>--%>
            <asp:TextBox ID="TextBox_headquartersOfFactoryOrWorkshop" runat="server" CssClass="form-control" meta:resourcekey="TextBox_headquartersOfFactoryOrWorkshopResource1"></asp:TextBox>
        </div>
    </div>
</div>
<div class="row">   
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal24" Text="Adresse dépôt" meta:resourcekey="Literal24Resource1"></asp:Literal> </label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal25" Text="مقر المستودع" meta:resourcekey="Literal25Resource1"></asp:Literal></label>
            <asp:TextBox ID="TextBox_headquartersOfStore" runat="server" CssClass="form-control" meta:resourcekey="TextBox_headquartersOfStoreResource1"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-3" runat="server" visible="false">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal26" Text="Personne responsable" meta:resourcekey="Literal26Resource1"></asp:Literal></label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal27" Text="إسم المسؤول" meta:resourcekey="Literal27Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RFV_ResponsiblePerson" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_ResponsiblePerson" ForeColor="Red" meta:resourcekey="RFV_ResponsiblePersonResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:TextBox ID="TextBox_ResponsiblePerson" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ResponsiblePersonResource1"></asp:TextBox>
        </div>
    </div>
  
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal28" Text="Adresse e-mail" meta:resourcekey="Literal28Resource1"></asp:Literal></label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal29" Text="البريد الالكتروني" meta:resourcekey="Literal29Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RFV_Email" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_Email" ForeColor="Red" meta:resourcekey="RFV_EmailResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="REV_Email" runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                ControlToValidate="TextBox_Email"
                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" meta:resourcekey="REV_EmailResource1">
                        <i class="fa fa-warning tooltips"></i> Email invalide ايميل غير صحيح
            </asp:RegularExpressionValidator>
            <asp:TextBox ID="TextBox_Email" runat="server" CssClass="form-control" meta:resourcekey="TextBox_EmailResource1"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-3">
        <div class="form-group">
            <label class="control-label"><asp:Literal runat="server" ID="Literal30" Text="Téléphone" meta:resourcekey="Literal30Resource1"></asp:Literal></label>
            <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal31" Text="رقم الهاتف" meta:resourcekey="Literal31Resource1"></asp:Literal></label>
            <asp:RequiredFieldValidator ID="RFV_NumTel" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_NumTel" ForeColor="Red" meta:resourcekey="RFV_NumTelResource1">
                        <i class="fa fa-warning tooltips"></i>
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="REV_NumTel" runat="server" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                ControlToValidate="TextBox_NumTel" SetFocusOnError="True" ValidationExpression="(0|\+212)[1-9]( *[0-9]{2}){4}" meta:resourcekey="REV_NumTelResource1">
                        <i class="fa fa-warning tooltips"></i> Numéro téléphone non valide ! رقم الهاتف غير صحيح
            </asp:RegularExpressionValidator>
            <asp:TextBox ID="TextBox_NumTel" runat="server" CssClass="form-control" meta:resourcekey="TextBox_NumTelResource1"></asp:TextBox>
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
            <div class="col-md-3">
                <div class="form-group">
                    <label class="control-label"><asp:Literal runat="server" ID="Literal32" Text="Région" meta:resourcekey="Literal32Resource1"></asp:Literal></label>
                    <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal33" Text="المنطقة" meta:resourcekey="Literal33Resource1"></asp:Literal></label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" InitialValue="-1" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="DropDownList_Region" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource1">
                        <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:DropDownList runat="server" ID="DropDownList_Region" AppendDataBoundItems="True" AutoPostBack="True" OnSelectedIndexChanged="DropDownList_Region_SelectedIndexChanged" CssClass="form-control" meta:resourcekey="DropDownList_RegionResource1">
                        <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource1"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <div class="col-md-3">
                <div class="form-group">
                    <label class="control-label"><asp:Literal runat="server" ID="Literal34" Text="Province/Préfecture" meta:resourcekey="Literal34Resource1"></asp:Literal></label>
                    <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal35" Text="المقاطعة / المحافظة" meta:resourcekey="Literal35Resource1"></asp:Literal></label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" InitialValue="-1" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="DropDownList_Province" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource2">
                        <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:DropDownList runat="server" Enabled="False" ID="DropDownList_Province" AutoPostBack="True" OnSelectedIndexChanged="DropDownList_Province_SelectedIndexChanged" CssClass="form-control" meta:resourcekey="DropDownList_ProvinceResource1">
                        <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource2"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>         
            <div class="col-md-3">
                <div class="form-group">
                    <label class="control-label"><asp:Literal runat="server" ID="Literal36" Text="Commune/Ville" meta:resourcekey="Literal36Resource1"></asp:Literal></label>
                    <label class="control-label" style="direction: rtl; float: right"><asp:Literal runat="server" ID="Literal37" Text="البلدية / المدينة" meta:resourcekey="Literal37Resource1"></asp:Literal></label>
                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" InitialValue="-1" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="DropDownList_Commune" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource3">
                        <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:DropDownList runat="server" Enabled="False" ID="DropDownList_Commune" CssClass="form-control" meta:resourcekey="DropDownList_CommuneResource1">
                        <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource3"></asp:ListItem>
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
       <%-- validator1 = document.getElementById('<%= CustomValidator_Uniqueness.ClientID %>'); youssef 13062024  --%>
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
        <%--validator20 = document.getElementById('<%= RFV_ResponsiblePerson.ClientID %>');--%>
        validator22 = document.getElementById('<%= RFV_Email.ClientID %>');
        validator23 = document.getElementById('<%= REV_Email.ClientID %>');

        /*validator1.isvalid && 13062024 */

        return (validator2.isvalid && validator3.isvalid && validator4.isvalid && validator5.isvalid && validator6.isvalid
            && validator8.isvalid && validator9.isvalid && validator10.isvalid && validator11.isvalid && validator12.isvalid
            && validator13.isvalid && validator14.isvalid && validator15.isvalid && validator16.isvalid && validator17.isvalid && validator18.isvalid
            && validator19.isvalid && validator22.isvalid && validator23.isvalid);   /*&& validator20.isvalid*/
        /*return false;*/
    }
</script>
