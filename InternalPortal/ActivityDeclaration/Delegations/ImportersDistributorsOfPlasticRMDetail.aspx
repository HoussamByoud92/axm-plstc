<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master" CodeBehind="ImportersDistributorsOfPlasticRMDetail.aspx.cs" Inherits="InternalPortal.ActivityDeclaration.Delegations.ImportersDistributorsOfPlasticRmDetail" %>

<%@ Register Src="~/UserControls/DeclarationLegalInformations.ascx" TagPrefix="uc1" TagName="DeclarationLegalInformations" %>
<%@ Register Src="~/UserControls/DocumentsV2.ascx" TagPrefix="uc1" TagName="DocumentsV2" %>
<%@ Register Src="~/UserControls/Visits.ascx" TagPrefix="uc1" TagName="Visits" %>
<%@ Register Src="~/UserControls/SpecificActions/ActionControllerDelegation.ascx" TagPrefix="uc1" TagName="ActionControllerDelegation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb">
        <li>
            <i class="fa fa-home"></i>
            <a href="../../Accueil.aspx">Accueil</a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#" runat="server" id="SecondA">Déclaration de l’activité</a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#" runat="server" id="ThirdA">Validation</a>
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <div class="portlet light bg-inverse">
                <div class="portlet-title">
                    <div class="caption">
                        <i class="icon-equalizer font-red-sunglo"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase">Importateurs distributeurs de la matière première en plastique</span>
                        <span class="caption-helper"></span>
                    </div>
                </div>
                <div class="portlet-body form">
                    <div class="tabbable-custom nav-justified">
                        <ul class="nav nav-tabs nav-justified">
                            <li id="liTraitement" class="active" runat="server">
                                <a href="#<%= tab_1_1_1.ClientID %>" data-toggle="tab">Traitement </a>
                            </li>
                            <li id="liGeneralInformations" runat="server">
                                <a href="#tab_1_1_2" data-toggle="tab">Informations légales</a>
                            </li>
                            <li>
                                <a href="#tab_1_1_3" data-toggle="tab">Activité</a>
                            </li>
                            <li id="liDocument">
                                <a id="aDocument" href="#tab_1_1_4" data-toggle="tab">Documents</a>
                            </li>
                        </ul>
                        <div class="tab-content">
                            <div class="tab-pane active" id="tab_1_1_1" runat="server">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                        <uc1:ActionControllerDelegation runat="server" ID="ActionControllerDelegation" />
                                        <uc1:Visits runat="server" ID="Visits" Visible="false" />
                                        <br />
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
                                                    <label class="control-label">Activité déclarée</label>
                                      <%--              <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_PrimaryActivityOfCompany" ForeColor="Red">
                                                <i class="fa fa-warning tooltips"></i>
                                                    </asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="TextBox_PrimaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>--%>
                                                   <asp:CheckBoxList runat="server" RepeatColumns="2" RepeatDirection="Vertical" ID="CheckBoxList_ActivitesDeclarantes"></asp:CheckBoxList>
                                                 </div>
                                            </div>
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label class="control-label">Activité exercée de la société </label>
                                                    <asp:TextBox ID="TextBox_SecondaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_4">
                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                    <ContentTemplate>
                                        <br />
                                        <uc1:DocumentsV2 runat="server" ID="DocumentsV2" />
                                        <br />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                    <div class="form-actions left" id="div_UpdateButton" runat="server" visible="false">
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
    <script>


</script>
</asp:Content>

