<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DemandeHistoryForLocalPurchaseAuthorization.ascx.cs" Inherits="InternalPortal.UserControls.DemandeHistoryForLocalPurchaseAuthorization" %>
<div>
    <div class="row">
        <div class="col-md-1"></div>
        <div class="col-md-10">
            <h4>Traitement de la déclaration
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
                        <asp:GridView ID="GridView_History" runat="server" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher"
                            CssClass="table table-striped table-bordered table-advance table-hover" EmptyDataRowStyle-HorizontalAlign="Center">
                            <Columns>
                                <asp:BoundField DataField="UserName" HeaderText="Utilisateur"></asp:BoundField>
                                <asp:BoundField DataField="OldUIStatusName" HeaderText="Ancien Statut"></asp:BoundField>
                                <asp:BoundField DataField="NewUIStatusName" HeaderText="Nouveau Statut"></asp:BoundField>
                                <asp:BoundField DataField="Comment" HeaderText="Suggestion/Commentaire"></asp:BoundField>
                                <asp:BoundField DataField="Time" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy HH:mm}" ></asp:BoundField>
                            </Columns>
                            <PagerStyle CssClass="pagination-ys" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
<div>
    <div class="row">
        <div class="col-md-1"></div>
        <div class="col-md-10">
            <h4>Traitement des visites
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
                        <asp:GridView ID="GridView_VisitsHistory" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher"
                            CssClass="table table-striped table-bordered table-advance table-hover" EmptyDataRowStyle-HorizontalAlign="Center">
                            <Columns>
                                <%--<asp:BoundField DataField="Delegation" HeaderText="Délégation"></asp:BoundField>--%>
                                <asp:BoundField DataField="UserName" HeaderText="Utilisateur"></asp:BoundField>
                                <asp:BoundField DataField="OldUIStatusName" HeaderText="Ancien Statut"></asp:BoundField>
                                <asp:BoundField DataField="NewUIStatusName" HeaderText="Nouveau Statut"></asp:BoundField>
                                <asp:BoundField DataField="Comment" HeaderText="Suggestion/Commentaire"></asp:BoundField>
                                <asp:BoundField DataField="Time" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy HH:mm}"></asp:BoundField>
                            </Columns>
                            <PagerStyle CssClass="pagination-ys" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
       <div class="row">
        <div class="col-md-1"></div>
        <div class="col-md-10">
            <h4>Traitement des réunions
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
                        <asp:GridView ID="GridView_MeetingsHistory" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher"
                            CssClass="table table-striped table-bordered table-advance table-hover" EmptyDataRowStyle-HorizontalAlign="Center">
                            <Columns>
                                <asp:BoundField DataField="UserName" HeaderText="Utilisateur"></asp:BoundField>
                                <asp:BoundField DataField="OldUIStatusName" HeaderText="Ancien Statut"></asp:BoundField>
                                <asp:BoundField DataField="NewUIStatusName" HeaderText="Nouveau Statut"></asp:BoundField>
                                <asp:BoundField DataField="Comment" HeaderText="Suggestion/Commentaire"></asp:BoundField>
                                <asp:BoundField DataField="Time" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy HH:mm}"></asp:BoundField>
                            </Columns>
                            <PagerStyle CssClass="pagination-ys" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
