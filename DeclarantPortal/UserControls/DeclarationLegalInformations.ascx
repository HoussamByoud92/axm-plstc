<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DeclarationLegalInformations.ascx.cs" Inherits="DeclarantPortal.UserControls.DeclarationLegalInformations" %>
<asp:UpdatePanel ID="UpdatePanel_LegalInformations" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
    <ContentTemplate>
        <div id="LegalInfoForm" runat="server">
            <div class="row">

                <div class="row" style="margin-right: 20px; margin-left: 20px;">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <%--   <asp:CustomValidator ID="CustomValidator_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="true" OnServerValidate="CustomValidator_Uniqueness_ServerValidate" ControlToValidate="TextBox_UnifiedIdentificationNumberOfCompany" Display="Dynamic" ValidationGroup="ActivityDeclarationValidate">
                            <i class="fa fa-warning tooltips"></i><span runat="server" id="S_CustomValidator_Uniqueness"></span>
                        </asp:CustomValidator>   youssef 13062024   --%>
                    </div>
                </div>
                <div runat="server" visible="false" class="row" style="margin-right: 20px; margin-left: 20px;">
                    <div class="form-group" runat="server" id="div_ClassificationDemande" visible="false">
                        <asp:RequiredFieldValidator ID="RFV_ClassificationDemande" SetFocusOnError="true" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="RBL_ClassificationDemande" ForeColor="Red">
                                    <i class="fa fa-warning tooltips"></i>
                        </asp:RequiredFieldValidator>
                        <label class="control-label" runat="server" id="L11"></label>
                        <asp:RadioButtonList ID="RBL_ClassificationDemande" runat="server" RepeatDirection="Horizontal" RepeatColumns="4" AutoPostBack="true" OnSelectedIndexChanged="ClassificationDemande_SelectedIndexChanged">
                        </asp:RadioButtonList>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-3" id="LegalInfoFormRight" runat="server">
                    <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L13"></label>

                            <asp:RequiredFieldValidator ID="RequiredFieldValidator_CompanyName" SetFocusOnError="true" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_CompanyName" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:TextBox ID="TextBox_CompanyName" runat="server" CssClass="form-control"></asp:TextBox>
                            <%--<span class="help-block">This is inline help </span>--%>
                        </div>
                    </div>

                    <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L17"></label>

                            <asp:RequiredFieldValidator ID="RFV_CommercialRegistrationNum" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_CommercialRegistrationNum" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="REV_CommercialRegistrationNum" SetFocusOnError="true" runat="server" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                                ControlToValidate="TextBox_CommercialRegistrationNum" ValidationExpression="[0-9]+">
                                <i class="fa fa-warning tooltips"></i><span runat="server" id="S4"></span>
                            </asp:RegularExpressionValidator>
                            <asp:TextBox ID="TextBox_CommercialRegistrationNum" MaxLength="15" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L21">Capital</label>

                            <asp:RequiredFieldValidator ID="RFV_Capital" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_Capital" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="REV_Capital" runat="server" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                                ControlToValidate="TextBox_Capital" SetFocusOnError="true" ValidationExpression="\d+(\.\d+)?">
                                <i class="fa fa-warning tooltips"></i><span runat="server" id="S6"></span>
                            </asp:RegularExpressionValidator>
                            <asp:TextBox ID="TextBox_Capital" MaxLength="15" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                     <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L27"></label>
                            <label class="control-label" style="direction: rtl; float: right"></label>
                            <asp:RequiredFieldValidator ID="RFV_Email" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_Email" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="REV_Email" runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                                ControlToValidate="TextBox_Email"
                                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">
                                <i class="fa fa-warning tooltips"></i><span runat="server" id="S9"></span>
                            </asp:RegularExpressionValidator>
                            <asp:TextBox ID="TextBox_Email" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div runat="server" visible="false" class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L25"></label>

                            <asp:RequiredFieldValidator ID="RFV_ResponsiblePerson" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_ResponsiblePerson" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:TextBox ID="TextBox_ResponsiblePerson" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>

                </div>
                <div class="col-md-3" id="LegalInfoFormRight2" runat="server">
                    <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L15"></label>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator_NameOfCompanyOwner" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_NameOfCompanyOwner" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:TextBox ID="TextBox_NameOfCompanyOwner" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                      <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L23"></label>

                            <asp:RequiredFieldValidator ID="RFV_SocialHeadquarters" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_SocialHeadquarters" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:TextBox ID="TextBox_SocialHeadquarters" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L18"></label>


                            <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                                <asp:TextBox ID="TextBox_CreationDateCompany" runat="server" CssClass="form-control"></asp:TextBox>
                                <span class="input-group-btn">
                                    <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                                </span>
                            </div>
                            <asp:RequiredFieldValidator ID="RFV__CreationDateCompany" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_CreationDateCompany" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                          <%--  <asp:CompareValidator ID="CompareEndTodayValidator" runat="server" ControlToValidate="TextBox_CreationDateCompany" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Operator="LessThanEqual" Type="Date">
                                <i class="fa fa-warning tooltips"></i><span runat="server" id="YErr1"></span>
                            </asp:CompareValidator>--%>
                        </div>
                    </div>
                
                  
                   
                </div>
                <div class="col-md-3" id="LegalInfoFormLeft" runat="server" style="margin-right: 5px; margin-left: -5px;">
                    <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <asp:UpdatePanel ID="UpdatePanel_motifDemande" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="col-md-12" id="div_motifDemande" runat="server" visible="false">
                                    <div class="form-group">
                                        <label class="control-label" runat="server" id="L12"></label>

                                        <asp:RequiredFieldValidator ID="RFV_MotifDemande" SetFocusOnError="true" runat="server" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_MotifDemande" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                                        </asp:RequiredFieldValidator>
                                        <asp:TextBox ID="TextBox_MotifDemande" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L16"></label>

                            <asp:RequiredFieldValidator ID="RequiredFieldValidator_UnifiedIdentificationNumberOfCompany" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_UnifiedIdentificationNumberOfCompany" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator_UnifiedIdentificationNumberOfCompany" runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                                ControlToValidate="TextBox_UnifiedIdentificationNumberOfCompany" ValidationExpression="[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]">
                                <i class="fa fa-warning tooltips"></i><span runat="server" id="S3"></span>
                            </asp:RegularExpressionValidator>
                            <asp:TextBox ID="TextBox_UnifiedIdentificationNumberOfCompany" MaxLength="15" Text="" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L20"></label>

                            <asp:RequiredFieldValidator ID="RFV_NumberOfJobPositions" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_NumberOfJobPositions" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="REV_NumberOfJobPositions" runat="server" SetFocusOnError="true" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                                ControlToValidate="TextBox_NumberOfJobPositions" ValidationExpression="[0-9]+">
                                <i class="fa fa-warning tooltips"></i><span runat="server" id="S5"></span>
                            </asp:RegularExpressionValidator>
                            <asp:TextBox ID="TextBox_NumberOfJobPositions" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L24"></label>

                            <asp:RequiredFieldValidator ID="RFV_NumTel" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_NumTel" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="REV_NumTel" runat="server" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                                ControlToValidate="TextBox_NumTel" SetFocusOnError="true" ValidationExpression="(0|\+212)[1-9]( *[0-9]{2}){4}">
                                <i class="fa fa-warning tooltips"></i><span runat="server" id="S7"></span>
                            </asp:RegularExpressionValidator>
                            <asp:TextBox ID="TextBox_NumTel" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                       <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L26"></label>

                            <asp:RequiredFieldValidator ID="RequiredFieldValidator_NumTelResponsiblePerson" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_NumTelResponsiblePerson" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="REV_NumTelResponsiblePerson" runat="server" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic"
                                ControlToValidate="TextBox_NumTelResponsiblePerson" SetFocusOnError="true" ValidationExpression="(0|\+212)[1-9]( *[0-9]{2}){4}">
                                <i class="fa fa-warning tooltips"></i><span runat="server" id="S8"></span>
                            </asp:RegularExpressionValidator>
                            <asp:TextBox ID="TextBox_NumTelResponsiblePerson" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="col-md-3" id="LegalInfoFormLeft2" runat="server">
                    <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L14"></label>

                            <asp:RequiredFieldValidator ID="RequiredFieldValidator_AbbreviationCompanyName" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_AbbreviationCompanyName" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:TextBox ID="TextBox_AbbreviationCompanyName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                        <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L22"></label>

                            <asp:RequiredFieldValidator ID="RFV_LegalSystem" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_LegalSystem" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:DropDownList ID="DropDownList_LegalSystem" runat="server" CssClass="form-control"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="row" style="margin-right: 5px; margin-left: 5px;">
                        <div class="form-group">
                            <label class="control-label" runat="server" id="L19"></label>

                            <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                                <asp:TextBox ID="TextBox_DateOfStartActivity" runat="server" CssClass="form-control"></asp:TextBox>
                                <span class="input-group-btn">
                                    <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                                </span>
                            </div>
                            <asp:RequiredFieldValidator ID="RFV_DateOfStartActivity" runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="TextBox_DateOfStartActivity" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                          <%--  <asp:CompareValidator ValidateEmptyText="True"
                                ID="CompareEndTodayValidator2"
                                runat="server"
                                ControlToValidate="TextBox_DateOfStartActivity" ForeColor="Red"  Operator="LessThanEqual" Type="Date">
                                <i class="fa fa-warning tooltips"></i><span runat="server" id="YErr2"></span>
                            </asp:CompareValidator>--%>
                            <asp:CompareValidator ValidateEmptyText="True"
                                ID="CompareValidator1"
                                runat="server"
                                ControlToValidate="TextBox_DateOfStartActivity" ControlToCompare="TextBox_CreationDateCompany" ErrorMessage="" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate" Operator="GreaterThan" Type="Date">
                                <i class="fa fa-warning tooltips"></i><span runat="server" id="YErr3"></span>
                            </asp:CompareValidator>
                        </div>
                    </div>
                
                 
                </div>
            </div>
            <div class="row">
                 <div class="col-md-12" runat="server" id="div_FactoryTitle">
                    <h4>
                        <span runat="server" id="S21"></span>
                        <%--<span style="direction: rtl; float: right"></span>--%>
                    </h4>
                    <div class="col-md-12" runat="server" id="div_FactoryAddress">
                        <asp:UpdatePanel ID="UpdatePanel_Factories" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="LinkButton_AddFactory" />
                                <asp:AsyncPostBackTrigger ControlID="LinkButton_UpdateFactory" />
                            </Triggers>
                            <ContentTemplate>
                                <div class="col-md-12">
                                    <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                        <br />
                                        <div class="row">
                                            <div class="col-md-12">
                                                <asp:GridView runat="server" ID="GridView_Factories" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
                                                    CssClass="table table-striped table-bordered table-advance table-hover" OnRowDataBound="GridView_Factories_RowDataBound" OnRowCommand="GridView_Factories_RowCommand" DataKeyNames="Id" BackColor="White" AllowPaging="true">
                                                    <Columns>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%#Eval("Name") %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%# ((Session["Lang"].ToString() == "fr-FR")?Eval("Region.Name"):Eval("Region.ArabicName"))  %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%# ((Session["Lang"].ToString() == "fr-FR")?Eval("Province.Name"):Eval("Province.ArabicName"))  %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%# ((Session["Lang"].ToString() == "fr-FR")?Eval("Commune.Name"):Eval("Commune.ArabicName"))  %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%#Eval("Headquarters") %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%#Eval("Latitude") %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%#Eval("Longitude") %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <%# !bool.Parse(Eval("IsPrincipal").ToString()) ? ((Session["Lang"].ToString() == "fr-FR")? "<div class='badge badge-danger'>Non</div>": "<div class='badge badge-danger'>لا</div>")  : ((Session["Lang"].ToString() == "fr-FR")? "<div class='badge badge-success'>Oui</div>" : "<div class='badge badge-success'>نعم</div>")   %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <asp:LinkButton runat="server" ID="LinkButton_Edit" CssClass="btn btn btn-icon-only blue" CommandName="EditFactory" CommandArgument='<%#Eval("UIID") %>'>
                                                                    <i class="fa fa-edit"></i>
                                                                </asp:LinkButton>
                                                                <asp:LinkButton runat="server" ID="LinkButton_Delete" CssClass="btn red delete" CommandName="DeleteFactory" CommandArgument='<%#Eval("UIID") %>'>
                                                                    <i class="fa fa-trash"></i>
                                                                </asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <PagerStyle CssClass="pagination-ys" />
                                                </asp:GridView>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div style="margin-top: 20px; margin-bottom: 20px">
                                                    <asp:LinkButton ID="LinkButton_AddNewFactoryForm" runat="server" CausesValidation="false" ToolTip="Ajouter | أضف" CssClass="btn blue" OnClick="LinkButton_AddNewFactoryForm_Click">
                                                        <i class="fa fa-plus" style="padding-right: 10px"></i><span runat="server" id="S22"></span>
                                                    </asp:LinkButton>
                                                </div>
                                            </div>
                                        </div>
                                        <br />
                                        <div id="ModalFactory" class="modal fade" tabindex="-1" aria-hidden="true">
                                            <div class="modal-dialog">
                                                <asp:UpdatePanel ID="UpdatePanel_AddFactory" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                                    <Triggers>
                                                        <%--<asp:AsyncPostBackTrigger ControlID="LinkButton_AddFactory" />--%>
                                                        <asp:AsyncPostBackTrigger ControlID="LinkButton_UpdateFactory" />
                                                        <asp:AsyncPostBackTrigger ControlID="LinkButton_AddFactory" />
                                                        <asp:AsyncPostBackTrigger ControlID="LinkButton_ConfirmDeleteFactory" />
                                                        <asp:AsyncPostBackTrigger ControlID="DropDownList_FactoryRegion" />
                                                        <asp:AsyncPostBackTrigger ControlID="DropDownList_FactoryProvince" />
                                                    </Triggers>
                                                    <ContentTemplate>
                                                        <div class="modal-content" style="width: 700px; left: -45px; top: 80px;">
                                                            <div class="modal-header">
                                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                                <h4 class="modal-title" runat="server" id="H1">
                                                                    <span id="Title_FactoryFr" runat="server"></span>
                                                                    <%--<span style="direction: rtl; float: right" id="Title_FactoryAr"></span>--%>
                                                                </h4>
                                                                <asp:HiddenField runat="server" ID="HiddenField1" />
                                                            </div>
                                                            <div class="modal-body" style="height: auto">
                                                                <div class="">
                                                                    <div class="form-body">
                                                                        <asp:HiddenField ID="HiddenField_codeFactory" runat="server" />
                                                                        <asp:HiddenField ID="HiddenField_codeDeclarationLegalInformations" runat="server" />
                                                                        <div class="row">
                                                                            <div class="col-md-6">
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L36"></label>

                                                                                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddFactory" Display="Dynamic" ControlToValidate="TextBox_FactoryName" ForeColor="Red">
                                                                                        <i class="fa fa-warning tooltips"></i>
                                                                                    </asp:RequiredFieldValidator>
                                                                                    <asp:CustomValidator ID="FactoryCustomValidator_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="true" AutoPostBack="false" OnServerValidate="CustomValidatorFactory_Uniqueness_ServerValidate" ControlToValidate="TextBox_FactoryName" Display="Dynamic" ValidationGroup="AddFactory">
                                                                                        <br />
                                                                                        <i class="fa fa-warning tooltips"></i><span runat="server" id="S23" style="direction: rtl; float: right;"></span>
                                                                                    </asp:CustomValidator>
                                                                                    <asp:TextBox ID="TextBox_FactoryName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L37"></label>

                                                                                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="AddFactory" Display="Dynamic" ControlToValidate="DropDownList_FactoryRegion" ForeColor="Red">
                                                                                    <i class="fa fa-warning tooltips"></i>
                                                                                    </asp:RequiredFieldValidator>
                                                                                    <asp:DropDownList ID="DropDownList_FactoryRegion" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_FactoryRegion_SelectedIndexChanged" runat="server" CssClass="form-control">
                                                                                        <%--<asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                                                    </asp:DropDownList>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L38"></label>

                                                                                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="AddFactory" Display="Dynamic" ControlToValidate="DropDownList_FactoryProvince" ForeColor="Red">
                                                                                    <i class="fa fa-warning tooltips"></i>
                                                                                    </asp:RequiredFieldValidator>
                                                                                    <asp:DropDownList ID="DropDownList_FactoryProvince" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_FactoryProvince_SelectedIndexChanged" runat="server" CssClass="form-control">
                                                                                        <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L39"></label>

                                                                                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="AddFactory" Display="Dynamic" ControlToValidate="DropDownList_FactoryCommune" ForeColor="Red">
                                                                                    <i class="fa fa-warning tooltips"></i>
                                                                                    </asp:RequiredFieldValidator>
                                                                                    <asp:DropDownList ID="DropDownList_FactoryCommune" Enabled="false" runat="server" CssClass="form-control">
                                                                                        <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L40"></label>

                                                                                    <asp:RequiredFieldValidator ID="RFV_ContactName" runat="server" SetFocusOnError="true" ValidationGroup="AddFactory" Display="Dynamic" ControlToValidate="TextBox_ContactName" ForeColor="Red">
                                                                                            <i class="fa fa-warning tooltips"></i>
                                                                                    </asp:RequiredFieldValidator>
                                                                                    <asp:TextBox ID="TextBox_ContactName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                                </div>

                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L41"></label>

                                                                                    <asp:RequiredFieldValidator ID="RFV_DeclaredActivity" runat="server" SetFocusOnError="true" ValidationGroup="AddFactory" Display="Dynamic" ControlToValidate="TextBox_DeclaredActivity" ForeColor="Red">
                                                                                        <i class="fa fa-warning tooltips"></i>
                                                                                    </asp:RequiredFieldValidator>
                                                                                    <asp:TextBox ID="TextBox_DeclaredActivity" TextMode="MultiLine" Rows="3" runat="server" CssClass="form-control"></asp:TextBox>
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-md-6">
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L42"></label>

                                                                                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddFactory" Display="Dynamic" ControlToValidate="TextBox_FactoryHeadquarters" ForeColor="Red">
                                                                                        <i class="fa fa-warning tooltips"></i>
                                                                                    </asp:RequiredFieldValidator>
                                                                                    <asp:TextBox ID="TextBox_FactoryHeadquarters" TextMode="MultiLine" Rows="3" runat="server" CssClass="form-control"></asp:TextBox>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L43"></label>

                                                                                    <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddFactory" Display="Dynamic"
                                                                                        ControlToValidate="TextBox_FactoryLatitude" SetFocusOnError="true" ValidationExpression="[+-]?([0-9])[0-9]*[.]?[0-9]*">
                                                                                        <i class="fa fa-warning tooltips"></i><span runat="server" id="S24"></span>
                                                                                    </asp:RegularExpressionValidator>
                                                                                    <asp:TextBox ID="TextBox_FactoryLatitude" runat="server" CssClass="form-control"></asp:TextBox>
                                                                                    <span class="help-block" runat="server" id="S25"></span>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L44"></label>

                                                                                    <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddFactory" Display="Dynamic"
                                                                                        ControlToValidate="TextBox_FactoryLongitude" SetFocusOnError="true" ValidationExpression="[+-]?([0-9])[0-9]*[.]?[0-9]*">
                                                                                        <i class="fa fa-warning tooltips"></i><span runat="server" id="S26"></span>
                                                                                    </asp:RegularExpressionValidator>
                                                                                    <asp:TextBox ID="TextBox_FactoryLongitude" runat="server" CssClass="form-control"></asp:TextBox>
                                                                                    <span class="help-block" runat="server" id="S27"></span>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L45"></label>

                                                                                    <asp:RequiredFieldValidator ID="RFV_Required_ContactPhone" runat="server" SetFocusOnError="true" ValidationGroup="AddFactory" Display="Dynamic" ControlToValidate="TextBox_ContactPhone" ForeColor="Red">
                                                                                            <i class="fa fa-warning tooltips"></i>
                                                                                    </asp:RequiredFieldValidator>
                                                                                    <asp:RegularExpressionValidator ID="RFV_Regex_ContactPhone" runat="server" ForeColor="Red" ValidationGroup="AddFactory" Display="Dynamic"
                                                                                        ControlToValidate="TextBox_ContactPhone" SetFocusOnError="true" ValidationExpression="(0|\+212)[1-9]( *[0-9]{2}){4}">
                                                                                        <i class="fa fa-warning tooltips"></i><span runat="server" id="S28"></span>
                                                                                    </asp:RegularExpressionValidator>
                                                                                    <asp:TextBox ID="TextBox_ContactPhone" runat="server" CssClass="form-control"></asp:TextBox>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <%-- <div class="custom-control custom-switch">
                                                                                        <asp:CheckBox runat="server" CssClass="custom-control-input" ID="CheckBox_FactoryIsPrincipal"></asp:CheckBox>--%>
                                                                                    <label class="custom-control-label" runat="server" id="L46"></label>
                                                                                    <asp:DropDownList ID="DropDownList_FactoryIsPrincipal" runat="server" CssClass="form-control">
                                                                                    </asp:DropDownList>
                                                                                    <%-- </div>--%>
                                                                                </div>
                                                                            </div>
                                                                            <div class="form-group last">
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <asp:LinkButton ID="LinkButton_AddFactory" runat="server" ValidationGroup="AddFactory" ToolTip="Ajouter | أضف" CssClass="btn green" OnClick="LinkButton_AddFactory_Click">
                                                                    <i class="fa fa-plus" style="padding-right: 10px"></i><span runat="server" id="S29"></span>
                                                                </asp:LinkButton>
                                                                <asp:LinkButton ID="LinkButton_UpdateFactory" runat="server" ValidationGroup="AddFactory" ToolTip="Ajouter | أضف" CssClass="btn green" OnClick="LinkButton_UpdateFactory_Click">
                                                                    <i class="fa fa-plus" style="padding-right: 10px"></i><span runat="server" id="S30"></span>
                                                                </asp:LinkButton>
                                                                <button type="button" data-dismiss="modal" runat="server" id="buttonCancel2" class="btn default"></button>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div id="ModalFactoryConfirmDelete" class="modal fade" tabindex="-1" aria-hidden="true">
                                            <div class="modal-dialog">
                                                <div class="modal-content">
                                                    <div class="modal-header">
                                                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                        <h4 class="modal-title" runat="server" id="TitleConfirmDelete">
                                                            <span runat="server" id="S31"></span>
                                                            <%--<span style="direction: rtl; float: right"></span>--%>
                                                        </h4>
                                                        <asp:HiddenField runat="server" ID="HiddenField_CodeFactoryToDelete" />
                                                    </div>
                                                    <div class="modal-body" style="height: 250px">
                                                        <div class="row">
                                                            <div runat="server" id="Message_ConfirmDelete" class="col-md-12">
                                                                <h3 runat="server" id="H5">
                                                                    <%--<span style="direction: rtl; float: right"></span>--%></h3>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="modal-footer">
                                                        <button type="button" data-dismiss="modal" runat="server" id="buttonCancel3" class="btn default"></button>
                                                        <asp:LinkButton ID="LinkButton_ConfirmDeleteFactory" runat="server" CssClass="btn green" OnClick="LinkButton_ConfirmDeleteFactory_Click"></asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <script>
                                            function ShowAddUpdateFactoryModal(edit) {
                                                //if (!edit) {
                                                //    $('#Title_FactoryFr').text("Ajouter un usine");
                                                //    $('#Title_FactoryAr').text("أضف مصنعا");
                                                //} else {
                                                //    $('#Title_FactoryFr').text("Modifier l'usine");
                                                //    $('#Title_FactoryAr').text("تعديل المصنع");
                                                //}

                                                $('#ModalFactory').modal();
                                                return false;
                                            }

                                            function HideAddUpdateFactoryModal() {
                                                $('#collapse_Factory').collapse('hide');
                                                return false;
                                            }
                                           <%-- function bootstrapFactorySwitch() {
                                                $("#<%=CheckBox_FactoryIsPrincipal.ClientID%>").bootstrapSwitch({
                                                    onText: 'Oui',
                                                    offText: 'Non'
                                                });
                                            }--%>

                                            function SearchCodeFactory() {
                                                return jQuery.trim($("#<%=HiddenField_codeFactory.ClientID %>").val());
                                            }

                                            function SearchCodeDeclarationLegalInformations() {
                                                return jQuery.trim($("#<%=HiddenField_codeDeclarationLegalInformations.ClientID %>").val());
                                            }

                                            function Factory_Uniqueness_ServerValidate(src, args) {
                                                var isValid;

                                                $.ajax({
                                                    type: "POST",
                                                    url: "PlasticRMTransformersDetail.aspx/FactoryCustomValidator",
                                                    data: "{'name': '" + args.Value + "', 'codeFactory': '" + SearchCodeFactory() + "', 'codeDeclarationLegalInformations': '" + SearchCodeDeclarationLegalInformations() + "'}",
                                                    contentType: "application/json; charset=utf-8",
                                                    dataType: 'json',
                                                    async: false,
                                                    success: function (msg) {
                                                        isValid = msg.d;
                                                    }
                                                });
                                                args.IsValid = isValid;
                                            }

                                            function ShowFactoryConfirmModal() {
                                                $('#ModalFactoryConfirmDelete').modal();
                                                return false;
                                            }
                                        </script>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
                <div class="col-md-12" runat="server" id="div_StoreTitle">
                    <h4>
                        <span runat="server" id="S10"></span>
                        <%--<span style="direction: rtl; float: right"> </span>--%>
                    </h4>
                    <div class="col-md-12" runat="server" id="div_StoreAddress">
                        <asp:UpdatePanel ID="UpdatePanel_Stores" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="LinkButton_AddStore" />
                                <asp:AsyncPostBackTrigger ControlID="LinkButton_UpdateStore" />
                            </Triggers>
                            <ContentTemplate>
                                <div class="col-md-12">
                                    <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                        <br />
                                        <div class="row">
                                            <div class="col-md-12">
                                                <asp:GridView runat="server" ID="GridView_Stores" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض" EmptyDataRowStyle-HorizontalAlign="Center"
                                                    CssClass="table table-striped table-bordered table-advance table-hover" OnRowDataBound="GridView_Stores_RowDataBound" OnRowCommand="GridView_Stores_RowCommand" DataKeyNames="Id" BackColor="White" AllowPaging="true">
                                                    <Columns>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%#Eval("Name") %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%# ((Session["Lang"].ToString() == "fr-FR")?Eval("Region.Name"):Eval("Region.ArabicName"))  %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%# ((Session["Lang"].ToString() == "fr-FR")?Eval("Province.Name"):Eval("Province.ArabicName"))  %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%# ((Session["Lang"].ToString() == "fr-FR")?Eval("Commune.Name"):Eval("Commune.ArabicName"))  %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%#Eval("Headquarters") %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%#Eval("Latitude") %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <%#Eval("Longitude") %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-CssClass="removeRightPadding" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <%# !bool.Parse(Eval("IsPrincipal").ToString()) ? ((Session["Lang"].ToString() == "fr-FR")? "<div class='badge badge-danger'>Non</div>": "<div class='badge badge-danger'>لا</div>")  : ((Session["Lang"].ToString() == "fr-FR")? "<div class='badge badge-success'>Oui</div>" : "<div class='badge badge-success'>نعم</div>")   %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Actions | إجراءات" HeaderStyle-CssClass="text-center">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="LinkButton_Edit" runat="server" CssClass="btn btn btn-icon-only blue" CommandName="EditStore" CommandArgument='<%#Eval("UIID") %>'>
                                                                        <i class="fa fa-edit"></i>
                                                                </asp:LinkButton>
                                                                <asp:LinkButton ID="LinkButton_Delete" runat="server" CssClass="btn red delete" CommandName="DeleteStore" CommandArgument='<%#Eval("UIID") %>'>
                                                                        <i class="fa fa-trash"></i>
                                                                </asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <PagerStyle CssClass="pagination-ys" />
                                                </asp:GridView>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div style="margin-top: 20px; margin-bottom: 20px">
                                                    <asp:LinkButton ID="LinkButton_AddNewStoreForm" runat="server" CausesValidation="false" ToolTip="Ajouter | أضف" CssClass="btn blue" OnClick="LinkButton_AddNewStoreForm_Click">
                                                        <i class="fa fa-plus" style="padding-right: 10px"></i><span runat="server" id="S11"></span>
                                                    </asp:LinkButton>
                                                </div>
                                            </div>
                                        </div>
                                        <br />
                                        <div id="ModalStore" class="modal fade" tabindex="-1" aria-hidden="true">
                                            <div class="modal-dialog">
                                                <asp:UpdatePanel ID="UpdatePanel_AddStore" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                                    <Triggers>
                                                        <%--<asp:AsyncPostBackTrigger ControlID="LinkButton_AddStore" />--%>
                                                        <asp:AsyncPostBackTrigger ControlID="LinkButton_UpdateStore" />
                                                        <asp:AsyncPostBackTrigger ControlID="LinkButton_AddStore" />
                                                        <asp:AsyncPostBackTrigger ControlID="LinkButton_ConfirmDeleteStore" />
                                                        <asp:AsyncPostBackTrigger ControlID="DropDownList_StoreRegion" />
                                                        <asp:AsyncPostBackTrigger ControlID="DropDownList_StoreProvince" />
                                                    </Triggers>
                                                    <ContentTemplate>
                                                        <div class="modal-content" style="width: 700px; left: -45px; top: 80px;">
                                                            <div class="modal-header">
                                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                                <h4 class="modal-title" runat="server" id="H2">
                                                                    <span id="Title_StoreFr" runat="server"></span>
                                                                    <%-- <span style="direction: rtl; float: right" id="Title_StoreAr">أضف/عدل مستودع</span>--%>
                                                                </h4>
                                                                <asp:HiddenField runat="server" ID="HiddenField2" />
                                                            </div>
                                                            <div class="modal-body" style="height: auto">
                                                                <div class="">
                                                                    <div class="form-body">
                                                                        <asp:HiddenField ID="HiddenField_codeStore" runat="server" />
                                                                        <asp:HiddenField ID="HiddenField3" runat="server" />
                                                                        <div class="row">
                                                                            <div class="col-md-6">
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L28"></label>
                                                                                    <%-- <label class="control-label" style="direction: rtl; float: right">اسم المستودع</label>--%>
                                                                                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddStore" Display="Dynamic" ControlToValidate="TextBox_StoreName" ForeColor="Red">
                                                                                            <i class="fa fa-warning tooltips"></i>
                                                                                    </asp:RequiredFieldValidator>
                                                                                    <asp:CustomValidator ID="StoreCustomValidator_Uniqueness" runat="server" ForeColor="Red" SetFocusOnError="true" AutoPostBack="false" OnServerValidate="CustomValidatorStore_Uniqueness_ServerValidate" ControlToValidate="TextBox_StoreName" Display="Dynamic" ValidationGroup="AddStore">
                                                                                        <br />
                                                                                        <i class="fa fa-warning tooltips"></i><span runat="server" id="S12"></span>
                                                                                    </asp:CustomValidator>
                                                                                    <asp:TextBox ID="TextBox_StoreName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L29"></label>

                                                                                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="AddStore" Display="Dynamic" ControlToValidate="DropDownList_StoreRegion" ForeColor="Red">
                                                                                        <i class="fa fa-warning tooltips"></i>
                                                                                    </asp:RequiredFieldValidator>
                                                                                    <asp:DropDownList ID="DropDownList_StoreRegion" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_StoreRegion_SelectedIndexChanged" runat="server" CssClass="form-control">
                                                                                        <%--<asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>--%>
                                                                                    </asp:DropDownList>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L30"></label>

                                                                                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="AddStore" Display="Dynamic" ControlToValidate="DropDownList_StoreProvince" ForeColor="Red">
                                                                                        <i class="fa fa-warning tooltips"></i>
                                                                                    </asp:RequiredFieldValidator>
                                                                                    <asp:DropDownList ID="DropDownList_StoreProvince" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_StoreProvince_SelectedIndexChanged" runat="server" CssClass="form-control">
                                                                                        <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L31"></label>

                                                                                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="AddStore" Display="Dynamic" ControlToValidate="DropDownList_StoreCommune" ForeColor="Red">
                                                                                        <i class="fa fa-warning tooltips"></i>
                                                                                    </asp:RequiredFieldValidator>
                                                                                    <asp:DropDownList ID="DropDownList_StoreCommune" Enabled="false" runat="server" CssClass="form-control">
                                                                                        <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <%-- <div class="custom-control custom-switch">--%>
                                                                                    <%--<asp:CheckBox runat="server" CssClass="custom-control-input" ID="CheckBox_StoreIsPrincipal"></asp:CheckBox>--%>

                                                                                    <label class="custom-control-label" runat="server" id="L32"></label>
                                                                                    <asp:DropDownList ID="DropDownList_StoreIsPrincipal" runat="server" CssClass="form-control">
                                                                                    </asp:DropDownList>
                                                                                    <%--<label class="custom-control-label" style="direction: rtl; float: right"></label>--%>
                                                                                    <%-- </div>--%>
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-md-6">
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L33"></label>

                                                                                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddStore" Display="Dynamic" ControlToValidate="TextBox_StoreHeadquarters" ForeColor="Red">
                                                                                            <i class="fa fa-warning tooltips"></i>
                                                                                    </asp:RequiredFieldValidator>
                                                                                    <asp:TextBox ID="TextBox_StoreHeadquarters" TextMode="MultiLine" Rows="3" runat="server" CssClass="form-control"></asp:TextBox>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L34"></label>

                                                                                    <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddStore" Display="Dynamic"
                                                                                        ControlToValidate="TextBox_StoreLatitude" SetFocusOnError="true" ValidationExpression="([0-9])[0-9]*[.]?[0-9]*">
                                                                                        <i class="fa fa-warning tooltips"></i><span runat="server" id="S13"></span>
                                                                                    </asp:RegularExpressionValidator>
                                                                                    <asp:TextBox ID="TextBox_StoreLatitude" runat="server" CssClass="form-control"></asp:TextBox>
                                                                                    <span class="help-block" runat="server" id="S15"></span>
                                                                                </div>
                                                                                <div class="form-group">
                                                                                    <label class="control-label" runat="server" id="L35"></label>

                                                                                    <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="AddStore" Display="Dynamic"
                                                                                        ControlToValidate="TextBox_StoreLongitude" SetFocusOnError="true" ValidationExpression="([0-9])[0-9]*[.]?[0-9]*">
                                                                                        <i class="fa fa-warning tooltips"></i><span runat="server" id="S14"></span>
                                                                                    </asp:RegularExpressionValidator>
                                                                                    <asp:TextBox ID="TextBox_StoreLongitude" runat="server" CssClass="form-control"></asp:TextBox>
                                                                                    <span class="help-block" runat="server" id="S16"></span>
                                                                                </div>
                                                                            </div>
                                                                            <div class="form-group last">
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="modal-footer">
                                                                <asp:LinkButton ID="LinkButton_AddStore" runat="server" ValidationGroup="AddStore" CssClass="btn green" OnClick="LinkButton_AddStore_Click">
                                                                    <i class="fa fa-plus" style="padding-right: 10px"></i><span runat="server" id="S17"></span>
                                                                </asp:LinkButton>
                                                                <asp:LinkButton ID="LinkButton_UpdateStore" runat="server" ValidationGroup="AddStore" CssClass="btn green" OnClick="LinkButton_UpdateStore_Click">
                                                                    <i class="fa fa-plus" style="padding-right: 10px"></i><span runat="server" id="S18"></span>
                                                                </asp:LinkButton>
                                                                <button type="button" data-dismiss="modal" class="btn default"><span runat="server" id="S19"></span></button>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div id="ModalStoreConfirmDelete" class="modal fade" tabindex="-1" aria-hidden="true">
                                            <div class="modal-dialog">
                                                <div class="modal-content">
                                                    <div class="modal-header">
                                                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                        <h4 class="modal-title" runat="server" id="H3">
                                                            <span id="S20" runat="server"></span>
                                                            <%--<span style="direction: rtl; float: right"></span>--%>
                                                        </h4>
                                                        <asp:HiddenField runat="server" ID="HiddenField_CodeStoreToDelete" />
                                                    </div>
                                                    <div class="modal-body" style="height: 250px">
                                                        <div class="row">
                                                            <div runat="server" id="Div1" class="col-md-12">
                                                                <h3 runat="server" id="H4">
                                                                    <%--<span style="direction: rtl; float: right"></span>--%></h3>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="modal-footer">
                                                        <button type="button" data-dismiss="modal" class="btn default" runat="server" id="buttonCancel"></button>
                                                        <asp:LinkButton ID="LinkButton_ConfirmDeleteStore" runat="server" CssClass="btn green" OnClick="LinkButton_ConfirmDeleteStore_Click"></asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <script>
                                            function ShowAddUpdateStoreModal(edit) {
                                                //if (!edit) {
                                                //    $('#Title_StoreFr').text("Ajouter un dépôt");
                                                //    $('#Title_StoreAr').text("أضف مستودعا");
                                                //} else {
                                                //    $('#Title_StoreFr').text("Modifier le dépôt");
                                                //    $('#Title_StoreAr').text("تعديل المستودع");
                                                //}

                                                $('#ModalStore').modal();
                                                return false;
                                            }

                                            function HideAddUpdateStoreModal() {
                                                $('#collapse_Store').collapse('hide');
                                                return false;
                                            }

                                           <%-- function bootstrapStoreSwitch() {
                                                $("#<%=CheckBox_StoreIsPrincipal.ClientID%>").bootstrapSwitch({
                                                    onText: 'Oui',
                                                    offText: 'Non'
                                                });
                                            }--%>

                                            function SearchCodeStore() {
                                                return jQuery.trim($("#<%=HiddenField_codeStore.ClientID %>").val());
                                            }

                                            function SearchCodeDeclarationLegalInformations() {
                                                return jQuery.trim($("#<%=HiddenField_codeDeclarationLegalInformations.ClientID %>").val());
                                            }

                                            function Store_Uniqueness_ServerValidate(src, args) {
                                                var isValid;

                                                $.ajax({
                                                    type: "POST",
                                                    url: "PlasticRMTransformersDetail.aspx/StoreCustomValidator",
                                                    data: "{'name': '" + args.Value + "', 'codeStore': '" + SearchCodeStore() + "', 'codeDeclarationLegalInformations': '" + SearchCodeDeclarationLegalInformations() + "'}",
                                                    contentType: "application/json; charset=utf-8",
                                                    dataType: 'json',
                                                    async: false,
                                                    success: function (msg) {
                                                        isValid = msg.d;
                                                    }
                                                });
                                                args.IsValid = isValid;
                                            }

                                            function ShowStoreConfirmModal() {
                                                $('#ModalStoreConfirmDelete').modal();
                                                return false;
                                            }

                                        </script>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
               
            </div>
        </div>

    </ContentTemplate>
