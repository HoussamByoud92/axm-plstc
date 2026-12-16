<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master" CodeBehind="ManufacturersAndImportersOfIndustrialBags.aspx.cs" Inherits="InternalPortal.Registers.Search.ManufacturersAndImportersOfIndustrialBags" %>

<%@ MasterType VirtualPath="~/MasterPage.Master" %>
<%@ Register Src="~/UserControls/Registers/Search/ManufacturersAndImportersOfIndustrialBags/MonthlyDeclarations.ascx" TagPrefix="uc1" TagName="MonthlyDeclarations" %>
<%@ Register Src="~/UserControls/Registers/Search/ManufacturersAndImportersOfIndustrialBags/MonitoringImportsForIndustrialBags.ascx" TagPrefix="uc1" TagName="MonitoringImportsForIndustrialBags" %>
<%@ Register Src="~/UserControls/Registers/Search/ManufacturersAndImportersOfIndustrialBags/MonitoringManufacturesForPlasticBags.ascx" TagPrefix="uc1" TagName="MonitoringManufacturesForPlasticBags" %>
<%@ Register Src="~/UserControls/Registers/Search/ManufacturersAndImportersOfIndustrialBags/MonitoringSalesForPlasticBags.ascx" TagPrefix="uc1" TagName="MonitoringSalesForPlasticBags" %>
<%@ Register Src="~/UserControls/BilanMatiere.ascx" TagPrefix="uc1" TagName="BilanMatiere" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title">Registre des fabricants et importateurs des sacs à usage industriels</h3>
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
                                <span class="caption-subject font-red-sunglo bold uppercase">Quantité des sacs à usage industriels importés et fabriqués (En Tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">كمية الأكياس البلاستيكية ذات الإستعمال الصناعي المصنعة أو المستوردة  (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarations runat="server" ID="MonthlyDeclarations_FinalStockOfPBags" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Stock finale des sacs en plastiques à usage industriels (en tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">المخزون النهائي  للأكياس البلاستيكية ذات الإستعمال الصناعي  (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarations runat="server" ID="MonthlyDeclarations_QuantityOfBagsImportedAndManufactured" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Total des opérations de vente des sacs à usage industriels (en tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">مجموع عمليات بيع  الأكياس البلاستيكية ذات الإستعمال الصناعي  (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarations runat="server" ID="MonthlyDeclarations_TotalBagSalesTransactions" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Total des opérations de vente des sacs à usage industriels (en tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">مجموع عمليات بيع  الأكياس البلاستيكية ذات الإستعمال الصناعي  (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonitoringImportsForIndustrialBags runat="server" id="MonitoringImportsForIndustrialBags" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Suivi de la fabrication des sacs à usage indutriels</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">تتبع عمليات تصنيع الأكياس البلاستيكية ذات الاستعمال الصناعي</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonitoringManufacturesForPlasticBags runat="server" ID="MonitoringManufacturesForPlasticBags" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Suivi des ventes des sacs à usage industriel (en tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">تتبع عمليات البيع النهائي للأكياس البلاستيكية ذات الإستعمال الصناعي  (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonitoringSalesForPlasticBags runat="server" ID="MonitoringSalesForPlasticBags" />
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
