<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="AuthorizationActionCadreDCSASD.ascx.cs" Inherits="InternalPortal.UserControls.SpecificActions.AuthorizationActionCadreDCSASD" %>
<asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel_Actions">
    <ContentTemplate>
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-10">
                <h4>Action</h4>
            </div>
        </div>
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-10">
                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                    <br />
                    <div class="row">
                        <div class="col-md-2"></div>
                        <div class="col-md-8">
                            <div class="form-group">
                                <label class="control-label">Commentaire</label>
                                <asp:TextBox ID="TextBox_Comment" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-2"></div>
                        <div class="col-md-6">
                            <asp:Label runat="server" Visible="false" ID="Label_Error" ForeColor="Red"></asp:Label>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-2"></div>
                        <div class="col-md-6">
                            <asp:RequiredFieldValidator ID="RFV_DropDownList_Actions" SetFocusOnError="true" runat="server" ValidationGroup="AgentControlDeclaration" InitialValue="-1" Display="Dynamic" ControlToValidate="DropDownList_Actions" ForeColor="Red">
                                                                     <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:DropDownList runat="server" ID="DropDownList_Actions" AutoPostBack="true"  CssClass="form-control">
                                <asp:ListItem Value="-1">Sélectionner</asp:ListItem>
                                <asp:ListItem Value="SendForCompletion">Envoyer pour complément</asp:ListItem>
                                <asp:ListItem Value="SendForSignature">Valider et envoyer pour signature</asp:ListItem>
                                <asp:ListItem Value="RejectDemand">Rejeter la demande</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2">
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel_Valider">
                                <ContentTemplate>
                                    <asp:LinkButton runat="server" ValidationGroup="AgentControlDeclaration" ID="LinkButton_Validate" CssClass="btn blue btn-block" OnClick="LinkButton_Validate_Click">
                                                                     Valider
                                    </asp:LinkButton>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                    <br />
                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>

<script>
    

    $(function () {
        if ($('input[id$="DownloadHided"]').val() == "true") {

            __doPostBack();
        }
    });

    function ValidateFirstTab() {
        validator2 = document.getElementById('<%= RFV_DropDownList_Actions.ClientID %>');
        return (validator2.isvalid);
        /*return false;*/
    }

</script>