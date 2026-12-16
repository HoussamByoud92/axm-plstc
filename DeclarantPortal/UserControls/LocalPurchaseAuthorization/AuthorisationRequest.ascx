<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="AuthorisationRequest.ascx.cs" Inherits="DeclarantPortal.UserControls.LocalPurchaseAuthorization.AuthorisationRequest" %>

<asp:UpdatePanel ID="UpdatePanel_Global" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False">
    <Triggers>
        <asp:PostBackTrigger ControlID="LinkButton_Save" />
        <asp:PostBackTrigger ControlID="DropDownList_Year" />
        <asp:PostBackTrigger ControlID="DropDownList_Operator" />
    </Triggers>
    <ContentTemplate>
        <style>
            .AddIcone {
                background: url(../assets/global/img/accordion-plusminus.png) no-repeat !important;
                background-position: right -19px;
                margin-right: 15px;
            }
        </style>
        <div class="note note-info" style="background-color: #d9eaf445;">
            <div class="row">
                <div class="col-md-12">
                    <div class="row">
                        <div class="col-md-6">
                            <asp:DropDownList runat="server" ID="DropDownList_Year" placeholder="Années" OnSelectedIndexChanged="DropDownList_Year_SelectedIndexChanged" AutoPostBack="True" CssClass="form-control" meta:resourcekey="DropDownList_YearResource1">
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-5">
                            <asp:DropDownList runat="server" ID="DropDownList_Operator" placeholder="Déclarations" OnSelectedIndexChanged="DropDownList_Operator_SelectedIndexChanged" AutoPostBack="True" AppendDataBoundItems="True" CssClass="form-control" meta:resourcekey="DropDownList_OperatorResource1">
                                <asp:ListItem Value="-1" meta:resourcekey="ListItemResource1">--Déclaration concerné | التصريح المعني--</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="clearfix">
                            <asp:LinkButton ID="LinkButton_Search" Visible="False" runat="server" ToolTip="Rechercher | بحث" CssClass="btn btn-icon-only grey-cascade" meta:resourcekey="LinkButton_SearchResource1">
                         <i class="fa fa-search"></i>
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <br />   



        <div style="margin-top: 20px; margin-bottom: 20px">
            <asp:LinkButton ID="LinkButton_AddNewBagType" Visible="False" OnClick="LinkButton_AddNewBagType_Click" CausesValidation="False" runat="server" CssClass="btn blue" meta:resourcekey="LinkButton_AddNewBagTypeResource1">
           <i class="fa fa-plus"></i> Demander une autorisation d'achat local | التقدم بطلب للحصول على إذن الشراء المحلي
            </asp:LinkButton>
        </div>


        <div id="ModalTest" class="modal fade" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog modal-lg" style="width: 80%">
                    <asp:UpdatePanel ID="UpdatePanel_AddClient" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                             <div class="modal-content">
                            <div class="modal-body" style="height: 80%">
                                    <asp:HiddenField runat="server" ID="HiddenField_CodeDeclarationToUpdate" />
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal2" runat="server" Text="Matière première" meta:resourcekey="Literal2Resource"></asp:Literal></label>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal3" runat="server" Text="نوعية المادة" meta:resourcekey="Literal3Resource"></asp:Literal></label>
                                            <br />
                                            <br />
                                            <br />
                                            <div class="col-md-6">
                                                <asp:CheckBoxList ID="CheckBoxList_Materials" runat="server" meta:resourcekey="CheckBoxList_MaterialsResource1"></asp:CheckBoxList>
                                                <asp:CustomValidator ID="CustomValidator1" runat="server" Display="Dynamic" ValidateEmptyText="True" ForeColor="Red" ErrorMessage="Veuillez sélectionner au moins un élément."
                                                    ValidationGroup="AuthorisationRequest" ClientValidationFunction="ValidateChkMaterials" SetFocusOnError="True" meta:resourcekey="CustomValidator1Resource1"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                            </div>

                                        </div>
                                        <div class="form-group col-md-6">
                                            <label class="col-md-3 control-label"><asp:Literal ID="Literal4" runat="server" Text="Grade de la matière" meta:resourcekey="Literal4Resource"></asp:Literal></label>
                                            <label class="col-md-3 control-label" style="direction: rtl; text-align: left"><asp:Literal ID="Literal5" runat="server" Text="درجة البولي إثيلين" meta:resourcekey="Literal5Resource"></asp:Literal></label>
                                            <br />
                                            <br />
                                            <br />
                                            <div class="col-md-6">
                                                <asp:CheckBoxList ID="CheckBoxList_PEGrades" runat="server" meta:resourcekey="CheckBoxList_PEGradesResource1"></asp:CheckBoxList>
                                                <asp:CustomValidator ID="CustomValidator_ValidateThirdTab" runat="server" Display="Dynamic" ValidateEmptyText="True" ForeColor="Red" ErrorMessage="Veuillez sélectionner au moins un élément."
                                                    ValidationGroup="AuthorisationRequest" ClientValidationFunction="ValidateChkPEGrades" SetFocusOnError="True" meta:resourcekey="CustomValidator_ValidateThirdTabResource1"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                            </div>

                                        </div>
                                    </div>
                                    <div class="modal-footer">
                                        <div class="row">
                                            <div class="col-md-offset-3 col-md-9">
                                                <asp:LinkButton ID="LinkButton_Save" runat="server" ValidationGroup="AuthorisationRequest" OnClick="LinkButton_Save_Click" CssClass="btn green" meta:resourcekey="LinkButton_SaveResource1">
                                                    <i class="fa fa-save"></i> Envoyer pour validation | أرسل من أجل التحقق من صحة الطلب
                                                </asp:LinkButton>
                                                <asp:LinkButton runat="server" CssClass="btn default" data-dismiss="modal" meta:resourcekey="LinkButtonResource1">Annuler | إلغاء</asp:LinkButton>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="form-actions left">
                                    </div>
                                </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        
       
        <script>
            function ShowAddUpdateModal() {
                $('#ModalTest').modal();
                return false;
            }

            function HideAddUpdateModal() {
                $('#collapse_3_3').collapse('hide');
                return false;
            }

            function ShowModalAddUpdateType() {

                $('#ModalAddUpdateType').collapse();
                return false;
            }

            function ShowConfirmModal() {
                $('#ModalConfirmDelete').modal();
                return false;
            }

        </script>

        <script type="text/javascript">
            function ValidateChkMaterials(sender, args) {
                var checkBoxList = document.getElementById("<%=CheckBoxList_Materials.ClientID %>");
                var checkboxes = checkBoxList.getElementsByTagName("input");
                var isValid = false;
                for (var i = 0; i < checkboxes.length; i++) {
                    if (checkboxes[i].checked) {
                        isValid = true;
                        break;
                    }
                }
                args.IsValid = isValid;
            }
            function ValidateChkPEGrades(sender, args) {
                var checkBoxList = document.getElementById("<%=CheckBoxList_PEGrades.ClientID %>");
                var checkboxes = checkBoxList.getElementsByTagName("input");
                var isValid = false;
                for (var i = 0; i < checkboxes.length; i++) {
                    if (checkboxes[i].checked) {
                        isValid = true;
                        break;
                    }
                }
                args.IsValid = isValid;
            }
        </script>
    </ContentTemplate>
</asp:UpdatePanel>
