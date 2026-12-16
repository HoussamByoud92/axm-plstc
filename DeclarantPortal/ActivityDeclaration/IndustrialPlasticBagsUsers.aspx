<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage2.Master" CodeBehind="IndustrialPlasticBagsUsers.aspx.cs" Inherits="DeclarantPortal.ActivityDeclaration.IndustrialPlasticBagsUsers" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>
<%@ MasterType VirtualPath="~/MasterPage2.Master" %>
<%@ Register Src="~/UserControls/DeclarationLegalInformationsForPBUsers.ascx" TagPrefix="uc1" TagName="DeclarationLegalInformationsForPBUsers" %>
<%@ Register Src="~/UserControls/DocumentsV2.ascx" TagPrefix="uc1" TagName="DocumentsV2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title"><asp:Literal ID="Literal" runat="server" Text="Déclaration conformément à l'article 4-1 de la loi 57.18" meta:resourcekey="LiteralResource1" visible="false"></asp:Literal> </h3>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
   <ul class="page-breadcrumb" id="ulBreadcrumb" runat="server">
        <li>
            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx"><asp:Literal ID="Literal1" runat="server" Text="Accueil الرئيسة" meta:resourcekey="Literal1Resource1" ></asp:Literal></a>
           <i class="fa fa-angle-right"></i>
        </li>
        <li>          
             <a href="#"><asp:Literal ID="Literal2" runat="server" Text="Déclaration de l’activité التصريح بالنشاط" meta:resourcekey="Literal2Resource1" ></asp:Literal></a>          
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#"><asp:Literal ID="Literal3" runat="server" Text="Utilisateurs des sacs en platiques industriels | مستعملي الأكياس البلاستيكية ذات الإستعمال الصناعي" meta:resourcekey="Literal3Resource1" ></asp:Literal></a>   
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Conditional" ChildrenAsTriggers="False">
        <Triggers>
            <%--<asp:PostBackTrigger ControlID="LinkButton_SaveActivityDeclaration" />--%>          
        </Triggers>
        <ContentTemplate>
            <div class="portlet light bg-inverse">
                <div class="portlet-title">
                      <div class="caption" runat ="server" id="captioFr" meta:resourcekey="captioFrResource1">
                        <i class="icon-equalizer font-red-sunglo"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase">Utilisateurs des sacs en platiques industriels</span>
                        <span class="caption-helper"></span>
                    </div>
                     <div class="caption" style="float: right; direction: rtl;" runat ="server" id="captioAr" meta:resourcekey="captioArResource1">
                        <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase">مستعملي الأكياس البلاستيكية ذات الإستعمال الصناعي</span>
                        <span class="caption-helper"></span>
                    </div>
                </div>
                <div class="portlet-body form">
                    <div class="tabbable-custom nav-justified">
                        <ul class="nav nav-tabs nav-justified">
                            <li class="active">
                                <a href="#tab_1_1_1" data-toggle="tab"> <asp:Literal ID="Literal4" runat="server" Text="Informations légales | المعلومات القانونية" meta:resourcekey="Literal4Resource1" ></asp:Literal> 
                                   <asp:CustomValidator ID="CustomValidator_ValidateFirstTab" runat="server" Display="Dynamic" ValidateEmptyText="True" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate"
                                       ClientValidationFunction="CustomValidator_FirstTab" SetFocusOnError="True" meta:resourcekey="CustomValidator_ValidateFirstTabResource1"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>
                            <li>
                                <a href="#tab_1_1_2" data-toggle="tab"> <asp:Literal ID="Literal5" runat="server" Text="Activité | النشاط" meta:resourcekey="Literal5Resource1" ></asp:Literal> 
                                      <asp:CustomValidator ID="CustomValidator_ValidateSecondTab" runat="server" Display="Dynamic" ValidateEmptyText="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate"
                                        ClientValidationFunction="CustomValidator_SecondTab" SetFocusOnError="true"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>
                            <li>
                                <a href="#tab_1_1_3" data-toggle="tab"> <asp:Literal ID="Literal6" runat="server" Text="Documents | المستندات" meta:resourcekey="Literal6Resource1" ></asp:Literal> 
                                    <asp:CustomValidator ID="CustomValidator_ValidateThirdTab" runat="server" Display="Dynamic" ValidateEmptyText="True" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate"
                                        ClientValidationFunction="CustomValidator_ThirdTab" SetFocusOnError="True" meta:resourcekey="CustomValidator_ValidateThirdTabResource1"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>
                        </ul>
                        <div class="tab-content">
                            <div class="tab-pane active" id="tab_1_1_1">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                        <uc1:DeclarationLegalInformationsForPBUsers runat="server" ID="DeclarationLegalInformationsForPBUsers" />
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
                                             <%--   <div class="form-group">
                                                    <label class="control-label"><asp:Literal ID="Literal7" runat="server" Text="Activité déclarée" meta:resourcekey="Literal7Resource" ></asp:Literal> </label>
                                                    <label class="control-label" style="direction: rtl; float: right"><asp:Literal ID="Literal8" runat="server" Text="النشاط المصرح به للشركة" meta:resourcekey="Literal8Resource" ></asp:Literal></label>
                                             --%> <%--    <asp:RequiredFieldValidator ID="RFV_PrimaryActivityOfCompany" SetFocusOnError="True" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_PrimaryActivityOfCompany" ForeColor="Red" meta:resourcekey="RFV_PrimaryActivityOfCompanyResource1">
                                                <i class="fa fa-warning tooltips"></i>
                                                    </asp:RequiredFieldValidator>
                                                <asp:TextBox ID="TextBox_PrimaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_PrimaryActivityOfCompanyResource1"></asp:TextBox>
                                          --%>
                                                             <%--   <asp:CheckBoxList runat="server" RepeatColumns="2" RepeatDirection="Vertical" ID="CheckBoxList_ActivitesDeclarantes"></asp:CheckBoxList>

                                                    </div>--%>
                                            </div>
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label class="control-label"><asp:Literal ID="Literal9" runat="server" Text="Activité exercée de la société" meta:resourcekey="Literal9Resource" ></asp:Literal></label>
                                                    <label class="control-label" style="direction: rtl; float: right"><asp:Literal ID="Literal10" runat="server" Text="النشاط المزاول للشركة" meta:resourcekey="Literal10Resource" ></asp:Literal></label>
                                                    <asp:TextBox ID="TextBox_SecondaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_SecondaryActivityOfCompanyResource1"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_3">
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
                   <asp:CheckBox ID="chk_infos" runat="server" OnCheckedChanged="chk_infos_CheckedChanged" AutoPostBack="True" Text="Je certifie sur l'honneur l'exactitude des renseignements fournis" meta:resourcekey="chk_infosResource1"/>
                    <br />
                    <%--<asp:CheckBox ID="chk_consignes" runat="server" Visible="False" OnCheckedChanged="chk_consignes_CheckedChanged" AutoPostBack="True" meta:resourcekey="chk_consignesResource1" />--%>
                    <asp:UpdatePanel ID="updatePanel_Actions" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="form-actions left">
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
        function activateTab(tab) {
            $('.nav-tabs a[href="#' + tab + '"]').tab('show');
        };

        function CustomValidator_FirstTab(sender, args) {

            args.IsValid = ValidateFirstTab();
        }

        function CustomValidator_SecondTab(sender, args) {
       <%--  validator = document.getElementById('<%= RFV_PrimaryActivityOfCompany.ClientID %>');--%>
            /*(validator.isvalid);*/

             args.IsValid = true;

          <%--  var chkListModules = document.getElementById('<%= CheckBoxList_ActivitesDeclarantes.ClientID %>');
            var chkListinputs = chkListModules.getElementsByTagName("input");
            for (var i = 0; i < chkListinputs.length; i++) {
                if (chkListinputs[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;--%>
        }

        function CustomValidator_ThirdTab(sender, args) {
            args.IsValid = ValidateThirdTab();
        }
    </script>
</asp:Content>
