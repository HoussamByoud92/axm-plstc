<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Visits.ascx.cs" Inherits="InternalPortal.UserControls.Visits" %>
<asp:UpdatePanel runat="server" ID="UpdatePanel_Visit">
    <Triggers>
        <asp:PostBackTrigger ControlID="LinkButton_ValidateInitiation" />
    </Triggers>
    <ContentTemplate>
        <div>
            <div class="row">
                <div class="col-md-1"></div>
                <div class="col-md-10">
                    <h4>Visites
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
                                <asp:GridView ID="GridView_Visits" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" EmptyDataText="Aucune visite ajoutée" EmptyDataRowStyle-HorizontalAlign="Center"
                                    CssClass="table table-striped table-bordered table-advance table-hover" OnRowCommand="GridView_Visits_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="User.Name" HeaderText="Agent" />
                                        <asp:BoundField DataField="CreatedDate" HeaderText="Date de la demande" DataFormatString="{0:dd/MM/yyyy HH}h" />
                                        <asp:BoundField DataField="Delegation.ArabicName" HeaderText="Délégation" />
                                        <asp:TemplateField HeaderText="Statut" ItemStyle-CssClass="success">
                                            <ItemTemplate>
                                                <%#Eval("UIStatus") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LinkButton_DownloadReport" CssClass="bt btn-info btn-sm" runat="server" CommandName="DownloadReport" ToolTip="Télécharger le rapport"
                                                    Enabled='<%# Eval("IsClosed").ToString() != "Null"  && bool.Parse(Eval("IsClosed").ToString()) == true %>' CommandArgument='<%# Eval("Document.PathOnServer")  %>' Style="margin-right: 3px">
                                                    <i class="fa fa-bolt"></i>
                                                    Télécharger le rapport
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <div style="margin-top: 20px; margin-bottom: 20px">
                                    <asp:LinkButton ID="LinkButton_InitiateVisit" OnClick="LinkButton_InitiateVisit_Click" CausesValidation="false" runat="server" CssClass="btn blue">
                                        <i class="fa fa-plus"></i> Initier une visite
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div id="ModalInitiateVisit" class="modal fade" tabindex="-1" aria-hidden="true">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                            <h4 class="modal-title">Initier la visite
                            </h4>
                        </div>
                        <div id="modal_initiateVisit" runat="server" class="modal-body" style="height: 200px">
                            <div class="scroller" data-always-visible="1" data-rail-visible1="1">
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="form-group">
                                            <label class="control-label">Délégation</label>
                                            <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" InitialValue="-1" ValidationGroup="InitiateVisit" Display="Dynamic" ControlToValidate="DropDownList_Delegation" ForeColor="Red">
                                                <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:DropDownList runat="server" ID="DropDownList_Delegation" AppendDataBoundItems="true" CssClass="form-control">
                                                <asp:ListItem Value="-1">--Sélectionner--</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="form-group" id="div_ExpectedReportDate" runat="server">
                                            <label class="control-label">Date prévue de réception du rapport</label>
                                            <label class="control-label" style="direction: rtl; float: right">التاريخ المتوقع لاستلام التقرير</label>
                                            <asp:RequiredFieldValidator ID="RFV__ExpectedReportDate" runat="server" SetFocusOnError="true" ValidationGroup="InitiateVisit" Display="Dynamic" ControlToValidate="TextBox_ExpectedReportDate" ForeColor="Red">
                                                <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                                                <asp:TextBox ID="TextBox_ExpectedReportDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                <span class="input-group-btn">
                                                    <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                                                </span>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" data-dismiss="modal" class="btn default">Annuler | إلغاء</button>
                            <asp:LinkButton ID="LinkButton_ValidateInitiation" ValidationGroup="InitiateVisit" OnClientClick="return CheckDouble();" runat="server" CausesValidation="false" CssClass="btn green" OnClick="LinkButton_ValidateInitiation_Click">Envoyer</asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
<script>
    function ShowInitiateVisitModal() {
        $('#ModalInitiateVisit').modal();
        return false;
    }

    var submit = 0;
    function CheckDouble() {
        if (++submit > 1) {
            alert('Une visite est déjà en cours.');
            return false;
        }
    }
</script>
