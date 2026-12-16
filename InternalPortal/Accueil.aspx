<%@ Page Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Accueil.aspx.cs" Inherits="InternalPortal.Accueil" %>

<%@ MasterType VirtualPath="~/MasterPage.Master" %>
<%@ Register Src="~/UserControls/ActivitiesDeclarationsToValidate.ascx" TagPrefix="uc1" TagName="ActivitiesDeclarationsToValidate" %>
<%@ Register Src="~/UserControls/VisitsToTreat.ascx" TagPrefix="uc1" TagName="VisitsToTreat" %>
<%@ Register Src="~/UserControls/DeclarationsCanceledByDeclarant.ascx" TagPrefix="uc1" TagName="DeclarationsCanceledByDeclarant" %>
<%@ Register Src="~/UserControls/UntreatedDeclarations.ascx" TagPrefix="uc1" TagName="UntreatedDeclarations" %>
<%@ Register Src="~/UserControls/DeclarationSentForCorrection.ascx" TagPrefix="uc1" TagName="DeclarationSentForCorrection" %>
<%@ Register Src="~/UserControls/LocalPurchaseAuthorizationVisitToTreat.ascx" TagPrefix="uc1" TagName="LocalPurchaseAuthorizationVisitToTreat" %>
<%@ Register Src="~/UserControls/LocalPurchaseAutorisationsToSign.ascx" TagPrefix="uc1" TagName="LocalPurchaseAutorisationsToSign" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb">
        <li>
            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx">Accueil</a>
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <asp:HiddenField runat="server" ID="DownloadHided" />
    <div class="portlet light bg-inverse" runat="server" id="DeclarationsCanceledByDeclarantDiv" visible="false">
        <div class="portlet-title">
            <div class="caption">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">Déclarations d'activité annuleé par le déclarant</span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <uc1:DeclarationsCanceledByDeclarant runat="server" ID="DeclarationsCanceledByDeclarant" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
    <uc1:UntreatedDeclarations runat="server" ID="UntreatedDeclarations" Visible="false" />
    <div class="portlet light bg-inverse" runat="server" id="DeclarationsForCorrectionDiv" visible="false">
        <div class="portlet-title">
            <div class="caption">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">Déclarations d'activités renvoyées pour complément d’information</span>
                <span class="caption-helper"></span>
            </div>
            <div class="caption" style="float: right; direction: rtl;">
                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">تصريحات أنشطة تمت إعادتها من أجل التصحيح</span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <uc1:DeclarationSentForCorrection runat="server" ID="DeclarationSentForCorrection" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
    <div class="portlet light bg-inverse" runat="server" id="ActivitiesDeclarationsToValidateDiv" visible="false">
        <div class="portlet-title">
            <div class="caption">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">Déclarations d'activité pour validation</span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <uc1:ActivitiesDeclarationsToValidate runat="server" ID="ActivitiesDeclarationsToValidate" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
    <div class="portlet light bg-inverse" runat="server" id="LocalPurchaseAutorisationsToValidateDiv" visible="false">
        <div class="portlet-title">
            <div class="caption">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">Demandes d'autorisations d'achat pour signature</span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <uc1:LocalPurchaseAutorisationsToSign runat="server" id="LocalPurchaseAutorisationsToSign" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
    <div class="portlet light bg-inverse" runat="server" id="VisitsToTreatDiv" visible="false">
        <div class="portlet-title">
            <div class="caption">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">Visites envoyées pour traitement</span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <uc1:VisitsToTreat runat="server" ID="VisitsToTreat" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
    <div class="portlet light bg-inverse" runat="server" id="VisitsToTreatForLPADiv" visible="false">
        <div class="portlet-title">
            <div class="caption">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">Visites envoyées pour traitement concérnant les demandes d'autorisations d'achat local</span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <uc1:LocalPurchaseAuthorizationVisitToTreat runat="server" ID="LocalPurchaseAuthorizationVisitToTreat" />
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


        function AfficherPdf() {

            window.open('../AfficherPDF.aspx', '_blank');

        }
    </script>
</asp:Content>

