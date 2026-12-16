<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="RequestSearch.aspx.cs" Inherits="InternalPortal.LocalPurchaseAuthorization.Search.RequestSearch" %>

<%@ MasterType VirtualPath="~/MasterPage.Master" %>
<%@ Register Src="~/UserControls/LocalPurchaseAuthorization/ValidatedLocalPurchaseAutorizations.ascx" TagPrefix="uc1" TagName="ValidatedLocalPurchaseAutorizations" %>
<%@ Register Src="~/UserControls/LocalPurchaseAuthorization/LocalPurchaseAutorizationForViewing.ascx" TagPrefix="uc1" TagName="LocalPurchaseAutorizationForViewing" %>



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
            <a href="#">Recherche</a>
        </li>
    </ul>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_Toolbar" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
     <div class="portlet light bg-inverse">
        <div class="portlet-title">
            <div class="caption">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">Demandes d'autorisations d'achat local</span>
                <span class="caption-helper"></span>
            </div>
            <div class="caption" style="float: right; direction: rtl;">
                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">طلبات الحصول على أذونات الشراء المحلية</span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <uc1:LocalPurchaseAutorizationForViewing runat="server" ID="LocalPurchaseAutorizationForViewing" />
                        </ContentTemplate>
                    </asp:UpdatePanel>                    
                </div>
            </div>
        </div>
    </div>
    <div class="portlet light bg-inverse">
        <div class="portlet-title">
            <div class="caption">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">Demandes d'autorisations d'achat local validée</span>
                <span class="caption-helper"></span>
            </div>
            <div class="caption" style="float: right; direction: rtl;">
                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">طلبات الحصول على أذونات تمّ التحقق من صحتها</span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <uc1:ValidatedLocalPurchaseAutorizations runat="server" id="ValidatedLocalPurchaseAutorizations" />
                        </ContentTemplate>
                    </asp:UpdatePanel>                    
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content6" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
</asp:Content>
