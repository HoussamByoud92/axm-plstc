<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Activities.ascx.cs" Inherits="InternalPortal.UserControls.Activities" %>
<div class="tabbable-custom nav-justified" id="div_activitiesTabs" runat="server" visible="false">
    <ul class="nav nav-tabs nav-justified">
        <li id="li3" class="active" runat="server">
            <a href="#tab_1_1_2_Activity_Current" data-toggle="tab">Activité</a>
        </li>
        <li id="li4" runat="server">
            <a href="#tab_1_1_2_Activity_Compare" data-toggle="tab">Activité avant modification</a>
        </li>
    </ul>
    <div class="tab-content">
        <div class="tab-pane active" id="tab_1_1_2_Activity_Current">
            <div class="horizontal-form">
                <div class="form-body">
                    <asp:PlaceHolder ID="PlaceHolder_ActivityCurrent" runat="server">
                        <div class="row">
                            <div class="col-md-1"></div>
                            <div class="col-md-5">
                                <div class="form-group">
                                    <label class="control-label">Activité déclarée</label>
                                   <asp:TextBox ID="TextBox_PrimaryActivityOfCompanyCurrent" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>
                          
                                    </div>
                            </div>
                            <div class="col-md-5">
                                <div class="form-group">
                                    <label class="control-label">Activité exercée de la société</label>
                                    <asp:TextBox ID="TextBox_SecondaryActivityOfCompanyCurrent" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div id="div_specificActivity_ImporterExporter_Current" runat="server" visible="false">
                            <asp:UpdatePanel ID="UpdatePanel_ImporterActivity_Current" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div runat="server" id="div_ImporterActivity_Current" visible="false">
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span>Importation des sacs industriels</span>
                                                </h4>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <asp:GridView ID="GridView_ImporterActivity_Current" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID">
                                                                <Columns>
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Type et désignation des sacs industriels importés" DataField="BagType.Name" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Utilisation" DataField="Usage.Name" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <br />

                                                    <br />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:UpdatePanel ID="UpdatePanel_ExportActivity_Current" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div runat="server" id="div_ExporterActivity_Current" visible="false">
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span>Exportation des sacs industriels</span>
                                                </h4>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <asp:GridView ID="GridView_ExporterActivity_Current" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID">
                                                                <Columns>
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Type et désignation des sacs industriels exportés" DataField="BagType.Name" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Utilisation" DataField="SourceSupplyOfPBag.Name" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <br />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <div id="div_specificActivityPlasticRecycler_Current" runat="server" visible="false">
                            <asp:UpdatePanel ID="UpdatePanel_MechanismHangar_Current" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span>Parc machines</span>
                                                </h4>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <asp:GridView ID="GridView_MechanismHangar_Current" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id">
                                                                <Columns>
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Activité de la machine" DataField="MechanismActivity.Name" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="N° de série" DataField="SerialNumber" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Capacité journalière (en tonnes)" DataField="DailyProductionCapacity__tons_" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <br />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:UpdatePanel ID="UpdatePanel_ManufacturedProduct_Current" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span>Produits fabriqués</span>
                                                </h4>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <asp:GridView ID="GridView_ManufacturedProduct_Current" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID">
                                                                <Columns>
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Produit" DataField="Product.Name" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Description du produit fabriqué" DataField="Description" />
                                                                    <asp:TemplateField HeaderStyle-CssClass="hidden-xs" HeaderText="Type de matière utilisée" HeaderStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                                                <ItemTemplate>[ <%# Eval("Name") %> ]</ItemTemplate>
                                                                            </asp:Repeater>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <br />
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <div id="div_specificActivityPlasticTransformer_Current" runat="server" visible="false">
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span>Parc machines</span>
                                                </h4>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <asp:GridView ID="GridView_MechanismHangar_Transformer_Current" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id">
                                                                <Columns>
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Activité de la machine" DataField="MechanismActivity.Name" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="N° de série" DataField="SerialNumber" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Capacité journalière (en tonnes)" DataField="DailyProductionCapacity__tons_" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <br />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span>Produits fabriqués</span>
                                                </h4>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <asp:GridView ID="GridView_ManufacturedProduct_Transformer_Current" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID">
                                                                <Columns>
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Produit" DataField="Product.Name" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Description du produit fabriqué" DataField="Description" />
                                                                    <asp:TemplateField HeaderStyle-CssClass="hidden-xs" HeaderText="Type de matière utilisée" HeaderStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                                                <ItemTemplate>[ <%# Eval("Name") %> ]</ItemTemplate>
                                                                            </asp:Repeater>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <br />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                    </asp:PlaceHolder>
                </div>
            </div>
        </div>
        <div class="tab-pane" id="tab_1_1_2_Activity_Compare">
            <div class="horizontal-form">
                <div class="form-body">
                    <asp:PlaceHolder ID="PlaceHolder_ActivityCompare" runat="server">
                        <div class="row">
                            <div class="col-md-1"></div>
                            <div class="col-md-5">
                                <div class="form-group">
                                    <label class="control-label">Activité déclarée</label>
                                    <asp:TextBox ID="TextBox_PrimaryActivityOfCompanyCompare" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-5">
                                <div class="form-group">
                                    <label class="control-label">Activité exercée de la société </label>
                                    <asp:TextBox ID="TextBox_SecondaryActivityOfCompanyCompare" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div id="div_specificActivity_ImporterExporter_Compare" runat="server" visible="false">
                            <asp:UpdatePanel ID="UpdatePanel_ImporterActivity_Compare" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div runat="server" id="div_ImporterActivity_Compare" visible="false">
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span>Importation des sacs industriels</span>
                                                </h4>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <asp:GridView ID="GridView_ImporterActivity_Compare" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID">
                                                                <Columns>
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Type et désignation des sacs industriels importés" DataField="BagType.Name" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Utilisation" DataField="Usage.Name" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <br />

                                                    <br />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:UpdatePanel ID="UpdatePanel_ExportActivity_Compare" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div runat="server" id="div_ExporterActivity_Compare" visible="false">
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span>Exportation des sacs industriels</span>
                                                </h4>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <asp:GridView ID="GridView_ExporterActivity_Compare" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID">
                                                                <Columns>
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Type et désignation des sacs industriels exportés" DataField="BagType.Name" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Utilisation" DataField="SourceSupplyOfPBag.Name" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <br />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <div id="div_specificActivityPlasticRecycler_Compare" runat="server" visible="false">
                            <asp:UpdatePanel ID="UpdatePanel_MechanismHangar_Compare" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span>Parc machines</span>
                                                </h4>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <asp:GridView ID="GridView_MechanismHangar_Compare" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id">
                                                                <Columns>
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Activité de la machine" DataField="MechanismActivity.Name" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="N° de série" DataField="SerialNumber" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Capacité journalière (en tonnes)" DataField="DailyProductionCapacity__tons_" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <br />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:UpdatePanel ID="UpdatePanel_ManufacturedProduct_Compare" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span>Produits fabriqués</span>
                                                </h4>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <asp:GridView ID="GridView_ManufacturedProduct_Compare" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID">
                                                                <Columns>
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Produit" DataField="Product.Name" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Description du produit fabriqué" DataField="Description" />
                                                                    <asp:TemplateField HeaderStyle-CssClass="hidden-xs" HeaderText="Type de matière utilisée" HeaderStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                                                <ItemTemplate>[ <%# Eval("Name") %> ]</ItemTemplate>
                                                                            </asp:Repeater>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <br />
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <div id="div_specificActivityPlasticTransformer_Compare" runat="server" visible="false">
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span>Parc machines</span>
                                                </h4>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <asp:GridView ID="GridView_MechanismHangar_Transformer_Compare" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id">
                                                                <Columns>
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Activité de la machine" DataField="MechanismActivity.Name" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="N° de série" DataField="SerialNumber" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Capacité journalière (en tonnes)" DataField="DailyProductionCapacity__tons_" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <br />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span>Produits fabriqués</span>
                                                </h4>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-1"></div>
                                                        <div class="col-md-10">
                                                            <asp:GridView ID="GridView_ManufacturedProduct_Transformer_Compare" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID">
                                                                <Columns>
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Produit" DataField="Product.Name" />
                                                                    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Description du produit fabriqué" DataField="Description" />
                                                                    <asp:TemplateField HeaderStyle-CssClass="hidden-xs" HeaderText="Type de matière utilisée" HeaderStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                                                <ItemTemplate>[ <%# Eval("Name") %> ]</ItemTemplate>
                                                                            </asp:Repeater>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <br />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                    </asp:PlaceHolder>
                </div>
            </div>
        </div>
    </div>
</div>



<div class="row" id="div_activities" runat="server">
    <div class="col-md-1"></div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Activité déclarée</label>
          <%--  <asp:TextBox ID="TextBox_PrimaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>--%>
             <asp:CheckBoxList runat="server" RepeatColumns="2" RepeatDirection="Vertical" ID="CheckBoxList_ActivitesDeclarantes"></asp:CheckBoxList>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Activité exercée de la société </label>
            <asp:TextBox ID="TextBox_SecondaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
</div>
<div id="div_specificActivity_ImporterExporter" runat="server" visible="false">
    <asp:UpdatePanel ID="UpdatePanel_ImporterActivityOnly" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div runat="server" id="div_ImporterActivity" visible="false">
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <h4>
                            <span>Importation des sacs industriels</span>
                        </h4>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                            <br />
                            <div class="row">
                                <div class="col-md-1"></div>
                                <div class="col-md-10">
                                    <asp:GridView ID="GridView_ImporterActivity" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                        CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID">
                                        <Columns>
                                            <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Type et désignation des sacs industriels importés" DataField="BagType.Name" />
                                            <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Utilisation" DataField="Usage.Name" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <br />

                            <br />
                        </div>
                    </div>
                </div>
            </div>
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdatePanel ID="UpdatePanel_ExporterActivityOnly" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div runat="server" id="div_ExporterActivity" visible="false">
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <h4>
                            <span>Exportation des sacs industriels</span>
                        </h4>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                            <br />
                            <div class="row">
                                <div class="col-md-1"></div>
                                <div class="col-md-10">
                                    <asp:GridView ID="GridView_ExporterActivity" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                        CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID">
                                        <Columns>
                                            <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Type et désignation des sacs industriels exportés" DataField="BagType.Name" />
                                        <%--    <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Utilisation" DataField="SourceSupplyOfPBag.Name" /> youssef 25042024 --%>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <br />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>
<div id="div_specificActivityPlasticRecycler" runat="server" visible="false">
    <asp:UpdatePanel ID="UpdatePanel_MechanismHangar" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div>
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <h4>
                            <span>Parc machines</span>
                        </h4>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                            <br />
                            <div class="row">
                                <div class="col-md-1"></div>
                                <div class="col-md-10">
                                    <asp:GridView ID="GridView_MechanismHangar" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                        CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id">
                                        <Columns>
                                            <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Activité de la machine" DataField="MechanismActivity.Name" />
                                            <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="N° de série" DataField="SerialNumber" />
                                            <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Capacité journalière (en tonnes)" DataField="DailyProductionCapacity__tons_" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <br />
                        </div>
                    </div>
                </div>
            </div>
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdatePanel ID="UpdatePanel_ManufacturedProduct" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div>
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <h4>
                            <span>Produits fabriqués</span>
                        </h4>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                            <br />
                            <div class="row">
                                <div class="col-md-1"></div>
                                <div class="col-md-10">
                                    <asp:GridView ID="GridView_ManufacturedProduct" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                        CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID">
                                        <Columns>
                                            <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Produit" DataField="Product.Name" />
                                            <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Description du produit fabriqué" DataField="Description" />
                                            <asp:TemplateField HeaderStyle-CssClass="hidden-xs" HeaderText="Type de matière utilisée" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                        <ItemTemplate>[ <%# Eval("Name") %> ]</ItemTemplate>
                                                    </asp:Repeater>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <br />
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>
<div id="div_specificActivityPlasticTransformer" runat="server" visible="false">
    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div>
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <h4>
                            <span>Parc machines</span>
                        </h4>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                            <br />
                            <div class="row">
                                <div class="col-md-1"></div>
                                <div class="col-md-10">
                                    <asp:GridView ID="GridView_MechanismHangar_Transformer" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                        CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id">
                                        <Columns>
                                            <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Activité de la machine" DataField="MechanismActivity.Name" />
                                            <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="N° de série" DataField="SerialNumber" />
                                            <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Capacité journalière (en tonnes)" DataField="DailyProductionCapacity__tons_" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <br />
                        </div>
                    </div>
                </div>
            </div>
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div>
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <h4>
                            <span>Produits fabriqués</span>
                        </h4>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                            <br />
                            <div class="row">
                                <div class="col-md-1"></div>
                                <div class="col-md-10">
                                    <asp:GridView ID="GridView_ManufacturedProduct_Transformer" runat="server" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataText="Aucune information ajouté"
                                        CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID">
                                        <Columns>
                                            <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Produit" DataField="Product.Name" />
                                            <asp:BoundField HeaderStyle-CssClass="hidden-xs" HeaderStyle-HorizontalAlign="Center" HeaderText="Description du produit fabriqué" DataField="Description" />
                                            <asp:TemplateField HeaderStyle-CssClass="hidden-xs" HeaderText="Type de matière utilisée" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                        <ItemTemplate>[ <%# Eval("Name") %> ]</ItemTemplate>
                                                    </asp:Repeater>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <br />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>
