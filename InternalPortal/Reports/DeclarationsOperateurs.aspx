<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="DeclarationsOperateurs.aspx.cs" Inherits="InternalPortal.Reports.DeclarationsOperateurs" %>

<%@ MasterType VirtualPath="~/MasterPage.Master" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title">Déclarations d’activités pour les opérateurs</h3>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb">
        <li>
            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx">Accueil</a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#">Reporting</a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="../Reports/DeclarationsOperateurs.aspx">Déclarations d’activités pour les opérateurs</a>
        </li>
    </ul>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_Toolbar" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel_report" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <div class="portlet light" style="padding: 0px 0px 0px 0px;">
                <div class="portlet box grey-cascade">
                    <div class="portlet-title">
                        <div class="caption">
                            <i class="fa fa-cogs"></i>Déclarations d’activités pour les opérateurs        
                        </div>
                        <div class="tools">
                            <asp:LinkButton runat="server" ID="ButtonFiltrer"></asp:LinkButton>
                            <a id="collapseExpandParametersDiv" href="javascript:$('#ParametersDiv').toggle();$('#collapseExpandParametersDiv').toggleClass('collapse');$('#collapseExpandParametersDiv').toggleClass('expand');" class="expand" data-original-title="" title=""></a>
                            <asp:LinkButton ID="LinkButton_Reload" runat="server" CssClass="reload" OnClick="LinkButton_Reload_Click"></asp:LinkButton>
                        </div>
                    </div>
                    <div id="ParametersDiv" class="portlet-body" style="display: block;">
                        <asp:UpdatePanel ID="UpdatePanel_Filter" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="row note note-info">
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <div class="col-md-3">
                                                    <label class="control-label">Région Principale</label>
                                                    <asp:DropDownList runat="server" ID="DropDownList_RegionP" AppendDataBoundItems="true" CssClass="form-control"
                                                        DataTextField="Name" DataValueField="Id" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_RegionP_SelectedIndexChanged">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-md-3">
                                                    <label class="control-label">Province principale</label>
                                                    <asp:DropDownList runat="server" ID="DropDownList_ProvinceP" AppendDataBoundItems="true" CssClass="form-control"
                                                        DataTextField="Name" DataValueField="Id" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_ProvinceP_SelectedIndexChanged">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-md-3">
                                                    <label class="control-label">Commune parincipale</label>
                                                    <asp:DropDownList runat="server" ID="DropDownList_CommuneP" AppendDataBoundItems="true" CssClass="form-control"
                                                        DataTextField="Name" DataValueField="Id">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <div class="col-md-3">
                                                    <label class="control-label">Région</label>
                                                    <asp:DropDownList runat="server" ID="DropDownList_Region" AppendDataBoundItems="true" CssClass="form-control"
                                                        DataTextField="Name" DataValueField="Id" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_Region_SelectedIndexChanged">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-md-3">
                                                    <label class="control-label">Province</label>
                                                    <asp:DropDownList runat="server" ID="DropDownList_Province" AppendDataBoundItems="true" CssClass="form-control"
                                                        DataTextField="Name" DataValueField="Id" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_Province_SelectedIndexChanged">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-md-3">
                                                    <label class="control-label">Commune</label>
                                                    <asp:DropDownList runat="server" ID="DropDownList_Commune" AppendDataBoundItems="true" CssClass="form-control"
                                                        DataTextField="Name" DataValueField="Id">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-md-3">
                                                    <label class="control-label">Type Opérateur</label>
                                                    <asp:DropDownList runat="server" ID="DropDownList_TypeOperateur" AppendDataBoundItems="true" CssClass="form-control"
                                                        DataTextField="Name" DataValueField="Id">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <div class="col-md-3">
                                                    <label class="control-label">Statut</label>
                                                    <asp:DropDownList runat="server" ID="DropDownList_Statut" AppendDataBoundItems="true" CssClass="form-control"
                                                        DataTextField="Name" DataValueField="Id">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                        <asp:ListItem Value="Correction">Correction</asp:ListItem>
                                                        <asp:ListItem Value="Validation de la correction">Validation de la correction</asp:ListItem>
                                                        <asp:ListItem Value="Validation">Validation</asp:ListItem>
                                                        <asp:ListItem Value="Validée">Validée</asp:ListItem>
                                                        <asp:ListItem Value="Remplacée">Remplacée</asp:ListItem>
                                                        <asp:ListItem Value="Annulée">Annulée</asp:ListItem>
                                                        <asp:ListItem Value="Hors champ">Hors champ</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-md-3">
                                                    <label class="control-label">ICE</label>
                                                    <asp:TextBox ID="TextBox_ICE" runat="server" CssClass="form-control form-filter input-sm" name="ICE"></asp:TextBox>
                                                </div>
                                                <div class="col-md-3">
                                                    <label class="control-label">Dénomination</label>
                                                    <asp:TextBox ID="TextBox_Denomination" runat="server" CssClass="form-control form-filter input-sm" name="Denomination"></asp:TextBox>
                                                </div>
                                                <div class="col-md-2">
                                                    <label class="control-label"></label>
                                                    <div class="table-group-actions ">
                                                        <asp:LinkButton ID="LinkButton_Filter" runat="server" ValidationGroup="Filter" CssClass="btn btn-sm blue table-group-action-submit" OnClick="LinkButton_Filter_Click">
                                        <i class="fa fa-search"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="row">
                            <div class="col-md-12">
                                <rsweb:ReportViewer ID="ReportViewer1" runat="server" BackColor="" ClientIDMode="AutoID" HighlightBackgroundColor="" InternalBorderColor="204, 204, 204" InternalBorderStyle="Solid" InternalBorderWidth="1px" LinkActiveColor="" LinkActiveHoverColor="" LinkDisabledColor="" PrimaryButtonBackgroundColor="" PrimaryButtonForegroundColor="" PrimaryButtonHoverBackgroundColor="" PrimaryButtonHoverForegroundColor="" SecondaryButtonBackgroundColor="" SecondaryButtonForegroundColor="" SecondaryButtonHoverBackgroundColor="" SecondaryButtonHoverForegroundColor="" SplitterBackColor="" ToolbarDividerColor="" ToolbarForegroundColor="" ToolbarForegroundDisabledColor="" ToolbarHoverBackgroundColor="" ToolbarHoverForegroundColor="" ToolBarItemBorderColor="" ToolBarItemBorderStyle="Solid" ToolBarItemBorderWidth="1px" ToolBarItemHoverBackColor="" ToolBarItemPressedBorderColor="51, 102, 153" ToolBarItemPressedBorderStyle="Solid" ToolBarItemPressedBorderWidth="1px"
                                    ToolBarItemPressedHoverBackColor="153, 187, 226" Width="100%">
                                    <LocalReport ReportPath="Reports\DeclarationsOperateurs.rdlc">
                                        <DataSources>
                                            <rsweb:ReportDataSource Name="DataSet_DeclarationsOperateurs" DataSourceId="ObjectDataSet_DeclarationsOperateurs"></rsweb:ReportDataSource>
                                        </DataSources>
                                    </LocalReport>
                                </rsweb:ReportViewer>
                                <asp:ObjectDataSource runat="server" ID="ObjectDataSet_DeclarationsOperateurs"
                                    SelectMethod="GetData" TypeName="InternalPortal.Datasets.DataSet_DeclarationsOperateursTableAdapters.GetOperatorsDeclarationTableAdapter">
                                    <SelectParameters>                            
                                        <asp:ControlParameter Name="RegionP" Type="String" ControlID="DropDownList_RegionP" PropertyName="Text" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="ProvinceP" Type="String" ControlID="DropDownList_ProvinceP" PropertyName="Text" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="CommuneP" Type="String" ControlID="DropDownList_CommuneP" PropertyName="Text" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="Region" Type="String" ControlID="DropDownList_Region" PropertyName="Text" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="Province" Type="String" ControlID="DropDownList_Province" PropertyName="Text" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="Commune" Type="String" ControlID="DropDownList_Commune" PropertyName="Text" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="ICE" Type="String" ControlID="TextBox_ICE" PropertyName="Text" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="Denomination" Type="String" ControlID="TextBox_Denomination" PropertyName="Text" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="TypeOperateur" Type="String" ControlID="DropDownList_TypeOperateur" PropertyName="Text" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="Statut" Type="String" ControlID="DropDownList_Statut" PropertyName="Text" ConvertEmptyStringToNull="true" />
                                    </SelectParameters>
                                </asp:ObjectDataSource>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
</asp:Content>
