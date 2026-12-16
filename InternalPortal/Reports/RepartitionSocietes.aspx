<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="RepartitionSocietes.aspx.cs" Inherits="InternalPortal.Reports.RepartitionSocietes" %>

<%@ MasterType VirtualPath="~/MasterPage.Master" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title">Répartition des societés</h3>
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
            <a href="../Reports/RepartitionSocietes.aspx">Répartition des societés</a>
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
                            <i class="fa fa-cogs"></i>Répartition des societés        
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
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                           <%--     <div class="col-md-3">
                                                    <label class="control-label">Type Opérateur</label>
                                                    <asp:DropDownList runat="server" ID="DropDownList_TypeOperateur" AppendDataBoundItems="true" CssClass="form-control"
                                                        DataTextField="Name" DataValueField="Id">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>--%>
                                                 <div class="col-md-3">
                                                    <label class="control-label">Année</label>
                                                    <asp:DropDownList runat="server" ID="DropDownList_Year" AppendDataBoundItems="true" CssClass="form-control"
                                                        DataTextField="Name" DataValueField="Id">
                                                        <asp:ListItem Value="">--Sélectionner--</asp:ListItem>
                                                    </asp:DropDownList>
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
                                    <LocalReport ReportPath="Reports\RepartitionSocietes1.rdlc">
                                        <DataSources>
                                            <rsweb:ReportDataSource Name="DataSet_RepartitionSocietes" DataSourceId="ObjectDataSet_RepartitionSocietes"></rsweb:ReportDataSource>
                                        </DataSources>
                                    </LocalReport>
                                </rsweb:ReportViewer>
                                <asp:ObjectDataSource runat="server" ID="ObjectDataSet_RepartitionSocietes"
                                    SelectMethod="GetData" TypeName="InternalPortal.Datasets.DataSet_RepartitionSocietesTableAdapters.GetRepartitionSocietesTableAdapter">
                                    <SelectParameters>
                                        <asp:ControlParameter Name="RegionP" Type="Int32" ControlID="DropDownList_RegionP" PropertyName="SelectedValue" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="ProvinceP" Type="Int32" ControlID="DropDownList_ProvinceP" PropertyName="SelectedValue" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="CommuneP" Type="Int32" ControlID="DropDownList_CommuneP" PropertyName="SelectedValue" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="Region" Type="Int32" ControlID="DropDownList_Region" PropertyName="SelectedValue" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="Province" Type="Int32" ControlID="DropDownList_Province" PropertyName="SelectedValue" ConvertEmptyStringToNull="true" />
                                        <asp:ControlParameter Name="Commune" Type="Int32" ControlID="DropDownList_Commune" PropertyName="SelectedValue" ConvertEmptyStringToNull="true" />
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
