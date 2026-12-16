<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ActionCadreDCSASD.ascx.cs" Inherits="InternalPortal.UserControls.SpecificActions.ActionCadreDCSASD" %>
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
                            <asp:DropDownList runat="server" ID="DropDownList_Actions" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_Actions_SelectedIndexChanged" CssClass="form-control">
                                <asp:ListItem Value="-1">Sélectionner</asp:ListItem>
                                <asp:ListItem Value="SendForCorrection">Envoyer pour complément</asp:ListItem>
                                <asp:ListItem Value="Validate">Valider la déclaration</asp:ListItem>
                                <asp:ListItem Value="HorsChamp">Rejeter la déclaration</asp:ListItem>
                                <asp:ListItem Value="CancelDeclaration" Text="Confirmer l'annulation de la demande"></asp:ListItem>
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
                            <asp:LinkButton runat="server" Visible="false" ID="LinkButton_ValidateWithoutValidationGroup" CssClass="btn blue btn-block" OnClick="LinkButton_ValidateWithoutValidationGroup_Click">
                                                                     Valider
                            </asp:LinkButton>
                        </div>
                    </div>
                    <br />
                    <div id="div_AddDocument" runat="server" visible="false">
                        <div class="row">
                            <div class="col-md-2"></div>
                            <div class="col-md-6">
                                <label class="control-label" style="margin-bottom: 0px">Cértificat</label>
                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddDocument" Display="Dynamic" ControlToValidate="FileUpload_Document" ForeColor="Red">
                                            <i class="fa fa-warning tooltips"></i>
                                </asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ForeColor="Red" ControlToValidate="FileUpload_Document" ValidationExpression="^.*\.(pdf|PDF|jpg|JPG|gif|GIF|jpeg|JPEG|bmp|BMP|png|PNG|doc|DOC|docx|DOCX)$" runat="server"
                                    ValidationGroup="AddDocument" SetFocusOnError="true" Display="Dynamic">
                                            <i class="fa fa-warning tooltips"></i>  Seuls les fichiers pdf/images/word sont autorisés
                                </asp:RegularExpressionValidator>
                                <asp:CustomValidator runat="server"
                                    ControlToValidate="FileUpload_Document"
                                    ClientValidationFunction="checkfilesize"
                                    ValidationGroup="AddDocument" ForeColor="Red">
                                            <i class="fa fa-warning tooltips"></i> La taille doit être inférieure à 10Mo.
                                </asp:CustomValidator>
                            </div>
                        </div>
                        <asp:UpdatePanel ID="UpdatePanel_FileUpload" runat="server" UpdateMode="Conditional">
                            <Triggers>
                                <asp:PostBackTrigger ControlID="LinkButton_NewDocument" />
                                <asp:PostBackTrigger ControlID="LinkButton_GenerateCertificate" />
                            </Triggers>
                            <ContentTemplate>
                                <div class="row">
                                    <div class="col-md-2"></div>
                                    <div class="col-md-5">
                                        <asp:FileUpload ID="FileUpload_Document" runat="server" CssClass="form-control" accept=".jpg , .JPG, .gif , .GIF , .jpeg , .JPEG , .bmp , .BMP , .png , .PNG , .pdf , .PDF, .doc, .DOC, .docx, .DOCX" />
                                    </div>
                                    <div class="col-md-1">
                                        <asp:LinkButton ID="LinkButton_NewDocument" runat="server" ValidationGroup="AddDocument" ToolTip="Ajouter le document | أضف الوثيقة" CssClass="btn btn-icon-only green" OnClick="LinkButton_NewDocument_Click">
                                            <i class="fa fa-plus"></i>
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:LinkButton runat="server" ID="LinkButton_GenerateCertificate" CssClass="btn blue btn-block" OnClick="LinkButton_GenerateCertificate_Click">Générer certificat</asp:LinkButton>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-2"></div>
                                    <div class="col-md-6">
                                        <asp:GridView ID="GridView_Documents" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" EmptyDataText="Aucun document ajouté | لم تتم إضافة أي مستند" EmptyDataRowStyle-HorizontalAlign="Center"
                                            CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="PathOnServer" OnRowCommand="GridView_Documents_RowCommand">
                                            <Columns>
                                                <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Certificat signé" DataField="Name" />
                                                <asp:TemplateField HeaderText="Actions" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="LinkButton_DeleteDocument" runat="server" ToolTip="Supprimer" CssClass="btn btn-icon-only red" CommandName="DeleteDocument" CommandArgument='<%# Container.DataItemIndex %>'>
                                                  <i class="fa fa-trash"></i>
                                                        </asp:LinkButton>
                                                        <asp:LinkButton ID="LinkButton_DownloadDocument" runat="server" ToolTip="Télécharger" CssClass="btn btn-icon-only default" CommandName="DownloadDocument" CommandArgument='<%# Container.DataItemIndex %>'>
                                                  <i class="fa fa-download"></i>
                                                        </asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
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

