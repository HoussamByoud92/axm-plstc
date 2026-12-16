<%@ Page Language="C#" MasterPageFile="~/MasterPage2.Master" AutoEventWireup="true" CodeBehind="Accueil.aspx.cs" Inherits="DeclarantPortal.Accueil" %>
<%@ MasterType VirtualPath="~/MasterPage2.Master" %>
<%@ Register Src="~/UserControls/DeclarationSentForCorrection.ascx" TagPrefix="uc1" TagName="DeclarationSentForCorrection" %>
<%@ Register Src="~/UserControls/DeclarationEnregistrerForCorrection.ascx" TagPrefix="uc5" TagName="DeclarationEnregistrerForCorrection" %>
<%@ Register Src="~/UserControls/PBagUsersDeclarations.ascx" TagPrefix="uc1" TagName="PBagUsersDeclarations" %>
<%@ Register Src="~/UserControls/DemandSentForCorrection.ascx" TagPrefix="uc1" TagName="DemandSentForCorrection" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title" visible="false" id="h_PageTitle" runat="server"><small></small></h3>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb" id="ulBreadcrumb" runat="server">
        <li>
            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx" id="hrefAccueil" runat="server"></a>
        </li>    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <asp:HiddenField runat="server" ID="DownloadHided" />
    <div class="portlet light bg-inverse">
        <div class="portlet-title">
            <div class="caption" id="divCaption" runat="server">
                <i class="icon-equalizer font-red-sunglo" id="i_icon" runat="server"></i>
                <span class="caption-subject font-red-sunglo bold uppercase" id="span_Notifications" runat="server"></span>
                <span class="caption-helper"></span>
            </div>
        </div>

    </div>
    <div class="portlet light bg-inverse">
        <div class="portlet-title">
            <div class="caption" id="caption2" runat="server">
                <i class="icon-equalizer font-red-sunglo" id="i2" runat="server"></i>
                <span class="caption-subject font-red-sunglo bold uppercase" id="span2" runat="server"></span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="form-body">
            <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <uc1:DeclarationSentForCorrection runat="server" ID="DeclarationSentForCorrection" />
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>
    <div class="portlet light bg-inverse">
        <div class="portlet-title">
            <div class="caption" id="caption4" runat="server">
                <i class="icon-equalizer font-red-sunglo" id="i1" runat="server"></i>
                <span class="caption-subject font-red-sunglo bold uppercase" id="span1" runat="server"></span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="form-body">
            <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <uc5:DeclarationEnregistrerForCorrection runat="server" ID="DeclarationEnregistrerForCorrection" />
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>

    <div class="portlet light bg-inverse" runat="server" id="usersplastic" visible="false">
        <div class="portlet-title">
            <div class="caption" id="caption3" runat="server">
                <i class="icon-equalizer font-red-sunglo" id="i3" runat="server"></i>
                <span class="caption-subject font-red-sunglo bold uppercase" id="span3" runat="server"></span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel_PBagUsers">
                        <ContentTemplate>
                            <uc1:PBagUsersDeclarations runat="server" ID="PBagUsersDeclarations" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
    <script>
        $(function () {
            if ($('input[id$="DownloadHided"]').val() == "true") {

                __doPostBack();
            }
        });
     </script>
</asp:Content>
