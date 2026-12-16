<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DocumentsV2.ascx.cs" Inherits="InternalPortal.UserControls.DocumentsV2" %>
<asp:UpdatePanel ID="UpdatePanel_Images" runat="server" UpdateMode="Conditional">
  
    <ContentTemplate>
        <br />
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-10">
                   <asp:UpdatePanel runat="server" ChildrenAsTriggers="true">          
               <ContentTemplate>
                <asp:GridView ID="GridView_Documents" ShowFooter="true" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" EmptyDataText="Aucun document ajouté" EmptyDataRowStyle-HorizontalAlign="Center"
                    CssClass="table table-striped table-bordered table-advance table-hover" OnRowDataBound="GridView_Documents_RowDataBound" DataKeyNames="PathOnServer, ID" OnRowCommand="GridView_Documents_RowCommand">
                    <Columns>
                        <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Document" DataField="Name">
                            <HeaderStyle CssClass="hidden-xs" HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Conformité">
                            <FooterTemplate>
                                <asp:RadioButtonList ID="RadioButtonList_Conformity_All" EnableViewState="true" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="RadioButtonList_Conformity_All_SelectedIndexChanged" RepeatLayout="Table" CellSpacing="10" CssClass="rbl">
                                    <asp:ListItem Text="Conformes" Value="Conforme"></asp:ListItem>
                                    <asp:ListItem Text="Non conformes" Value="NonConforme"></asp:ListItem>
                                </asp:RadioButtonList>
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator_Conformity" CssClass="GridView_Documents_RFVC" SetFocusOnError="true" runat="server" ValidationGroup="AgentControlDeclaration" Display="Dynamic" ControlToValidate="RadioButtonList_Conformity" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                                </asp:RequiredFieldValidator>
                                <asp:RadioButtonList ID="RadioButtonList_Conformity" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="RadioButtonList_Conformity_SelectedIndexChanged" RepeatLayout="Table" CellSpacing="10" CssClass="rbl">
                                    <asp:ListItem Text="Conforme" Value="Conforme"></asp:ListItem>
                                    <asp:ListItem Text="Non conforme" Value="NonConforme"></asp:ListItem>
                                </asp:RadioButtonList>
                                <%--  <%# ((bool?)Eval("IsConforme")).HasValue && ((bool?)Eval("IsConforme")).Value %>--%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Commentaire" DataField="Commentaire">
                            <HeaderStyle CssClass="hidden-xs" HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Actions" HeaderStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="LinkButton_DeleteDocument" runat="server" ToolTip="Supprimer" CssClass="btn btn-icon-only red" Visible="false" CommandName="DeleteDocument" CommandArgument='<%# Container.DataItemIndex %>'>
                                     <i class="fa fa-trash"></i>
                                </asp:LinkButton>
                                
                                <asp:LinkButton ID="LinkButton_DownloadDocument" runat="server" ToolTip="Télécharger" CssClass="btn btn-icon-only default" CommandName="DownloadDocument" CommandArgument='<%# Container.DataItemIndex %>'>
                                     <i class="fa fa-download"></i>
                                </asp:LinkButton>  
                               
                                <asp:LinkButton ID="LinkButton_Commentaire" runat="server" ToolTip="Ajouter Commentaire" CssClass="btn btn-icon-only default" CommandName="CommentairedDocument" CommandArgument='<%# Container.DataItemIndex %>'>
                                     <i class="fa fa-comment"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataRowStyle HorizontalAlign="Center" />
                </asp:GridView>
     <div id="ModalAddCommentaire" class="modal fade" tabindex="-1" aria-hidden="true">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                            <h4 class="modal-title">Ajouter un commentaire
                            </h4>
                        </div>
                        <div id="modal_AddCommentaire" runat="server" class="modal-body" style="height: 200px">
                                                         <div class="row">
                                    <div class="col-md-12">
                                        <div class="form-group">
                                            <label class="control-label">Commentaire</label>
                                            <asp:TextBox runat="server" ID="TextBox_Commentaire" TextMode="MultiLine" Rows="5" CssClass="form-control"></asp:TextBox>

                                        </div>
                                </div>
                            </div>
                        
                    </div>
                    <div class="modal-footer">
                        <button type="button" data-dismiss="modal" class="btn default">Annuler | إلغاء</button>
                        <asp:LinkButton ID="LinkButton_AddCommentaireDocument" ValidationGroup="AddCommentaire" runat="server" CausesValidation="false" CssClass="btn green" OnClick="LinkButton_AddCommentaireDocument_Click">Enregistrer</asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>

                     </ContentTemplate>     
                    <%--  <Triggers>
                      <asp:PostBackTrigger ControlID="GridView_Declarations" />
               </Triggers>--%>
            </asp:UpdatePanel>

            </div>


       

        </div>
   
    </ContentTemplate>
</asp:UpdatePanel>

<script>
    function ShowModalAddCommentaire() {
        $('#ModalAddCommentaire').modal();
        return false;
    }

    function test() {
        for (i = 1; i < Page_Validators.length; i++) {
            ValidatorValidate(Page_Validators[i]);
        }
        var listeDocumentsRequis = $('.GridView_Documents_RFVC');
        $(listeDocumentsRequis).each(function (index, value) {
            console.log(`div${index}: ${this.isvalid}`);
        });
    }

    function ValidateTabDocuments() {
        var RVF = true;
        var listeDocumentsRequis = $('.GridView_Documents_RFVC');
        $(listeDocumentsRequis).each(function (index, value) {
            var v = this.isvalid;
            console.log(`div${index}: ${this.isvalid}`);
            if (v == false) { RVF = false; }
        });
        return (RVF);
    }
</script>