</asp:UpdatePanel>
<script>

    function ValidateFirstTab() {
     <%--   validator1 = document.getElementById('<%= CustomValidator_Uniqueness.ClientID %>');--%>  // youssef 13062024
        validator2 = document.getElementById('<%= RequiredFieldValidator_CompanyName.ClientID %>');
        validator3 = document.getElementById('<%= RequiredFieldValidator_AbbreviationCompanyName.ClientID %>');
        validator4 = document.getElementById('<%= RequiredFieldValidator_NameOfCompanyOwner.ClientID %>');
        validator5 = document.getElementById('<%= RequiredFieldValidator_UnifiedIdentificationNumberOfCompany.ClientID %>');
        validator6 = document.getElementById('<%= RegularExpressionValidator_UnifiedIdentificationNumberOfCompany.ClientID %>');
        validator7 = document.getElementById('<%= RequiredFieldValidator_NumTelResponsiblePerson.ClientID %>');
        validator8 = document.getElementById('<%= RFV_CommercialRegistrationNum.ClientID %>');
        validator9 = document.getElementById('<%= REV_CommercialRegistrationNum.ClientID %>');
        validator10 = document.getElementById('<%= RFV__CreationDateCompany.ClientID %>');
        validator11 = document.getElementById('<%= RFV_DateOfStartActivity.ClientID %>');
        validator12 = document.getElementById('<%= RFV_NumberOfJobPositions.ClientID %>');
        validator13 = document.getElementById('<%= REV_NumberOfJobPositions.ClientID %>');
        validator14 = document.getElementById('<%= RFV_Capital.ClientID %>');
        validator15 = document.getElementById('<%= REV_Capital.ClientID %>');
        validator16 = document.getElementById('<%= RFV_LegalSystem.ClientID %>');
        validator17 = document.getElementById('<%= RFV_SocialHeadquarters.ClientID %>');
        validator18 = document.getElementById('<%= RFV_NumTel.ClientID %>');
        validator19 = document.getElementById('<%= REV_NumTel.ClientID %>');
  <%--      validator20 = document.getElementById('<%= RFV_ResponsiblePerson.ClientID %>');--%>
        validator21 = document.getElementById('<%= REV_NumTelResponsiblePerson.ClientID %>');
        validator22 = document.getElementById('<%= RFV_Email.ClientID %>');
        validator23 = document.getElementById('<%= REV_Email.ClientID %>');
  <%--      validator24 = document.getElementById('<%= CompareEndTodayValidator.ClientID %>');
        validator25 = document.getElementById('<%= CompareEndTodayValidator2.ClientID %>');--%>

        // youssef 13062024
        /*validator1.isvalid && */

        return (validator2.isvalid && validator3.isvalid && validator4.isvalid && validator5.isvalid && validator6.isvalid
            && validator7.isvalid && validator8.isvalid && validator9.isvalid && validator10.isvalid && validator11.isvalid && validator12.isvalid
            && validator13.isvalid && validator14.isvalid && validator15.isvalid && validator16.isvalid && validator17.isvalid && validator18.isvalid
            && validator19.isvalid && validator21.isvalid && validator22.isvalid && validator23.isvalid);  //&& validator24.isvalid && validator25.isvalid

        /* && validator20.isvalid*/
        /*return false;*/
    }

</script>
