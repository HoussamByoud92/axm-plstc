<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.Master" CodeBehind="IndustrialBagUsers.aspx.cs" Inherits="InternalPortal.Registers.Search.IndustrialBagUsers" %>

<%@ MasterType VirtualPath="~/MasterPage.Master" %>
<%@ Register Src="~/UserControls/Registers/Search/IndustrialBagUsers/MonthlyDeclarations.ascx" TagPrefix="uc1" TagName="MonthlyDeclarations" %>
<%@ Register Src="~/UserControls/Registers/Search/IndustrialBagUsers/MonitoringImportsForIndustrialBags.ascx" TagPrefix="uc1" TagName="MonitoringImportsForIndustrialBags" %>
<%@ Register Src="~/UserControls/Registers/Search/IndustrialBagUsers/MonitoringLocalPurchasesForIndustrialBags.ascx" TagPrefix="uc1" TagName="MonitoringLocalPurchasesForIndustrialBags" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title">Rgistres des Utilisateurs des sacs industriels</h3>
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
                                <span class="caption-subject font-red-sunglo bold uppercase">Stock des sacs industriels (en tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">المخزون النهائي  للأكياس البلاستيكية ذات الإستعمال الصناعي  (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarations runat="server" ID="MonthlyDeclarations_IndustrialBagUsers_StockOfIndustrialBags" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">SACS INDUSTRIELS IMPORTÉS (EN TONNES)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">الأكياس الصناعية المستوردة (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarations runat="server" id="MonthlyDeclarations_IndustrialBagUsers_ImportedIndustrialBags" />
                        </div>
                    </div>
                       <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Achats locaux des sacs industriels (en tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">الاقتناء المحلي الأكياس البلاستيكية ذات الإستعمال الصناعي  (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarations runat="server" ID="MonthlyDeclarations_IndustrialBagUsers_LocalPurchasesOfIndustrialBags" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Sacs industriels consommés pour le conditionnement (en tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">الأكياس الصناعية المستهلكة للتغليف (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarations runat="server" ID="MonthlyDeclarations_IndustrialBagUsers_IndustrialBagsConsumedForPackaging" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Sacs industriels consommés par produit fini conditionné (en tonnes)</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">استعمال الأكياس البلاستيكية الصناعية لكل منتوج نهائي (بالطن)</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonthlyDeclarations runat="server" ID="MonthlyDeclarations_IndustrialBagUsers_IndustrialBagsConsumedPerFinishedProductPackaged" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Suivi des importations des sacs à usage industriel</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">تتبع عمليات الاستيراد للأكياس البلاستيكية ذات الاستعمال الصناعي</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonitoringImportsForIndustrialBags runat="server" id="MonitoringImportsForIndustrialBags_IndustrialBagUsers" />
                        </div>
                    </div>
                    <div class="portlet light bg-inverse">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="icon-equalizer font-red-sunglo"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">Suivi des achats locaux des sacs industriels</span>
                                <span class="caption-helper"></span>
                            </div>
                            <div class="caption" style="float: right; direction: rtl;">
                                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                <span class="caption-subject font-red-sunglo bold uppercase">تتبع عمليات الاقتناء المحلي للأكياس البلاستيكية ذات الإستعمال الصناعي</span>
                                <span class="caption-helper"></span>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <uc1:MonitoringLocalPurchasesForIndustrialBags runat="server" ID="MonitoringLocalPurchasesForIndustrialBags_IndustrialBagUsers" />
                        </div>
                    </div>
                   
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
</asp:Content>