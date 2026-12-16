<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage2.Master" CodeBehind="LocalPurchasesForPlasticWastes.aspx.cs" Inherits="DeclarantPortal.Registers.PlasticWasteRecyclers.LocalPurchasesForPlasticWastes" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>

<%@ MasterType VirtualPath="~/MasterPage2.Master" %>
<%@ Register Src="~/UserControls/PlasticRecyclers/MonthlyDeclarationsForPlasticWastes.ascx" TagPrefix="uc1" TagName="MonthlyDeclarationsForPlasticWastes" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title"><asp:Literal ID="Literal1" runat="server" Text="Acquisitions locales de déchets plastiques (tonnes)" meta:resourcekey="Literal1Resource1" ></asp:Literal></h3>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb"  id="ulBreadcrumb" runat="server" >
        <li>
            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx"><asp:Literal ID="Literal2" runat="server" Text="Accueil" meta:resourcekey="Literal2Resource1" ></asp:Literal></a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#"><asp:Literal ID="Literal3" runat="server" Text="Registre" meta:resourcekey="Literal3Resource1" ></asp:Literal></a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#"><asp:Literal ID="Literal4" runat="server" Text="Acquisitions locales de déchets plastiques (tonnes)" meta:resourcekey="Literal4Resource1" ></asp:Literal></a>
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <div class="portlet light bg-inverse">
        <div class="portlet-title">
             <div class="caption" runat ="server" id="captioFr" visible="true" meta:resourcekey="captioFrResource1">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase"><asp:Literal ID="Literal5" runat="server" Text="Acquisitions locales de déchets plastiques (tonnes)" meta:resourcekey="Literal5Resource1" ></asp:Literal></span>
                <span class="caption-helper"></span>
            </div>
            <div class="caption" style="float: right; direction: rtl;" runat ="server" id="captioAr" visible="true"  meta:resourcekey="captioArResource1">
                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size:20px"><asp:Literal ID="Literal6" runat="server" Text="المقتنيات المحلية من نفايات البلاستيك (بالطن)" meta:resourcekey="Literal6Resource1" ></asp:Literal></span>
                <span class="caption-helper"></span>
            </div>
        </div>       
        <div class="portlet-body form">    
             <uc1:MonthlyDeclarationsForPlasticWastes runat="server" ID="MonthlyDeclarationsForPlasticWastes" />
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
</asp:Content>



