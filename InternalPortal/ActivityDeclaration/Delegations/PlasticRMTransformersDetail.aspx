<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master" CodeBehind="PlasticRMTransformersDetail.aspx.cs" Inherits="InternalPortal.ActivityDeclaration.Delegations.PlasticRmTransformersDetail" %>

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
        <Triggers>
            <%--<asp:PostBackTrigger ControlID="LinkButton_Validate" />--%>
        </Triggers>
        <ContentTemplate>
            <div class="portlet light bg-inverse">
                <div class="portlet-title">
                    <div class="caption">
                        <i class="icon-equalizer font-red-sunglo"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase">Transformateurs de la matière première plastique</span>
                        <span class="caption-helper"></span>
                    </div>
                </div>
                <div class="portlet-body form">
                    <div class="tabbable-custom nav-justified">
                        <ul class="nav nav-tabs nav-justified">
                            <li id="liTraitement" class="active" runat="server">
                                <a href="#<%= tab_1_1_1.ClientID %>" data-toggle="tab">Traitement</a>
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
                                  <%--       <div class="row">
                                            <div class="col-md-3"></div>
                                            <div class="col-md-6">

                                                <asp:LinkButton runat="server" ID="LinkButton_ImprimerDataSociete" CssClass="btn green btn-block" OnClick="LinkButton_ImprimerDataSociete_Click" >
                                           Imprimer les données de l’entreprise 
                                                </asp:LinkButton>
                                            </div>
                                        </div>--%>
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
                                                    <div class="col-md-1"></div>
                                                    <div class="col-md-5">
                                                        <div class="form-group">
                                                            <asp:TextBox runat="server" ID="TextBox_ToValidate" Visible="false"></asp:TextBox>
                                                            <label class="control-label"></label>
                                                            <label class="control-label" style="direction: rtl; float: right"></label>
                                                            <div class="input-group">
                                                                <div class="icheck-inline">
                                                                    <label>
                                                                        <asp:RadioButton runat="server" GroupName="IsCompany" Checked="true" ID="RadioButton_IsCompany" CssClass="icheck" />
                                                                        Entreprise | شركة
                                                                    </label>
                                                                    <label class="">
                                                                        <asp:RadioButton runat="server" GroupName="IsCompany" ID="RadioButton_IsPhysicalPerson" CssClass="icheck" />
                                                                        Personne physique | شخص مادي
                                                                    </label>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-5">
                                                        <div class="form-group">
                                                            <label class="control-label">Source d'approvisonnement de la matière première recyclée</label>
                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_SourceOfRecycledRawMaterial" ForeColor="Red">
                                                                 <i class="fa fa-warning tooltips"></i>
                                                            </asp:RequiredFieldValidator>
                                                            <asp:DropDownList runat="server" ID="DropDownList_SourceOfRecycledRawMaterial" CssClass="form-control" AppendDataBoundItems="true">
                                                                <asp:ListItem Value="-1" Text="--Sélectionner"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-1"></div>
                                                    <div class="col-md-5">
                                                        <div class="form-group">
                                                            <label class="control-label">Approvisionnement en matière première</label>
                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_RawMaterialSupply" ForeColor="Red">
                                                                 <i class="fa fa-warning tooltips"></i>
                                                            </asp:RequiredFieldValidator>
                                                            <asp:DropDownList runat="server" ID="DropDownList_RawMaterialSupply" CssClass="form-control" AppendDataBoundItems="true">
                                                                <asp:ListItem Value="-1" Text="--Sélectionner"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-5">
                                                        <div class="form-group">
                                                            <label class="control-label">Source d'approvisonnement de la matière première</label>
                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_SourceSupplyOfRawMaterial" ForeColor="Red">
                                                                 <i class="fa fa-warning tooltips"></i>
                                                            </asp:RequiredFieldValidator>
                                                            <asp:DropDownList runat="server" ID="DropDownList_SourceSupplyOfRawMaterial" CssClass="form-control" AppendDataBoundItems="true">
                                                                <asp:ListItem Value="-1" Text="--Sélectionner"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>
                                                <uc1:DeclarationLegalInformations runat="server" ID="DeclarationLegalInformations" />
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
                                                    <label class="control-label">Activité déclarée</label>
                                                   <%-- <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_PrimaryActivityOfCompany" ForeColor="Red">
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
                                        <br />
                                        <asp:UpdatePanel ID="UpdatePanel_MechanismHangar" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div>
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <h4>
                                                                <span>Parc machines</span>
                                                            </h4>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                                <br />
                                                                <div class="row">
                                                                    <div class="col-md-1"></div>
                                                                    <div class="col-md-10">
                                                                        <asp:GridView ID="GridView_MechanismHangar" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                            CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id">
                                                                            <Columns>
                                                                                <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Activité de la machine" DataField="MechanismActivity.Name" />
                                                                                <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="N° de série" DataField="SerialNumber" />
                                                                                <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Capacité journalière (en tonnes)" DataField="DailyProductionCapacity__tons_" />
                                                                            </Columns>
                                                                        </asp:GridView>
                                                                    </div>
                                                                </div>
                                                                <br />

                                                                <br />
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <br />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <asp:UpdatePanel ID="UpdatePanel_ManufacturedProduct" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div>
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <h4>
                                                                <span>Produits fabriqués</span>
                                                            </h4>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                                <br />
                                                                <div class="row">
                                                                    <div class="col-md-1"></div>
                                                                    <div class="col-md-10">
                                                                        <asp:GridView ID="GridView_ManufacturedProduct" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                            CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID">
                                                                            <Columns>
                                                                                <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Produit" DataField="Product.Name" />
                                                                                <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Description du produit fabriqué" DataField="Description" />
                                                                                <asp:TemplateField HeaderStyle-CssClass="hidden-xs" HeaderText="Type de matière utilisée" HeaderStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                                                            <ItemTemplate>[ <%# Eval("Name") %> ]</ItemTemplate>
                                                                                        </asp:Repeater>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                        </asp:GridView>
                                                                    </div>
                                                                </div>
                                                                <br />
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
                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                    <Triggers>
                                    </Triggers>
                                    <ContentTemplate>
                                        <uc1:DocumentsV2 runat="server" ID="DocumentsV2" />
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
