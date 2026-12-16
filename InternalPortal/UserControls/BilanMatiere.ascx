<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="BilanMatiere.ascx.cs" Inherits="InternalPortal.UserControls.BilanMatiere" %>
<asp:UpdatePanel ID="UpdatePanel_BilanMatiere" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <div class="row">
             <div class="col-md-1"></div>
            <div class="col-md-10">
                <div class="row">
                    <div class="col-md-6">
                        <asp:DropDownList runat="server" ID="DropDownList_Year" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_Year_SelectedIndexChanged" placeholder="Années" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                </div>
            </div>
        </div>
        <br />
        <div class="row" id="div_ImportersAndExportersOfPlasticBags" runat="server" visible="false">
            <div class="col-md-1"></div>
            <div class="col-md-10">
                <asp:GridView ID="GridView_ImportersAndExportersOfPlasticBags" ShowHeaderWhenEmpty="True" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information à afficher" EmptyDataRowStyle-HorizontalAlign="Center"
                    CssClass="table table-striped table-bordered table-advance table-hover">
                    <Columns>
                        <asp:BoundField DataField="Name" HeaderText="Bilan" />
                        <asp:BoundField DataField="CalculatedValue" HeaderText="Valeur calculée" />
                    </Columns>
                    <EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>
                </asp:GridView>
            </div>
        </div>

        <br />
        <div class="row" id="div_PlasticsRecyclers" runat="server" visible="false">
            <div class="col-md-1"></div>
            <div class="col-md-10">
                <asp:GridView ID="GridView_PlasticsRecyclers" ShowHeaderWhenEmpty="True" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information à afficher" EmptyDataRowStyle-HorizontalAlign="Center"
                    CssClass="table table-striped table-bordered table-advance table-hover">
                    <Columns>
                        <asp:BoundField DataField="Name" HeaderText="Bilan" />
                        <asp:BoundField DataField="CalculatedValue" HeaderText="Valeur calculée" />
                    </Columns>
                    <EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>
                </asp:GridView>
            </div>
        </div>

        <br />
        <div class="row" id="div_RawMaterialTransformers" runat="server" visible="false">
            <div class="col-md-1"></div>
            <div class="col-md-10">
                <asp:GridView ID="GridView_RawMaterialTransformers" ShowHeaderWhenEmpty="True" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information à afficher" EmptyDataRowStyle-HorizontalAlign="Center"
                    CssClass="table table-striped table-bordered table-advance table-hover">
                    <Columns>
                        <asp:BoundField DataField="Name" HeaderText="Bilan" />
                        <asp:BoundField DataField="CalculatedValue" HeaderText="Valeur calculée" />
                    </Columns>
                    <EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>
                </asp:GridView>
            </div>
        </div>

        <br />
        <div class="row" id="div_RawMaterialDistributors" runat="server" visible="true">
            <div class="col-md-1"></div>
            <div class="col-md-10">
                <asp:GridView ID="GridView_RawMaterialDistributors" ShowHeaderWhenEmpty="True" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information à afficher" EmptyDataRowStyle-HorizontalAlign="Center"
                    CssClass="table table-striped table-bordered table-advance table-hover">
                    <Columns>
                        <asp:BoundField DataField="Name" HeaderText="Bilan" />
                        <asp:BoundField DataField="CalculatedValue" HeaderText="Valeur calculée" />
                    </Columns>
                    <EmptyDataRowStyle HorizontalAlign="Center"></EmptyDataRowStyle>
                </asp:GridView>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
