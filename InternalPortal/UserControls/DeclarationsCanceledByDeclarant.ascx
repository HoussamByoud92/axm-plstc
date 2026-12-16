<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DeclarationsCanceledByDeclarant.ascx.cs" Inherits="InternalPortal.UserControls.DeclarationsCanceledByDeclarant" %>
<asp:GridView runat="server" ID="GridView_Declarations" PageSize="5" OnPageIndexChanging="GridView_Declarations_PageIndexChanging" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher" EmptyDataRowStyle-HorizontalAlign="Center"
    CssClass="table table-striped table-bordered table-advance table-hover" BackColor="White" DataKeyNames="CodeOperator" AllowPaging="true" OnRowCommand="GridView_Declarations_RowCommand" OnRowDataBound="GridView_Declarations_RowDataBound">
    <Columns>
        <asp:TemplateField HeaderStyle-Width="12px">
            <ItemTemplate>
                <asp:ImageButton ID="ImageButton_Visits" runat="server" OnClick="ImageButton_Visits_Click" ImageUrl="~/images/plus.gif" CommandArgument="Show" />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Type déclaration">
            <ItemTemplate>
                <%#Eval("TypeOperatorName") %>
            </ItemTemplate>
        </asp:TemplateField>
         <asp:BoundField DataField="AbbreviationCompanyName" HeaderText="La société" />
        <asp:BoundField DataField="CreatedDate" HeaderText="Date de déclaration"  DataFormatString="{0:dd/MM/yyyy HH:mm}"/>
        <asp:BoundField DataField="CompanyName" HeaderText="M/Mme" />
        <asp:BoundField DataField="UnifiedIdentificationNumberOfCompany" HeaderText="Numéro d'ICE" />
        <asp:BoundField DataField="CommercialRegistrationNum" HeaderText="Numéro du RC" />
        <asp:TemplateField HeaderText="Motif d'annulation" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <%#Eval("ReasonForCancellation") %> 
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Actions | إجراءات" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="116" HeaderStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:LinkButton ID="LinkButton_ConfirmCancellation" runat="server" ToolTip="Confirmer l'annulation" CssClass="btn btn-xs red" CommandName="ConfirmCancellation" CommandArgument='<%#Eval("CodeOperator") %>'>
                          <i class="glyphicon glyphicon-ok"></i> Confirmer l'annulation
                </asp:LinkButton>
                <tr visible="false" runat="server" id="trImages">
                    <td visible="false" runat="server" id="tdImages2"></td>
                    <td colspan="9" visible="false" runat="server" id="tdImages">
                        <asp:GridView ID="GridView_Visits" runat="server" CssClass="table table-striped table-bordered table-hover"
                            AutoGenerateColumns="false" EmptyDataText="Aucune visite à afficher">
                            <Columns>
                                <asp:BoundField DataField="Name" HeaderText="Agent" />
                                <asp:BoundField DataField="VisitCreatedDate" HeaderText="Date de la demande"  DataFormatString="{0:dd/MM/yyyy HH:mm}"/>
                                <asp:BoundField DataField="ArabicName" HeaderText="Délégation" />
                                <asp:TemplateField HeaderText="Statut" ItemStyle-CssClass="success">
                                    <ItemTemplate>
                                        <%#Eval("VisitStepName") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <PagerStyle CssClass="pagination-ys" />
</asp:GridView>
