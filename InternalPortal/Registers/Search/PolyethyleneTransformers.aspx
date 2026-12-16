<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="PolyethyleneTransformers.aspx.cs" Inherits="InternalPortal.Registers.Search.PolyethyleneTransformers" %>

<%@ Register Src="~/UserControls/Registers/Search/PlasticTransformers/MonitoringImportsForRawMaterials.ascx" TagPrefix="uc1" TagName="MonitoringImportsForRawMaterials" %>
<%@ Register Src="~/UserControls/Registers/Search/PlasticTransformers/MonitoringLocalPurchasesForRawMaterials.ascx" TagPrefix="uc1" TagName="MonitoringLocalPurchasesForRawMaterials" %>
<%@ Register Src="~/UserControls/Registers/Search/PlasticTransformers/MonitoringSalesForFinishedProducts.ascx" TagPrefix="uc1" TagName="MonitoringSalesForFinishedProducts" %>
<%@ Register Src="~/UserControls/Registers/Search/PlasticTransformers/MonthlyDeclarationsForFinishedProducts.ascx" TagPrefix="uc1" TagName="MonthlyDeclarationsForFinishedProducts" %>
<%@ Register Src="~/UserControls/Registers/Search/PlasticTransformers/MonthlyDeclarationsForRawMaterials.ascx" TagPrefix="uc1" TagName="MonthlyDeclarationsForRawMaterials" %>
<%@ Register Src="~/UserControls/Registers/Search/General/MonthlyDeclarationsForElectricityConsumption.ascx" TagPrefix="uc1" TagName="MonthlyDeclarationsForElectricityConsumption" %>
<%@ Register Src="~/UserControls/BilanMatiere.ascx" TagPrefix="uc1" TagName="BilanMatiere" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title">Registres des transformateurs du polyéthylène</h3>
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
                            <uc1:monthlydeclarationsforelectricityconsumption runat="server" id="MonthlyDeclarationsForElectricityConsumption" />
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
                            <uc1:monthlydeclarationsforfinishedproducts runat="server" id="MonthlyDeclarationsForFinishedProducts" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Stock final pour chaque produit fini (tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size: 20px">المخزون النهائي لكل منتج نهائي (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:monthlydeclarationsforfinishedproducts runat="server" id="MonthlyDeclarationsForFinishedProducts1" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Acquisitions locales de matières premières (tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size: 20px">المقتنيات المحلية من المواد الأولية (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:monthlydeclarationsforrawmaterials runat="server" id="MonthlyDeclarationsForRawMaterials" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Suivi des opérations de vente du produit fini | تتبع عمليات بيع المنتج النهائي</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">تتبع إستيراد النفايات البلاستيكية</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:monitoringsalesforfinishedproducts runat="server" id="monitoringSalesForFinishedProducts" />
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
                            <uc1:monitoringimportsforrawmaterials runat="server" id="monitoringImportsForRawMaterials" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Suivi des achats locaux des matières premières| تتبع المشتريات المحلية من المواد الأولية</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">تتبع المشتريات المحلية من المواد الأولية</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:monitoringlocalpurchasesforrawmaterials runat="server" id="monitoringLocalPurchasesForRawMaterials" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Quantité de matières premières consommés (tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size: 20px">كميةالمواد الأولية المستهلكة (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:monthlydeclarationsforrawmaterials runat="server" id="MonthlyDeclarationsForRawMaterials1" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Quantité de matières premières importés (tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size: 20px">كمية المواد الأولية المستوردة (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:monthlydeclarationsforrawmaterials runat="server" id="MonthlyDeclarationsForRawMaterials2" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Stock de matières premières (tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size: 20px">مخزون المواد الأولية (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:monthlydeclarationsforrawmaterials runat="server" id="MonthlyDeclarationsForRawMaterials3" />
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
                                <span class="caption-subject font-red-sunglo bold uppercase" style="font-size: 20px">إجمالي المبيعات حسب المنتج النهائي (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>

                        <div class="portlet-body form">
                            <uc1:monthlydeclarationsforfinishedproducts runat="server" id="MonthlyDeclarationsForFinishedProducts2" />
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
