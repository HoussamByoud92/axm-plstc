<%@ Page Language="C#" EnableEventValidation="false" AutoEventWireup="true" MasterPageFile="~/MasterPage2.Master" CodeBehind="ImportersExportersOfPlasticBagsDetail.aspx.cs" Inherits="DeclarantPortal.ActivityDeclaration.ImportersExportersOfPlasticBagsDetail" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>
<%@ MasterType VirtualPath="~/MasterPage2.Master" %>
<%@ Register Src="~/UserControls/DeclarationLegalInformations.ascx" TagPrefix="uc1" TagName="DeclarationLegalInformations" %>
<%@ Register Src="~/UserControls/DocumentsV2.ascx" TagPrefix="uc1" TagName="DocumentsV2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title"><asp:Literal ID="Literal" visible="false" runat="server" Text="Déclaration conformément à l'article 4-2 de la loi 57.18 | التصريح المطابق للمادة 4-2 من القانون 57.18" meta:resourcekey="LiteralResource1"></asp:Literal> </h3>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <div >
    <ul class="page-breadcrumb" id="ulBreadcrumb" runat="server">
        <li>
            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx"><asp:Literal ID="Literal1" runat="server" Text="Accueil الرئيسية" meta:resourcekey="Literal1Resource1"></asp:Literal></a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#" runat="server" id="SecondA"><asp:Literal ID="Literal2" runat="server" Text="Déclaration de l’activité | التصريح بالنشاط" meta:resourcekey="Literal2Resource1"></asp:Literal></a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#" runat="server" id="ThirdA"><asp:Literal ID="Literal3" runat="server" Text="Correction | التصحيح " meta:resourcekey="Literal3Resource1" ></asp:Literal></a>
        </li>
    </ul>
          </div>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <asp:UpdatePanel runat="server" ID="UpdatePanel_Modal" UpdateMode="Conditional" ChildrenAsTriggers="False">
        <Triggers>
            <asp:PostBackTrigger ControlID="LinkButton_Validate" />
        </Triggers>
        <ContentTemplate>
            <div class="portlet light bg-inverse">
                <div class="portlet-title">
                        <div class="caption" runat="server" id="captioFr">
                        <i class="icon-equalizer font-red-sunglo"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase"><asp:Literal ID="Literal4" runat="server" Text="Importateurs distributeurs de la matière première en plastique" meta:resourcekey="Literal4Resource1" ></asp:Literal></span>
                        <span class="caption-helper"></span>
                    </div>
                        <div class="caption" style="float: right; direction: rtl;" runat="server" id="captioAr">
                        <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase"><asp:Literal ID="Literal5" runat="server" Text="المستوردين، الموزعين للمادة الأولية البلاستيكية" meta:resourcekey="Literal5Resource1" ></asp:Literal></span>
                        <span class="caption-helper"></span>
                    </div>
                </div>
                <div class="portlet-body form">
                    <div class="tabbable-custom nav-justified">
                        <ul class="nav nav-tabs nav-justified">
                            <li id="liTraitement" class="active" runat="server">
                                <a href="#<%= tab_1_1_1.ClientID %>" data-toggle="tab"><asp:Literal ID="Literal6" runat="server" Text="Traitement | معالجة" meta:resourcekey="Literal6Resource1" ></asp:Literal> </a>
                            </li>
                            
                            <li id="liGeneralInformations" runat="server">
                                <a href="#tab_1_1_2" data-toggle="tab"><asp:Literal ID="Literal7" runat="server" Text="Informations légales | المعلومات القانونية" meta:resourcekey="Literal7Resource1" ></asp:Literal> 
                                     <asp:CustomValidator ID="CustomValidator_ValidateFirstTab" runat="server" Display="Dynamic" ValidateEmptyText="True" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" 
                                    ClientValidationFunction="CustomValidator_FirstTab" SetFocusOnError="True" meta:resourcekey="CustomValidator_ValidateFirstTabResource1" ><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>
                            <li>
                                <a href="#tab_1_1_3" data-toggle="tab"><asp:Literal ID="Literal8" runat="server" Text="Activité | النشاط" meta:resourcekey="Literal8Resource1" ></asp:Literal>
                                    <asp:CustomValidator ID="CustomValidator_ValidateSecondTab" runat="server" Display="Dynamic" ValidateEmptyText="True" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" 
                                    ClientValidationFunction="CustomValidator_SecondTab" SetFocusOnError="True" meta:resourcekey="CustomValidator_ValidateSecondTabResource1" ><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>
                            <li id="liDocument">
                                <a id="aDocument" href="#tab_1_1_4" data-toggle="tab"><asp:Literal ID="Literal9" runat="server" Text="Documents | المستندات" meta:resourcekey="Literal9Resource1" ></asp:Literal>
                                    <asp:CustomValidator ID="CustomValidator_ValidateThirdTab" runat="server" Display="Dynamic" ValidateEmptyText="True" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" 
                                    ClientValidationFunction="CustomValidator_ThirdTab" SetFocusOnError="True" meta:resourcekey="CustomValidator_ValidateThirdTabResource1" ><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                </a>
                            </li>
                        </ul>
                        <div class="tab-content">
                            <div class="tab-pane active" id="tab_1_1_1" runat="server">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                   <div class="row" runat="server" id="AfficheCommentaire">
                                            <div class="col-md-3"></div>
                                            <div class="col-md-6">
                                                <div class="note note-danger">
                                                    <h4 class="block">
                                                        <span style="float: left; direction: ltr;"><asp:Literal ID="Literal10" runat="server" Text="Cause de renvoi" meta:resourcekey="Literal10Resource1" ></asp:Literal></span>
                                                        <span style="float: right; direction: rtl;"><asp:Literal ID="Literal11" runat="server" Text="سبب الإرجاع" meta:resourcekey="Literal11Resource1" ></asp:Literal></span>
                                                    </h4>
                                                    <br />
                                                    <p runat="server" id="ReturnReason">
                                                    </p>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-3"></div>
                                            <div class="col-md-6">
                                                <div class="form-group">
                                                    <label class="control-label"><asp:Literal ID="Literal12" runat="server" Text="Commentaire" meta:resourcekey="Literal12Resource1" ></asp:Literal></label>
                                                    <label class="control-label" style="direction: rtl; float: right"><asp:Literal ID="Literal13" runat="server" Text="تعليق" meta:resourcekey="Literal13Resource1" ></asp:Literal></label>
                                                    <asp:TextBox ID="TextBox_Comment" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" meta:resourcekey="TextBox_CommentResource1"></asp:TextBox>
                                                    <span class="help-block"><asp:Literal ID="Literal14" runat="server" Text="Ce commentaire est facultatif .. تعليق اختياري" meta:resourcekey="Literal14Resource1" ></asp:Literal></span>
                                                </div>
                                            </div>
                                        </div>
                                              <div class="row">
                                            <div class="col-md-3"></div>
                                            <div class="col-md-6">
                                                <asp:LinkButton runat="server" Visible="false"  ID="LinkButton_SaveData" CssClass="btn green btn-block" OnClick="LinkButton_SaveData_Click" meta:resourcekey="LinkButton_LinkButton_SaveData">
                                            Enregistrer sans envoyer | تسجيل بدون إرسال 
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                          <br />
                                        <div class="row">
                                            <div class="col-md-3"></div>
                                            <div class="col-md-6">
                                                  <asp:UpdatePanel ID="updatePaneLinkButton_Validate" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                <asp:LinkButton runat="server" Enabled="false" ValidationGroup="ActivityDeclarationValidate" ID="LinkButton_Validate" CssClass="btn blue btn-block" OnClick="LinkButton_Validate_Click" meta:resourcekey="LinkButton_ValidateResource1">
                                            Valider et envoyer la correction | تحقق و أرسل التصحيح
                                                </asp:LinkButton>
                                                          </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_2">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <br />
                                                <div class="row">
                                                    <div class="col-md-1"></div>
                                                    <div class="col-md-5">
                                                        <asp:CustomValidator runat="server" Display="Dynamic" ForeColor="Red" ID="CustomValidator_ImporterExporter" ValidationGroup="ActivityDeclarationValidate"
                                                            ClientValidationFunction="CustomValidator_ImporterExporter_FV" meta:resourcekey="CustomValidator_ImporterExporterResource1">
 <i class="fa fa-warning tooltips"></i> <asp:Literal ID="Literal15" runat="server" Text="Au moins l'un des deux cases à cocher : Importateur, Exportateur doit être cochée | يجب وضع علامة واحدة على الأقل من بين مربعي الاختيار : مستورد، مصدر" meta:resourcekey="Literal15Resource1" ></asp:Literal>
