<h3 class="block">Remplir les informations concernant les ascendants</h3>
                                        <asp:UpdatePanel runat="server">
                                            <ContentTemplate>
                                                <div class="table-responsive">
                                                    <asp:GridView ID="GridView_Parents" runat="server" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher"
                                                        CssClass="table table-striped table-bordered table-hover" DataKeyNames="Id" OnRowCommand="GridView_Parents_RowCommand">
                                                        <Columns>
                                                            <asp:BoundField DataField="FirstName" HeaderText="Prénom" />
                                                            <asp:BoundField DataField="LAstName" HeaderText="Nom" />
                                                            <asp:BoundField DataField="CIN" HeaderText="CIN" />
                                                            <asp:TemplateField HeaderText="Vivant">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox runat="server" Checked='<%# (bool) Eval("IsAlive") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Lien">
                                                                <ItemTemplate>
                                                                    <label>
                                                                        <%# ((bool)(Eval("IsFather"))) ? "Père" : "Mère" %>
                                                                    </label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Actions">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton runat="server" CssClass="btn btn-xs blue" CommandArgument='<%# Eval("Id")%>' CommandName="UpdateParent" CausesValidation="false" placeholder="Modifier"><i class="fa fa-edit"></i></asp:LinkButton>
                                                                    <asp:LinkButton runat="server" CssClass="btn btn-xs red" CommandArgument='<%# Eval("Id")%>' CommandName="DelateParent" placeholder="Supprimer"
                                                                        OnClientClick="return confirm('Êtes-vous sûr de vouloir supprimer?');">
                                                                    <i class="fa fa-times"></i></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                        <PagerStyle CssClass="pagination-ys" />
                                                    </asp:GridView>
                                                    <asp:LinkButton ID="LinkButton_NewParent" runat="server" CssClass="btn btn-sm default" CausesValidation="false" OnClick="LinkButton_NewParent_Click">
                                                     <i class="fa fa-plus"></i> Nouvelle
                                                    </asp:LinkButton>
                                                </div>
                                                <div id="PrentsModal" class="modal" tabindex="-1" role="dialog" aria-hidden="true">
                                                    <div class="modal-dialog modal-lg">
                                                        <div class="modal-content">
                                                            <div class="modal-header">
                                                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                                                <h4 class="modal-title">Parent</h4>
                                                            </div>
                                                            <div class="modal-body" style="height: 60%">
                                                                <div class="row">
                                                                    <div class="col-md-12">
                                                                        <div class="form-group">
                                                                            <div class="col-md-1"></div>
                                                                            <label class="control-label col-md-2">Nom</label>
                                                                            <div class="col-md-3">
                                                                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="TextBox_ParentLastName" Display="Dynamic" ValidationGroup="SaveParent">
                                                                                   <i class="fa fa-exclamation-triangle"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:TextBox ID="TextBox_ParentLastName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                            </div>
                                                                            <div class="col-md-3">
                                                                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ControlToValidate="TextBox_ArabicParentLastName" Display="Dynamic" ValidationGroup="SaveParent">
                                                                                   <i class="fa fa-exclamation-triangle"></i>
                                                                                </asp:RequiredFieldValidator>
                                                                                <asp:TextBox ID="TextBox_ArabicParentLastName" runat="server" CssClass="form-control rtl"></asp:TextBox>
                                                                            </div>
                                                                            <label class="control-label col-md-2" style="text-align: left">النسب</label>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="row">
                                                                    <div class="col-md-12">
                                                                        <div class="form-group">
                                                                            <div class="col-md-1"></div>
                                                                            <label class="control-label col-md-2">Prénom</label>
                                                                            <div class="col-md-3">
                                                                                <asp:TextBox ID="TextBox_ParentFirstName" runat="server" CssClass="form-control"></asp:TextBox>
                                                                            </div>
                                                                            <div class="col-md-3">
                                                                                <asp:TextBox ID="TextBox_ArabicParentFirstName" runat="server" CssClass="form-control rtl"></asp:TextBox>
                                                                            </div>
                                                                            <label class="control-label col-md-2" style="text-align: left">الإسم</label>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="row">
                                                                    <div class="col-md-12">
                                                                        <div class="form-group">
                                                                            <div class="col-md-1"></div>
                                                                            <label class="control-label col-md-2">CIN</label>
                                                                            <div class="col-md-6">
                                                                                <asp:TextBox runat="server" ID="TextBox_ParentCIN" CssClass="form-control"></asp:TextBox>
                                                                            </div>
                                                                            <label class="control-label col-md-2" style="text-align: left">بطاقة التعريف الوطنية</label>
                                                                            <div class="col-md-2"></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="row">
                                                                    <div class="col-md-12">
                                                                        <div class="form-group">
                                                                            <div class="col-md-1"></div>
                                                                            <label class="control-label col-md-2">Lien</label>
                                                                            <div class="col-md-6">
                                                                                <asp:DropDownList ID="DropDownList_ParentalLink" runat="server" CssClass="form-control" AppendDataBoundItems="true">
                                                                                    <asp:ListItem Value="-1" Selected="True">Selectionner - اختر</asp:ListItem>
                                                                                    <asp:ListItem Value="father">Père</asp:ListItem>
                                                                                    <asp:ListItem Value="mother">Mère</asp:ListItem>
                                                                                </asp:DropDownList>
                                                                            </div>
                                                                            <label class="control-label col-md-2" style="text-align: left">الرابط</label>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="row">
                                                                    <div class="col-md-12">
                                                                        <div class="form-group">
                                                                            <div class="col-md-1"></div>
                                                                            <label class="control-label col-md-2">Etat</label>
                                                                            <div class="col-md-6">
                                                                                <asp:DropDownList ID="DropDownList_ParentStatus" runat="server" CssClass="form-control" AppendDataBoundItems="true">
                                                                                    <asp:ListItem Value="-1" Selected="True">Selectionner - اختر</asp:ListItem>
                                                                                    <asp:ListItem Value="alive">Vivant - على قيد الحياة</asp:ListItem>
                                                                                    <asp:ListItem Value="dead">Décédé - متوفي</asp:ListItem>
                                                                                </asp:DropDownList>
                                                                            </div>
                                                                            <label class="control-label col-md-2" style="text-align: left">الحالة</label>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <asp:HiddenField runat="server" ID="HiddenField_CodeParentEdited" />
                                                            <div class="modal-footer">
                                                                <asp:Button ID="Button_SaveParent" runat="server" Text="Sauvegarder" CssClass="btn blue" ValidationGroup="SaveAction" OnClick="Button_SaveParent_Click" />
                                                                <asp:Button ID="Button_EditParent" runat="server" Text="Modifier" CssClass="btn blue" ValidationGroup="SaveAction" OnClick="Button_EditParent_Click" />
                                                                <button type="button" class="btn default" data-dismiss="modal">Fermer</button>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>