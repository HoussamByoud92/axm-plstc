<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DemandSentForCorrection.ascx.cs" Inherits="DeclarantPortal.UserControls.DemandSentForCorrection" %>
<asp:UpdatePanel ID="UpdatePanel_Global" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False">
    <ContentTemplate>
        <div class="note note-info" style="background-color: #d9eaf445;">
            <div class="row">
                <div class="col-md-12">
                    <div class="row">
                        <div class="col-md-6">
                            <asp:TextBox runat="server" ID="TextBox_KeyWord" OnTextChanged="TextBox_KeyWord_TextChanged" AutoPostBack="True" placeholder="Mot clé : M/Mme, Titulaire de la Carte Nationale N, RC, ICE ... | ... كلمة مفتاحية : نحن السيد ، الحامل للبطاقة الوطنية للتعريف الالكترونية رقم , السجل التجاري , التعريف الموحد للشركة" CssClass="form-control" meta:resourcekey="TextBox_KeyWordResource1"></asp:TextBox>
                        </div>
                        <div class="col-md-5">
                            <div class="input-group input-large date-picker input-daterange" lang="fr" data-date="10/11/2012" data-date-format="dd/mm/yyyy">
                                <asp:TextBox runat="server" ID="TextBox_FirstDate" CssClass="form-control" ToolTip="Créée après | تمت إضافته بعد" placeholder="Aprés | بعد" meta:resourcekey="TextBox_FirstDateResource1"></asp:TextBox>
                                <span class="input-group-addon" runat="server" id="s1"><asp:Literal ID="Literal1" runat="server" Text="à | إلى" meta:resourcekey="Literal1Resource1"></asp:Literal></span>
                                <asp:TextBox runat="server" ID="TextBox_EndDate" CssClass="form-control" ToolTip="Créée avant | تمت إضافته قبل" placeholder="Avant | قبل" meta:resourcekey="TextBox_EndDateResource1"></asp:TextBox>
                            </div>
                        </div>
                        <div class="clearfix">
                            <asp:LinkButton ID="LinkButton_Search" runat="server" OnClick="LinkButton_Search_Click" ToolTip="Rechercher | بحث" CssClass="btn btn-icon-only grey-cascade" meta:resourcekey="LinkButton_SearchResource1">
                         <i class="fa fa-search"></i>
                            </asp:LinkButton>
                            <asp:LinkButton ID="LinkButton_Refresh" runat="server" OnClick="LinkButton_Refresh_Click" ToolTip="Rafraîchir | تحديث" CssClass="btn btn-icon-only default" meta:resourcekey="LinkButton_RefreshResource1">
                         <i class="fa fa-refresh"></i>
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>
        </div>        <br />
        <asp:UpdatePanel ID="UpdatePanel_authorisations" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:GridView runat="server" ID="GridView_Authorizations" PageSize="5" OnPageIndexChanging="GridView_Authorizations_PageIndexChanging" AutoGenerateColumns="False" EmptyDataText="Aucune information à afficher | لا توجد معلومات للعرض"
                    CssClass="table table-striped table-bordered table-advance table-hover" BackColor="White" DataKeyNames="IdLPA" AllowPaging="True" OnRowDataBound="GridView_Authorizations_RowDataBound" OnRowCommand="GridView_Authorizations_RowCommand" meta:resourcekey="GridView_AuthorizationsResource1">
                    <Columns>

                        <asp:TemplateField meta:resourcekey="TemplateFieldResource1" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <asp:ImageButton ID="ImageButton_MaterialsAndPEGrades" runat="server" OnClick="ImageButton_MaterialsAndPEGrades_Click" ImageUrl="~/images/plus.gif" CommandArgument="Show" meta:resourcekey="ImageButton_MaterialsAndPEGradesResource1" />
                            </ItemTemplate>
                            <HeaderStyle Width="12px" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="IdLPA" HeaderText="ID" meta:resourcekey="BoundFieldResource1"  HeaderStyle-CssClass="text-center"/>
                        <asp:TemplateField HeaderText="Type déclaration | نوع التصريح" meta:resourcekey="TemplateFieldResource2" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <%#Eval("TypeOperatorName") %>
                                <br />
                                <%#Eval("TypeOperatorArabicName") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="RequestDate"  DataFormatString="{0:dd/MM/yyyy}" meta:resourcekey="BoundFieldResource2" HeaderStyle-CssClass="text-center"/>
                        <asp:BoundField DataField="CompanyName" meta:resourcekey="BoundFieldResource3"   HeaderStyle-CssClass="text-center"/>
                        <asp:BoundField DataField="UnifiedIdentificationNumberOfCompany" meta:resourcekey="BoundFieldResource4"   HeaderStyle-CssClass="text-center"/>
                        <asp:BoundField DataField="CommercialRegistrationNum" meta:resourcekey="BoundFieldResource5"   HeaderStyle-CssClass="text-center"/>
                        <asp:TemplateField HeaderText="Statut" meta:resourcekey="TemplateFieldResource3" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <span class="label label-sm label-success"><%# GetStatus(Eval("StepName").ToString())%> </span>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField meta:resourcekey="TemplateFieldResource4" HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <tr visible="False" runat="server" id="trImages">
                                    <td visible="False" runat="server" id="tdImages2"></td>
                                    <td colspan="9" visible="False" runat="server" id="tdImages">

                                        <div class="row">
                                            <div class="form-group col-md-6">
                                                <label class="col-md-3 control-label" runat="server" id="label1">Matière première</label>
                                                <br />
                                                <br />
                                                <br />
                                                <div class="col-md-6">
                                                    <asp:CheckBoxList ID="CheckBoxList_Materials" runat="server"></asp:CheckBoxList>
                                                    <asp:CustomValidator ID="CustomValidator_Materials" runat="server" Display="Dynamic" ValidateEmptyText="True" ForeColor="Red" ErrorMessage="Veuillez sélectionner au moins un élément."
                                                        ValidationGroup="validation" ClientValidationFunction="ValidateChkMaterials" SetFocusOnError="True"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                                </div>
                                            </div>
                                            <div class="form-group col-md-6">
                                                <label class="col-md-3 control-label" runat="server" id="label2">Grade de la matière</label>
                                                <br />
                                                <br />
                                                <br />
                                                <div class="col-md-6">
                                                    <asp:CheckBoxList ID="CheckBoxList_PEGrades" runat="server"></asp:CheckBoxList>
                                                    <asp:CustomValidator ID="CustomValidator_PEGrades" runat="server" Display="Dynamic" ValidateEmptyText="True" ForeColor="Red" ErrorMessage="Veuillez sélectionner au moins un élément."
                                                        ValidationGroup="validation" ClientValidationFunction="ValidateChkPEGrades" SetFocusOnError="True"><i class="fa fa-warning tooltips"></i></asp:CustomValidator>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="form-actions">
                                            <div class="row">
                                                <div class="col-md-offset-3 col-md-9">
                                                    <asp:LinkButton ID="LinkButton_Save" runat="server" CommandName="SaveNewMaterialsAndPEGrades" CommandArgument='<%# Eval("IdLPA") %>' CssClass="btn green">
                                                    <i class="fa fa-save"></i> Envoyer pour validation | أرسل من أجل التحقق من صحة الطلب
                                                    </asp:LinkButton>
                                                    <asp:LinkButton runat="server" ID="LinkButton_Cancel" CssClass="btn default" CommandName="Annuler" CommandArgument='<%# Eval("IdLPA") %>'>Annuler | إلغاء</asp:LinkButton>
                                               </div>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="0px" />
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataRowStyle HorizontalAlign="Center" />
                    <PagerStyle CssClass="pagination-ys" />
                </asp:GridView>
                <asp:HiddenField runat="server" ID="HF_IdAuthorization" />
                <asp:HiddenField runat="server" ID="HF_Row" />
            </ContentTemplate>
        </asp:UpdatePanel>
    </ContentTemplate>
</asp:UpdatePanel>



<script runat="server">
    protected String GetStatus(string stat)
    {

        var status = String.Empty;
        switch (stat)
        {
            case "DocumentsControl":
                status = "Contrôle des documents";
                break;
            case "DocumentCompletion":
                status = "Complément des documents";
                break;
            case "DemandRejected":
                status = "Demande rejetée";
                break;
            case "ReportValidation":
                status = "En cours de validation";
                break;
            case "authorizationSignature":
                status = "En cours de signature";
                break;
            case "DemandeValidated":
                status = "Demande validée";
                break;
            default:
                break;
        }
        return status;
    }

</script>

<script type="text/javascript">
    function ValidateChkMaterials(sender, args) {
        var checkBoxList = document.getElementById('CheckBoxList_Materials');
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
                var checkBoxList = document.getElementById('CheckBoxList_PEGrades');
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
