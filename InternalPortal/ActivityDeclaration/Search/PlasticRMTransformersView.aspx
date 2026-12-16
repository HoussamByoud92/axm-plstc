<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master" CodeBehind="PlasticRMTransformersView.aspx.cs" Inherits="InternalPortal.ActivityDeclaration.Search.PlasticRmTransformersView" %>

<%@ Register Src="~/UserControls/DeclarationLegalInformations.ascx" TagPrefix="uc1" TagName="DeclarationLegalInformations" %>
<%@ Register Src="~/UserControls/DocumentsV2.ascx" TagPrefix="uc1" TagName="DocumentsV2" %>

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
                            <div class="tab-pane active" id="tab_1_1_2">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <br />
                                                <div class="row">
                                                    <div class="col-md-1"></div>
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
                                                                            CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" OnRowCommand="GridView_MechanismHangar_RowCommand">
                                                                            <Columns>
                                                                                <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Activité de la machine" DataField="MechanismActivity.Name" />
                                                                                <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="N° de série" DataField="SerialNumber" />
                                                                                <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Capacité journalière (en tonnes)" DataField="DailyProductionCapacity__tons_" />
                                                                                <asp:TemplateField HeaderText="Actions" HeaderStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:LinkButton runat="server" ToolTip="Supprimer" CssClass="btn red delete" CommandName="DeleteMechanism" CommandArgument='<%# Container.DataItemIndex %>'>
                                                                                               <i class="fa fa-trash"></i>
                                                                                        </asp:LinkButton>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                        </asp:GridView>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                                <div id="div_AddMechanismHangar" runat="server">
                                                                    <div class="row">
                                                                        <div class="col-md-1"></div>
                                                                        <div class="col-md-4">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">Activité de la machine</label>
                                                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="AddMechanismHangar" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_MechanismActivity" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">N° de série</label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddMechanismHangar" Display="Dynamic" ControlToValidate="TextBox_SerialNumber" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddMechanismHangar" Display="Dynamic"
                                                                                    ControlToValidate="TextBox_SerialNumber" ValidationExpression="[a-zA-Z0-9]+"> 
                                                                                <i class="fa fa-warning tooltips"></i> Chiffres et lettres uniquement !
                                                                                </asp:RegularExpressionValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">Capacité journalière (en tonnes)</label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddMechanismHangar" Display="Dynamic" ControlToValidate="TextBox_DailyProductionCapacity" ForeColor="Red">
                                                                                 <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddMechanismHangar" Display="Dynamic"
                                                                                    ControlToValidate="TextBox_DailyProductionCapacity" SetFocusOnError="true" ValidationExpression="\d+(\,\d+)?">
                                                                                   <i class="fa fa-warning tooltips"></i> Entrez un décimal valide (exp: 14,123)
                                                                                </asp:RegularExpressionValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-1">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="display: none"></label>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="row">
                                                                        <div class="col-md-1"></div>
                                                                        <div class="col-md-4">
                                                                            <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_MechanismActivity" AppendDataBoundItems="true">
                                                                                <asp:ListItem Value="-1" Text="--Sélectionner"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <asp:TextBox runat="server" ID="TextBox_SerialNumber" CssClass="form-control"></asp:TextBox>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <asp:TextBox runat="server" ID="TextBox_DailyProductionCapacity" CssClass="form-control"></asp:TextBox>
                                                                        </div>
                                                                        <div class="col-md-1">
                                                                            <asp:LinkButton ID="LinkButton_AddMechanismHangar" runat="server" ValidationGroup="AddMechanismHangar" ToolTip="Ajouter" CssClass="btn btn-icon-only green" OnClick="LinkButton_AddMechanismHangar_Click">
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
                                                <br />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <asp:UpdatePanel ID="UpdatePanel_ManufacturedProduct" runat="server" UpdateMode="Conditional">
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="LinkButton_AddManufacturedProduct" />
                                            </Triggers>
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
                                                                            CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" OnRowCommand="GridView_ManufacturedProduct_RowCommand">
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
                                                                                <asp:TemplateField HeaderText="Actions" HeaderStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:LinkButton runat="server" ToolTip="Supprimer" CssClass="btn red delete" CommandName="DeleteProduct" CommandArgument='<%# Container.DataItemIndex %>'>
                                                                                            <i class="fa fa-trash"></i>
                                                                                        </asp:LinkButton>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                        </asp:GridView>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                                <div id="div_AddManufacturedProduct" runat="server">
                                                                    <div class="row">
                                                                        <div class="col-md-1"></div>
                                                                        <div class="col-md-3">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">Désignation produit</label>
                                                                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="AddManufacturedProduct" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_Product" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">Description</label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddManufacturedProduct" Display="Dynamic" ControlToValidate="TextBox_Description" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-4">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px">Type de matière utilisée</label>
                                                                                <asp:CustomValidator runat="server" Display="Dynamic" ForeColor="Red" ID="CustomValidator_CheckboxList" ValidationGroup="AddManufacturedProduct"
                                                                                    ClientValidationFunction="CheckboxListRequired">
                                                                                <i class="fa fa-warning tooltips"></i> 
                                                                                </asp:CustomValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-1">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="display: none"></label>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="row">
                                                                        <div class="col-md-1"></div>
                                                                        <div class="col-md-3">
                                                                            <asp:DropDownList runat="server" ID="DropDownList_Product" CssClass="form-control" AppendDataBoundItems="true">
                                                                                <asp:ListItem Value="-1" Text="--Sélectionner"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <asp:TextBox runat="server" ID="TextBox_Description" TextMode="MultiLine" Rows="2" CssClass="form-control"></asp:TextBox>
                                                                        </div>
                                                                        <div class="col-md-4">
                                                                            <asp:CheckBoxList runat="server" RepeatColumns="3" RepeatDirection="Vertical" ID="CheckBoxList_MaterialsUsed"></asp:CheckBoxList>

                                                                        </div>
                                                                        <div class="col-md-1">
                                                                            <asp:LinkButton ID="LinkButton_AddManufacturedProduct" runat="server" ValidationGroup="AddManufacturedProduct" ToolTip="Ajouter" CssClass="btn btn-icon-only green" OnClick="LinkButton_AddManufacturedProduct_Click">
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

    </script>
</asp:Content>