</asp:CustomValidator>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-1"></div>
                                                    <div class="col-md-5">
                                                        <div class="form-group">
                                                            <label class="control-label"><asp:Literal ID="Literal16" runat="server" Text="Catégorie" meta:resourcekey="Literal16Resource1" ></asp:Literal> </label>
                                                            <label class="control-label" style="direction: rtl; float: right"><asp:Literal ID="Literal17" runat="server" Text="الفئة" meta:resourcekey="Literal17Resource1" ></asp:Literal></label>
                                                            <div class="input-group">
                                                                <div class="icheck-inline">
                                                                    <label>
                                                                        <asp:CheckBox runat="server" ID="CheckBox_IsImporter" AutoPostBack="True" OnCheckedChanged="CheckBox_IsImporter_CheckedChanged" CssClass="icheck" meta:resourcekey="CheckBox_IsImporterResource1" />
                                                                       <asp:Literal ID="Literal18" runat="server" Text="Importateur | مستورد" meta:resourcekey="Literal18Resource1" ></asp:Literal> 
                                                                    </label>
                                                                    <label class="">
                                                                        <asp:CheckBox runat="server" ID="CheckBox_IsExporter" AutoPostBack="True" OnCheckedChanged="CheckBox_IsExporter_CheckedChanged" CssClass="icheck" meta:resourcekey="CheckBox_IsExporterResource1" />
                                                                       <asp:Literal ID="Literal19" runat="server" Text="Exportateur | مصدر" meta:resourcekey="Literal19Resource1" ></asp:Literal> 
                                                                    </label>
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
                            <div class="tab-pane" id="tab_1_1_3">
                                <div class="horizontal-form">
                                    <div class="form-body">
                                        <br />
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label class="control-label"><asp:Literal ID="Literal20" runat="server" Text="Activité déclarée" meta:resourcekey="Literal20Resource1" ></asp:Literal></label>
                                                    <label class="control-label" style="direction: rtl; float: right"><asp:Literal ID="Literal21" runat="server" Text="النشاط المصرح به للشركة" meta:resourcekey="Literal21Resource1" ></asp:Literal></label>
                                            <%--        <asp:RequiredFieldValidator ID="RFV_PrimaryActivityOfCompany" SetFocusOnError="True" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_PrimaryActivityOfCompany" ForeColor="Red" meta:resourcekey="RFV_PrimaryActivityOfCompanyResource1">
                                                <i class="fa fa-warning tooltips"></i>
                                                    </asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="TextBox_PrimaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_PrimaryActivityOfCompanyResource1"></asp:TextBox>
                                               --%> 
                                                              <asp:CheckBoxList runat="server" RepeatColumns="2" RepeatDirection="Vertical" ID="CheckBoxList_ActivitesDeclarantes"></asp:CheckBoxList>
                                            

                                                </div>
                                            </div>
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label class="control-label"><asp:Literal ID="Literal22" runat="server" Text="Activité exercée de la société" meta:resourcekey="Literal22Resource1" ></asp:Literal> </label>
                                                    <label class="control-label" style="direction: rtl; float: right"><asp:Literal ID="Literal23" runat="server" Text="النشاط المزاول للشركة" meta:resourcekey="Literal23Resource1" ></asp:Literal></label>
                                                    <asp:TextBox ID="TextBox_SecondaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_SecondaryActivityOfCompanyResource1"></asp:TextBox>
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
                                                <div runat="server" id="div_ImporterActivity" visible="False">
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <h4>
                                                                <span><asp:Literal ID="Literal24" runat="server" Text="Importation des sacs en plastique" meta:resourcekey="Literal24Resource1" ></asp:Literal></span>
                                                                <span style="direction: rtl; float: right"><asp:Literal ID="Literal25" runat="server" Text="استيراد الأكياس البلاستيكية" meta:resourcekey="Literal25Resource1" ></asp:Literal></span>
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
                                                                        <asp:GridView ID="GridView_ImporterActivity" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté | لم تتم إضافة أي معلومات"
                                                                            CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" OnRowCommand="GridView_ImporterActivity_RowCommand" meta:resourcekey="GridView_ImporterActivityResource1">
                                                                            <Columns>
                                                                                <asp:BoundField HeaderText="Type et désignation des sacs en plastique | نوع الأكياس البلاستيكية" DataField="BagType.CompoundName" meta:resourcekey="BoundFieldResource1" HeaderStyle-CssClass="text-center"></asp:BoundField>
                                                                                <asp:BoundField HeaderText="Dépôt | المستودع" DataField="Store.CompoundName" meta:resourcekey="BoundFieldResource2" HeaderStyle-CssClass="text-center"></asp:BoundField>
                                                                                <asp:BoundField HeaderText="Utilisation | الاستعمال" DataField="Usage.CompoundName" meta:resourcekey="BoundFieldResource3" HeaderStyle-CssClass="text-center">                                                                              
                                                                                </asp:BoundField>
                                                                                <asp:TemplateField HeaderText="Actions" meta:resourcekey="TemplateFieldResource1" HeaderStyle-CssClass="text-center">
                                                                                    <ItemTemplate>
                                                                                        <asp:LinkButton ID="LinkButton_DeleteDocument" runat="server" ToolTip="Supprimer" CssClass="btn red delete" CommandName="DeleteActivity" CommandArgument='<%# Container.DataItemIndex %>' meta:resourcekey="LinkButton_DeleteDocumentResource1">
                                                                      <i class="fa fa-trash"></i>
                                                                                        </asp:LinkButton>
                                                                                    </ItemTemplate>                                                                                
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                            <EmptyDataRowStyle HorizontalAlign="Center" />
                                                                        </asp:GridView>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                                <div id="div_AddImporterActivity" runat="server">
                                                                    <div class="row">
                                                                        <div class="col-md-4">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px"><asp:Literal ID="Literal26" runat="server" Text="Type et désignation des sacs en plastique" meta:resourcekey="Literal26Resource1" ></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"><asp:Literal ID="Literal27" runat="server" Text="نوع الأكياس البلاستيكية" meta:resourcekey="Literal27Resource1" ></asp:Literal> </label>
                                                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ValidationGroup="AddImporterActivity" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_BagTypes_Importer" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource1">
                                                                                     <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-4">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px"><asp:Literal ID="Literal28" runat="server" Text="Dépôt" meta:resourcekey="Literal28Resource1" ></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"><asp:Literal ID="Literal29" runat="server" Text="المستودع" meta:resourcekey="Literal29Resource1" ></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddImporterActivity" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_ImporterActivityStore" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource2">
                                                                                    <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-4">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px"><asp:Literal ID="Literal30" runat="server" Text="Utilisation" meta:resourcekey="Literal30Resource1" ></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"><asp:Literal ID="Literal31" runat="server" Text="الاستعمال" meta:resourcekey="Literal31Resource1" ></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddImporterActivity" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_Usage_Importer" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource3">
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
                                                                                <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_BagTypes_Importer" AppendDataBoundItems="True" meta:resourcekey="DropDownList_BagTypes_ImporterResource1">
                                                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource1"></asp:ListItem>
                                                                                </asp:DropDownList>
                                                                                <div class="input-group-btn">
                                                                                    <asp:LinkButton runat="server" class="btn red-pink" OnClientClick=" $('#AddBagTypesImporterModal').modal(); return false;" ToolTip="Ajouter un élément si il n'existe pas dans la liste | أضف عنصرًا إذا لم يكن موجودًا في القائمة" meta:resourcekey="LinkButtonResource1">
                                                                                        <i class="fa fa-plus"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
                                                                            </div>
                                                                            <div class="clearfix margin-top-10">
                                                                                <span class="label label-success"><asp:Literal ID="Literal32" runat="server" Text="NOTE: | هام" meta:resourcekey="Literal32Resource1" ></asp:Literal> </span>
                                                                                &nbsp; <asp:Literal ID="Literal33" runat="server" Text="Si vous avez besoin d'un type qui n'existe pas, vous pouvez l'ajouter via le bouton rouge" meta:resourcekey="Literal33Resource1" ></asp:Literal>
                                                                               
                                                                               <asp:Literal ID="Literal34" runat="server" Text="إذا كنت بحاجة إلى نوع غير موجود ، يمكنك إضافته عبر الزر الأحمر" meta:resourcekey="Literal34Resource1" ></asp:Literal> 
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-4">
                                                                            <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_ImporterActivityStore" AppendDataBoundItems="True" meta:resourcekey="DropDownList_ImporterActivityStoreResource1">
                                                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource2"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_Usage_Importer" AppendDataBoundItems="True" meta:resourcekey="DropDownList_Usage_ImporterResource1">
                                                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource3"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </div>
                                                                        <div class="col-md-1">
                                                                            <asp:LinkButton ID="LinkButton_ImporterActivity" runat="server" ValidationGroup="AddImporterActivity" ToolTip="Ajouter | أضف" CssClass="btn btn-icon-only green" OnClick="LinkButton_ImporterActivity_Click" meta:resourcekey="LinkButton_ImporterActivityResource1">
                                                                                <i class="fa fa-plus"></i>
                                                                            </asp:LinkButton>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <br/>
                                                <div id="AddBagTypesImporterModal" class="modal fade" tabindex="-1" aria-hidden="true">
                                                    <div class="modal-dialog">
                                                        <div class="modal-content">
                                                            <div class="modal-header">
                                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                                <h4 class="modal-title">
                                                                    <span><asp:Literal ID="Literal35" runat="server" Text="Type et désignation des sacs en plastique" meta:resourcekey="Literal35Resource1" ></asp:Literal></span>
                                                                    <span style="direction: rtl; float: right"><asp:Literal ID="Literal36" runat="server" Text="نوع الأكياس البلاستيكية" meta:resourcekey="Literal36Resource1" ></asp:Literal></span>
                                                                </h4>
                                                            </div>
                                                            <div class="modal-body" style="height: 150px">
                                                                <div class="" data-always-visible="1" data-rail-visible1="1">
                                                                    <div class="row">
                                                                        <div class="col-md-6">
                                                                            <div class="form-group">
                                                                                <label class="control-label"><asp:Literal ID="Literal37" runat="server" Text="Nom en français" meta:resourcekey="Literal37Resource1" ></asp:Literal></label>
                                                                                <label class="control-label" style="direction: rtl; float: right"><asp:Literal ID="Literal38" runat="server" Text="الاسم بالفرنسية" meta:resourcekey="Literal38Resource1" ></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddImporterBagType" Display="Dynamic" ControlToValidate="TextBox_ImporterFrName" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource4">
                                                                                     <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:CustomValidator ID="CustomValidatorBagTypesImporter_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="True" AutoPostBack="true"  OnServerValidate="CustomValidatorBagTypesImporter_Uniqueness_ServerValidate" ControlToValidate="TextBox_ImporterFrName" Display="Dynamic" ValidationGroup="AddImporterBagType" meta:resourcekey="CustomValidatorBagTypesImporter_UniquenessResource1">
                                                                                    <br /> <i class="fa fa-warning tooltips"></i><asp:Literal ID="Literal39" runat="server" Text="Ce nom existe déjà !" meta:resourcekey="Literal39Resource1" ></asp:Literal>
  <span style="direction:rtl; float:right;"><asp:Literal ID="Literal40" runat="server" Text="هذا الاسم موجود" meta:resourcekey="Literal40Resource1" ></asp:Literal>
 !</span>
                                                                                </asp:CustomValidator>
                                                                                <asp:TextBox ID="TextBox_ImporterFrName" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ImporterFrNameResource1"></asp:TextBox>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-6">
                                                                            <div class="form-group">
                                                                                <label class="control-label"><asp:Literal ID="Literal41" runat="server" Text="Nom en arabe" meta:resourcekey="Literal41Resource1" ></asp:Literal></label>
                                                                                <label class="control-label" style="direction: rtl; float: right"><asp:Literal ID="Literal42" runat="server" Text="الاسم بالعربية" meta:resourcekey="Literal42Resource1" ></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddImporterBagType" Display="Dynamic" ControlToValidate="TextBox_ImporterArName" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource5">
                                                                                      <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:TextBox ID="TextBox_ImporterArName" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ImporterArNameResource1"></asp:TextBox>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <button type="button" data-dismiss="modal" class="btn default"><asp:Literal ID="Literal43" runat="server" Text="Annuler | إلغاء" meta:resourcekey="Literal43Resource1" ></asp:Literal></button>
                                                                <asp:LinkButton ID="LinkButton_AddImporterBagType" ValidationGroup="AddImporterBagType" runat="server" CssClass="btn green" OnClick="LinkButton_AddImporterBagType_Click" meta:resourcekey="LinkButton_AddImporterBagTypeResource1">Sauvegarder | حفظ</asp:LinkButton>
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
                                                <div runat="server" id="div_ExporterActivity" visible="False">
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <h4>
                                                                <span><asp:Literal ID="Literal44" runat="server" Text="Exportation des sacs en plastique" meta:resourcekey="Literal44Resource1" ></asp:Literal></span>
                                                                <span style="direction: rtl; float: right"><asp:Literal ID="Literal45" runat="server" Text="تصدير الأكياس البلاستيكية" meta:resourcekey="Literal45Resource1" ></asp:Literal></span>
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
                                                                        <asp:GridView ID="GridView_ExorterActivity" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté | لم تتم إضافة أي معلومات"
                                                                            CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" OnRowCommand="GridView_ExorterActivity_RowCommand" meta:resourcekey="GridView_ExorterActivityResource1">
                                                                            <Columns>
                                                                                <asp:BoundField HeaderText="Type et désignation des sacs en plastique | نوع الأكياس البلاستيكية" DataField="BagType.CompoundName" meta:resourcekey="BoundFieldResource4" HeaderStyle-CssClass="text-center">
                                                                              
                                                                                </asp:BoundField>
                                                                                <asp:BoundField HeaderText="Dépôt | المستودع" DataField="Store.CompoundName" meta:resourcekey="BoundFieldResource5" HeaderStyle-CssClass="text-center">
                                                                              
                                                                                </asp:BoundField>
                                                                                <asp:BoundField HeaderText="Utilisation | الاستعمال" DataField="SourceSupplyOfPBag.CompoundName" meta:resourcekey="BoundFieldResource6" HeaderStyle-CssClass="text-center">
                                                                             
                                                                                </asp:BoundField>
                                                                                <asp:TemplateField HeaderText="Actions" meta:resourcekey="TemplateFieldResource2" HeaderStyle-CssClass="text-center">
                                                                                    <ItemTemplate>
                                                                                        <asp:LinkButton runat="server" ToolTip="Supprimer" CssClass="btn red delete" CommandName="DeleteActivity" CommandArgument='<%# Container.DataItemIndex %>' meta:resourcekey="LinkButtonResource2">
                                                                                            <i class="fa fa-trash"></i>
                                                                                        </asp:LinkButton>
                                                                                    </ItemTemplate>
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                            <EmptyDataRowStyle HorizontalAlign="Center" />
                                                                        </asp:GridView>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                                <div id="div_AddExporterActivity" runat="server">
                                                                    <div class="row">
                                                                        <div class="col-md-4">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px"><asp:Literal ID="Literal46" runat="server" Text="Type et désignation des sacs en plastique" meta:resourcekey="Literal46Resource1" ></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"><asp:Literal ID="Literal47" runat="server" Text="نوع الأكياس البلاستيكية" meta:resourcekey="Literal47Resource1" ></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ValidationGroup="AddExporterActivity" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_BagTypes_Exporter" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource6">
                                                                                 <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-4">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px"><asp:Literal ID="Literal48" runat="server" Text="Dépôt" meta:resourcekey="Literal48Resource1" ></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"><asp:Literal ID="Literal49" runat="server" Text="المستودع" meta:resourcekey="Literal49Resource1" ></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddExporterActivity" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_ExporterActivityStore" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource7">
                                                                                    <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <div class="form-group">
                                                                                <label class="control-label" style="margin-bottom: 0px"><asp:Literal ID="Literal50" runat="server" Text="Source d'approvisonnement" meta:resourcekey="Literal50Resource1" ></asp:Literal></label>
                                                                                <label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"><asp:Literal ID="Literal51" runat="server" Text="مصدر التوريد" meta:resourcekey="Literal51Resource1" ></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddExporterActivity" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_SourceSupplyOfPBags" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource8">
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
                                                                                <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_BagTypes_Exporter" AppendDataBoundItems="True" meta:resourcekey="DropDownList_BagTypes_ExporterResource1">
                                                                                    <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource4"></asp:ListItem>
                                                                                </asp:DropDownList>
                                                                                <div class="input-group-btn">
                                                                                    <asp:LinkButton runat="server" class="btn red-pink" OnClientClick=" $('#AddBagTypesExporterModal').modal(); return false;" ToolTip="Ajouter un élément si il n'existe pas dans la liste | أضف عنصرًا إذا لم يكن موجودًا في القائمة" meta:resourcekey="LinkButtonResource3">
                                                                                        <i class="fa fa-plus"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
                                                                            </div>
                                                                            <div class="clearfix margin-top-10">
                                                                                <span class="label label-success"><asp:Literal ID="Literal52" runat="server" Text="NOTE: | هام" meta:resourcekey="Literal52Resource1" ></asp:Literal> </span>
                                                                                &nbsp; <asp:Literal ID="Literal53" runat="server" Text="Si vous avez besoin d'un type qui n'existe pas, vous pouvez l'ajouter via le bouton rouge" meta:resourcekey="Literal53Resource1" ></asp:Literal>
                                                                                <br />
                                                                             <asp:Literal ID="Literal54" runat="server" Text=" إذا كنت بحاجة إلى نوع غير موجود ، يمكنك إضافته عبر الزر الأحمر" meta:resourcekey="Literal54Resource1" ></asp:Literal>  
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-4">
                                                                            <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_ExporterActivityStore" AppendDataBoundItems="True" meta:resourcekey="DropDownList_ExporterActivityStoreResource1">
                                                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource5"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </div>
                                                                        <div class="col-md-3">
                                                                            <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_SourceSupplyOfPBags" AppendDataBoundItems="True" meta:resourcekey="DropDownList_SourceSupplyOfPBagsResource1">
                                                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--" meta:resourcekey="ListItemResource6"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </div>
                                                                        <div class="col-md-1">
                                                                            <asp:LinkButton ID="LinkButton_ExporterActivity" runat="server" ValidationGroup="AddExporterActivity" ToolTip="Ajouter | أضف" CssClass="btn btn-icon-only green" OnClick="LinkButton_ExporterActivity_Click" meta:resourcekey="LinkButton_ExporterActivityResource1">
                                                                             <i class="fa fa-plus"></i>
                                                                            </asp:LinkButton>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <br />
                                                <div id="AddBagTypesExporterModal" class="modal fade" tabindex="-1" aria-hidden="true">
                                                    <div class="modal-dialog">
                                                        <div class="modal-content">
                                                            <div class="modal-header">
                                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                                <h4 class="modal-title">
                                                                    <span><asp:Literal ID="Literal55" runat="server" Text="Type et désignation des sacs en plastique" meta:resourcekey="Literal55Resource1" ></asp:Literal></span>
                                                                    <span style="direction: rtl; float: right"><asp:Literal ID="Literal56" runat="server" Text="نوع الأكياس البلاستيكية" meta:resourcekey="Literal56Resource1" ></asp:Literal></span>
                                                                </h4>
                                                            </div>
                                                            <div class="modal-body" style="height: 150px">
                                                                <div class="" data-always-visible="1" data-rail-visible1="1">
                                                                    <div class="row">
                                                                        <div class="col-md-6">
                                                                            <div class="form-group">
                                                                                <label class="control-label"><asp:Literal ID="Literal57" runat="server" Text="Nom en français" meta:resourcekey="Literal57Resource1" ></asp:Literal></label>
                                                                                <label class="control-label" style="direction: rtl; float: right"><asp:Literal ID="Literal58" runat="server" Text="الاسم بالفرنسية" meta:resourcekey="Literal58Resource1" ></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddExporterBagType" Display="Dynamic" ControlToValidate="TextBox_ExporterFrName" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource9">
                                                                                     <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:CustomValidator ID="CustomValidatorBagTypesExporter" runat="server" ForeColor="Red" SetFocusOnError="True" AutoPostBack="true"  OnServerValidate="CustomValidatorBagTypesExporter_Uniqueness_ServerValidate" ControlToValidate="TextBox_ExporterFrName" Display="Dynamic" ValidationGroup="AddExporterBagType" meta:resourcekey="CustomValidatorBagTypesExporterResource1">
                                                                                    <br /> <i class="fa fa-warning tooltips"></i><asp:Literal ID="Literal59" runat="server" Text="Ce nom existe déjà !" meta:resourcekey="Literal59Resource1" ></asp:Literal>
  <span style="direction:rtl; float:right;"><asp:Literal ID="Literal60" runat="server" Text="هذا الاسم موجود !" meta:resourcekey="Literal60Resource1" ></asp:Literal>
