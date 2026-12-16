<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="SocietesAutoriser.aspx.cs" Inherits="InternalPortal.Graphes.SocietesAutoriser" %>




<%@ MasterType VirtualPath="~/MasterPage.Master" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title">Graphes</h3>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb">
        <li>
            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx">Accueil</a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#">Graphes</a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="../Graphes/SocietesAutoriser.aspx">Nombre de sociétés autorisées</a>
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
                            <i class="fa fa-cogs"></i>Nombre de sociétés autorisées     
                        </div>
                        <div class="tools">
                            <asp:LinkButton runat="server" ID="ButtonFiltrer"></asp:LinkButton>
                            <a id="collapseExpandParametersDiv" href="javascript:$('#ParametersDiv').toggle();$('#collapseExpandParametersDiv').toggleClass('collapse');$('#collapseExpandParametersDiv').toggleClass('expand');" class="expand" data-original-title="" title=""></a>
                            <asp:LinkButton ID="LinkButton_Reload" runat="server" CssClass="reload" OnClick="LinkButton_Reload_Click"></asp:LinkButton>
                        </div>
                    </div>
                    <div id="ParametersDiv" class="portlet-body" style="display: block;">
                        <div class="row">
                            <div class="col-md-12">
                                <rsweb:ReportViewer ID="ReportViewer1" runat="server" BackColor="" ClientIDMode="AutoID" HighlightBackgroundColor="" InternalBorderColor="204, 204, 204" InternalBorderStyle="Solid" InternalBorderWidth="1px" LinkActiveColor="" LinkActiveHoverColor="" LinkDisabledColor="" PrimaryButtonBackgroundColor="" PrimaryButtonForegroundColor="" PrimaryButtonHoverBackgroundColor="" PrimaryButtonHoverForegroundColor="" SecondaryButtonBackgroundColor="" SecondaryButtonForegroundColor="" SecondaryButtonHoverBackgroundColor="" SecondaryButtonHoverForegroundColor="" SplitterBackColor="" ToolbarDividerColor="" ToolbarForegroundColor="" ToolbarForegroundDisabledColor="" ToolbarHoverBackgroundColor="" ToolbarHoverForegroundColor="" ToolBarItemBorderColor="" ToolBarItemBorderStyle="Solid" ToolBarItemBorderWidth="1px" ToolBarItemHoverBackColor="" ToolBarItemPressedBorderColor="51, 102, 153" ToolBarItemPressedBorderStyle="Solid" ToolBarItemPressedBorderWidth="1px"
                                    ToolBarItemPressedHoverBackColor="153, 187, 226" Width="100%">
                                    <LocalReport ReportPath="Graphes\SocietesAutoriser.rdlc">
                                        <DataSources>
                                            <rsweb:ReportDataSource Name="DataSet_SocietesAutoriser" DataSourceId="ObjectDataSet_SocietesAutoriser"></rsweb:ReportDataSource>
                                        </DataSources>
                                    </LocalReport>
                                </rsweb:ReportViewer>
                                <asp:ObjectDataSource runat="server" ID="ObjectDataSet_SocietesAutoriser"
                                    SelectMethod="GetData" TypeName="InternalPortal.Datasets.DataSet_SocietesAutoriserTableAdapters.GetSocietesAutoriserTableAdapter" OldValuesParameterFormatString="original_{0}">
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
