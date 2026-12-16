<%@ Page Language="C#" EnableEventValidation="false" AutoEventWireup="true" MasterPageFile="~/MasterPage2.Master" CodeBehind="PlasticRMTransformersDetail.aspx.cs" Inherits="DeclarantPortal.ActivityDeclaration.PlasticRmTransformersDetail" Culture="auto" meta:resourcekey="PageResource1" UICulture="auto" %>

<%@ MasterType VirtualPath="~/MasterPage2.Master" %>
<%@ Register Src="~/UserControls/DeclarationLegalInformations.ascx" TagPrefix="uc1" TagName="DeclarationLegalInformations" %>
<%@ Register Src="~/UserControls/DocumentsV2.ascx" TagPrefix="uc1" TagName="DocumentsV2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title">
        <asp:Literal ID="Literal" runat="server" visible="false" Text="Déclaration conformément à l'article 4-2 de la loi 57.18" meta:resourcekey="LiteralResource1"></asp:Literal>
    </h3>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb" id="ulBreadcrumb" runat="server">
        <li><i class="fa fa-home"></i>
            <a href="../Accueil.aspx">
                <asp:Literal ID="Literal1" runat="server" Text="Accueil الرئيسة" meta:resourcekey="Literal1Resource1"></asp:Literal></a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#" runat="server" id="SecondA">
                <asp:Literal ID="Literal2" runat="server" Text="Déclaration de l’activité" meta:resourcekey="Literal2Resource1"></asp:Literal></a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#" runat="server" id="ThirdA">
                <asp:Literal ID="Literal3" runat="server" Text="Correction" meta:resourcekey="Literal3Resource1"></asp:Literal></a>
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Conditional" ChildrenAsTriggers="False">
        <Triggers>
            <asp:PostBackTrigger ControlID="LinkButton_Validate" />
            <%-- <asp:PostBackTrigger ControlID="LinkButton_SaveActivityDeclaration" />--%>
        </Triggers>
        <ContentTemplate>
            <div class="portlet light bg-inverse"  id="PageContent" runat="server">
                <div class="portlet-title">
                    <div class="caption" runat="server" id="captioFr">
                        <i class="icon-equalizer font-red-sunglo"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase">
                            <asp:Literal ID="Literal4" runat="server" Text="Transformateurs de la matière première plastique" meta:resourcekey="Literal4Resource1"></asp:Literal></span>
                        <span class="caption-helper"></span>
                    </div>
                    <div class="caption" style="float: right; direction: rtl;" runat="server" id="captioAr">
                        <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase">
                            <asp:Literal ID="Literal5" runat="server" Text="المحولين للمادة الأولية البلاستيكية" meta:resourcekey="Literal5Resource1"></asp:Literal></span>
                        <span class="caption-helper"></span>
                    </div>
                </div>
                <div class="portlet-body form">
                    <div class="tabbable-custom nav-justified">
                        <ul class="nav nav-tabs nav-justified">
                            <li id="liTraitement" class="active" runat="server">
                                <a href="#<%= tab_1_1_1.ClientID %>" data-toggle="tab">
                                    <asp:Literal ID="Literal6" runat="server" Text="Traitement | معالجة" meta:resourcekey="Literal6Resource1"></asp:Literal>
                                </a>
                            </li>
                               <li id="liGeneralInformations" runat="server">
                                <a href="#tab_1_1_2" data-toggle="tab">
                                    <asp:Literal ID="Literal7" runat="server" Text="Informations légales | المعلومات القانونية" meta:resourcekey="Literal7Resource1"></asp:Literal>
                                    <asp:CustomValidator ID="CustomValidator_ValidateFirstTab" runat="server" Display="Dynamic" ValidateEmptyText="True" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate"
                                        ClientValidationFunction="CustomValidator_FirstTab" SetFocusOnError="True" meta:resourcekey="CustomValidator_ValidateFirstTabResource1"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>

                           
                            <li>
                                <a href="#tab_1_1_3" data-toggle="tab">
                                    <asp:Literal ID="Literal8" runat="server" Text="Activité | النشاط" meta:resourcekey="Literal8Resource1"></asp:Literal>
                                    <asp:CustomValidator ID="CustomValidator_ValidateSecondTab" runat="server" Display="Dynamic" ValidateEmptyText="True" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate"
                                        ClientValidationFunction="CustomValidator_SecondTab" SetFocusOnError="True" meta:resourcekey="CustomValidator_ValidateSecondTabResource1"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>
                           <li id="liDocument">
                                <a id="aDocument" href="#tab_1_1_4" data-toggle="tab">
                                    <asp:Literal ID="Literal9" runat="server" Text="Documents | المستندات" meta:resourcekey="Literal9Resource1"></asp:Literal>
                                    <asp:CustomValidator ID="CustomValidator_ValidateThirdTab" runat="server" Display="Dynamic" ValidateEmptyText="True" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate"
                                        ClientValidationFunction="CustomValidator_ThirdTab" SetFocusOnError="True" meta:resourcekey="CustomValidator_ValidateThirdTabResource1"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>
                           
                        </ul>
                        <div class="tab-content">
                            <div class="tab-pane active" id="tab_1_1_1" runat="server">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                        <div class="row" runat="server" id="AfficheCommentaire">
                                            <div class="col-md-3"></div>
                                            <div class="col-md-6">
                                                <div class="note note-danger">
                                                    <h4 class="block">
                                                        <span style="float: left; direction: ltr;">
                                                            <asp:Literal ID="Literal10" runat="server" Text="Cause de renvoi" meta:resourcekey="Literal10Resource1"></asp:Literal></span>
                                                        <span style="float: right; direction: rtl;">
                                                            <asp:Literal ID="Literal11" runat="server" Text="سبب الإرجاع" meta:resourcekey="Literal11Resource1"></asp:Literal></span>
                                                    </h4>
                                                    <br />
                                                    <p runat="server" id="ReturnReason">
                                                    </p>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-3"></div>
                                            <div class="col-md-6">
                                                <div class="form-group">
                                                    <label class="control-label">
                                                        <asp:Literal ID="Literal12" runat="server" Text="Commentaire" meta:resourcekey="Literal12Resource1"></asp:Literal></label>
                                                    <label class="control-label" style="direction: rtl; float: right">
                                                        <asp:Literal ID="Literal13" runat="server" Text="تعليق" meta:resourcekey="Literal13Resource1"></asp:Literal></label>
                                                    <asp:TextBox ID="TextBox_Comment" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" meta:resourcekey="TextBox_CommentResource1"></asp:TextBox>
                                                    <span class="help-block">
                                                        <asp:Literal ID="Literal14" runat="server" Text="Ce commentaire est facultatif .. تعليق اختياري" meta:resourcekey="Literal14Resource1"></asp:Literal></span>
                                                </div>
                                            </div>
                                        </div>
                                     
                                      
                                        <div class="row">
                                            <div class="col-md-3"></div>
                                            <div class="col-md-6">
                                                <asp:LinkButton runat="server" Visible="false"  ID="LinkButton_SaveData" CssClass="btn green btn-block" OnClick="LinkButton_SaveData_Click" meta:resourcekey="LinkButton_LinkButton_SaveData">
                                            Enregistrer sans envoyer | تسجيل بدون إرسال 
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                          <br />
                                           <div class="row">
                                            <div class="col-md-3"></div>
                                            <div class="col-md-6">
                                                      <asp:UpdatePanel ID="updatePaneLinkButton_Validate" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                                                <asp:LinkButton Enabled="false" runat="server" ValidationGroup="ActivityDeclarationValidate" ID="LinkButton_Validate" CssClass="btn blue btn-block" OnClick="LinkButton_Validate_Click" meta:resourcekey="LinkButton_ValidateResource1">
                                            Valider et envoyer la correction | تحقق و أرسل التصحيح
                                                </asp:LinkButton>
                             </ContentTemplate>
                    </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_2">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <br />
                                                <div class="row">
                                                <%--    <div class="col-md-1"></div>--%>
                                                    <div class="col-md-6">
                                                        <asp:CustomValidator runat="server" Display="Dynamic" ForeColor="Red" ID="CustomValidator_CompanyPhysicalPerson" ValidationGroup="ActivityDeclarationValidate"
                                                            ClientValidationFunction="CustomValidator_CompanyPhysicalPerson_FV" meta:resourcekey="CustomValidator_CompanyPhysicalPersonResource1">
                                                            <i class="fa fa-warning tooltips"></i> Au moins l'un des deux cases à cocher : Entreprise, Personne physique doit être cochée | يجب وضع علامة واحدة على الأقل من بين مربعي الاختيار : شركة، شخص مادي
                                                        </asp:CustomValidator>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                 <%--   <div class="col-md-1"></div>--%>
                                                  <%--  <div class="col-md-6">
                                                        <div class="form-group" runat="server" Visible="false">
                                                            <asp:TextBox runat="server" ID="TextBox_ToValidate" Visible="False" meta:resourcekey="TextBox_ToValidateResource1"></asp:TextBox>
                                                            <label class="control-label"></label>
                                                            <label class="control-label" style="direction: rtl; float: right"></label>
                                                            <div class="input-group">
                                                                <div class="icheck-inline">
                                                                    <label>
                                                                        <asp:RadioButton Visible="false" runat="server" GroupName="IsCompany" Checked="True" ID="RadioButton_IsCompany" AutoPostBack="True" OnCheckedChanged="CheckBox_IsCompany_CheckedChanged" CssClass="icheck" meta:resourcekey="RadioButton_IsCompanyResource1" />
                                                                        <asp:Literal ID="Literal15" runat="server" Text="Entreprise | شركة" meta:resourcekey="Literal15Resource1"></asp:Literal>
                                                                    </label>
                                                                    <label class="">
                                                                        <asp:RadioButton Visible="false" runat="server" GroupName="IsCompany" ID="RadioButton_IsPhysicalPerson" AutoPostBack="True" OnCheckedChanged="CheckBox_IsPhysicalPerson_CheckedChanged" CssClass="icheck" meta:resourcekey="RadioButton_IsPhysicalPersonResource1" />
                                                                        <asp:Literal ID="Literal16" runat="server" Text="Personne physique | شخص مادي" meta:resourcekey="Literal16Resource1"></asp:Literal>
                                                                    </label>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>--%>
                                                      <div class="col-md-12">
                                                        <div class="form-group">
                                                            <label class="control-label">
                                                                <asp:Literal ID="Literal19" runat="server" Text="Approvisionnement en matière première" meta:resourcekey="Literal19Resource1"></asp:Literal></label>
                                                            <label class="control-label" style="direction: rtl; float: right">
                                                                <asp:Literal ID="Literal20" runat="server" Text="توريد المادة الأولية" meta:resourcekey="Literal20Resource1"></asp:Literal></label>
                                                            <asp:RequiredFieldValidator ID="RFV_RawMaterialSupply" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_RawMaterialSupply" ForeColor="Red" meta:resourcekey="RFV_RawMaterialSupplyResource1">
                                                                 <i class="fa fa-warning tooltips"></i>
                                                            </asp:RequiredFieldValidator>
                                                            <asp:DropDownList runat="server" ID="DropDownList_RawMaterialSupply" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_RawMaterialSupply_SelectedIndexChanged" CssClass="form-control" AppendDataBoundItems="True" meta:resourcekey="DropDownList_RawMaterialSupplyResource1">
                                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource2"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                  
                                                </div>
                                                <div class="row">
                                                  <%--  <div class="col-md-1"></div>--%>
                                                    <div class="col-md-6">
                                                        <div class="form-group">
                                                            <label class="control-label">
                                                                <asp:Literal ID="Literal17" runat="server" Text="Source d'approvisonnement de la matière première recyclée" meta:resourcekey="Literal17Resource1"></asp:Literal></label>
                                                            <label class="control-label" style="direction: rtl; float: right">
                                                                <asp:Literal ID="Literal18" runat="server" Text="مصدر توريد المادة الأولية المعاد تدويرها" meta:resourcekey="Literal18Resource1"></asp:Literal></label>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator_SourceOfRecycledRawMaterial" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_SourceOfRecycledRawMaterial" ForeColor="Red" meta:resourcekey="RequiredFieldValidator_SourceOfRecycledRawMaterialResource1">
                                                                 <i class="fa fa-warning tooltips"></i>
                                                            </asp:RequiredFieldValidator>
                                                            <asp:DropDownList runat="server" ID="DropDownList_SourceOfRecycledRawMaterial" CssClass="form-control" AppendDataBoundItems="True" meta:resourcekey="DropDownList_SourceOfRecycledRawMaterialResource1">
                                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource1"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-6">
                                                        <div class="form-group">
                                                            <label class="control-label">
                                                                <asp:Literal ID="Literal21" runat="server" Text="Source d'approvisonnement de la matière première" meta:resourcekey="Literal21Resource1"></asp:Literal></label>
                                                            <label class="control-label" style="direction: rtl; float: right">
                                                                <asp:Literal ID="Literal22" runat="server" Text="مصدر توريد المادة الأولية" meta:resourcekey="Literal22Resource1"></asp:Literal></label>
                                                            <asp:RequiredFieldValidator ID="RFV_SourceSupplyOfRawMaterial" runat="server" SetFocusOnError="True" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_SourceSupplyOfRawMaterial" ForeColor="Red" meta:resourcekey="RFV_SourceSupplyOfRawMaterialResource1">
                                                                 <i class="fa fa-warning tooltips"></i>
                                                            </asp:RequiredFieldValidator>
                                                            <asp:DropDownList runat="server" ID="DropDownList_SourceSupplyOfRawMaterial" CssClass="form-control" AppendDataBoundItems="True" meta:resourcekey="DropDownList_SourceSupplyOfRawMaterialResource1">
                                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource3"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>
                                                <uc1:DeclarationLegalInformations runat="server" ID="DeclarationLegalInformations" />
                                                <br />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_3">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label class="control-label">
                                                        <asp:Literal ID="Literal23" runat="server" Text="Activité déclarée" meta:resourcekey="Literal23Resource1"></asp:Literal></label>
                                                    <label class="control-label" style="direction: rtl; float: right">
                                                        <asp:Literal ID="Literal24" runat="server" Text="النشاط المصرح به للشركة" meta:resourcekey="Literal24Resource1"></asp:Literal></label>
                                                    <%--  <asp:RequiredFieldValidator ID="RFV_PrimaryActivityOfCompany" SetFocusOnError="True" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_PrimaryActivityOfCompany" ForeColor="Red" meta:resourcekey="RFV_PrimaryActivityOfCompanyResource1">
                                                <i class="fa fa-warning tooltips"></i>
                                                    </asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="TextBox_PrimaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_PrimaryActivityOfCompanyResource1"></asp:TextBox>--%>
                                                    <%--youssef 20042024 --%>
                                                    <asp:CheckBoxList runat="server" RepeatColumns="2" RepeatDirection="Vertical" ID="CheckBoxList_ActivitesDeclarantes"></asp:CheckBoxList>
                                                </div>
                                            </div>
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label class="control-label">
                                                        <asp:Literal ID="Literal25" runat="server" Text="Activité exercée de la société" meta:resourcekey="Literal25Resource1"></asp:Literal>
                                                    </label>
                                                    <label class="control-label" style="direction: rtl; float: right">
                                                        <asp:Literal ID="Literal26" runat="server" Text="النشاط المزاول للشركة" meta:resourcekey="Literal26Resource1"></asp:Literal></label>
                                                    <asp:TextBox ID="TextBox_SecondaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_SecondaryActivityOfCompanyResource1"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <br />
                                        <asp:UpdatePanel ID="UpdatePanel_MechanismHangar" runat="server" UpdateMode="Conditional">
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="LinkButton_AddMechanismHangar" />
                                            </Triggers>
                                            <ContentTemplate>
                                                <div>
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <h4>
                                                                <span>
                                                                    <asp:Literal ID="Literal28" runat="server" Text="Parc machines" meta:resourcekey="Literal28Resource1"></asp:Literal></span>
                                                                <span style="direction: rtl; float: right">
                                                                    <asp:Literal ID="Literal27" runat="server" Text="حظيرة الآليات" meta:resourcekey="Literal27Resource1"></asp:Literal></span>
                                                            </h4>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                                <br />
                                                                <div class="row">
                                                                    <div class="col-md-12">
                                                                        <asp:GridView ID="GridView_MechanismHangar" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté | لم تتم إضافة أي معلومات"
                                                                            CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" OnRowCommand="GridView_MechanismHangar_RowCommand" meta:resourcekey="GridView_MechanismHangarResource1">
                                                                            <Columns>
                                                                                <asp:BoundField HeaderText="Activité de la machine | نشاط الآلية" DataField="MechanismActivity.CompoundName" meta:resourcekey="BoundFieldResource1">
                                                                                    
                                                                                </asp:BoundField>
                                                                                <asp:BoundField HeaderText="Usine | المصنع" DataField="Factory.CompoundName" meta:resourcekey="BoundFieldResource2">
                                                                                    
                                                                                </asp:BoundField>
                                                                                <asp:BoundField HeaderText="N° de série | الرقم التسلسلي" DataField="SerialNumber" meta:resourcekey="BoundFieldResource3">
                                                                                    
                                                                                </asp:BoundField>
                                                                                <asp:BoundField HeaderText="Capacité journalière (en tonnes) | الطاقة الإنتاجية اليومية (بالطن)" DataField="DailyProductionCapacity__tons_" meta:resourcekey="BoundFieldResource4">
                                                                                    
                                                                                </asp:BoundField>
                                                                                <asp:TemplateField HeaderText="Actions" meta:resourcekey="TemplateFieldResource1" HeaderStyle-CssClass="text-center">
                                                                                    <ItemTemplate>
                                                                                        <asp:LinkButton runat="server" ToolTip="Supprimer" CssClass="btn red delete" CommandName="DeleteMechanism" CommandArgument='<%# Container.DataItemIndex %>' meta:resourcekey="LinkButtonResource1">
                                                                                               <i class="fa fa-trash"></i>
                                                                                        </asp:LinkButton>
                                                                                    </ItemTemplate>
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                            <EmptyDataRowStyle HorizontalAlign="Center" />
                                                                        </asp:GridView>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                                <div id="div_AddMechanismHangar" runat="server">
                                                                    <div class="row">
                                                                        <div class="col-md-3">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">
                                                                                    <asp:Literal ID="Literal29" runat="server" Text="Activité de la machine" meta:resourcekey="Literal29Resource1"></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right">
                                                                                    <asp:Literal ID="Literal30" runat="server" Text="نشاط الآلية" meta:resourcekey="Literal30Resource1"></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ValidationGroup="AddMechanismHangar" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_MechanismActivity" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource1">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">
                                                                                    <asp:Literal ID="Literal31" runat="server" Text="L'Usine" meta:resourcekey="Literal31Resource1"></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right">
                                                                                    <asp:Literal ID="Literal32" runat="server" Text="المصنع" meta:resourcekey="Literal32Resource1"></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ValidationGroup="AddMechanismHangar" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_MechanismHangarFactory" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource2">
                                                                                    <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">
                                                                                    <asp:Literal ID="Literal33" runat="server" Text="N° de série" meta:resourcekey="Literal33Resource1"></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right">
                                                                                    <asp:Literal ID="Literal34" runat="server" Text="الرقم التسلسلي" meta:resourcekey="Literal34Resource1"></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddMechanismHangar" Display="Dynamic" ControlToValidate="TextBox_SerialNumber" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource3">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="True" ForeColor="Red" ValidationGroup="AddMechanismHangar" Display="Dynamic"
                                                                                    ControlToValidate="TextBox_SerialNumber" ValidationExpression="[a-zA-Z0-9]+" meta:resourcekey="RegularExpressionValidatorResource1"> 
                                                                                <i class="fa fa-warning tooltips"></i> Chiffres et lettres uniquement !
                                                                                </asp:RegularExpressionValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-2">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">
                                                                                    <asp:Literal ID="Literal35" runat="server" Text="Capacité journalière (en tonnes)" meta:resourcekey="Literal35Resource1"></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right">
                                                                                    <asp:Literal ID="Literal36" runat="server" Text="الطاقة الإنتاجية اليومية (بالطن)" meta:resourcekey="Literal36Resource1"></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddMechanismHangar" Display="Dynamic" ControlToValidate="TextBox_DailyProductionCapacity" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource4">
                                                                                 <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddMechanismHangar" Display="Dynamic"
                                                                                    ControlToValidate="TextBox_DailyProductionCapacity" SetFocusOnError="True" ValidationExpression="\d+(\,\d+)?" meta:resourcekey="RegularExpressionValidatorResource2">
                                                                                   <i class="fa fa-warning tooltips"></i> Entrez un décimal valide (exp: 14,123)
                                                                                </asp:RegularExpressionValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-1">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="display: none"></label>
                                                                                <label class="control-label" style="direction: rtl; float: right; display: none"></label>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="row">
                                                                        <div class="col-md-3">
                                                                            <div class="input-group">
                                                                                <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_MechanismActivity" AppendDataBoundItems="True" meta:resourcekey="DropDownList_MechanismActivityResource1">
                                                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource4"></asp:ListItem>
                                                                                </asp:DropDownList>
                                                                                <div class="input-group-btn">
                                                                                    <asp:LinkButton runat="server" class="btn red-pink" OnClientClick=" $('#AddMechanismActivityModal').modal(); $('#AddMechanismActivityModal').find('input[name=text]').val(''); return false;" ToolTip="Ajouter un élément si il n'existe pas dans la liste | أضف عنصرًا إذا لم يكن موجودًا في القائمة" meta:resourcekey="LinkButtonResource2">
                                                                                    <i class="fa fa-plus"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_MechanismHangarFactory" AppendDataBoundItems="True" meta:resourcekey="DropDownList_MechanismHangarFactoryResource1">
                                                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource5"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <asp:TextBox runat="server" ID="TextBox_SerialNumber" CssClass="form-control" meta:resourcekey="TextBox_SerialNumberResource1"></asp:TextBox>
                                                                        </div>
                                                                        <div class="col-md-2">
                                                                            <asp:TextBox runat="server" ID="TextBox_DailyProductionCapacity" CssClass="form-control" meta:resourcekey="TextBox_DailyProductionCapacityResource1"></asp:TextBox>
                                                                        </div>
                                                                        <div class="col-md-1">
                                                                            <asp:LinkButton ID="LinkButton_AddMechanismHangar" runat="server" ValidationGroup="AddMechanismHangar" ToolTip="Ajouter | أضف" CssClass="btn btn-icon-only green" OnClick="LinkButton_AddMechanismHangar_Click" meta:resourcekey="LinkButton_AddMechanismHangarResource1">
                                                                            <i class="fa fa-plus"></i>
                                                                            </asp:LinkButton>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div id="AddMechanismActivityModal" class="modal fade" tabindex="-1" aria-hidden="true">
                                                    <div class="modal-dialog">
                                                        <div class="modal-content">
                                                            <div class="modal-header">
                                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                                <h4 class="modal-title">
                                                                    <span>
                                                                        <asp:Literal ID="Literal37" runat="server" Text="Activité de la machine" meta:resourcekey="Literal37Resource1"></asp:Literal></span>
                                                                    <span style="direction: rtl; float: right">
                                                                        <asp:Literal ID="Literal38" runat="server" Text="نشاط الآلية" meta:resourcekey="Literal38Resource1"></asp:Literal></span>
                                                                </h4>
                                                            </div>
                                                            <div class="modal-body" style="height: 150px">
                                                                <div class="row">
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label">
                                                                                <asp:Literal ID="Literal39" runat="server" Text="Nom en français" meta:resourcekey="Literal39Resource1"></asp:Literal></label>
                                                                            <label class="control-label" style="direction: rtl; float: right">
                                                                                <asp:Literal ID="Literal40" runat="server" Text="الاسم بالفرنسية" meta:resourcekey="Literal40Resource1"></asp:Literal></label>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddMechanismActivity" Display="Dynamic" ControlToValidate="TextBox_MechanismActivityFrName" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource5">
                                                                                     <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:CustomValidator ID="CustomValidator_MechanismActivity" runat="server" ForeColor="Red" SetFocusOnError="True" AutoPostBack="false" OnServerValidate="CustomValidator_MechanismActivity_ServerValidate"
                                                                                ControlToValidate="TextBox_MechanismActivityFrName" Display="Dynamic" ValidationGroup="AddMechanismActivity" meta:resourcekey="CustomValidator_MechanismActivityResource1">
                                                                                        <br /> <i class="fa fa-warning tooltips"></i> Ce nom existe déjà ! <span style="direction:rtl; float:right;">هذا الاسم موجود !</span>
                                                                            </asp:CustomValidator>
                                                                            <asp:TextBox ID="TextBox_MechanismActivityFrName" runat="server" CssClass="form-control" meta:resourcekey="TextBox_MechanismActivityFrNameResource1"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label">
                                                                                <asp:Literal ID="Literal41" runat="server" Text="Nom en arabe" meta:resourcekey="Literal41Resource1"></asp:Literal></label>
                                                                            <label class="control-label" style="direction: rtl; float: right">
                                                                                <asp:Literal ID="Literal42" runat="server" Text="الاسم بالعربية" meta:resourcekey="Literal42Resource1"></asp:Literal></label>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddMechanismActivity" Display="Dynamic" ControlToValidate="TextBox_MechanismActivityArName" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource6">
                                                                                      <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:TextBox ID="TextBox_MechanismActivityArName" runat="server" CssClass="form-control" meta:resourcekey="TextBox_MechanismActivityArNameResource1"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <button type="button" data-dismiss="modal" class="btn default">
                                                                    <asp:Literal ID="Literal66" runat="server" Text="Annuler | إلغاء" meta:resourcekey="Literal66Resource"></asp:Literal></button>
                                                                <asp:LinkButton ID="LinkButton_AddMechanismActivity" ValidationGroup="AddMechanismActivity" runat="server" CssClass="btn green" OnClick="LinkButton_AddMechanismActivity_Click" meta:resourcekey="LinkButton_AddMechanismActivityResource1">Sauvegarder | حفظ</asp:LinkButton>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <br />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <asp:UpdatePanel ID="UpdatePanel_ManufacturedProduct" runat="server" UpdateMode="Conditional">
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="LinkButton_AddManufacturedProduct" />
                                                <asp:AsyncPostBackTrigger ControlID="LinkButton_AddProduct" />
                                                <asp:AsyncPostBackTrigger ControlID="LinkButton_AddMaterialType" />
                                            </Triggers>
                                            <ContentTemplate>
                                                <div>
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <h4>
                                                                <span>
                                                                    <asp:Literal ID="Literal43" runat="server" Text="Produits fabriqués" meta:resourcekey="Literal43Resource1"></asp:Literal></span>
                                                                <span style="direction: rtl; float: right">
                                                                    <asp:Literal ID="Literal44" runat="server" Text="المنتوجات المصنعة" meta:resourcekey="Literal44Resource1"></asp:Literal></span>
                                                            </h4>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                                <br />
                                                                <div class="row">
                                                                    <div class="col-md-12">
                                                                        <asp:GridView ID="GridView_ManufacturedProduct" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté | لم تتم إضافة أي معلومات"
                                                                            CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" OnRowCommand="GridView_ManufacturedProduct_RowCommand" meta:resourcekey="GridView_ManufacturedProductResource1">
                                                                            <Columns>
                                                                                <asp:BoundField HeaderText="Produit | المنتوج" DataField="Product.CompoundName" meta:resourcekey="BoundFieldResource5">
                                                                                    
                                                                                </asp:BoundField>
                                                                                <asp:BoundField HeaderText="Usine | المصنع" DataField="Factory.CompoundName" meta:resourcekey="BoundFieldResource6">
                                                                                    
                                                                                </asp:BoundField>
                                                                                <asp:BoundField HeaderText="Description du produit fabriqué | وصف المنتوج المصنع" DataField="Description" meta:resourcekey="BoundFieldResource7">
                                                                                    
                                                                                </asp:BoundField>
                                                                                <asp:TemplateField HeaderText="Type de matière utilisée | نوعية المواد المستعملة" meta:resourcekey="TemplateFieldResource2">
                                                                                    <ItemTemplate>
                                                                                        <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                                                            <ItemTemplate>[ <%# Eval("CompoundName") %> ]</ItemTemplate>
                                                                                        </asp:Repeater>
                                                                                    </ItemTemplate>
                                                                                    
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Actions" meta:resourcekey="TemplateFieldResource3">
                                                                                    <ItemTemplate>
                                                                                        <asp:LinkButton runat="server" ToolTip="Supprimer" CssClass="btn red delete" CommandName="DeleteProduct" CommandArgument='<%# Container.DataItemIndex %>' meta:resourcekey="LinkButtonResource3">
                                                                                            <i class="fa fa-trash"></i>
                                                                                        </asp:LinkButton>
                                                                                    </ItemTemplate>
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                            <EmptyDataRowStyle HorizontalAlign="Center" />
                                                                        </asp:GridView>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                                <div id="div_AddManufacturedProduct" runat="server">
                                                                    <div class="row">
                                                                        <div class="col-md-3">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">
                                                                                    <asp:Literal ID="Literal45" runat="server" Text="Désignation produit" meta:resourcekey="Literal45Resource1"></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right">
                                                                                    <asp:Literal ID="Literal46" runat="server" Text="تعريف المنتوج" meta:resourcekey="Literal46Resource1"></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ValidationGroup="AddManufacturedProduct" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_Product" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource7">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">
                                                                                    <asp:Literal ID="Literal47" runat="server" Text="L'Usine" meta:resourcekey="Literal47Resource1"></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right">
                                                                                    <asp:Literal ID="Literal48" runat="server" Text="المصنع" meta:resourcekey="Literal48Resource1"></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ValidationGroup="AddManufacturedProduct" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_ManufacturedProductFactory" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource8">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-2">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">
                                                                                    <asp:Literal ID="Literal49" runat="server" Text="Description" meta:resourcekey="Literal49Resource1"></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right">
                                                                                    <asp:Literal ID="Literal50" runat="server" Text="تفاصيل المنتوج المصنع" meta:resourcekey="Literal50Resource1"></asp:Literal></label>
                                                                              <%--  <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddManufacturedProduct" Display="Dynamic" ControlToValidate="TextBox_Description" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource9">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>--%>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">
                                                                                    <asp:Literal ID="Literal51" runat="server" Text="Type de matière utilisée" meta:resourcekey="Literal51Resource1"></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right">
                                                                                    <asp:Literal ID="Literal52" runat="server" Text="نوعية المواد المستعملة" meta:resourcekey="Literal52Resource1"></asp:Literal></label>
                                                                                <asp:CustomValidator runat="server" Display="Dynamic" ForeColor="Red" ID="CustomValidator_CheckboxList" ValidationGroup="AddManufacturedProduct"
                                                                                    ClientValidationFunction="CheckboxListRequired" meta:resourcekey="CustomValidator_CheckboxListResource1">
                                                                                <i class="fa fa-warning tooltips"></i> 
                                                                                </asp:CustomValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-1">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="display: none"></label>
                                                                                <label class="control-label" style="direction: rtl; float: right; display: none"></label>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="row">
                                                                        <div class="col-md-3">
                                                                            <div class="input-group">
                                                                                <asp:DropDownList runat="server" ID="DropDownList_Product" CssClass="form-control" AppendDataBoundItems="True" meta:resourcekey="DropDownList_ProductResource1">
                                                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource6"></asp:ListItem>
                                                                                </asp:DropDownList>
                                                                                <div class="input-group-btn">
                                                                                    <asp:LinkButton runat="server" class="btn red-pink" OnClientClick=" $('#AddProductModal').modal(); return false;" ToolTip="Ajouter un élément si il n'existe pas dans la liste | أضف عنصرًا إذا لم يكن موجودًا في القائمة" meta:resourcekey="LinkButtonResource4">
                                                                                        <i class="fa fa-plus"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_ManufacturedProductFactory" AppendDataBoundItems="True" meta:resourcekey="DropDownList_ManufacturedProductFactoryResource1">
                                                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource7"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </div>
                                                                        <div class="col-md-2">
                                                                            <asp:TextBox runat="server" ID="TextBox_Description" TextMode="MultiLine" Rows="2" CssClass="form-control" meta:resourcekey="TextBox_DescriptionResource1"></asp:TextBox>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <div class="input-group">
                                                                                <asp:CheckBoxList runat="server" RepeatColumns="3" ID="CheckBoxList_MaterialsUsed" meta:resourcekey="CheckBoxList_MaterialsUsedResource1"></asp:CheckBoxList>
                                                                                <div class="input-group-btn">
                                                                                    <asp:LinkButton runat="server" class="btn red-pink" OnClientClick=" $('#AddMaterialModal').modal(); return false;" ToolTip="Ajouter un élément si il n'existe pas dans la liste | أضف عنصرًا إذا لم يكن موجودًا في القائمة" meta:resourcekey="LinkButtonResource5">
                                                                                    <i class="fa fa-plus"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-1">
                                                                            <asp:LinkButton ID="LinkButton_AddManufacturedProduct" runat="server" ValidationGroup="AddManufacturedProduct" ToolTip="Ajouter | أضف" CssClass="btn btn-icon-only green" OnClick="LinkButton_AddManufacturedProduct_Click" meta:resourcekey="LinkButton_AddManufacturedProductResource1">
                                                                             <i class="fa fa-plus"></i>
                                                                            </asp:LinkButton>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div id="AddProductModal" class="modal fade" tabindex="-1" aria-hidden="true">
                                                    <div class="modal-dialog">
                                                        <div class="modal-content">
                                                            <div class="modal-header">
                                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                                <h4 class="modal-title">
                                                                    <span>
                                                                        <asp:Literal ID="Literal53" runat="server" Text="Désignation produit" meta:resourcekey="Literal53Resource1"></asp:Literal></span>
                                                                    <span style="direction: rtl; float: right">
                                                                        <asp:Literal ID="Literal54" runat="server" Text="تعريف المنتوج" meta:resourcekey="Literal54Resource1"></asp:Literal></span>
                                                                </h4>
                                                            </div>
                                                            <div class="modal-body" style="height: 150px">
                                                                <div class="row">
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label">
                                                                                <asp:Literal ID="Literal55" runat="server" Text="Nom en français" meta:resourcekey="Literal55Resource1"></asp:Literal></label>
                                                                            <label class="control-label" style="direction: rtl; float: right">
                                                                                <asp:Literal ID="Literal56" runat="server" Text="الاسم بالفرنسية" meta:resourcekey="Literal56Resource1"></asp:Literal></label>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddProduct" Display="Dynamic" ControlToValidate="TextBox_FrName" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource10">
                                                                                     <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:CustomValidator ID="ProductCustomValidator_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="True" AutoPostBack="true" OnServerValidate="CustomValidatorProduct_Uniqueness_ServerValidate" ControlToValidate="TextBox_FrName" Display="Dynamic" ValidationGroup="AddProduct" meta:resourcekey="ProductCustomValidator_UniquenessResource1">
                                                                                        <br /> <i class="fa fa-warning tooltips"></i> Ce nom existe déjà ! <span style="direction:rtl; float:right;">هذا الاسم موجود !</span>
                                                                            </asp:CustomValidator>
                                                                            <asp:TextBox ID="TextBox_FrName" runat="server" CssClass="form-control" meta:resourcekey="TextBox_FrNameResource1"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label">
                                                                                <asp:Literal ID="Literal57" runat="server" Text="Nom en arabe" meta:resourcekey="Literal57Resource1"></asp:Literal></label>
                                                                            <label class="control-label" style="direction: rtl; float: right">
                                                                                <asp:Literal ID="Literal58" runat="server" Text="الاسم بالعربية" meta:resourcekey="Literal58Resource1"></asp:Literal></label>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddProduct" Display="Dynamic" ControlToValidate="TextBox_ArName" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource11">
                                                                                      <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:TextBox ID="TextBox_ArName" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ArNameResource1"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <button type="button" data-dismiss="modal" class="btn default">
                                                                    <asp:Literal ID="Literal67" runat="server" Text="Annuler | إلغاء" meta:resourcekey="Literal67Resource"></asp:Literal></label></button>
                                                                <asp:LinkButton ID="LinkButton_AddProduct" ValidationGroup="AddProduct" runat="server" CssClass="btn green" OnClick="LinkButton_AddProduct_Click" meta:resourcekey="LinkButton_AddProductResource1">Sauvegarder | حفظ</asp:LinkButton>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div id="AddMaterialModal" class="modal fade" tabindex="-1" aria-hidden="true">
                                                    <div class="modal-dialog">
                                                        <div class="modal-content">
                                                            <div class="modal-header">
                                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                                <h4 class="modal-title">
                                                                    <span>
                                                                        <asp:Literal ID="Literal59" runat="server" Text="Type de matière utilisée" meta:resourcekey="Literal59Resource1"></asp:Literal></span>
                                                                    <span style="direction: rtl; float: right">
                                                                        <asp:Literal ID="Literal60" runat="server" Text="نوعية المواد المستعملة" meta:resourcekey="Literal60Resource1"></asp:Literal></span>
                                                                </h4>
                                                            </div>
                                                            <div class="modal-body" style="height: 150px">
                                                                <div class="row">
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label">
                                                                                <asp:Literal ID="Literal61" runat="server" Text="Nom en français" meta:resourcekey="Literal61Resource1"></asp:Literal></label>
                                                                            <label class="control-label" style="direction: rtl; float: right">
                                                                                <asp:Literal ID="Literal62" runat="server" Text="الاسم بالفرنسية" meta:resourcekey="Literal62Resource1"></asp:Literal></label>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddMaterialType" Display="Dynamic" ControlToValidate="TextBox_TypeNameFr" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource12">
                                                                                     <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:CustomValidator ID="MaterialCustomValidator_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="True" AutoPostBack="true" OnServerValidate="CustomValidatorMaterial_Uniqueness_ServerValidate" ControlToValidate="TextBox_TypeNameFr" Display="Dynamic" ValidationGroup="AddMaterialType" meta:resourcekey="MaterialCustomValidator_UniquenessResource1">
                                                                                        <br /> <i class="fa fa-warning tooltips"></i> Ce nom existe déjà ! <span style="direction:rtl; float:right;">هذا الاسم موجود !</span>
                                                                            </asp:CustomValidator>
                                                                            <asp:TextBox ID="TextBox_TypeNameFr" runat="server" CssClass="form-control" meta:resourcekey="TextBox_TypeNameFrResource1"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label">
                                                                                <asp:Literal ID="Literal63" runat="server" Text="Nom en arabe" meta:resourcekey="Literal63Resource1"></asp:Literal></label>
                                                                            <label class="control-label" style="direction: rtl; float: right">
                                                                                <asp:Literal ID="Literal64" runat="server" Text="الاسم بالعربية" meta:resourcekey="Literal64Resource1"></asp:Literal></label>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddMaterialType" Display="Dynamic" ControlToValidate="TextBox_TypeNameAr" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource13">
                                                                                      <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:TextBox ID="TextBox_TypeNameAr" runat="server" CssClass="form-control" meta:resourcekey="TextBox_TypeNameArResource1"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <button type="button" data-dismiss="modal" class="btn default">
                                                                    <asp:Literal ID="Literal65" runat="server" Text="Annuler | إلغاء" meta:resourcekey="Literal65Resource1"></asp:Literal></button>
                                                                <asp:LinkButton ID="LinkButton_AddMaterialType" ValidationGroup="AddMaterialType" runat="server" CssClass="btn green" OnClick="LinkButton_AddMaterialType_Click" meta:resourcekey="LinkButton_AddMaterialTypeResource1">Sauvegarder | حفظ</asp:LinkButton>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_4">
                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False">
                                    <ContentTemplate>
                                        <uc1:DocumentsV2 runat="server" ID="DocumentsV2" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                    <asp:CheckBox ID="chk_infos" runat="server" OnCheckedChanged="chk_infos_CheckedChanged" AutoPostBack="True" Text="Je certifie sur l'honneur l'exactitude des renseignements fournis" meta:resourcekey="chk_infosResource1" />
                    <br />
                    <%--<asp:CheckBox ID="chk_consignes" runat="server" OnCheckedChanged="chk_consignes_CheckedChanged" AutoPostBack="True" meta:resourcekey="chk_consignesResource1" />--%>
                
                    <asp:UpdatePanel ID="updatePanel_Actions" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="form-actions left" id="div_UpdateButton" runat="server" visible="False">
                                <asp:LinkButton runat="server" ID="LinkButton_Cancel" OnClick="LinkButton_Cancel_Click" CssClass="btn default" meta:resourcekey="LinkButton_CancelResource1">Annuler | إلغاء</asp:LinkButton>
                                <asp:LinkButton ID="LinkButton_SaveActivityDeclaration" runat="server" ValidationGroup="ActivityDeclarationValidate" OnClick="LinkButton_SaveActivityDeclaration_Click" CssClass="btn blue" meta:resourcekey="LinkButton_SaveActivityDeclarationResource1">
                              <i class="fa fa-check"></i>Sauvegarder | حفظ
                                </asp:LinkButton>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
    <script>

        function SetDocumentTabActive() {
            $('a[href="# tab_1_1_4 "]').tab('show');
        };

        function activateTab(tab) {
            $('.nav-tabs a[href="#' + tab + '"]').tab('show');
        };

        function CheckboxListRequired(source, args) {
            var chkListModules = document.getElementById('<%= CheckBoxList_MaterialsUsed.ClientID %>');
            var chkListinputs = chkListModules.getElementsByTagName("input");
            for (var i = 0; i < chkListinputs.length; i++) {
                if (chkListinputs[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }

        function ShowAddProductModal() {
            $('#AddProductModal').modal();
            return false;
        }

        function ShowAddMaterialModal() {
            $('#AddMaterialModal').modal();
            return false;
        }

        function CustomValidator_CompanyPhysicalPerson_FV(sender, args) {

           <%-- var checkBoxIsCompany = document.getElementById('<%= RadioButton_IsCompany.ClientID %>');
            var checkBoxIsPhysicalPerson = document.getElementById('<%= RadioButton_IsPhysicalPerson.ClientID %>');

            if ($(checkBoxIsCompany).is(':checked') || $(checkBoxIsPhysicalPerson).is(':checked')) {
                args.IsValid = true;
            }
            else {
                args.IsValid = false;
            }--%>

            args.IsValid = true;
        }

        function ShowAddMechanismActivityModal() {
            $('#AddMechanismActivityModal').modal();
            return false;
        }

        function CustomValidator_FirstTab(sender, args) {
            for (i = 1; i < Page_Validators.length; i++) {
                ValidatorValidate(Page_Validators[i]);
            }
        <%--    validator24 = document.getElementById('<%= CustomValidator_CompanyPhysicalPerson.ClientID %>');--%>
            validator25 = document.getElementById('<%= RFV_RawMaterialSupply.ClientID %>');
        <%--    validator26 = document.getElementById('<%= RFV_SourceSupplyOfRawMaterial.ClientID %>');--%>
           <%-- validator27 = document.getElementById('<%= RequiredFieldValidator_SourceOfRecycledRawMaterial.ClientID %>');--%>

            args.IsValid = (validator25.isvalid && ValidateFirstTab());   /*validator24.isvalid && && validator26.isvalid && validator27.isvalid*/
        }

        function CustomValidator_SecondTab(sender, args) {

       <%--     validator = document.getElementById('<%= RFV_PrimaryActivityOfCompany.ClientID %>');
            args.IsValid = (validator.isvalid);--%>
            var chkListModules = document.getElementById('<%= CheckBoxList_ActivitesDeclarantes.ClientID %>');
            var chkListinputs = chkListModules.getElementsByTagName("input");
            for (var i = 0; i < chkListinputs.length; i++) {
                if (chkListinputs[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }

        function CustomValidator_ThirdTab(sender, args) {

            args.IsValid = ValidateThirdTab();
        }

    </script>
</asp:Content>
