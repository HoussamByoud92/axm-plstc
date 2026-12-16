<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ActivitiesDeclarationsToValidate.ascx.cs" Inherits="InternalPortal.UserControls.ActivitiesDeclarationsToValidate" %>
<div class="note note-info" style="background-color: #d9eaf445;">
    <div class="row">
        <div class="col-md-12">
            <div class="row">
                <div class="col-md-6">
                    <asp:TextBox runat="server" ID="TextBox_KeyWord" OnTextChanged="TextBox_KeyWord_TextChanged" AutoPostBack="true" placeholder="Mot clé : Nom société, propriétaire, RC, ICE" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-md-5">
                    <div class="input-group input-large date-picker input-daterange" lang="fr" data-date="10/11/2012" data-date-format="dd/mm/yyyy">
                        <asp:TextBox runat="server" ID="TextBox_FirstDate" CssClass="form-control" ToolTip="Créée après" placeholder="Aprés"></asp:TextBox>
                        <span class="input-group-addon">à</span>
                        <asp:TextBox runat="server" ID="TextBox_EndDate" CssClass="form-control" ToolTip="Créée avant" placeholder="Avant"></asp:TextBox>
                    </div>
                </div>
                <div class="clearfix">
                    <asp:LinkButton ID="LinkButton_Search" runat="server" OnClick="LinkButton_Search_Click" ToolTip="Rechercher" CssClass="btn btn-icon-only grey-cascade">
                         <i class="fa fa-search"></i>
                    </asp:LinkButton>
                    <asp:LinkButton ID="LinkButton_Refresh" runat="server" OnClick="LinkButton_Refresh_Click" ToolTip="Rafraîchir" CssClass="btn btn-icon-only default">
                         <i class="fa fa-refresh"></i>
                    </asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
</div>
<br />
<asp:GridView runat="server" ID="GridView_Declarations" PageSize="5" OnPageIndexChanging="GridView_Declarations_PageIndexChanging" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher" EmptyDataRowStyle-HorizontalAlign="Center"
    CssClass="table table-striped table-bordered table-advance table-hover" BackColor="White" DataKeyNames="CodeOperator" AllowPaging="true" OnRowDataBound="GridView_Declarations_RowDataBound">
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
        <asp:BoundField DataField="CreatedDate" HeaderText="Date de déclaration"  DataFormatString="{0:dd/MM/yyyy HH:mm}" />
        <asp:BoundField DataField="CompanyName" HeaderText="M/Mme" />
        <asp:BoundField DataField="UnifiedIdentificationNumberOfCompany" HeaderText="Numéro d'ICE" />
        <asp:BoundField DataField="CommercialRegistrationNum" HeaderText="Numéro du RC" />
        <asp:TemplateField HeaderText="Statut" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <span class="label label-sm label-success"><%#Eval("StepName") %> </span>
                <tr visible="false" runat="server" id="trImages">
                    <td visible="false" runat="server" id="tdImages2"></td>
                    <td colspan="9" visible="false" runat="server" id="tdImages">
                        <asp:GridView ID="GridView_Visits" runat="server" CssClass="table table-striped table-bordered table-hover"
                            AutoGenerateColumns="false" EmptyDataText="Aucune visite à afficher">
                            <Columns>
                                <asp:BoundField DataField="Name" HeaderText="Agent" />
                                <asp:BoundField DataField="VisitCreatedDate" HeaderText="Date de la demande" />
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

