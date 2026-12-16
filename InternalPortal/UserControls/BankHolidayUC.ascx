<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="BankHolidayUC.ascx.cs" Inherits="InternalPortal.UserControls.BankHolidayUC" %>

<asp:UpdatePanel ID="UpdatePanel_KnownHoldays" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <div class="portlet light bg-inverse" runat="server" id="ActivitiesDeclarationsToValidateDiv">
            <div class="portlet-title">
                <div class="caption">
                    <i class="icon-equalizer font-red-sunglo"></i>
                    <span class="caption-subject font-red-sunglo bold uppercase">Paramétrage des jours fériés</span>
                    <span class="caption-helper"></span>
                </div>
            </div>
            <div class="portlet-body form">
                <div class="form-horizontal">
                    <div class="form-body">
                        <br />
                        <asp:GridView runat="server" ID="GridView_KnownHolidays" PageSize="20" OnPageIndexChanging="GridView_KnownHolidays_PageIndexChanging" AutoGenerateColumns="False" EmptyDataText="Aucune information à afficher" EmptyDataRowStyle-HorizontalAlign="Center"
                            CssClass="table table-striped table-bordered table-advance table-hover" BackColor="White" DataKeyNames="Id" AllowPaging="True" OnRowCommand="GridView_KnownHolidays_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="Id" HeaderText="" Visible="false" />
                                <asp:BoundField DataField="Label" HeaderText="Jours férié" />
                                <asp:BoundField DataField="Date" HeaderText="Date" DataFormatString="{0:D}" />
                                <asp:TemplateField HeaderText="Actions | إجراءات" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ToolTip="Supprimer" CssClass="btn red delete" CommandName="DeleteHoliday" CommandArgument='<%#Eval("Id") %>'>
                                                                    <i class="fa fa-trash"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataRowStyle HorizontalAlign="Center" />
                            <PagerStyle CssClass="pagination-ys" />
                        </asp:GridView>

                        <asp:UpdatePanel ID="updatePanel_Actions" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="form-actions left" id="div_SaveBankHolidays" runat="server">
                                    <asp:LinkButton runat="server" ID="LinkButton_AddBankHoliday" OnClick="LinkButton_AddBankHoliday_Click" CssClass="btn blue">
                                        <i class="fa fa-plus"></i> Ajouter un jour férié</asp:LinkButton>
                                    <asp:LinkButton ID="LinkButton_SaveBankHolidays" runat="server" OnClick="LinkButton_SaveBankHolidays_Click" CssClass="btn green">
                                        Ajouter tout les jours fériés fixes
                                    </asp:LinkButton>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>

<div id="BankHolidayModal" class="modal fade" tabindex="-1" aria-hidden="true">
    <div class="modal-dialog">
        <asp:UpdatePanel ID="UpdatePanel_AddHoliday" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="LinkButton_SaveHoliday" />
            </Triggers>
            <ContentTemplate>
                <div class="modal-content" style="width: 700px; left: -45px; top: 80px;">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                        <h4 class="modal-title" runat="server" id="H2">
                            <span id="Title_StoreFr">Ajouter/Modifier jours férié</span>
                            <span style="direction: rtl; float: right" id="Title_StoreAr">أضف/عدل يوم العطلة</span>
                        </h4>
                        <asp:HiddenField runat="server" ID="HiddenField2" />
                    </div>
                    <div class="modal-body" style="height: auto">
                        <div class="">
                            <div class="form-body">
                                <br />
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="form-group">
                                            <label class="control-label">Année de jour férié</label>
                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="AddHoliday" Display="Dynamic" ControlToValidate="DropDownList_Year" ForeColor="Red">
                                                                                    <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:DropDownList ID="DropDownList_Year" AppendDataBoundItems="true" runat="server" CssClass="form-control">
                                                <asp:ListItem Value="-1" Text="--Sélectionner | إختر--"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="form-group">
                                            <label class="control-label">Label de jours férié</label>
                                            <label class="control-label" style="direction: rtl; float: right">اسم يوم العطلة</label>
                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddHoliday" Display="Dynamic" ControlToValidate="TextBox_HolidayLabel" ForeColor="Red">
                                                                                        <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:TextBox ID="TextBox_HolidayLabel" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="form-group">
                                            <label class="control-label">Date de jour férié</label>
                                            <label class="control-label" style="direction: rtl; float: right">تاريخ يوم العطلة</label>
                                            <asp:RequiredFieldValidator ID="RFV_TextBox_HolidayDate" runat="server" SetFocusOnError="true" ValidationGroup="AddHoliday" Display="Dynamic" ControlToValidate="TextBox_HolidayDate" ForeColor="Red">
                                                    <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                                                <asp:TextBox ID="TextBox_HolidayDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                <span class="input-group-btn">
                                                    <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                                                </span>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <asp:LinkButton ID="LinkButton_SaveHoliday" runat="server" ValidationGroup="AddHoliday" ToolTip="Ajouter | أضف" CssClass="btn green" OnClick="LinkButton_SaveHoliday_Click">
                                              <i class="fa fa-plus" style="padding-right: 10px"></i>Sauvegarder | حفظ
                        </asp:LinkButton>
                        <button type="button" data-dismiss="modal" class="btn default">Annuler | إلغاء</button>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</div>

<script>
    function ShowBankHolidayModal() {
        $('#BankHolidayModal').modal();
        return false;
    }

    function HideBankHolidayModal() {
        $('#BankHolidayModal').collapse('hide');
        return false;
    }
</script>
