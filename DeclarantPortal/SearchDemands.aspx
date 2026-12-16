<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage2.Master" AutoEventWireup="true" CodeBehind="SearchDemands.aspx.cs" Inherits="DeclarantPortal.SearchDemands" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>
<%@ MasterType VirtualPath="~/MasterPage2.Master" %>
<%@ Register Src="~/UserControls/DemandSentForCorrection.ascx" TagPrefix="uc1" TagName="DemandSentForCorrection" %>
<%@ Register Src="~/UserControls/DemandsValidated.ascx" TagPrefix="uc1" TagName="DemandsValidated" %>
<%@ Register Src="~/UserControls/DemandsSuspended.ascx" TagPrefix="uc1" TagName="DemandsSuspended" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
      <ul class="page-breadcrumb"  id="ulBreadcrumb" runat="server">
        <li>
            <i class="fa fa-home"></i>
           <a href="../Accueil.aspx"><asp:Literal ID="Literal1" runat="server" Text="Accueil الرئيسية" meta:resourcekey="Literal1Resource1"></asp:Literal></a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
             <a href="#"><asp:Literal ID="Literal2" runat="server" Text="Recherche البحث" meta:resourcekey="Literal2Resource1"></asp:Literal></a>          
        </li>
    </ul>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_Toolbar" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <div class="portlet light bg-inverse">
        <div class="portlet-title">
            <div class="caption" runat ="server" id="captioFr" visible="true" meta:resourcekey="captioFrResource1">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">Demandes d'autorisations d'achat local renvoyées pour complément d’information</span>
                <span class="caption-helper"></span>
            </div>
            <div class="caption" style="float: right; direction: rtl;" runat ="server" id="captioAr" visible="true" meta:resourcekey="captioArResource1">
                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">طلبات تمت إعادتها من أجل التصحيح</span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <uc1:DemandSentForCorrection runat="server" ID="DemandSentForCorrection1" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>   
    <div class="portlet light bg-inverse">
        <div class="portlet-title">
            <div class="caption" runat ="server" id="captioFr2" visible="true"  meta:resourcekey="captioFr2Resource1">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">Demandes d'autorisations d'achat local validées</span>
                <span class="caption-helper"></span>
            </div>
            <div class="caption" style="float: right; direction: rtl;" runat ="server" id="captioAr2" visible="true"  meta:resourcekey="captioAr2Resource1">
                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">طلبات تمّ التحقق من صحتها</span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <uc1:DemandsValidated runat="server" ID="DemandsValidated" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
    
    <div class="portlet light bg-inverse">
        <div class="portlet-title">
            <div class="caption" runat ="server" id="captioFr3" visible="true"  meta:resourcekey="captioFr3Resource1">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">Demandes d'autorisations d'achat local suspendu</span>
                <span class="caption-helper"></span>
            </div>
            <div class="caption" style="float: right; direction: rtl;" runat ="server" id="captioAr3" visible="true"  meta:resourcekey="captioAr3Resource1">
                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">طلبات تم توقيفها</span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <uc1:DemandsSuspended runat="server" ID="DemandsSuspended" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
</asp:Content>
