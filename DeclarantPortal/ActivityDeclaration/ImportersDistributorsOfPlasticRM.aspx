<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage2.Master" CodeBehind="ImportersDistributorsOfPlasticRM.aspx.cs" Inherits="DeclarantPortal.ActivityDeclaration.ImportersDistributorsOfPlasticRm" %>
<%@ MasterType VirtualPath="~/MasterPage2.Master" %>
<%@ Register Src="~/UserControls/DeclarationLegalInformations.ascx" TagPrefix="uc1" TagName="DeclarationLegalInformations" %>
<%--<%@ Register Src="~/UserControls/Documents.ascx" TagPrefix="uc1" TagName="Documents" %>--%>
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
            <a href="../Accueil.aspx" runat="server" id="hrefAccueil">Accueil</a>
            <i class="fa fa-angle-right" runat="server" id="i_angle"></i>
        </li>
        <li>
            <a href="#" runat="server" id="href2"></a>
            <i class="fa fa-angle-right" runat="server" id="i_angle2"></i>
        </li>
        <li>
            <a href="#" runat="server" id="href3"></a>
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <Triggers>
        
        </Triggers>
        <ContentTemplate>
            <div class="portlet light bg-inverse" id="PageContent" runat="server">
                <div class="portlet-title">
                    <div class="caption" runat="server" id="divCaption">
                        <i class="icon-equalizer font-red-sunglo" runat="server" id="i_icon"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase" runat="server" id="S2">Importateurs distributeurs de la matière première en plastique</span>
                        <span class="caption-helper"></span>
                    </div>                  
                </div>
                <div class="portlet-body form">
                    <div class="tabbable-custom nav-justified">
                        <ul class="nav nav-tabs nav-justified">
                            <li class="active">
                                <a href="#tab_1_1_1" data-toggle="tab" ><span runat="server" id="href_tab1"></span>
                                     <asp:CustomValidator ID="CustomValidator_ValidateFirstTab" runat="server" Display="Dynamic" ValidateEmptyText="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate"
                                         ClientValidationFunction="CustomValidator_FirstTab" SetFocusOnError="true"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>
                            <li>
                                <a href="#tab_1_1_2" data-toggle="tab"><span runat="server" id="href_tab2"></span> 
                                     <asp:CustomValidator ID="CustomValidator_ValidateSecondTab" runat="server" Display="Dynamic" ValidateEmptyText="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate"
                                        ClientValidationFunction="CustomValidator_SecondTab" SetFocusOnError="true"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>
                            <li>
                                <a href="#tab_1_1_3" data-toggle="tab"><span runat="server" id="href_tab3"></span> 
                                    <asp:CustomValidator ID="CustomValidator_ValidateThirdTab" runat="server" Display="Dynamic" ValidateEmptyText="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate"
                                        ClientValidationFunction="CustomValidator_ThirdTab" SetFocusOnError="true"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>
                        </ul>
                        <div class="tab-content">
                            <div class="tab-pane active" id="tab_1_1_1">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                        <uc1:DeclarationLegalInformations runat="server" ID="DeclarationLegalInformations" />
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_2">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label class="control-label" runat="server" id="L9"></label>
                                                         <%--youssef 20042024 --%>
                                                    <%--<label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                  <%--  <asp:RequiredFieldValidator ID="RFV_PrimaryActivityOfCompany" SetFocusOnError="true" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_PrimaryActivityOfCompany" ForeColor="Red">
                                                <i class="fa fa-warning tooltips"></i>
                                                    </asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="TextBox_PrimaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>--%>
                                                     <asp:CheckBoxList runat="server" RepeatColumns="2" RepeatDirection="Vertical" ID="CheckBoxList_ActivitesDeclarantes"></asp:CheckBoxList>
                                                </div>
                                            </div>
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label class="control-label" runat="server" id="L10"> </label>
                                                    <%--<label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                    <asp:TextBox ID="TextBox_SecondaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_3">
                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                    <Triggers>
                                    </Triggers>
                                    <ContentTemplate>
                                        <br />
                                        <uc1:DocumentsV2 runat="server" ID="DocumentsV2" />
                                        <br />
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                            </div>
                        </div>
                    </div>

                    <asp:CheckBox ID="chk_infos" runat="server" Visible="true" OnCheckedChanged="chk_infos_CheckedChanged" AutoPostBack="true"/>
                    <br />
                    <%--<asp:CheckBox ID="chk_consignes" runat="server" Visible="false" OnCheckedChanged="chk_consignes_CheckedChanged" AutoPostBack="True" />--%>
                    <asp:UpdatePanel ID="updatePanel_Actions" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="form-actions left">
                                <asp:LinkButton runat="server" ID="LinkButton_Cancel" OnClick="LinkButton_Cancel_Click" CssClass="btn default"><span runat="server" id="S_Cancel"></span></asp:LinkButton>
                                <asp:LinkButton ID="LinkButton_SaveActivityDeclaration" runat="server" ValidationGroup="ActivityDeclarationValidate" OnClick="LinkButton_SaveActivityDeclaration_Click" CssClass="btn blue">
                              <span runat="server" id="S_SaveActivityDeclaration"></span>
                                </asp:LinkButton>
                                  
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                         <div class="form-actions left">

                               <asp:LinkButton ID="LinkButton_Enregistrer" runat="server"  OnClick="LinkButton_Enregistrer_Click" CssClass="btn green">
                                    <span id="S_EnregistrerActivityDeclaration" runat="server"></span>
                                </asp:LinkButton>
                            </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
    <script>
        <%-- function Reset_FileUpload_PropertyTitleOrRentalContract() {
            var fu = document.getElementById("<%= FileUpload_PropertyTitleOrRentalContract.ClientID %>");
            if (fu != null) {
                try {
                    fu.setAttribute("type", "input");
                    fu.setAttribute("type", "file");
                }
                catch (ex) {
                    fu.outerHTML = fu.outerHTML;
                }
            }
        }--%>

        function activateTab(tab) {
            $('.nav-tabs a[href="#' + tab + '"]').tab('show');
        };

        function CustomValidator_FirstTab(sender, args) {
            for (i = 1; i < Page_Validators.length; i++) {
                ValidatorValidate(Page_Validators[i]);
            }

            args.IsValid = ValidateFirstTab();
        }

        function CustomValidator_SecondTab(sender, args)
        {
   <%--  validator = document.getElementById('<%= RFV_PrimaryActivityOfCompany.ClientID %>');--%>
            /*(validator.isvalid);*/

            // args.IsValid = true;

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

