<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="LocalPurchaseAuthorization.aspx.cs" Inherits="InternalPortal.LocalPurchaseAuthorization.Delegations.LocalPurchaseAuthorization1" %>


<%@ Register Src="~/UserControls/DeclarationLegalInformations.ascx" TagPrefix="uc1" TagName="DeclarationLegalInformations" %>
<%@ Register Src="~/UserControls/DocumentsV2.ascx" TagPrefix="uc1" TagName="DocumentsV2" %>
<%@ Register Src="~/UserControls/LocalPurchaseAuthorizationVisit.ascx" TagPrefix="uc1" TagName="LocalPurchaseAuthorizationVisit" %>
<%@ Register Src="~/UserControls/SpecificActions/AuthorizationActionControllerDelegation.ascx" TagPrefix="uc1" TagName="AuthorizationActionControllerDelegation" %>
<%@ Register Src="~/UserControls/BilanMatiere.ascx" TagPrefix="uc1" TagName="BilanMatiere" %>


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
            <a href="#" runat="server" id="SecondA">Demande d'autorisation d'achat local</a>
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
                        <span class="caption-subject font-red-sunglo bold uppercase">Demande d'autorisation d'achat local</span>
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
                            <li>
                                <a href="#tab_1_1_6" data-toggle="tab">Bilan matière</a>
                            </li>
                             <%--<li id="liPointsOfControl">
                                <a id="aPointsOfControl" href="#tab_1_1_5" data-toggle="tab">Points de contrôle</a>
                            </li>--%>
                        </ul>
                        <div class="tab-content">
                            <div class="tab-pane active" id="tab_1_1_1" runat="server">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                        <uc1:AuthorizationActionControllerDelegation runat="server" ID="AuthorizationActionControllerDelegation" />
                                        <uc1:LocalPurchaseAuthorizationVisit runat="server" ID="LocalPurchaseAuthorizationVisit" />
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
                                                    <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_PrimaryActivityOfCompany" ForeColor="Red">
                                                <i class="fa fa-warning tooltips"></i>
                                                    </asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="TextBox_PrimaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>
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
                            <div class="tab-pane" id="tab_1_1_6">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                        <uc1:BilanMatiere runat="server" id="BilanMatiere" />
                                    </div>
                                </div>
                            </div>
                          <%--  <div class="tab-pane" id="tab_1_1_5">
                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                    <ContentTemplate>
                                        <br />
                                        <br />
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <asp:GridView ID="GridView_Documents" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" EmptyDataText="Aucun document ajouté" EmptyDataRowStyle-HorizontalAlign="Center"
                                                    CssClass="table table-striped table-bordered table-advance table-hover" OnRowDataBound="GridView_Documents_RowDataBound" DataKeyNames="PathOnServer, ID" OnRowCommand="GridView_Documents_RowCommand">
                                                    <Columns>
                                                        <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Document" DataField="Name" />
                                                        <asp:TemplateField HeaderText="Conformité">
                                                            <ItemTemplate>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator_Conformity" CssClass="GridView_Documents_RFVC" SetFocusOnError="true" runat="server" ValidationGroup="AgentControlDeclaration" Display="Dynamic" ControlToValidate="RadioButtonList_Conformity" ForeColor="Red">
                                                                        <i class="fa fa-warning tooltips"></i>
                                                                </asp:RequiredFieldValidator>
                                                                <asp:RadioButtonList ID="RadioButtonList_Conformity" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="RadioButtonList_Conformity_SelectedIndexChanged" RepeatLayout="Table" CellSpacing="8" CssClass="rbl">
                                                                    <asp:ListItem Text="Conforme" Value="Conforme"></asp:ListItem>
                                                                    <asp:ListItem Text="Non conforme" Value="NonConforme"></asp:ListItem>
                                                                </asp:RadioButtonList>
                                                                 <%# ((bool?)Eval("IsConforme")).HasValue && ((bool?)Eval("IsConforme")).Value %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>                                   
                                            </div>
                                        </div>
                                        <br />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>--%>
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
