<%@ Page Language="C#" MasterPageFile="~/MasterPage2.Master" AutoEventWireup="true" CodeBehind="PlasticRMTransformers.aspx.cs" Inherits="DeclarantPortal.ActivityDeclaration.PlasticRmTransformers" %>

<%@ MasterType VirtualPath="~/MasterPage2.Master" %>
<%@ Register Src="~/UserControls/DeclarationLegalInformations.ascx" TagPrefix="uc1" TagName="DeclarationLegalInformations" %>
<%--<%@ Register Src="~/UserControls/Documents.ascx" TagPrefix="uc1" TagName="Documents" %>--%>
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
    <asp:UpdatePanel runat="server" ID="UpdatePanel_Modal" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <Triggers>
            <%--  <asp:PostBackTrigger ControlID="LinkButton_SaveActivityDeclaration" />--%>
        </Triggers>
        <ContentTemplate>

            <div class="portlet light bg-inverse" id="PageContent" runat="server">
                <div class="portlet-title">
                    <div class="caption" runat="server" id="divCaption">
                        <i class="icon-equalizer font-red-sunglo" runat="server" id="i_icon"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase" runat="server" id="S2"></span>
                        <span class="caption-helper"></span>
                    </div>
                </div>
                <div class="portlet-body form">

                    <div class="tabbable-custom nav-justified">
                        <ul class="nav nav-tabs nav-justified">
                            <li class="active">
                                <a href="#tab_1_1_1" data-toggle="tab"><span runat="server" id="href_tab1"></span>
                                    <asp:CustomValidator ID="CustomValidator_ValidateFirstTab" runat="server" Display="Dynamic" ValidateEmptyText="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate"
                                        ClientValidationFunction="CustomValidator_FirstTab" SetFocusOnError="true"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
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
                                        ClientValidationFunction="CustomValidator_ThirdTab" SetFocusOnError="true"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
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
                                                <div class="row">
                                                    <div class="col-md-1"></div>
                                                    <div class="col-md-5">
                                                        <asp:CustomValidator runat="server" Enabled="false" Display="Dynamic" ForeColor="Red" ID="CustomValidator_CompanyPhysicalPerson" ValidationGroup="ActivityDeclarationValidate"
                                                            ClientValidationFunction="CustomValidator_CompanyPhysicalPerson_FV">
                                                            <i class="fa fa-warning tooltips"></i><span runat="server" id="s_CV_CompanyPhysicalPerson"></span>
                                                        </asp:CustomValidator>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                <%--    <div class="col-md-1"></div>--%>
                                                    <%--<div class="col-md-6">
                                                        <div class="form-group" runat="server" visible="false">
                                                            <asp:TextBox runat="server" ID="TextBox_ToValidate" Visible="false"></asp:TextBox>
                                                            <label class="control-label"></label>
                                                            <label class="control-label" style="direction: rtl; float: right"></label>
                                                            <div class="input-group">
                                                                <div class="icheck-inline">
                                                                    <label>
                                                                        <asp:RadioButton Visible="false" runat="server" GroupName="IsCompany" Checked="true" ID="RadioButton_IsCompany" AutoPostBack="true" OnCheckedChanged="CheckBox_IsCompany_CheckedChanged" CssClass="icheck" />
                                                                        <span runat="server" id="S_Company"></span>
                                                                    </label>
                                                                    <label class="">
                                                                        <asp:RadioButton Visible="false" runat="server" GroupName="IsCompany" ID="RadioButton_IsPhysicalPerson" AutoPostBack="true" OnCheckedChanged="CheckBox_IsPhysicalPerson_CheckedChanged" CssClass="icheck" />
                                                                        <span runat="server" id="S_PP"></span>
                                                                    </label>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>--%>
                                                    <div class="col-md-12">
                                                        <div class="form-group">
                                                            <label class="control-label"><span runat="server" id="S_AMP"></span></label>
                                                            <%--<label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                            <asp:RequiredFieldValidator ID="RFV_RawMaterialSupply" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_RawMaterialSupply" ForeColor="Red">
                                                                 <i class="fa fa-warning tooltips"></i>
                                                            </asp:RequiredFieldValidator>
                                                            <asp:DropDownList runat="server" ID="DropDownList_RawMaterialSupply" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_RawMaterialSupply_SelectedIndexChanged" CssClass="form-control" AppendDataBoundItems="true">
                                                                <%--<asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>

                                                </div>
                                                <div class="row">
                                                   <%-- <div class="col-md-1"></div>--%>
                                                    <div class="col-md-6">
                                                        <div class="form-group">
                                                            <label class="control-label"><span runat="server" id="S_SA"></span></label>
                                                            <%--<label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator_SourceOfRecycledRawMaterial" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_SourceOfRecycledRawMaterial" ForeColor="Red">
                                                                 <i class="fa fa-warning tooltips"></i>
                                                            </asp:RequiredFieldValidator>
                                                            <asp:DropDownList runat="server" ID="DropDownList_SourceOfRecycledRawMaterial" CssClass="form-control" AppendDataBoundItems="true">
                                                                <%--<asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-6">
                                                        <div class="form-group">
                                                            <label class="control-label"><span runat="server" id="S_SAMP"></span></label>
                                                            <%--<label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                            <asp:RequiredFieldValidator ID="RFV_SourceSupplyOfRawMaterial" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_SourceSupplyOfRawMaterial" ForeColor="Red">
                                                                 <i class="fa fa-warning tooltips"></i>
                                                            </asp:RequiredFieldValidator>
                                                            
                                                            <asp:DropDownList runat="server" ID="DropDownList_SourceSupplyOfRawMaterial" CssClass="form-control" AppendDataBoundItems="true">
                                                                <%--<asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                            </asp:DropDownList>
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
                                                    <%--    <asp:RequiredFieldValidator ID="RFV_PrimaryActivityOfCompany" SetFocusOnError="true" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_PrimaryActivityOfCompany" ForeColor="Red">
                                                <i class="fa fa-warning tooltips"></i>
                                                    </asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="TextBox_PrimaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>--%>
                                                    <%--youssef 20042024 --%>
                                                    <asp:CheckBoxList runat="server" RepeatColumns="2" RepeatDirection="Vertical" ID="CheckBoxList_ActivitesDeclarantes"></asp:CheckBoxList>

                                                </div>
                                            </div>
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label class="control-label" runat="server" id="L10"></label>
                                                    <%--<label class="control-label" style="direction: rtl; float: right">النشاط المزاول للشركة</label>--%>
                                                    <asp:TextBox ID="TextBox_SecondaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <br />
                                        <asp:UpdatePanel ID="UpdatePanel_MechanismHangar" runat="server" UpdateMode="Conditional">
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="LinkButton_AddMechanismHangar" />
                                            </Triggers>
                                            <ContentTemplate>
                                                <div>
                                                    <div class="row" >
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <h4>
                                                                <span runat="server" id="S_PM"></span>
                                                                <%--<span style="direction: rtl; float: right"></span>--%>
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
                                                                        <asp:GridView ID="GridView_MechanismHangar" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté | لم تتم إضافة أي معلومات"
                                                                            CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" OnRowDataBound="GridView_MechanismHangar_RowDataBound" OnRowCommand="GridView_MechanismHangar_RowCommand">
                                                                            <Columns>
                                                                                <asp:BoundField  HeaderStyle-CssClass="text-center" DataField="MechanismActivity.CompoundName" />
                                                                                <asp:BoundField  HeaderStyle-CssClass="text-center" DataField="Factory.CompoundName" />
                                                                                <asp:BoundField  HeaderStyle-CssClass="text-center" DataField="SerialNumber" />
                                                                                <asp:BoundField  HeaderStyle-CssClass="text-center" DataField="DailyProductionCapacity__tons_" />
                                                                                <asp:TemplateField HeaderStyle-CssClass="text-center">
                                                                                    <ItemTemplate>
                                                                                        <asp:LinkButton runat="server" ID="LinkButton_DeleteMechanism" ToolTip="Supprimer" CssClass="btn red delete" CommandName="DeleteMechanism" CommandArgument='<%# Container.DataItemIndex %>'>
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
                                                                    <div class="col-md-3">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="margin-bottom: 0px" runat="server" id="L_AM"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="AddMechanismHangar" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_MechanismActivity" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-3">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="margin-bottom: 0px" runat="server" id="L_U"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="AddMechanismHangar" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_MechanismHangarFactory" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-3">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="margin-bottom: 0px" runat="server" id="L_NS"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddMechanismHangar" Display="Dynamic" ControlToValidate="TextBox_SerialNumber" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:RegularExpressionValidator runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="AddMechanismHangar" Display="Dynamic"
                                                                                ControlToValidate="TextBox_SerialNumber" ValidationExpression="[a-zA-Z0-9]+">
                                                                                <i class="fa fa-warning tooltips"></i><span runat="server" id="S_CLU"></span>
                                                                            </asp:RegularExpressionValidator>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-2">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="margin-bottom: 0px" runat="server" id="L_CJ"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddMechanismHangar" Display="Dynamic" ControlToValidate="TextBox_DailyProductionCapacity" ForeColor="Red">
                                                                                 <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddMechanismHangar" Display="Dynamic"
                                                                                ControlToValidate="TextBox_DailyProductionCapacity" SetFocusOnError="true" ValidationExpression="\d+(\,\d+)?">
                                                                                <i class="fa fa-warning tooltips"></i><span runat="server" id="S_Decimal"></span>
                                                                            </asp:RegularExpressionValidator>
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
                                                                    <div class="col-md-3">
                                                                        <div class="input-group">
                                                                            <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_MechanismActivity" AppendDataBoundItems="true">
                                                                                <%-- <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                                            </asp:DropDownList>
                                                                            <div class="input-group-btn">
                                                                                <asp:LinkButton runat="server" ID="LinkButton_AddBagTypes" class="btn red-pink" OnClientClick=" $('#AddMechanismActivityModal').modal(); $('#AddMechanismActivityModal').find('input[name=text]').val(''); return false;">
                                                                                    <i class="fa fa-plus"></i>
                                                                                </asp:LinkButton>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-3">
                                                                        <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_MechanismHangarFactory" AppendDataBoundItems="true">
                                                                            <%--<asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                    <div class="col-md-3">
                                                                        <asp:TextBox runat="server" ID="TextBox_SerialNumber" CssClass="form-control"></asp:TextBox>
                                                                    </div>
                                                                    <div class="col-md-2">
                                                                        <asp:TextBox runat="server" ID="TextBox_DailyProductionCapacity" CssClass="form-control"></asp:TextBox>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <asp:LinkButton ID="LinkButton_AddMechanismHangar" runat="server" ValidationGroup="AddMechanismHangar" CssClass="btn btn-icon-only green" OnClick="LinkButton_AddMechanismHangar_Click">
                                                                            <i class="fa fa-plus"></i>
                                                                        </asp:LinkButton>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div id="AddMechanismActivityModal" class="modal fade" tabindex="-1" aria-hidden="true">
                                                    <div class="modal-dialog">
                                                        <div class="modal-content">
                                                            <div class="modal-header">
                                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                                <h4 class="modal-title">
                                                                    <span runat="server" id="S_AM"></span>
                                                                    <%--<span style="direction: rtl; float: right"></span>--%>
                                                                </h4>
                                                            </div>
                                                            <div class="modal-body" style="height: 150px">
                                                                <div class="row">
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label" runat="server" id="S_NF"></label>
                                                                            <%--<label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddMechanismActivity" Display="Dynamic" ControlToValidate="TextBox_MechanismActivityFrName" ForeColor="Red">
                                                                                     <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:CustomValidator ID="CustomValidator_MechanismActivity" runat="server" ForeColor="Red" SetFocusOnError="true" AutoPostBack="false" OnServerValidate="CustomValidator_MechanismActivity_ServerValidate"
                                                                                ControlToValidate="TextBox_MechanismActivityFrName" Display="Dynamic" ValidationGroup="AddMechanismActivity">
                                                                                <br />
                                                                                <i class="fa fa-warning tooltips"></i><span runat="server" id="S29"></span>
                                                                            </asp:CustomValidator>
                                                                            <asp:TextBox ID="TextBox_MechanismActivityFrName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label" runat="server" id="S_NA"></label>
                                                                            <%-- <label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddMechanismActivity" Display="Dynamic" ControlToValidate="TextBox_MechanismActivityArName" ForeColor="Red">
                                                                                      <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:TextBox ID="TextBox_MechanismActivityArName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <button type="button" runat="server" id="S_Cancel2" data-dismiss="modal" class="btn default"></button>
                                                                <asp:LinkButton ID="LinkButton_AddMechanismActivity" ValidationGroup="AddMechanismActivity" runat="server" CssClass="btn green" OnClick="LinkButton_AddMechanismActivity_Click">
                                                                    <span runat="server" id="S_save"></span>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <br />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <asp:UpdatePanel ID="UpdatePanel_ManufacturedProduct" runat="server" UpdateMode="Conditional">
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="LinkButton_AddManufacturedProduct" />
                                                <asp:AsyncPostBackTrigger ControlID="LinkButton_AddProduct" />
                                            </Triggers>
                                            <ContentTemplate>
                                                <div>
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <h4>
                                                                <span runat="server" id="S_PF"></span>
                                                                <%--<span style="direction: rtl; float: right"></span>--%>
                                                            </h4>
                                                        </div>
                                                    </div>
                                                    <div class="row"  >
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300">
                                                                <br />
                                                                <div class="row">
                                                                    <div class="col-md-12">
                                                                        <asp:GridView ID="GridView_ManufacturedProduct" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté | لم تتم إضافة أي معلومات"
                                                                            CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" OnRowDataBound="GridView_ManufacturedProduct_RowDataBound" OnRowCommand="GridView_ManufacturedProduct_RowCommand">
                                                                            <Columns>
                                                                                <asp:BoundField  HeaderStyle-CssClass="text-center" DataField="Product.CompoundName" />
                                                                                <asp:BoundField  HeaderStyle-CssClass="text-center" DataField="Factory.CompoundName" />
                                                                                <asp:BoundField  HeaderStyle-CssClass="text-center" DataField="Description" />
                                                                                <asp:TemplateField  HeaderStyle-CssClass="text-center">
                                                                                    <ItemTemplate>
                                                                                        <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                                                            <ItemTemplate>[ <%# ((Session["Lang"].ToString() == "fr-FR")? Eval("Name"):Eval("ArabicName"))  %> ]</ItemTemplate>
                                                                                        </asp:Repeater>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderStyle-CssClass="text-center">
                                                                                    <ItemTemplate>
                                                                                        <asp:LinkButton runat="server" ID="LinkButton_DeleteProduct" ToolTip="Supprimer" CssClass="btn red delete" CommandName="DeleteProduct" CommandArgument='<%# Container.DataItemIndex %>'>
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
                                                                    <div class="col-md-3">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="margin-bottom: 0px" runat="server" id="L_DP"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="AddManufacturedProduct" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_Product" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-3">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="margin-bottom: 0px" runat="server" id="L_U2"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right">المصنع</label>--%>
                                                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="AddManufacturedProduct" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_ManufacturedProductFactory" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-3">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="margin-bottom: 0px" runat="server" id="L_TMU"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                                                                            <asp:CustomValidator runat="server" Display="Dynamic" ForeColor="Red" ID="CustomValidator_CheckboxList" ValidationGroup="AddManufacturedProduct"
                                                                                ClientValidationFunction="CheckboxListRequired">
                                                                                <i class="fa fa-warning tooltips"></i> 
                                                                            </asp:CustomValidator>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-2">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="margin-bottom: 0px" runat="server" id="L_D"></label>
                                                                            <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                                                                          <%--  <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddManufacturedProduct" Display="Dynamic" ControlToValidate="TextBox_Description" ForeColor="Red">
                                                                                <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>--%>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <div class="form-group">
                                                                            <label class="control-label" style="display: none"></label>
                                                                            <label class="control-label" style="direction: rtl; float: right; display: none"></label>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="row" >
                                                                    <div class="col-md-3">
                                                                        <div class="input-group">
                                                                            <asp:DropDownList runat="server" ID="DropDownList_Product" CssClass="form-control" AppendDataBoundItems="true">
                                                                                <%--<asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                                            </asp:DropDownList>
                                                                            <div class="input-group-btn">
                                                                                <asp:LinkButton runat="server" ID="LinkButton_btn_red_pink" class="btn red-pink" OnClientClick=" $('#AddProductModal').modal(); return false;">
                                                                                    <i class="fa fa-plus"></i>
                                                                                </asp:LinkButton>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-3">
                                                                        <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_ManufacturedProductFactory" AppendDataBoundItems="true">
                                                                            <%--<asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                    <div class="col-md-3">
                                                                        <div class="input-group">
                                                                            <asp:CheckBoxList runat="server" RepeatColumns="3" RepeatDirection="Vertical" ID="CheckBoxList_MaterialsUsed"></asp:CheckBoxList>
                                                                            <div class="input-group-btn">
                                                                                <asp:LinkButton runat="server" ID="LinkButton_btn_red_pink2" class="btn red-pink" OnClientClick=" $('#AddMaterialModal').modal(); return false;">
                                                                                    <i class="fa fa-plus"></i>
                                                                                </asp:LinkButton>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-2">
                                                                        <asp:TextBox runat="server" ID="TextBox_Description" TextMode="MultiLine" Rows="2" CssClass="form-control"></asp:TextBox>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <asp:LinkButton ID="LinkButton_AddManufacturedProduct" runat="server" ValidationGroup="AddManufacturedProduct" CssClass="btn btn-icon-only green" OnClick="LinkButton_AddManufacturedProduct_Click">
                                                                             <i class="fa fa-plus"></i>
                                                                        </asp:LinkButton>
                                                                    </div>
                                                                </div>
                                                                <div class="row">
                                                                    <div class="col-md-3">
                                                                        <div class="clearfix margin-top-10">
                                                                            <span class="label label-success" runat="server" id="Span1"></span>
                                                                            &nbsp; <span runat="server" id="Span2"></span><code><span runat="server" id="Span3"></span></code>
                                                                            <%--<br />
                                                                            إذا كنت بحاجة إلى نوع غير موجود ، يمكنك إضافته عبر <code>الزر الأحمر</code>--%>
                                                                        </div>

                                                                    </div>
                                                                    <div class="col-md-9"></div>
                                                                </div>
                                                                <br />
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div id="AddProductModal" class="modal fade" tabindex="-1" aria-hidden="true">
                                                    <div class="modal-dialog">
                                                        <div class="modal-content">
                                                            <div class="modal-header">
                                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                                <h4 class="modal-title">
                                                                    <span runat="server" id="S_DP"></span>
                                                                    <%--<span style="direction: rtl; float: right"></span>--%>
                                                                </h4>
                                                            </div>
                                                            <div class="modal-body" style="height: 150px">
                                                                <div class="row">
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label" runat="server" id="L_NF"></label>
                                                                            <%--<label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddProduct" Display="Dynamic" ControlToValidate="TextBox_FrName" ForeColor="Red">
                                                                                     <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:CustomValidator ID="ProductCustomValidator_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="true" AutoPostBack="false" OnServerValidate="CustomValidatorProduct_Uniqueness_ServerValidate" ControlToValidate="TextBox_FrName" Display="Dynamic" ValidationGroup="AddProduct">
                                                                                <br />
                                                                                <i class="fa fa-warning tooltips"></i><span runat="server" id="CV_Existe"></span>
                                                                            </asp:CustomValidator>
                                                                            <asp:TextBox ID="TextBox_FrName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label" runat="server" id="L_NA"></label>
                                                                            <%--<label class="control-label" style="direction: rtl; float: right"></label>--%>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddProduct" Display="Dynamic" ControlToValidate="TextBox_ArName" ForeColor="Red">
                                                                                      <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:TextBox ID="TextBox_ArName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <button type="button" data-dismiss="modal" class="btn default"><span runat="server" id="S_Cancel3"></span></button>
                                                                <asp:LinkButton ID="LinkButton_AddProduct" ValidationGroup="AddProduct" runat="server" CssClass="btn green" OnClick="LinkButton_AddProduct_Click"><span runat="server" id="S_save2"></span></asp:LinkButton>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div id="AddMaterialModal" class="modal fade" tabindex="-1" aria-hidden="true">
                                                    <div class="modal-dialog">
                                                        <div class="modal-content">
                                                            <div class="modal-header">
                                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                                <h4 class="modal-title">
                                                                    <span runat="server" id="S_TMU"></span>
                                                                    <%--<span style="direction: rtl; float: right"></span>--%>
                                                                </h4>
                                                            </div>
                                                            <div class="modal-body" style="height: 150px">
                                                                <div class="row">
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label" runat="server" id="L_NF2"></label>
                                                                            <%-- <label class="control-label" style="direction: rtl; float: right">الاسم بالفرنسية</label>--%>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddMaterialType" Display="Dynamic" ControlToValidate="TextBox_TypeNameFr" ForeColor="Red">
                                                                                     <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:CustomValidator ID="MaterialCustomValidator_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="true" AutoPostBack="false" OnServerValidate="CustomValidatorMaterial_Uniqueness_ServerValidate" ControlToValidate="TextBox_TypeNameFr" Display="Dynamic" ValidationGroup="AddMaterialType">
                                                                                <br />
                                                                                <i class="fa fa-warning tooltips"></i><span runat="server" id="S_CV_Existe2"></span>
                                                                            </asp:CustomValidator>
                                                                            <asp:TextBox ID="TextBox_TypeNameFr" runat="server" CssClass="form-control"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-6">
                                                                        <div class="form-group">
                                                                            <label class="control-label" runat="server" id="L_NA2"></label>
                                                                            <%--<label class="control-label" style="direction: rtl; float: right">الاسم بالعربية</label>--%>
                                                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddMaterialType" Display="Dynamic" ControlToValidate="TextBox_TypeNameAr" ForeColor="Red">
                                                                                      <i class="fa fa-warning tooltips"></i>
                                                                            </asp:RequiredFieldValidator>
                                                                            <asp:TextBox ID="TextBox_TypeNameAr" runat="server" CssClass="form-control"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <button type="button" data-dismiss="modal" class="btn default"><span runat="server" id="S_Cancel4"></span></button>
                                                                <asp:LinkButton ID="LinkButton_AddMaterialType" ValidationGroup="AddMaterialType" runat="server" CssClass="btn green" OnClick="LinkButton_AddMaterialType_Click"><span runat="server" id="S_save3"></span></asp:LinkButton>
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

                    <asp:CheckBox ID="chk_infos" runat="server" Visible="true" OnCheckedChanged="chk_infos_CheckedChanged" AutoPostBack="true" />
                    <br />
                    <%-- <asp:CheckBox ID="chk_consignes" runat="server" Visible="false" OnCheckedChanged="chk_consignes_CheckedChanged" AutoPostBack="True" />--%>

                    <asp:UpdatePanel ID="updatePanel_Actions" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="form-actions left">
                                <asp:LinkButton runat="server" ID="LinkButton_Cancel" OnClick="LinkButton_Cancel_Click" CssClass="btn default"><span runat="server" id="S_Cancel"></span></asp:LinkButton>
                                <asp:LinkButton ID="LinkButton_SaveActivityDeclaration" runat="server" ValidationGroup="ActivityDeclarationValidate" OnClick="LinkButton_SaveActivityDeclaration_Click" CssClass="btn blue">
                                    <span id="S_SaveActivityDeclaration" runat="server"></span>
                                </asp:LinkButton>

                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <div class="form-actions left">
                        <asp:LinkButton ID="LinkButton_Enregistrer" runat="server" OnClick="LinkButton_Enregistrer_Click" CssClass="btn green">
                            <span id="S_EnregistrerActivityDeclaration" runat="server"></span>
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
    <script>
        function activateTab(tab) {
            $('.nav-tabs a[href="#' + tab + '"]').tab('show');
        };
        function CheckboxListRequired(source, args) {
            var chkListModules = document.getElementById('<%= CheckBoxList_MaterialsUsed.ClientID %>');
            var chkListinputs = chkListModules.getElementsByTagName("input");
            for (var i = 0; i < chkListinputs.length; i++) {
                if (chkListinputs[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }
        function ShowAddProductModal() {
            $('#AddProductModal').modal();
            return false;
        }
        function ShowAddMaterialModal() {
            $('#AddMaterialModal').modal();
            return false;
        }
        function activateTab(tab) {
            $('.nav-tabs a[href="#' + tab + '"]').tab('show');
        };
        function CustomValidator_CompanyPhysicalPerson_FV(sender, args)
        {

            <%--var checkBoxIsCompany = document.getElementById('<%= RadioButton_IsCompany.ClientID %>');
            var checkBoxIsPhysicalPerson = document.getElementById('<%= RadioButton_IsPhysicalPerson.ClientID %>');

            if ($(checkBoxIsCompany).is(':checked') || $(checkBoxIsPhysicalPerson).is(':checked')) {
                args.IsValid = true;
            }
            else {
                args.IsValid = false;
            }--%>
            args.IsValid = true;
        }

        function ShowAddMechanismActivityModal() {
            $('#AddMechanismActivityModal').modal();
            return false;
        }

        function CustomValidator_FirstTab(sender, args) {
            /* alert(Page_ClientValidate('ActivityDeclarationValidate'));*/
            for (i = 1; i < Page_Validators.length; i++) {
                /* alert(Page_Validators[i].evaluationfunction.name);*/
                ValidatorValidate(Page_Validators[i]);
            }
            
          <%--  validator24 = document.getElementById('<%= CustomValidator_CompanyPhysicalPerson.ClientID %>');--%>
            validator25 = document.getElementById('<%= RFV_RawMaterialSupply.ClientID %>');
          <%--  validator26 = document.getElementById('<%= RFV_SourceSupplyOfRawMaterial.ClientID %>');--%>
          <%--  validator27 = document.getElementById('<%= RequiredFieldValidator_SourceOfRecycledRawMaterial.ClientID %>');--%>
            /*alert(RequiredFieldValidator_SourceOfRecycledRawMaterial.isvalid ? "true" : "false");*/

            args.IsValid = (validator25.isvalid && ValidateFirstTab());  /*validator24.isvalid && validator26.isvalid &&  && validator27.isvalid*/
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
