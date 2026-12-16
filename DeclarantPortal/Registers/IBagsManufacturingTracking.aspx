<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage2.Master" CodeBehind="IBagsManufacturingTracking.aspx.cs" Inherits="DeclarantPortal.Registers.BagsManufacturingTracking" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>

<%@ MasterType VirtualPath="~/MasterPage2.Master" %>
<%@ Register Src="~/UserControls/ManufacturingOperation.ascx" TagPrefix="uc1" TagName="ManufacturingOperation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title" runat="server"><asp:Literal ID="Literal" runat="server" Text="Suivi de la fabrication des sacs à usage indutriels" meta:resourcekey="LiteralResource1"></asp:Literal></h3>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb"  id="ulBreadcrumb" runat="server">
        <li>
            <i class="fa fa-home"></i>
              <a href="../Accueil.aspx"><asp:Literal ID="Literal1" runat="server" Text="Accueil" meta:resourcekey="Literal1Resource1"></asp:Literal></a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
           <a href="#"><asp:Literal ID="Literal2" runat="server" Text="Registre" meta:resourcekey="Literal2Resource1"></asp:Literal></a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
             <a href="#"><asp:Literal ID="Literal3" runat="server" Text="Suivi de la fabrication des sacs à usage indutriels" meta:resourcekey="Literal3Resource1"></asp:Literal></a>       
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <div class="portlet light bg-inverse">
        <div class="portlet-title">
             <%--<div class="caption" id="divCaption" runat="server">
                <i class="icon-equalizer font-red-sunglo" id="i_icon" runat="server"></i>
                <span class="caption-subject font-red-sunglo bold uppercase" id="IBM_span_Notifications" runat="server"></span>
                <span class="caption-helper"></span>
            </div>--%>
         <div class="caption" runat ="server" id="captioFr" visible="true" meta:resourcekey="captioFrResource1">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase"><asp:Literal ID="Literal4" runat="server" Text="Suivi de la fabrication des sacs à usage indutriels" meta:resourcekey="Literal4Resource1"></asp:Literal></span>
                <span class="caption-helper"></span>
            </div>
          <div class="caption" style="float: right; direction: rtl;" runat ="server" id="captioAr" visible="true"  meta:resourcekey="captioArResource1">
                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                <span class="caption-subject font-red-sunglo bold uppercase"><asp:Literal ID="Literal5" runat="server" Text="تتبع عمليات تصنيع الأكياس البلاستيكية ذات الاستعمال الصناعي" meta:resourcekey="Literal5Resource1"></asp:Literal></span>
                <span class="caption-helper"></span>
            </div>
        </div>        
        <div class="portlet-body form">   
            <uc1:ManufacturingOperation runat="server" id="ManufacturingOperation" />
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
</asp:Content>
