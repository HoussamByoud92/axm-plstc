<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LocalPurchaseAuthorizationMeeting.ascx.cs" Inherits="InternalPortal.UserControls.LocalPurchaseAuthorizationMeeting" %>
<asp:UpdatePanel runat="server" ID="UpdatePanel_Meeting">
    <Triggers>
        <asp:PostBackTrigger ControlID="LinkButton_ValidateInitiation" />
        <asp:PostBackTrigger ControlID="LinkButton_CloseMeeting" />
        <asp:PostBackTrigger ControlID="LinkButton_CancelMeeting" />
    </Triggers>
    <ContentTemplate>
        <div>
            <div class="row">
                <div class="col-md-1"></div>
                <div class="col-md-10">
                    <h4>Réunions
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
                                <asp:GridView ID="GridView_Meetings" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" EmptyDataText="Aucun réunion ajouté" EmptyDataRowStyle-HorizontalAlign="Center"
                                    CssClass="table table-striped table-bordered table-advance table-hover" OnRowCommand="GridView_Meetings_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="User.Name" HeaderText="Agent" />
                                        <asp:BoundField DataField="CreatedDate" HeaderText="Date de la demande" DataFormatString="{0:dd/MM/yyyy HH}h" />
                                        <asp:TemplateField HeaderText="Statut" ItemStyle-CssClass="success">
                                            <ItemTemplate>
                                                <%# GetStatus(Eval("State").ToString()) %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LinkButton_Cloturer" CssClass="bt btn-sm" runat="server" 
                                                    Enabled='<%# Eval("State").ToString() == "waitingReport" %>'
                                                    CommandName="CloseMeeting" CommandArgument='<%# Eval("Id")  %>' ToolTip="Clôturer la réunion" Style="margin-right: 3px">
                                                    Clôturer la réunion
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="LinkButton_Cancel" CssClass="bt btn-sm" runat="server" 
                                                    Enabled='<%# Eval("State").ToString() == "waitingReport" %>'
                                                    CommandName="CancelMeeting" CommandArgument='<%# Eval("Id")  %>' ToolTip="Annuler la réunion" Style="margin-right: 3px">
                                                    Annuler la réunion
                                                </asp:LinkButton>

                                                
                                                    <%--Enabled='<%# Eval("IsClosed").ToString() == "Null" || Eval("IsCanceled").ToString() == "Null" %>'--%>

                                                <%--<asp:LinkButton ID="LinkButton_DownloadReport" CssClass="bt btn-info btn-sm" runat="server" CommandName="DownloadReport" ToolTip="Télécharger le rapport"
                                                    Enabled='<%# Eval("IsClosed").ToString() != "Null"  && bool.Parse(Eval("IsClosed").ToString()) == true %>' CommandArgument='<%# Eval("Document.PathOnServer")  %>' Style="margin-right: 3px">
                                                    <i class="fa fa-bolt"></i>
                                                    Télécharger la convocation
                                                </asp:LinkButton>--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <div style="margin-top: 20px; margin-bottom: 20px">
                                    <asp:LinkButton ID="LinkButton_InitiateMeeting" OnClick="LinkButton_InitiateMeeting_Click" CausesValidation="false" runat="server" CssClass="btn blue">
                                        <i class="fa fa-plus"></i> Initier un réunion
                                    </asp:LinkButton>
                                    <asp:HiddenField ID="HiddenField1" runat="server" Visible="False" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div id="ModalInitiateMeeting" class="modal fade" tabindex="-1" aria-hidden="true">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                            <h4 class="modal-title">Initier la réunion
                            </h4>
                        </div>
                        <div id="modal_initiateMeeting" runat="server" class="modal-body" style="height: 200px">
                            <div class="scroller" data-always-visible="1" data-rail-visible1="1">
                                <div class="row">
                                    <div class="col-md-12">
                                        <h1></h1>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-2"></div>
                                    <div class="col-md-8">
                                        <div class="form-group">
                                            <label class="control-label">Convocation</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator_Report" runat="server" SetFocusOnError="true" ValidationGroup="TreatVisit" Display="Dynamic" ControlToValidate="FileUpload_Document" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i>
                                            </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator_Report" ForeColor="Red" ControlToValidate="FileUpload_Document" ValidationExpression="^.*\.(pdf|PDF|jpg|JPG|gif|GIF|jpeg|JPEG|bmp|BMP|png|PNG|doc|DOC|docx|DOCX)$" runat="server"
                                                ValidationGroup="TreatVisit" SetFocusOnError="true" Display="Dynamic">
                                        <i class="fa fa-warning tooltips"></i>  Seuls les fichiers pdf/images/word sont autorisés
                                            </asp:RegularExpressionValidator>
                                            <asp:CustomValidator runat="server" ID="CustomValidator_Report"
                                                ControlToValidate="FileUpload_Document"
                                                ClientValidationFunction="checkfilesize"
                                                ValidationGroup="TreatVisit" ForeColor="Red">
                                        <i class="fa fa-warning tooltips"></i> La taille doit être inférieure à 10Mo.
                                            </asp:CustomValidator>
                                            <asp:FileUpload ID="FileUpload_Document" runat="server" CssClass="form-control" accept=".jpg , .JPG, .gif , .GIF , .jpeg , .JPEG , .bmp , .BMP , .png , .PNG , .pdf , .PDF, .doc, .DOC, .docx, .DOCX" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" data-dismiss="modal" class="btn default">Annuler | إلغاء</button>
                            <asp:LinkButton ID="LinkButton_ValidateInitiation" ValidationGroup="InitiateMeeting" runat="server" CausesValidation="false" CssClass="btn green" OnClick="LinkButton_ValidateInitiation_Click">Envoyer</asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>
            <div id="ModalCancelMeeting" class="modal fade" tabindex="-1" aria-hidden="true">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                            <h4 class="modal-title">Annuler la réunion
                            </h4>
                        </div>
                        <div id="modal_cancelMeeting" runat="server" class="modal-body" style="height: 200px">
                            <div class="scroller" data-always-visible="1" data-rail-visible1="1">
                                <br />
                                <div class="row">
                                    <div class="col-md-2"></div>
                                    <div class="col-md-8">
                                        <div class="form-group">
                                            <label class="control-label">Commentaire</label>
                                            <asp:TextBox ID="TextBox_CancelComment" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>

                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" data-dismiss="modal" class="btn default">Annuler | إلغاء</button>
                            <asp:LinkButton ID="LinkButton_CancelMeeting" ValidationGroup="InitiateMeeting" runat="server" CausesValidation="false" CssClass="btn green" OnClick="LinkButton_CancelMeeting_Click">Envoyer</asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>
            <div id="ModalCloseMeeting" class="modal fade" tabindex="-1" aria-hidden="true">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                            <h4 class="modal-title">Clôturer la réunion
                            </h4>
                        </div>
                        <div id="modal_closeMeeting" runat="server" class="modal-body" style="height: 200px">
                            <div class="scroller" data-always-visible="1" data-rail-visible1="1">
                                <br />
                                <div class="row">
                                    <div class="col-md-2"></div>
                                    <div class="col-md-8">
                                        <div class="form-group">
                                            <label class="control-label">Commentaire</label>
                                            <asp:TextBox ID="TextBox_CloseComment" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>

                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" data-dismiss="modal" class="btn default">Annuler | إلغاء</button>
                            <asp:LinkButton ID="LinkButton_CloseMeeting" ValidationGroup="InitiateMeeting" runat="server" CausesValidation="false" CssClass="btn green" OnClick="LinkButton_CloseMeeting_Click">Envoyer</asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
<script>
    function ShowInitiateMeetingModal() {
        $('#ModalInitiateMeeting').modal();
        return false;
    }

    function ShowCancelMeetingModal() {
        $('#ModalCancelMeeting').modal();
        return false;
    }

    function ShowCloseMeetingModal() {
        $('#ModalCloseMeeting').modal();
        return false;
    }

</script>

 <script runat="server">
 protected String GetStatus(string stat)
            {

                var status = String.Empty;
                switch (stat)
                {
                    case "waitingReport":
                        status = "Attente de compte rendu";
                        break;
                    case "canceled":
                        status = "Annulé";
                        break;
                    case "closed":
                        status = "Cloturé";
                        break;
                    default:
                        break;
                }
                return status;
            }
     </script>