</span>
                                                                                </asp:CustomValidator>
                                                                                <asp:TextBox ID="TextBox_ExporterFrName" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ExporterFrNameResource1"></asp:TextBox>
                                                                            </div>
                                                                        </div>
                                                                        <div class="col-md-6">
                                                                            <div class="form-group">
                                                                                <label class="control-label"><asp:Literal ID="Literal61" runat="server" Text="Nom en arabe" meta:resourcekey="Literal61Resource1" ></asp:Literal></label>
                                                                                <label class="control-label" style="direction: rtl; float: right"><asp:Literal ID="Literal62" runat="server" Text="الاسم بالعربية" meta:resourcekey="Literal62Resource1" ></asp:Literal></label>
                                                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="AddExporterBagType" Display="Dynamic" ControlToValidate="TextBox_ExporterArName" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource10">
                                                                                      <i class="fa fa-warning tooltips"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:TextBox ID="TextBox_ExporterArName" runat="server" CssClass="form-control" meta:resourcekey="TextBox_ExporterArNameResource1"></asp:TextBox>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <button type="button" data-dismiss="modal" class="btn default"><asp:Literal ID="Literal63" runat="server" Text="Annuler | إلغاء" meta:resourcekey="Literal63Resource1" ></asp:Literal></button>
                                                                <asp:LinkButton ID="LinkButton_AddExporterBagType" ValidationGroup="AddExporterBagType" runat="server" CssClass="btn green" OnClick="LinkButton_AddExporterBagType_Click" meta:resourcekey="LinkButton_AddExporterBagTypeResource1">Sauvegarder | حفظ</asp:LinkButton>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                            <div class="tab-pane" id="tab_1_1_4">
                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False">
                                    <ContentTemplate>
                                        <br />
                                        <uc1:DocumentsV2 runat="server" ID="DocumentsV2" />
                                        <br />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                   <asp:CheckBox ID="chk_infos" runat="server" OnCheckedChanged="chk_infos_CheckedChanged" AutoPostBack="True" Text="Je certifie sur l'honneur l'exactitude des renseignements fournis" meta:resourcekey="chk_infosResource1"/>
                    <br />
                     <%--<asp:CheckBox ID="chk_consignes" runat="server" OnCheckedChanged="chk_consignes_CheckedChanged" AutoPostBack="True" meta:resourcekey="chk_consignesResource1" />--%>
                    <asp:UpdatePanel ID="updatePanel_Actions" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="form-actions left" id="div_UpdateButton" runat="server" visible="False">
                                <asp:LinkButton runat="server" ID="LinkButton_Cancel" OnClick="LinkButton_Cancel_Click" CssClass="btn default" meta:resourcekey="LinkButton_CancelResource1">Annuler | إلغاء</asp:LinkButton>
                                <asp:LinkButton ID="LinkButton_SaveActivityDeclaration" runat="server" ValidationGroup="ActivityDeclarationValidate" OnClick="LinkButton_SaveActivityDeclaration_Click" CssClass="btn blue" meta:resourcekey="LinkButton_SaveActivityDeclarationResource1">
                              <i class="fa fa-check"></i>Sauvegarder | حفظ
                                </asp:LinkButton>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
    <script>

        function SetDocumentTabActive() {
            $('a[href="# tab_1_1_4 "]').tab('show');
        };

        function activateTab(tab) {
            $('.nav-tabs a[href="#' + tab + '"]').tab('show');
        };

        function ShowAddBagTypesImporterModal() {
            $('#AddBagTypesImporterModal').modal();
            return false;
        }

        function ShowAddBagTypesExporterModal() {
            $('#AddBagTypesExporterModal').modal();
            return false;
        }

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

        function CustomValidator_FirstTab(sender, args) {
            for (i = 1; i < Page_Validators.length; i++) {
                ValidatorValidate(Page_Validators[i]);
            }
            validator24 = document.getElementById('<%= CustomValidator_ImporterExporter.ClientID %>');

            args.IsValid = (validator24.isvalid &&  ValidateFirstTab());          
        }

        function CustomValidator_SecondTab(sender, args) {

        <%--    validator = document.getElementById('<%= RFV_PrimaryActivityOfCompany.ClientID %>');
            args.IsValid = (validator.isvalid);--%>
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
