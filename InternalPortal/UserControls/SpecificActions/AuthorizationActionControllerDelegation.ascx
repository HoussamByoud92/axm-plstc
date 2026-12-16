<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="AuthorizationActionControllerDelegation.ascx.cs" Inherits="InternalPortal.UserControls.SpecificActions.AuthorizationActionControllerDelegation" %>
<asp:UpdatePanel runat="server" ID="UpdatePanel_Action">
    <Triggers>
        <asp:PostBackTrigger ControlID="LinkButton_Validate" />
    </Triggers>
    <ContentTemplate>
        <div>
            <div class="row">
                <div class="col-md-1"></div>
                <div class="col-md-10">
                    <h4>Action
                    </h4>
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
                                <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="TreatVisit" InitialValue="-1" Display="Dynamic" ControlToValidate="DropDownList_Actions" ForeColor="Red">
                                    <i class="fa fa-warning tooltips"></i>
                                </asp:RequiredFieldValidator>
                                <asp:DropDownList runat="server" ID="DropDownList_Actions" OnSelectedIndexChanged="DropDownList_Actions_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                                    <asp:ListItem Value="-1">Sélectionner</asp:ListItem>
                                    <asp:ListItem Value="Validate">Envoyer le rapport</asp:ListItem>
                                    <asp:ListItem Value="Annuler">Annuler la visite</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-2">
                                <asp:LinkButton runat="server" ValidationGroup="TreatVisit" CausesValidation="false" ID="LinkButton_Validate" CssClass="btn blue btn-block" OnClick="LinkButton_Validate_Click">
                                     Valider
                                </asp:LinkButton>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-2"></div>
                            <div class="col-md-8">
                                <div class="form-group">
                                    <label class="control-label">Rapport</label>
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
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
<script>

    function checkfilesize(source, arguments) {
        arguments.IsValid = false;

        var uploadedFile = document.getElementById('<%=FileUpload_Document.ClientID %>');
        var size = uploadedFile.files[0].size;
        if (size > 10000000) {
            arguments.IsValid = false;
        }
        else {
            arguments.IsValid = true;
        }
    }
</script>
