<%@ Page Language="C#" MasterPageFile="~/MasterPage2.Master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="ImportersExportersOfPlasticBags.aspx.cs" Inherits="DeclarantPortal.ActivityDeclaration.ImportersExportersOfPlasticBags" %>
<%@ MasterType VirtualPath="~/MasterPage2.Master" %>
<%@ Register Src="~/UserControls/DeclarationLegalInformations.ascx" TagPrefix="uc1" TagName="DeclarationLegalInformations" %>
<%@ Register Src="~/UserControls/Documents.ascx" TagPrefix="uc1" TagName="Documents" %>
<%@ Register Src="~/UserControls/DocumentsV2.ascx" TagPrefix="uc1" TagName="DocumentsV2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title" runat="server" id="h_PageTitle1" visible="false"></h3>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb" id="ulBreadcrumb" runat="server">
        <li>
            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx" runat="server" id="hrefAccueil">Accueil</a>
            <i class="fa fa-angle-right" runat="server" id="i_angle"></i>
        </li>
        <li>
            <a href="#" runat="server" id="href2"></a>
            <i class="fa fa-angle-right" runat="server" id="i_angle2"></i>
        </li>
        <li>
            <a href="#" runat="server" id="href3"></a>
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <div class="portlet light bg-inverse" id="PageContent" runat="server">
        <div class="portlet-title">
            <div class="caption"  runat="server" id="divCaption">
                <i class="icon-equalizer font-red-sunglo" runat="server" id="i_icon"></i>
                <span class="caption-subject font-red-sunglo bold uppercase" runat="server" id="S2">Importateurs et exportateurs des sacs en plastique</span>
                <span class="caption-helper"></span>
            </div>    
        </div>
        <div class="portlet-body form">
            <asp:UpdatePanel runat="server" ID="UpdatePanel_Modal" UpdateMode="Conditional" ChildrenAsTriggers="false">
                <Triggers>
                   <%-- <asp:PostBackTrigger ControlID="LinkButton_SaveActivityDeclaration" />--%>
                </Triggers>
                <ContentTemplate>
                    <div class="tabbable-custom nav-justified">
                        <ul class="nav nav-tabs nav-justified">
                            <li class="active">
                                <a href="#tab_1_1_1" data-toggle="tab"><span runat="server" id="href_tab1"></span>
                                     <asp:CustomValidator ID="CustomValidator_ValidateFirstTab" runat="server" Display="Dynamic" ValidateEmptyText="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" 
                                    ClientValidationFunction="CustomValidator_FirstTab" SetFocusOnError="true" ><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>
                            <li>
                                <a href="#tab_1_1_2" data-toggle="tab"><span runat="server" id="href_tab2"></span>
                                   <asp:CustomValidator ID="CustomValidator_ValidateSecondTab" runat="server" Display="Dynamic" ValidateEmptyText="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate"
                                        ClientValidationFunction="CustomValidator_SecondTab" SetFocusOnError="true"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                  </a>
                            </li>
                            <li>
                                <a href="#tab_1_1_3" data-toggle="tab"><span runat="server" id="href_tab3"></span>
                                    <asp:CustomValidator ID="CustomValidator_ValidateThirdTab" runat="server" Display="Dynamic" ValidateEmptyText="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" 
                                    ClientValidationFunction="CustomValidator_ThirdTab" SetFocusOnError="true" ><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>
                        </ul>
                        <div class="tab-content">
                            <div class="tab-pane active" id="tab_1_1_1">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <br />
                                                <div runat="server" id="Div_Categorie">
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-5">
                                                            <asp:CustomValidator runat="server" Display="Dynamic" ForeColor="Red" ID="CustomValidator_ImporterExporter" ValidationGroup="ActivityDeclarationValidate"
                                                                ClientValidationFunction="CustomValidator_ImporterExporter_FV">
                                                                <i class="fa fa-warning tooltips"></i> <span runat="server" id="s_CV_ImporterExporter_FV"></span>
                                                            </asp:CustomValidator>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        
                                                        <div class="col-md-12">
                                                            <div class="form-group">
                                                                <asp:TextBox runat="server" ID="TextBox_ToValidate" Visible="false"></asp:TextBox>
                                                                <label class="control-label" runat="server" id="L_Categorie"></label>
                                                                <%--<label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                                <div class="input-group">
                                                                    <div class="icheck-inline">
                                                                        <label>
                                                                            <asp:CheckBox runat="server" ID="CheckBox_IsImporter" AutoPostBack="true" OnCheckedChanged="CheckBox_IsImporter_CheckedChanged" CssClass="icheck" />
                                                                            <span runat="server" id="s_Importer"></span>
                                                                        </label>
                                                                        <label class="">
                                                                            <asp:CheckBox runat="server" ID="CheckBox_IsExporter" AutoPostBack="true" OnCheckedChanged="CheckBox_IsExporter_CheckedChanged" CssClass="icheck" />
                                                                            <span runat="server" id="S_Exporter"></span>
                                                                        </label>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>                                                
                                                <uc1:DeclarationLegalInformations runat="server" ID="DeclarationLegalInformations" />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_2">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label class="control-label" runat="server" id="L9"></label>
                                                         <%--youssef 20042024 --%>
                                                    <%--<label class="control-label" style="direction: rtl; float: right">النشاط المصرح به للشركة</label>--%>
                                                 <%--   <asp:RequiredFieldValidator ID="RFV_PrimaryActivityOfCompany" SetFocusOnError="true" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_PrimaryActivityOfCompany" ForeColor="Red">
                                                <i class="fa fa-warning tooltips"></i>
                                                    </asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="TextBox_PrimaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>--%>
                                                     <asp:CheckBoxList runat="server" RepeatColumns="2" RepeatDirection="Vertical" ID="CheckBoxList_ActivitesDeclarantes"></asp:CheckBoxList>
                                                </div>
                                            </div>
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label class="control-label" runat="server" id="L10"> </label>
                                                    <%--<label class="control-label" style="direction: rtl; float: right">النشاط المزاول للشركة</label>--%>
                                                    <asp:TextBox ID="TextBox_SecondaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <br />
                                        <asp:UpdatePanel ID="UpdatePanel_ImporterActivity" runat="server" UpdateMode="Conditional">
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="LinkButton_ImporterActivity" />
                                                <asp:AsyncPostBackTrigger ControlID="LinkButton_AddImporterBagType" />
                                            </Triggers>
                                            <ContentTemplate>
                                                <div runat="server" id="div_ImporterActivity" visible="true">
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <h4>
                                                                <span runat="server" id="S_ImpoSac"></span>
                                                                <%--<span style="direction: rtl; float: right"> </span>--%>
                                                            </h4>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                                <br />
                                                                <div class="row">
                                                                    <div class="col-md-12">
                                                                        <asp:GridView ID="GridView_ImporterActivity" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté | لم تتم إضافة أي معلومات"
                                                                            CssClass="table table-striped table-bordered table-advance table-hover" OnRowDataBound="GridView_ImporterActivity_RowDataBound" DataKeyNames="ID" OnRowCommand="GridView_ImporterActivity_RowCommand">
                                                                            <Columns>
                                                                                <asp:BoundField HeaderStyle-CssClass="text-center" DataField="BagType.CompoundName" />
                                                                                <asp:BoundField HeaderStyle-CssClass="text-center" DataField="Store.CompoundName" />
                                                                                <asp:BoundField HeaderStyle-CssClass="text-center" DataField="Usage.CompoundName" />
                                                                                <asp:TemplateField HeaderText="" HeaderStyle-CssClass="text-center">
                                                                                    <ItemTemplate>
                                                                                        <asp:LinkButton ID="LinkButton_DeleteDocument" runat="server" ToolTip="Supprimer" CssClass="btn red delete" CommandName="DeleteActivity" CommandArgument='<%# Container.DataItemIndex %>'>
                                                                      <i class="fa fa-trash"></i>
                                                                                        </asp:LinkButton>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                        </asp:GridView>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                                <div class="row">
                                                                    <div class="col-md-4">
                                                                        <div class="form-group">
                                                                            <label class="control-label" runat="server" id="L47" style="margin-bottom: 0px"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="AddImporterActivity" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_BagTypes_Importer" ForeColor="Red">
                                                          <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-4">
                                                                        <div class="form-group">
                                                                            <label class="control-label" runat="server" id="L48" style="margin-bottom: 0px"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddImporterActivity" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_ImporterActivityStore" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-3">
                                                                        <div class="form-group">
                                                                            <label class="control-label" runat="server" id="L49" style="margin-bottom: 0px"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddImporterActivity" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_Usage_Importer" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="display: none"></label>
                                                                            <label class="control-label" style="direction: rtl; float: right; display: none"></label>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="row">
                                                                    <div class="col-md-4">
                                                                        <div class="input-group">
                                                                            <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_BagTypes_Importer" AppendDataBoundItems="true">
                                                                               <%-- <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                                            </asp:DropDownList>
                                                                            <div class="input-group-btn">
                                                                                <asp:LinkButton runat="server" ID="LinkButton_AddBagTypes" class="btn red-pink" OnClientClick=" $('#AddBagTypesImporterModal').modal(); return false;">
                                                                                    <i class="fa fa-plus"></i>
                                                                                </asp:LinkButton>
                                                                            </div>
                                                                        </div>
                                                                        <div class="clearfix margin-top-10">
                                                                            <span class="label label-success" runat="server" id="S_note"> </span>
                                                                            &nbsp; <span runat="server" id="s_ajouter"></span>  <code><span runat="server" id="s_BR"></span></code>
                                                                            <%--<br />
                                                                            إذا كنت بحاجة إلى نوع غير موجود ، يمكنك إضافته عبر <code>الزر الأحمر</code>--%>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-4">
                                                                        <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_ImporterActivityStore" AppendDataBoundItems="true">
                                                                            <%--<asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                    <div class="col-md-3">
                                                                        <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_Usage_Importer" AppendDataBoundItems="true">
                                                                            <%--<asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <asp:LinkButton ID="LinkButton_ImporterActivity" runat="server" ValidationGroup="AddImporterActivity" CssClass="btn btn-icon-only green" OnClick="LinkButton_ImporterActivity_Click">
                                                                             <i class="fa fa-plus"></i>
                                                                        </asp:LinkButton>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <br />
                                                <div id="AddBagTypesImporterModal" class="modal fade" tabindex="-1" aria-hidden="true">
                                                    <div class="modal-dialog">
                                                        <div class="modal-content">
                                                            <div class="modal-header">
                                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                                <h4 class="modal-title">
                                                                    <span runat="server" id="S27"></span>
                                                                    <%--<span style="direction: rtl; float: right"></span>--%>
                                                                </h4>
                                                            </div>
                                                            <div class="modal-body" style="height: 150px">
                                                                <div class="" data-always-visible="1" data-rail-visible1="1">
                                                                    <div class="row">
                                                                        <div class="col-md-6">
                                                                            <div class="form-group">
                                                                                <label class="control-label" runat="server" id="L50"></label>
                                                                                <%--<label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddImporterBagType" Display="Dynamic" ControlToValidate="TextBox_ImporterFrName" ForeColor="Red">
                                                                                     <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:CustomValidator ID="CustomValidatorBagTypesImporter_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="true" AutoPostBack="false"  OnServerValidate="CustomValidatorBagTypesImporter_Uniqueness_ServerValidate" ControlToValidate="TextBox_ImporterFrName" Display="Dynamic" ValidationGroup="AddImporterBagType">
                                                                                    <br /> <i class="fa fa-warning tooltips"></i> <span runat="server" id="S29"></span>
                                                                                </asp:CustomValidator>
                                                                                <asp:TextBox ID="TextBox_ImporterFrName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-6">
                                                                            <div class="form-group">
                                                                                <label class="control-label" runat="server" id="L51"></label>
                                                                                <%--<label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddImporterBagType" Display="Dynamic" ControlToValidate="TextBox_ImporterArName" ForeColor="Red">
                                                                                      <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:TextBox ID="TextBox_ImporterArName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <button type="button" data-dismiss="modal" class="btn default"><span runat="server" id="S_Cancel2"></span></button>
                                                                <asp:LinkButton ID="LinkButton_AddImporterBagType" ValidationGroup="AddImporterBagType" runat="server" CssClass="btn green" OnClick="LinkButton_AddImporterBagType_Click">
                                                                    <span runat="server" id="S_save"></span></asp:LinkButton>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <asp:UpdatePanel ID="UpdatePanel_ExporterActivity" runat="server" UpdateMode="Conditional">
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="LinkButton_ExporterActivity" />
                                                <asp:AsyncPostBackTrigger ControlID="LinkButton_AddExporterBagType" />
                                            </Triggers>
                                            <ContentTemplate>
                                                <div runat="server" id="div_ExporterActivity" visible="true">
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <h4>
                                                                <span runat="server" id="S30"></span>
                                                               <%-- <span style="direction: rtl; float: right"></span>--%>
                                                            </h4>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                                <br />
                                                                <div class="row">
                                                                    <div class="col-md-12">
                                                                        <asp:GridView ID="GridView_ExorterActivity" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté | لم تتم إضافة أي معلومات"
                                                                            CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" OnRowCommand="GridView_ExorterActivity_RowCommand">
                                                                            <Columns>
                                                                                <asp:BoundField HeaderStyle-CssClass="text-center"  DataField="BagType.CompoundName" />
                                                                                <asp:BoundField HeaderStyle-CssClass="text-center"  DataField="Store.CompoundName" />
                                                                                <asp:BoundField HeaderStyle-CssClass="text-center"  DataField="SourceSupplyOfPBag.CompoundName" />
                                                                                <asp:TemplateField  HeaderStyle-CssClass="text-center">
                                                                                    <ItemTemplate>
                                                                                        <asp:LinkButton ID="LinkButton_DeleteActivity" runat="server" ToolTip="Supprimer" CssClass="btn red delete" CommandName="DeleteActivity" CommandArgument='<%# Container.DataItemIndex %>'>
                                                                      <i class="fa fa-trash"></i>
                                                                                        </asp:LinkButton>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                        </asp:GridView>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                                <div class="row">
                                                                    <div class="col-md-4">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="margin-bottom: 0px" runat="server" id="L52"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="AddExporterActivity" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_BagTypes_Exporter" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-4">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="margin-bottom: 0px" runat="server" id="L53"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddExporterActivity" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_ExporterActivityStore" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-3">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="margin-bottom: 0px" runat="server" id="L54"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddExporterActivity" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_SourceSupplyOfPBags" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="display: none"></label>
                                                                            <label class="control-label" style="direction: rtl; float: right; display: none"></label>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="row">
                                                                    <div class="col-md-4">
                                                                        <div class="input-group">
                                                                            <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_BagTypes_Exporter" AppendDataBoundItems="true">
                                                                                <%--<asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                                            </asp:DropDownList>
                                                                            <div class="input-group-btn">
                                                                                <asp:LinkButton runat="server" ID="LinkButton_AddBagTypesExporter" class="btn red-pink" OnClientClick=" $('#AddBagTypesExporterModal').modal(); return false;" >
                                                                                    <i class="fa fa-plus"></i>
                                                                                </asp:LinkButton>
                                                                            </div>
                                                                        </div>
                                                                        <div class="clearfix margin-top-10">
                                                                            <span class="label label-success" runat="server" id="Span1"> </span>
                                                                            &nbsp; <span runat="server" id="Span2"></span>  <code><span runat="server" id="Span3"></span></code>
                                                                            <%--<br />
                                                                            إذا كنت بحاجة إلى نوع غير موجود ، يمكنك إضافته عبر <code>الزر الأحمر</code>--%>
                                                                        </div>
                                                                        <%--<div class="clearfix margin-top-10">
                                                                            <span class="label label-success">NOTE: </span>
                                                                            &nbsp; Si vous avez besoin d'un type qui n'existe pas, vous pouvez l'ajouter via <code>le bouton rouge</code>
                                                                            <br />
                                                                            إذا كنت بحاجة إلى نوع غير موجود ، يمكنك إضافته عبر <code>الزر الأحمر</code>
                                                                        </div>--%>
                                                                    </div>
                                                                    <div class="col-md-4">
                                                                        <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_ExporterActivityStore" AppendDataBoundItems="true">
                                                                            <%--<asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                    <div class="col-md-3">
                                                                        <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_SourceSupplyOfPBags" AppendDataBoundItems="true">
                                                                            <%--<asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <asp:LinkButton ID="LinkButton_ExporterActivity" runat="server" ValidationGroup="AddExporterActivity"  CssClass="btn btn-icon-only green" OnClick="LinkButton_ExporterActivity_Click">
                                                                             <i class="fa fa-plus"></i>
                                                                        </asp:LinkButton>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div id="AddBagTypesExporterModal" class="modal fade" tabindex="-1" aria-hidden="true">
                                                    <div class="modal-dialog">
                                                        <div class="modal-content">
                                                            <div class="modal-header">
                                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                                <h4 class="modal-title">
                                                                    <span runat="server" id="S32"></span>
                                                                    <%--<span style="direction: rtl; float: right"></span>--%>
                                                                </h4>
                                                            </div>
                                                            <div class="modal-body" style="height: 150px">
                                                                <div class="" data-always-visible="1" data-rail-visible1="1">
                                                                    <div class="row">
                                                                        <div class="col-md-6">
                                                                            <div class="form-group">
                                                                                <label class="control-label" runat="server" id="L55"></label>
                                                                                <%--<label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddExporterBagType" Display="Dynamic" ControlToValidate="TextBox_ExporterFrName" ForeColor="Red">
                                                                                     <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:CustomValidator ID="CustomValidatorBagTypesExporter" runat="server" ForeColor="Red" SetFocusOnError="true" AutoPostBack="false"  OnServerValidate="CustomValidatorBagTypesExporter_Uniqueness_ServerValidate" ControlToValidate="TextBox_ExporterFrName" Display="Dynamic" ValidationGroup="AddExporterBagType">
                                                                                    <br /> <i class="fa fa-warning tooltips"></i>  <span runat="server" id="S33"></span>
                                                                                </asp:CustomValidator>
                                                                                <asp:TextBox ID="TextBox_ExporterFrName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-6">
                                                                            <div class="form-group">
                                                                                <label class="control-label" runat="server" id="L56"></label>
                                                                               <%-- <label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddExporterBagType" Display="Dynamic" ControlToValidate="TextBox_ExporterArName" ForeColor="Red">
                                                                                      <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:TextBox ID="TextBox_ExporterArName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <button type="button" data-dismiss="modal" class="btn default" ><span runat="server" id="S_Cancel3"></span></button>
                                                                <asp:LinkButton ID="LinkButton_AddExporterBagType" ValidationGroup="AddExporterBagType" runat="server" CssClass="btn green" OnClick="LinkButton_AddExporterBagType_Click">
                                                                    <span runat="server" id="S_save2"></span></asp:LinkButton>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_3">
                                 <asp:UpdatePanel runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                    <Triggers>
                                    </Triggers>
                                    <ContentTemplate>
                                        <br />
                                        <uc1:DocumentsV2 runat="server" ID="DocumentsV2" />
                                        <br />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                  <asp:CheckBox ID="chk_infos" runat="server" Visible="true" OnCheckedChanged="chk_infos_CheckedChanged" AutoPostBack="true" Text=""/>
                    <br />
                     <%--<asp:CheckBox ID="chk_consignes" runat="server" Visible="false" OnCheckedChanged="chk_consignes_CheckedChanged" AutoPostBack="True" />--%>
                    <asp:UpdatePanel ID="updatePanel_Actions" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="form-actions left">
                                <asp:LinkButton runat="server" ID="LinkButton_Cancel" OnClick="LinkButton_Cancel_Click" CssClass="btn default"><span runat="server" id="S_Cancel"></span></asp:LinkButton>
                                <asp:LinkButton ID="LinkButton_SaveActivityDeclaration" runat="server" ValidationGroup="ActivityDeclarationValidate" OnClick="LinkButton_SaveActivityDeclaration_Click" CssClass="btn blue">
                             <span runat="server" id="S_SaveActivityDeclaration"></span>
                                </asp:LinkButton>
                                
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                      <div class="form-actions left">

                                 <asp:LinkButton ID="LinkButton_Enregistrer" runat="server" OnClick="LinkButton_Enregistrer_Click" CssClass="btn green">
                                    <span id="S_EnregistrerActivityDeclaration" runat="server"></span>
                                </asp:LinkButton>
                            </div>

                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
    <script>

        function activateTab(tab) {
            $('.nav-tabs a[href="#' + tab + '"]').tab('show');
        };

        function CustomValidator_ImporterExporter_FV(sender, args) {

            var checkBoxIsImporter = document.getElementById('<%= CheckBox_IsImporter.ClientID %>');
            var checkBoxIsExporter = document.getElementById('<%= CheckBox_IsExporter.ClientID %>');

            if ($(checkBoxIsImporter).is(':checked') || $(checkBoxIsExporter).is(':checked')) {
                args.IsValid = true;
            }
            else {
                args.IsValid = false;
            }
        }

        function ShowAddBagTypesImporterModal() {
            $('#AddBagTypesImporterModal').modal();
            return false;
        }

        function ShowAddBagTypesExporterModal() {
            $('#AddBagTypesExporterModal').modal();
            return false;
        }

        function Store_Uniqueness_ServerValidate(src, args) {
            var isValid;
            $.ajax({
                type: "POST",
                url: "ImportersExportersOfPlasticBags.aspx/StoreCustomValidator",
                data: "{'name': '" + args.Value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: 'json',
                async: false,
                success: function (msg) {
                    isValid = msg.d;
                }
            });
            args.IsValid = isValid;
        };

        function activateTab(tab) {
            $('.nav-tabs a[href="#' + tab + '"]').tab('show');
        };

        function CustomValidator_FirstTab(sender, args) {
            for (i = 1; i < Page_Validators.length; i++) {
                ValidatorValidate(Page_Validators[i]);
            }
            validator24 = document.getElementById('<%= CustomValidator_ImporterExporter.ClientID %>');

            args.IsValid = (validator24.isvalid &&  ValidateFirstTab());          
        }

        function CustomValidator_SecondTab(sender, args) {

          <%--  validator = document.getElementById('<%= RFV_PrimaryActivityOfCompany.ClientID %>');--%>
            /*(validator.isvalid);*/

            // args.IsValid = true;

            var chkListModules = document.getElementById('<%= CheckBoxList_ActivitesDeclarantes.ClientID %>');
            var chkListinputs = chkListModules.getElementsByTagName("input");
            for (var i = 0; i < chkListinputs.length; i++) {
                if (chkListinputs[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }

        function CustomValidator_ThirdTab(sender, args) {

            args.IsValid = ValidateThirdTab();
        }

    </script>

</asp:Content>
