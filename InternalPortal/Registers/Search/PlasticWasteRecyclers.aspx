<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="PlasticWasteRecyclers.aspx.cs" Inherits="InternalPortal.Registers.Search.PlasticWasteRecyclers" %>

<%@ MasterType VirtualPath="~/MasterPage.Master" %>
<%@ Register Src="~/UserControls/Registers/Search/General/MonthlyDeclarationsForElectricityConsumption.ascx" TagPrefix="uc1" TagName="MonthlyDeclarationsForElectricityConsumption" %>
<%@ Register Src="~/UserControls/Registers/Search/PlasticRecyclers/MonitoringImportsForPlasticWastes.ascx" TagPrefix="uc1" TagName="MonitoringImportsForPlasticWastes" %>
<%@ Register Src="~/UserControls/Registers/Search/PlasticRecyclers/MonitoringLocalPurchasesForPlasticWastes.ascx" TagPrefix="uc1" TagName="MonitoringLocalPurchasesForPlasticWastes" %>
<%@ Register Src="~/UserControls/Registers/Search/PlasticRecyclers/MonitoringSalesForFinishedProducts.ascx" TagPrefix="uc1" TagName="MonitoringSalesForFinishedProducts" %>
<%@ Register Src="~/UserControls/Registers/Search/PlasticRecyclers/MonthlyDeclarationsForFinishedProducts.ascx" TagPrefix="uc1" TagName="MonthlyDeclarationsForFinishedProducts" %>
<%@ Register Src="~/UserControls/Registers/Search/PlasticRecyclers/MonthlyDeclarationsForPlasticWastes.ascx" TagPrefix="uc1" TagName="MonthlyDeclarationsForPlasticWastes" %>
<%@ Register Src="~/UserControls/BilanMatiere.ascx" TagPrefix="uc1" TagName="BilanMatiere" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title">Registres des recycleurs des déchets plastiques</h3>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb">
        <li>
            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx">Accueil</a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#">Registre</a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#">Recherches</a>
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel_RegisterSearch" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="DropDownList_Year" />
            <asp:AsyncPostBackTrigger ControlID="DropDownList_Operator" />
        </Triggers>
        <ContentTemplate>
            <div class="portlet light bg-inverse">
                <div class="portlet-body form">
                    <div class="note note-info" style="background-color: #d9eaf445;">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="row">
                                    <div class="col-md-6">
                                        <asp:DropDownList runat="server" ID="DropDownList_Year" placeholder="Années" OnSelectedIndexChanged="DropDownList_Year_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-5">
                                        <asp:DropDownList runat="server" ID="DropDownList_Operator" placeholder="Déclarations" OnSelectedIndexChanged="DropDownList_Operator_SelectedIndexChanged" AutoPostBack="true" AppendDataBoundItems="true" CssClass="form-control">
                                            <asp:ListItem Value="-1">--Déclaration concerné | التصريح المعني--</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="clearfix">
                                        <%--<asp:LinkButton ID="LinkButton_Search" Visible="false" runat="server" OnClick="LinkButton_Search_Click" ToolTip="Rechercher | بحث" CssClass="btn btn-icon-only grey-cascade">
                                                <i class="fa fa-search"></i>
                                        </asp:LinkButton>--%>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Consommation d'électricité (kW)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">إستهلاك الكهرباء (بالكيلوواط)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarationsForElectricityConsumption runat="server" id="MonthlyDeclarationsForElectricityConsumption" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Produits finis (tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size: 20px">المنتجات النهائية (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarationsForFinishedProducts runat="server" id="MonthlyDeclarationsForFinishedProducts" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Stock final pour chaque produit (tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size: 20px">كمية النفايات البلاستيكية المستوردة (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarationsForFinishedProducts runat="server" ID="MonthlyDeclarationsForFinishedProducts1" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Acquisitions locales de déchets plastiques (tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size: 20px">المقتنيات المحلية من نفايات البلاستيك (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarationsForPlasticWastes runat="server" ID="MonthlyDeclarationsForPlasticWastes" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Suivi des importations des déchets plastiques | تتبع إستيراد النفايات البلاستيكية</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">تتبع إستيراد النفايات البلاستيكية</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonitoringImportsForPlasticWastes runat="server" id="monitoringImportsForPlasticWastes" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Suivi des achats locaux des déchets plastiques | تتبع المشتريات المحلية من النفايات البلاستيكية</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">تتبع المشتريات المحلية من النفايات البلاستيكية</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonitoringLocalPurchasesForPlasticWastes runat="server" id="monitoringLocalPurchasesForPlasticWastes" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Opérations de vente du produit fini | عمليات بيع المنتج النهائي</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">تتبع عمليات بيع المنتج النهائي</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonitoringSalesForFinishedProducts runat="server" ID="monitoringSalesForFinishedProducts" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Déchets consommés (tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size: 20px">النفايات المستهلكة (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarationsForPlasticWastes runat="server" ID="MonthlyDeclarationsForPlasticWastes1" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Quantité de déchets plastiques importés (tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size: 20px">كمية النفايات البلاستيكية المستوردة (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarationsForPlasticWastes runat="server" ID="MonthlyDeclarationsForPlasticWastes2" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Stock de déchets plastiques (tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size: 20px">مخزون النفايات البلاستيكية  (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarationsForPlasticWastes runat="server" ID="MonthlyDeclarationsForPlasticWastes3" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Ventes totales par produit fini (tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size: 20px">المخزون النهائي لكل منتج (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarationsForFinishedProducts runat="server" ID="MonthlyDeclarationsForFinishedProducts2" />
                        </div>
                    </div>
                     <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Bilan matière</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase"></span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:BilanMatiere runat="server" ID="BilanMatiere" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
</asp:Content>
