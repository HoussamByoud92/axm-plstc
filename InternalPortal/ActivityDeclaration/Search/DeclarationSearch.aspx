<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master" CodeBehind="DeclarationSearch.aspx.cs" Inherits="InternalPortal.ActivityDeclaration.Search.DeclarationSearch" %>

<%@ MasterType VirtualPath="~/MasterPage.Master" %>
<%@ Register Src="~/UserControls/ActivityDeclaration/ActivitiesDeclarationToViewing.ascx" TagPrefix="uc1" TagName="ActivitiesDeclarationForViewing" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <%--<h3 class="page-title">Horizontal Mega Menu 1 <small>horizontal mega menu layout</small></h3>--%>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
     <ul class="page-breadcrumb">
        <li>
            <i class="fa fa-home"></i>
            <a href="../../Accueil.aspx">Accueil</a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#">Recherche</a>
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">   
    <div class="portlet light bg-inverse">
        <div class="portlet-title">
            <div class="caption">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">Déclarations d'activité en cours de validation</span>
                <span class="caption-helper"></span>
            </div>
            <div class="caption" style="float: right; direction: rtl;">
                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">تصريحات أنشطة يتمّ التحقق من صحتها</span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <uc1:ActivitiesDeclarationForViewing runat="server" ID="ActivitiesDeclarationForViewing" />
                        </ContentTemplate>
                    </asp:UpdatePanel>                    
                </div>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
</asp:Content>
