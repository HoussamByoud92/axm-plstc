<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="RepartitionAutorisation.aspx.cs" Inherits="InternalPortal.Reports.RepartitionAutorisation" %>

<%@ MasterType VirtualPath="~/MasterPage.Master" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title">Répartition des autorisations</h3>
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
            <a href="../Reports/RepartitionAutorisation.aspx">Répartition des autorisations</a>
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
                            <i class="fa fa-cogs"></i>Répartition des autorisations        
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
                                                        DataTextField="Name" DataValueField="Id">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-md-3">
                                                    <label class="control-label">Région</label>
                                                    <asp:DropDownList runat="server" ID="DropDownList_Region" AppendDataBoundItems="true" CssClass="form-control"
                                                        DataTextField="Name" DataValueField="Id">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-md-2">
                                                    <label class="control-label">Statut</label>
                                                    <asp:DropDownList runat="server" ID="DropDownList_Statut" AppendDataBoundItems="true" CssClass="form-control">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                        <asp:ListItem Value="requested">En cours</asp:ListItem>
                                                        <asp:ListItem Value="validated">Validée</asp:ListItem>
                                                        <asp:ListItem Value="rejected">Refusées</asp:ListItem>
                                                        <asp:ListItem Value="suspended">Suspendue</asp:ListItem>
                                                        <asp:ListItem Value="Epuise">Epuisée</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-md-2">
                                               <%--     <label class="control-label">Type Opérateur</label>
                                                    <asp:DropDownList runat="server" ID="DropDownList_TypeOperateur" AppendDataBoundItems="true" CssClass="form-control"
                                                        DataTextField="Name" DataValueField="Id">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                    </asp:DropDownList>--%>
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
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group">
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
                                    <LocalReport ReportPath="Reports\RepartitionAutorisation.rdlc">
                                        <DataSources>
                                            <rsweb:ReportDataSource Name="DataSet_RepartitionAutorisation" DataSourceId="ObjectDataSet_RepartitionAutorisation"></rsweb:ReportDataSource>
                                        </DataSources>
                                    </LocalReport>
                                </rsweb:ReportViewer>
                                <asp:ObjectDataSource runat="server" ID="ObjectDataSet_RepartitionAutorisation"
                                    SelectMethod="GetData" TypeName="InternalPortal.Datasets.DataSet_RepartitionAutorisationTableAdapters.GetRepartitionAuthorisationTableAdapter">
                                    <SelectParameters>
                                        <asp:ControlParameter Name="RegionP" Type="Int32" ControlID="DropDownList_RegionP" PropertyName="SelectedValue" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="Region" Type="Int32" ControlID="DropDownList_Region" PropertyName="SelectedValue" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="Statut" Type="String" ControlID="DropDownList_Statut" PropertyName="SelectedValue" ConvertEmptyStringToNull="true" />
                                        <%--<asp:ControlParameter Name="CodeOperatorType" Type="Int32" ControlID="DropDownList_TypeOperateur" PropertyName="SelectedValue" ConvertEmptyStringToNull="true" />--%>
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
