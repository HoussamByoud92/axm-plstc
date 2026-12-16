<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage2.Master" CodeBehind="ImportersDistributorsOfPlasticRMDetail.aspx.cs" Inherits="DeclarantPortal.ActivityDeclaration.ImportersDistributorsOfPlasticRmDetail" Culture="auto" meta:resourcekey="PageResource1" UICulture="auto" %>

<%@ MasterType VirtualPath="~/MasterPage2.Master" %>
<%@ Register Src="~/UserControls/DeclarationLegalInformations.ascx" TagPrefix="uc1" TagName="DeclarationLegalInformations" %>
<%@ Register Src="~/UserControls/DocumentsV2.ascx" TagPrefix="uc1" TagName="DocumentsV2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title" runat="server" id="h_PageTitle1" visible="false"></h3>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
     <ul class="page-breadcrumb" id="ulBreadcrumb" runat="server">
        <li>
            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx">
                <asp:Literal ID="Literal1" runat="server" Text="Accueil الرئيسية" meta:resourcekey="Literal1Resource1"></asp:Literal></a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#" runat="server" id="SecondA">
                <asp:Literal ID="Literal4" runat="server" Text="Déclaration de l’activité | التصريح بالنشاط" meta:resourcekey="Literal4Resource1"></asp:Literal></a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#" runat="server" id="ThirdA">
                <asp:Literal ID="Literal5" runat="server" Text="Correction | التصحيح" meta:resourcekey="Literal5Resource1"></asp:Literal></a>
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Conditional" ChildrenAsTriggers="False">
        <Triggers>
            <asp:PostBackTrigger ControlID="LinkButton_Validate" />
            <%--<asp:PostBackTrigger ControlID="LinkButton_SaveActivityDeclaration" />--%>
        </Triggers>
        <ContentTemplate>
            <div class="portlet light bg-inverse" id="PageContent" runat="server">
                <div class="portlet-title">
                      <div class="caption" runat="server" id="captioFr">
                        <i class="icon-equalizer font-red-sunglo"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase">
                            <asp:Literal ID="Literal2" runat="server" Text="Importateurs distributeurs de la matière première en plastique" meta:resourcekey="Literal2Resource1"></asp:Literal></span>
                        <span class="caption-helper"></span>
                    </div>
                        <div class="caption" style="float: right; direction: rtl;" runat="server" id="captioAr">
                        <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase">
                            <asp:Literal ID="Literal3" runat="server" Text="المستوردين، الموزعين للمادة الأولية البلاستيكية" meta:resourcekey="Literal3Resource1"></asp:Literal></span>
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
                                    <asp:Literal ID="Literal8" runat="server" Text="Activité | النشاط " meta:resourcekey="Literal8Resource1"></asp:Literal>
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
                                                <asp:LinkButton runat="server" Visible="false" ID="LinkButton_SaveData" CssClass="btn green btn-block" OnClick="LinkButton_SaveData_Click" meta:resourcekey="LinkButton_LinkButton_SaveData">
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
                                                        <asp:LinkButton runat="server" Enabled="false" ValidationGroup="ActivityDeclarationValidate" ID="LinkButton_Validate" CssClass="btn blue btn-block" OnClick="LinkButton_Validate_Click" meta:resourcekey="LinkButton_ValidateResource1">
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
                                        <br />
                                        <uc1:DeclarationLegalInformations runat="server" ID="DeclarationLegalInformations" />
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
                                                        <asp:Literal ID="Literal15" runat="server" Text="Activité déclarée" meta:resourcekey="Literal15Resource1"></asp:Literal></label>
                                                    <label class="control-label" style="direction: rtl; float: right">
                                                        <asp:Literal ID="Literal16" runat="server" Text="النشاط المصرح به للشركة" meta:resourcekey="Literal16Resource1"></asp:Literal></label>
                                                    <%--       <asp:RequiredFieldValidator ID="RFV_PrimaryActivityOfCompany" SetFocusOnError="True" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_PrimaryActivityOfCompany" ForeColor="Red" meta:resourcekey="RFV_PrimaryActivityOfCompanyResource1">
                                                <i class="fa fa-warning tooltips"></i>
                                                    </asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="TextBox_PrimaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_PrimaryActivityOfCompanyResource1"></asp:TextBox>
                                                    --%>  <%--youssef 20042024 --%>
                                                    <asp:CheckBoxList runat="server" RepeatColumns="2" RepeatDirection="Vertical" ID="CheckBoxList_ActivitesDeclarantes"></asp:CheckBoxList>
                                                </div>
                                            </div>
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label class="control-label">
                                                        <asp:Literal ID="Literal17" runat="server" Text="Activité exercée de la société" meta:resourcekey="Literal17Resource1"></asp:Literal>
                                                    </label>
                                                    <label class="control-label" style="direction: rtl; float: right">
                                                        <asp:Literal ID="Literal18" runat="server" Text="النشاط المزاول للشركة" meta:resourcekey="Literal18Resource1"></asp:Literal></label>
                                                    <asp:TextBox ID="TextBox_SecondaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_SecondaryActivityOfCompanyResource1"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_4">
                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False">
                                    <ContentTemplate>
                                        <br />
                                        <uc1:DocumentsV2 runat="server" ID="DocumentsV2" />
                                        <br />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                    <asp:CheckBox ID="chk_infos" runat="server" OnCheckedChanged="chk_infos_CheckedChanged" AutoPostBack="True" Text="Je certifie sur l'honneur l'exactitude des renseignements fournis | أقر بموجبه على دقة المعلومات المقدمة" meta:resourcekey="chk_infosResource1" />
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

        function CustomValidator_FirstTab(sender, args) {
            for (i = 1; i < Page_Validators.length; i++) {
                ValidatorValidate(Page_Validators[i]);
            }

            args.IsValid = ValidateFirstTab();
        }

        function CustomValidator_SecondTab(sender, args) {

        <%--    validator = document.getElementById('<%= RFV_PrimaryActivityOfCompany.ClientID %>');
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

