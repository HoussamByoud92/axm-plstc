<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master" CodeBehind="PlasticRMTransformersDetail.aspx.cs" Inherits="InternalPortal.ActivityDeclaration.PlasticRMTransformersDetail" %>
<%@ Register Src="~/UserControls/DeclarationLegalInformations.ascx" TagPrefix="uc1" TagName="DeclarationLegalInformations" %>
<%@ Register Src="~/UserControls/DocumentsV2.ascx" TagPrefix="uc1" TagName="DocumentsV2" %>
<%@ Register Src="~/UserControls/Visits.ascx" TagPrefix="uc1" TagName="Visits" %>
<%@ Register Src="~/UserControls/SpecificActions/ActionCadreDCSASD.ascx" TagPrefix="uc1" TagName="ActionCadreDCSASD" %>
<%@ Register Src="~/UserControls/Activities.ascx" TagPrefix="uc1" TagName="Activities" %>
<%@ Register Src="~/UserControls/DemandeHistory.ascx" TagPrefix="uc1" TagName="DemandeHistory" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb">
        <li>
            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx">Accueil</a>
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
                        <span class="caption-subject font-red-sunglo bold uppercase">Transformateurs de la matière première plastique</span>
                        <span class="caption-helper"></span>
                    </div>
                </div>
                <div class="portlet-body form">
                    <div class="tabbable-custom nav-justified">
                        <ul class="nav nav-tabs nav-justified">
                            <li id="liTraitement" class="active" runat="server">
                                <a href="#<%= tab_1_1_1.ClientID %>" data-toggle="tab">Traitement <asp:CustomValidator ID="CustomValidator_ValidateFirstTab" runat="server" Display="Dynamic" ValidateEmptyText="true" ForeColor="Red" ValidationGroup="AgentControlDeclaration"
                                         ClientValidationFunction="CustomValidator_FirstTab" SetFocusOnError="true"><i class="fa fa-warning tooltips"></i></asp:CustomValidator></a>
                            </li>
                            <li id="liGeneralInformations" runat="server">
                                <a href="#tab_1_1_2" data-toggle="tab">Informations légales</a>
                            </li>
                            <li>
                                <a href="#tab_1_1_3" data-toggle="tab">Activité</a>
                            </li>
                            <li id="liDocument">
                                <a id="aDocument" href="#tab_1_1_4" data-toggle="tab">Documents  <asp:CustomValidator ID="CustomValidator_ValidateThirdTab" runat="server" Display="Dynamic" ValidateEmptyText="true" ForeColor="Red" ValidationGroup="AgentControlDeclaration"
                                        ClientValidationFunction="CustomValidator_ThirdTab" SetFocusOnError="true"><i class="fa fa-warning tooltips"></i></asp:CustomValidator></a>
                            </li>
                            <li>
                                <a href="#tab_1_1_5" data-toggle="tab">Historique du traitement</a>
                            </li>
                        </ul>
                        <div class="tab-content">
                            <div class="tab-pane active" id="tab_1_1_1" runat="server">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                        <uc1:ActionCadreDCSASD runat="server" ID="ActionCadreDCSASD" />
                                        <uc1:Visits runat="server" ID="Visits" />
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_2">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <br />
                                                <div class="tabbable-custom nav-justified" id="div_legalInformationsTabs" runat="server" visible="false">
                                                    <ul class="nav nav-tabs nav-justified">
                                                        <li id="li1" class="active" runat="server">
                                                            <a href="#tab_1_1_2_InfosLegales_1" data-toggle="tab">Informations légales</a>
                                                        </li>
                                                        <li id="li2" runat="server">
                                                            <a href="#tab_1_1_2_InfosLegales_2" data-toggle="tab">Informations légales avant modification</a>
                                                        </li>
                                                    </ul>
                                                    <div class="tab-content">
                                                        <div class="tab-pane active" id="tab_1_1_2_InfosLegales_1">
                                                            <div class="horizontal-form">
                                                                <div class="form-body">
                                                                    <div class="row" id="div_specificLegalInfos_Current" runat="server">
                                                                        <div class="row">
                                                                            <div class="col-md-1"></div>
                                                                            <div class="col-md-5">
                                                                                <div class="form-group">
                                                                                    <asp:TextBox runat="server" ID="TextBox_ToValidate_Current" Visible="false"></asp:TextBox>
                                                                                    <label class="control-label"></label>
                                                                                    <label class="control-label" style="direction: rtl; float: right"></label>
                                                                                    <div class="input-group" ID="div_IsCompanyOrPhysicalPerson_Current" runat="server">
                                                                                        <div class="icheck-inline">
                                                                                            <label>
                                                                                                <asp:RadioButton runat="server" GroupName="IsCompany" Checked="true" ID="RadioButton_IsCompany_Current" CssClass="icheck" />
                                                                                                Entreprise | شركة
                                                                                            </label>
                                                                                            <label class="">
                                                                                                <asp:RadioButton runat="server" GroupName="IsCompany" ID="RadioButton_IsPhysicalPerson_Current" CssClass="icheck" />
                                                                                                Personne physique | شخصية مادية
                                                                                            </label>
                                                                                        </div>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-md-5">
                                                                                <div class="form-group">
                                                                                    <label class="control-label">Source d'approvisonnement de la matière première recyclée</label>
                                                                                    <asp:DropDownList runat="server" ID="DropDownList_SourceOfRecycledRawMaterial_Current" CssClass="form-control" AppendDataBoundItems="true">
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
                                                                                    <asp:DropDownList runat="server" ID="DropDownList_RawMaterialSupply_Current" CssClass="form-control" AppendDataBoundItems="true">
                                                                                        <asp:ListItem Value="-1" Text="--Sélectionner"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-md-5">
                                                                                <div class="form-group">
                                                                                    <label class="control-label">Source d'approvisonnement de la matière première</label>
                                                                                    <asp:DropDownList runat="server" ID="DropDownList_SourceSupplyOfRawMaterial_Current" CssClass="form-control" AppendDataBoundItems="true">
                                                                                        <asp:ListItem Value="-1" Text="--Sélectionner"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <asp:PlaceHolder ID="PlaceHolder_DeclarationLegalInformationsCurrent" runat="server"></asp:PlaceHolder>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="tab-pane" id="tab_1_1_2_InfosLegales_2">
                                                            <div class="horizontal-form">
                                                                <div class="form-body">
                                                                    <div class="row" id="div_specificLegalInfos_Compare" runat="server">
                                                                        <div class="row">
                                                                            <div class="col-md-1"></div>
                                                                            <div class="col-md-5">
                                                                                <div class="form-group">
                                                                                    <asp:TextBox runat="server" ID="TextBox_ToValidate_Compare" Visible="false"></asp:TextBox>
                                                                                    <label class="control-label"></label>
                                                                                    <label class="control-label" style="direction: rtl; float: right"></label>
                                                                                    <div class="input-group" ID="div_IsCompanyOrPhysicalPerson_Compare" runat="server">
                                                                                        <div class="icheck-inline">
                                                                                            <label>
                                                                                                <asp:RadioButton runat="server" GroupName="IsCompany" Checked="true" ID="RadioButton_IsCompany_Compare" CssClass="icheck" />
                                                                                                Entreprise | شركة
                                                                                            </label>
                                                                                            <label class="">
                                                                                                <asp:RadioButton runat="server" GroupName="IsCompany" ID="RadioButton_IsPhysicalPerson_Compare" CssClass="icheck" />
                                                                                                Personne physique | شخصية مادية
                                                                                            </label>
                                                                                        </div>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-md-5">
                                                                                <div class="form-group">
                                                                                    <label class="control-label">Source d'approvisonnement de la matière première recyclée</label>
                                                                                    <asp:DropDownList runat="server" ID="DropDownList_SourceOfRecycledRawMaterial_Compare" CssClass="form-control" AppendDataBoundItems="true">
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
                                                                                    <asp:DropDownList runat="server" ID="DropDownList_RawMaterialSupply_Compare" CssClass="form-control" AppendDataBoundItems="true">
                                                                                        <asp:ListItem Value="-1" Text="--Sélectionner"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-md-5">
                                                                                <div class="form-group">
                                                                                    <label class="control-label">Source d'approvisonnement de la matière première</label>
                                                                                    <asp:DropDownList runat="server" ID="DropDownList_SourceSupplyOfRawMaterial_Compare" CssClass="form-control" AppendDataBoundItems="true">
                                                                                        <asp:ListItem Value="-1" Text="--Sélectionner"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <asp:PlaceHolder ID="PlaceHolder_DeclarationLegalInformationsCompare" runat="server"></asp:PlaceHolder>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row" id="div_specificLegalInfos" runat="server">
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
                                                                            Personne physique | شخصية مادية
                                                                        </label>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-5">
                                                            <div class="form-group">
                                                                <label class="control-label">Source d'approvisonnement de la matière première recyclée</label>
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
                                                                <asp:DropDownList runat="server" ID="DropDownList_RawMaterialSupply" CssClass="form-control" AppendDataBoundItems="true">
                                                                    <asp:ListItem Value="-1" Text="--Sélectionner"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-5">
                                                            <div class="form-group">
                                                                <label class="control-label">Source d'approvisonnement de la matière première</label>
                                                                <asp:DropDownList runat="server" ID="DropDownList_SourceSupplyOfRawMaterial" CssClass="form-control" AppendDataBoundItems="true">
                                                                    <asp:ListItem Value="-1" Text="--Sélectionner"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <asp:PlaceHolder ID="PlaceHolder_DeclarationLegalInformations" runat="server">
                                                    <uc1:DeclarationLegalInformations runat="server" ID="DeclarationLegalInformations" />
                                                </asp:PlaceHolder>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_3">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                        <asp:PlaceHolder ID="PlaceHolder_Activites" runat="server">
                                            <uc1:Activities runat="server" ID="Activities" />
                                        </asp:PlaceHolder>
                                        <br />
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
                            <div class="tab-pane" id="tab_1_1_5">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                        <uc1:DemandeHistory runat="server" ID="DemandeHistory" />
                                    </div>
                                </div>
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
        function CustomValidator_ThirdTab(sender, args) {

            args.IsValid = ValidateTabDocuments();
        }
    </script>
</asp:Content>

