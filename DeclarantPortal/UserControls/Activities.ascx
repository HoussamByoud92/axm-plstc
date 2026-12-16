<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Activities.ascx.cs" Inherits="DeclarantPortal.UserControls.Activities" %>
<div class="tabbable-custom nav-justified" id="div_activitiesTabs" runat="server" visible="false">
    <ul class="nav nav-tabs nav-justified">
        <li id="li3" class="active" runat="server">
            <a href="#tab_1_1_2_Activity_Current" data-toggle="tab"><asp:Literal ID="Literal" runat="server" Text="Activité | النشاط" meta:resourcekey="LiteralResource1"></asp:Literal></a>
        </li>
        <li id="li4" runat="server">
            <a href="#tab_1_1_2_Activity_Compare" data-toggle="tab"><asp:Literal ID="Literal1" runat="server" Text="Activité avant modification | النشاط قبل التعديل" meta:resourcekey="Literal1Resource1"></asp:Literal></a>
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
                                    <label class="control-label"><asp:Literal ID="Literal5" runat="server" Text="Activité déclarée | النشاط المعلن" meta:resourcekey="Literal5Resource1"></asp:Literal></label>
                                    <asp:TextBox ID="TextBox_PrimaryActivityOfCompanyCurrent" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_PrimaryActivityOfCompanyCurrentResource1"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-5">
                                <div class="form-group">
                                    <label class="control-label"><asp:Literal ID="Literal2" runat="server" Text="Activité exercée de la société | نشاط الشركة" meta:resourcekey="Literal2Resource1"></asp:Literal></label>
                                    <asp:TextBox ID="TextBox_SecondaryActivityOfCompanyCurrent" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_SecondaryActivityOfCompanyCurrentResource1"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div id="div_specificActivity_ImporterExporter_Current" runat="server" visible="false">
                            <asp:UpdatePanel ID="UpdatePanel_ImporterActivity_Current" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div runat="server" id="div_ImporterActivity_Current" visible="False">
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span><asp:Literal ID="Literal3" runat="server" Text="Importation des sacs industriels | استيراد الأكياس الصناعية" meta:resourcekey="Literal3Resource1"></asp:Literal></span>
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
                                                            <asp:GridView ID="GridView_ImporterActivity_Current" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" meta:resourcekey="GridView_ImporterActivity_CurrentResource1">
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Type et désignation des sacs industriels importés | نوع وتسمية الأكياس الصناعية المستوردة" DataField="BagType.Name" meta:resourcekey="BoundFieldResource1"  HeaderStyle-CssClass="text-center">
                                                                  
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="Utilisation | الاستعمال" DataField="Usage.Name" meta:resourcekey="BoundFieldResource2"  HeaderStyle-CssClass="text-center">
                                                                    
                                                                    </asp:BoundField>
                                                                </Columns>
                                                                <EmptyDataRowStyle HorizontalAlign="Center" />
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
                                    <div runat="server" id="div_ExporterActivity_Current" visible="False">
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span><asp:Literal ID="Literal4" runat="server" Text="Exportation des sacs industriels | تصدير الأكياس الصناعية" meta:resourcekey="Literal4Resource1"></asp:Literal></span>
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
                                                            <asp:GridView ID="GridView_ExporterActivity_Current" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" meta:resourcekey="GridView_ExporterActivity_CurrentResource1">
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Type et désignation des sacs industriels exportés | نوع وتسمية الأكياس الصناعية المصدرة" DataField="BagType.Name" meta:resourcekey="BoundFieldResource3" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="Utilisation | الاستعمال" DataField="SourceSupplyOfPBag.Name" meta:resourcekey="BoundFieldResource4" >
                                                                    
                                                                    </asp:BoundField>
                                                                </Columns>
                                                                <EmptyDataRowStyle HorizontalAlign="Center" />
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
                                                    <span><asp:Literal ID="Literal6" runat="server" Text="Parc machines | الالة" meta:resourcekey="Literal6Resource1"></asp:Literal></span>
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
                                                            <asp:GridView ID="GridView_MechanismHangar_Current" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" meta:resourcekey="GridView_MechanismHangar_CurrentResource1">
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Activité de la machine |  نشاط الآلة" DataField="MechanismActivity.Name" meta:resourcekey="BoundFieldResource5" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="N° de série | رقم تسلسلي" DataField="SerialNumber" meta:resourcekey="BoundFieldResource6" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="Capacité journalière (en tonnes) | القدرة اليومية (بالأطنان) " DataField="DailyProductionCapacity__tons_" meta:resourcekey="BoundFieldResource7" >
                                                                    
                                                                    </asp:BoundField>
                                                                </Columns>
                                                                <EmptyDataRowStyle HorizontalAlign="Center" />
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
                                                    <span><asp:Literal ID="Literal7" runat="server" Text="Produits fabriqués | منتجات مصنعة" meta:resourcekey="Literal7Resource1"></asp:Literal></span>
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
                                                            <asp:GridView ID="GridView_ManufacturedProduct_Current" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" meta:resourcekey="GridView_ManufacturedProduct_CurrentResource1">
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Produit |منتج" DataField="Product.Name" meta:resourcekey="BoundFieldResource8" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="Description du produit fabriqué | وصف المنتج المصنع" DataField="Description" meta:resourcekey="BoundFieldResource9" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:TemplateField HeaderText="Type de matière utilisée | نوع المادة المستخدمة" meta:resourcekey="TemplateFieldResource1">
                                                                        <ItemTemplate>
                                                                            <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                                                <ItemTemplate>[ <%# Eval("Name") %> ]</ItemTemplate>
                                                                            </asp:Repeater>
                                                                        </ItemTemplate>
                                                                        
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <EmptyDataRowStyle HorizontalAlign="Center" />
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
                                                    <span><asp:Literal ID="Literal8" runat="server" Text="Parc machines | الالة" meta:resourcekey="Literal8Resource1"></asp:Literal></span>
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
                                                            <asp:GridView ID="GridView_MechanismHangar_Transformer_Current" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" meta:resourcekey="GridView_MechanismHangar_Transformer_CurrentResource1">
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Activité de la machine |  نشاط الآلة" DataField="MechanismActivity.Name" meta:resourcekey="BoundFieldResource10" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="N° de série | رقم تسلسلي" DataField="SerialNumber" meta:resourcekey="BoundFieldResource11" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="Capacité journalière (en tonnes) | القدرة اليومية (بالأطنان) " DataField="DailyProductionCapacity__tons_" meta:resourcekey="BoundFieldResource12" >
                                                                    
                                                                    </asp:BoundField>
                                                                </Columns>
                                                                <EmptyDataRowStyle HorizontalAlign="Center" />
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
                                                    <span><asp:Literal ID="Literal9" runat="server" Text="Produits fabriqués | منتجات مصنعة" meta:resourcekey="Literal9Resource1"></asp:Literal></span>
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
                                                            <asp:GridView ID="GridView_ManufacturedProduct_Transformer_Current" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" meta:resourcekey="GridView_ManufacturedProduct_Transformer_CurrentResource1">
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Produit |منتج" DataField="Product.Name" meta:resourcekey="BoundFieldResource13" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="Description du produit fabriqué | وصف المنتج المصنع" DataField="Description" meta:resourcekey="BoundFieldResource14" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:TemplateField HeaderText="Type de matière utilisée | نوع المادة المستخدمة" meta:resourcekey="TemplateFieldResource2">
                                                                        <ItemTemplate>
                                                                            <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                                                <ItemTemplate>[ <%# Eval("Name") %> ]</ItemTemplate>
                                                                            </asp:Repeater>
                                                                        </ItemTemplate>
                                                                        
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <EmptyDataRowStyle HorizontalAlign="Center" />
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
                                    <label class="control-label"><asp:Literal ID="Literal10" runat="server" Text="Activité déclarée | النشاط المعلن" meta:resourcekey="Literal10Resource1"></asp:Literal></label>
                                    <asp:TextBox ID="TextBox_PrimaryActivityOfCompanyCompare" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_PrimaryActivityOfCompanyCompareResource1"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-5">
                                <div class="form-group">
                                    <label class="control-label"><asp:Literal ID="Literal11" runat="server" Text="Activité exercée de la société | نشاط الشركة" meta:resourcekey="Literal11Resource1"></asp:Literal> </label>
                                    <asp:TextBox ID="TextBox_SecondaryActivityOfCompanyCompare" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_SecondaryActivityOfCompanyCompareResource1"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div id="div_specificActivity_ImporterExporter_Compare" runat="server" visible="false">
                            <asp:UpdatePanel ID="UpdatePanel_ImporterActivity_Compare" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div runat="server" id="div_ImporterActivity_Compare" visible="False">
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span><asp:Literal ID="Literal12" runat="server" Text="Importation des sacs industriels | استيراد الأكياس الصناعية" meta:resourcekey="Literal12Resource1"></asp:Literal></span>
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
                                                            <asp:GridView ID="GridView_ImporterActivity_Compare" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" meta:resourcekey="GridView_ImporterActivity_CompareResource1">
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Type et désignation des sacs industriels importés | نوع وتسمية الأكياس الصناعية المستوردة" DataField="BagType.Name" meta:resourcekey="BoundFieldResource15" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="Utilisation | الاستعمال" DataField="Usage.Name" meta:resourcekey="BoundFieldResource16" >
                                                                    
                                                                    </asp:BoundField>
                                                                </Columns>
                                                                <EmptyDataRowStyle HorizontalAlign="Center" />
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
                                    <div runat="server" id="div_ExporterActivity_Compare" visible="False">
                                        <div class="row">
                                            <div class="col-md-1"></div>
                                            <div class="col-md-10">
                                                <h4>
                                                    <span><asp:Literal ID="Literal13" runat="server" Text="Exportation des sacs industriels | تصدير الأكياس الصناعية" meta:resourcekey="Literal13Resource1"></asp:Literal></span>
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
                                                            <asp:GridView ID="GridView_ExporterActivity_Compare" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" meta:resourcekey="GridView_ExporterActivity_CompareResource1">
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Type et désignation des sacs industriels exportés | نوع وتسمية الأكياس الصناعية المصدرة" DataField="BagType.Name" meta:resourcekey="BoundFieldResource17" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="Utilisation | الاستعمال" DataField="SourceSupplyOfPBag.Name" meta:resourcekey="BoundFieldResource18" >
                                                                    
                                                                    </asp:BoundField>
                                                                </Columns>
                                                                <EmptyDataRowStyle HorizontalAlign="Center" />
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
                                                    <span><asp:Literal ID="Literal14" runat="server" Text="Parc machines | الالة" meta:resourcekey="Literal14Resource1"></asp:Literal></span>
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
                                                            <asp:GridView ID="GridView_MechanismHangar_Compare" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" meta:resourcekey="GridView_MechanismHangar_CompareResource1">
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Activité de la machine |  نشاط الآلة" DataField="MechanismActivity.Name" meta:resourcekey="BoundFieldResource19" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="N° de série | رقم تسلسلي" DataField="SerialNumber" meta:resourcekey="BoundFieldResource20" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="Capacité journalière (en tonnes) | القدرة اليومية (بالأطنان) " DataField="DailyProductionCapacity__tons_" meta:resourcekey="BoundFieldResource21" >
                                                                    
                                                                    </asp:BoundField>
                                                                </Columns>
                                                                <EmptyDataRowStyle HorizontalAlign="Center" />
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
                                                    <span><asp:Literal ID="Literal15" runat="server" Text="Produits fabriqués | منتجات مصنعة" meta:resourcekey="Literal15Resource1"></asp:Literal></span>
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
                                                            <asp:GridView ID="GridView_ManufacturedProduct_Compare" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" meta:resourcekey="GridView_ManufacturedProduct_CompareResource1">
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Produit |منتج" DataField="Product.Name" meta:resourcekey="BoundFieldResource22" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="Description du produit fabriqué | وصف المنتج المصنع" DataField="Description" meta:resourcekey="BoundFieldResource23" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:TemplateField HeaderText="Type de matière utilisée | نوع المادة المستخدمة" meta:resourcekey="TemplateFieldResource3">
                                                                        <ItemTemplate>
                                                                            <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                                                <ItemTemplate>[ <%# Eval("Name") %> ]</ItemTemplate>
                                                                            </asp:Repeater>
                                                                        </ItemTemplate>
                                                                        
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <EmptyDataRowStyle HorizontalAlign="Center" />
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
                                                    <span><asp:Literal ID="Literal16" runat="server" Text="Parc machines | الالة" meta:resourcekey="Literal16Resource1"></asp:Literal></span>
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
                                                            <asp:GridView ID="GridView_MechanismHangar_Transformer_Compare" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" meta:resourcekey="GridView_MechanismHangar_Transformer_CompareResource1">
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Activité de la machine |  نشاط الآلة" DataField="MechanismActivity.Name" meta:resourcekey="BoundFieldResource24" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="N° de série | رقم تسلسلي" DataField="SerialNumber" meta:resourcekey="BoundFieldResource25" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="Capacité journalière (en tonnes) | القدرة اليومية (بالأطنان) " DataField="DailyProductionCapacity__tons_" meta:resourcekey="BoundFieldResource26" >
                                                                    
                                                                    </asp:BoundField>
                                                                </Columns>
                                                                <EmptyDataRowStyle HorizontalAlign="Center" />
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
                                                    <span><asp:Literal ID="Literal17" runat="server" Text="Produits fabriqués | منتجات مصنعة" meta:resourcekey="Literal17Resource1"></asp:Literal></span>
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
                                                            <asp:GridView ID="GridView_ManufacturedProduct_Transformer_Compare" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" meta:resourcekey="GridView_ManufacturedProduct_Transformer_CompareResource1">
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Produit |منتج" DataField="Product.Name" meta:resourcekey="BoundFieldResource27" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="Description du produit fabriqué | وصف المنتج المصنع" DataField="Description" meta:resourcekey="BoundFieldResource28" >
                                                                    
                                                                    </asp:BoundField>
                                                                    <asp:TemplateField HeaderText="Type de matière utilisée | نوع المادة المستخدمة" meta:resourcekey="TemplateFieldResource4">
                                                                        <ItemTemplate>
                                                                            <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                                                <ItemTemplate>[ <%# Eval("Name") %> ]</ItemTemplate>
                                                                            </asp:Repeater>
                                                                        </ItemTemplate>
                                                                        
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <EmptyDataRowStyle HorizontalAlign="Center" />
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
            <label class="control-label"><asp:Literal ID="Literal18" runat="server" Text="Activité déclarée | النشاط المعلن" meta:resourcekey="Literal18Resource1"></asp:Literal></label>
            <asp:TextBox ID="TextBox_PrimaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_PrimaryActivityOfCompanyResource1"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label"><asp:Literal ID="Literal19" runat="server" Text="Activité exercée de la société | نشاط الشركة" meta:resourcekey="Literal19Resource1"></asp:Literal> </label>
            <asp:TextBox ID="TextBox_SecondaryActivityOfCompany" TextMode="MultiLine" Rows="4" runat="server" CssClass="form-control" meta:resourcekey="TextBox_SecondaryActivityOfCompanyResource1"></asp:TextBox>
        </div>
    </div>
</div>
<div id="div_specificActivity_ImporterExporter" runat="server" visible="false">
    <asp:UpdatePanel ID="UpdatePanel_ImporterActivityOnly" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div runat="server" id="div_ImporterActivity" visible="False">
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <h4>
                            <span><asp:Literal ID="Literal20" runat="server" Text="Importation des sacs industriels | استيراد الأكياس الصناعية" meta:resourcekey="Literal20Resource1"></asp:Literal></span>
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
                                    <asp:GridView ID="GridView_ImporterActivity" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                        CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" meta:resourcekey="GridView_ImporterActivityResource1">
                                        <Columns>
                                            <asp:BoundField HeaderText="Type et désignation des sacs industriels importés | نوع وتسمية الأكياس الصناعية المستوردة" DataField="BagType.Name" meta:resourcekey="BoundFieldResource29" >
                                            
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Utilisation | الاستعمال" DataField="Usage.Name" meta:resourcekey="BoundFieldResource30" >
                                            
                                            </asp:BoundField>
                                        </Columns>
                                        <EmptyDataRowStyle HorizontalAlign="Center" />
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
            <div runat="server" id="div_ExporterActivity" visible="False">
                <div class="row">
                    <div class="col-md-1"></div>
                    <div class="col-md-10">
                        <h4>
                            <span><asp:Literal ID="Literal21" runat="server" Text="Exportation des sacs industriels | تصدير الأكياس الصناعية" meta:resourcekey="Literal21Resource1"></asp:Literal></span>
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
                                    <asp:GridView ID="GridView_ExporterActivity" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                        CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" meta:resourcekey="GridView_ExporterActivityResource1">
                                        <Columns>
                                            <asp:BoundField HeaderText="Type et désignation des sacs industriels exportés | نوع وتسمية الأكياس الصناعية المصدرة" DataField="BagType.Name" meta:resourcekey="BoundFieldResource31" >
                                            
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Utilisation | الاستعمال" DataField="SourceSupplyOfPBag.Name" meta:resourcekey="BoundFieldResource32" >
                                            
                                            </asp:BoundField>
                                        </Columns>
                                        <EmptyDataRowStyle HorizontalAlign="Center" />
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
                            <span><asp:Literal ID="Literal22" runat="server" Text="Parc machines | الالة" meta:resourcekey="Literal22Resource1"></asp:Literal></span>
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
                                    <asp:GridView ID="GridView_MechanismHangar" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                        CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" meta:resourcekey="GridView_MechanismHangarResource1">
                                        <Columns>
                                            <asp:BoundField HeaderText="Activité de la machine |  نشاط الآلة" DataField="MechanismActivity.Name" meta:resourcekey="BoundFieldResource33" >
                                            
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="N° de série | رقم تسلسلي" DataField="SerialNumber" meta:resourcekey="BoundFieldResource34" >
                                            
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Capacité journalière (en tonnes) | القدرة اليومية (بالأطنان) " DataField="DailyProductionCapacity__tons_" meta:resourcekey="BoundFieldResource35" >
                                            
                                            </asp:BoundField>
                                        </Columns>
                                        <EmptyDataRowStyle HorizontalAlign="Center" />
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
                            <span><asp:Literal ID="Literal23" runat="server" Text="Produits fabriqués | منتجات مصنعة" meta:resourcekey="Literal23Resource1"></asp:Literal></span>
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
                                    <asp:GridView ID="GridView_ManufacturedProduct" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                        CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" meta:resourcekey="GridView_ManufacturedProductResource1">
                                        <Columns>
                                            <asp:BoundField HeaderText="Produit |منتج" DataField="Product.Name" meta:resourcekey="BoundFieldResource36" >
                                            
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Description du produit fabriqué | وصف المنتج المصنع" DataField="Description" meta:resourcekey="BoundFieldResource37" >
                                            
                                            </asp:BoundField>
                                            <asp:TemplateField HeaderText="Type de matière utilisée | نوع المادة المستخدمة" meta:resourcekey="TemplateFieldResource5">
                                                <ItemTemplate>
                                                    <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                        <ItemTemplate>[ <%# Eval("Name") %> ]</ItemTemplate>
                                                    </asp:Repeater>
                                                </ItemTemplate>
                                                
                                            </asp:TemplateField>
                                        </Columns>
                                        <EmptyDataRowStyle HorizontalAlign="Center" />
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
                            <span><asp:Literal ID="Literal24" runat="server" Text="Parc machines | الالة" meta:resourcekey="Literal24Resource1"></asp:Literal></span>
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
                                    <asp:GridView ID="GridView_MechanismHangar_Transformer" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                        CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" meta:resourcekey="GridView_MechanismHangar_TransformerResource1">
                                        <Columns>
                                            <asp:BoundField HeaderText="Activité de la machine |  نشاط الآلة" DataField="MechanismActivity.Name" meta:resourcekey="BoundFieldResource38" >
                                            
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="N° de série | رقم تسلسلي" DataField="SerialNumber" meta:resourcekey="BoundFieldResource39" >
                                            
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Capacité journalière (en tonnes) | القدرة اليومية (بالأطنان) " DataField="DailyProductionCapacity__tons_" meta:resourcekey="BoundFieldResource40" >
                                            
                                            </asp:BoundField>
                                        </Columns>
                                        <EmptyDataRowStyle HorizontalAlign="Center" />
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
                            <span><asp:Literal ID="Literal25" runat="server" Text="Produits fabriqués | منتجات مصنعة" meta:resourcekey="Literal25Resource1"></asp:Literal></span>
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
                                    <asp:GridView ID="GridView_ManufacturedProduct_Transformer" runat="server" AutoGenerateColumns="False" EmptyDataText="Aucune information ajouté لا توجد اي معلومات"
                                        CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" meta:resourcekey="GridView_ManufacturedProduct_TransformerResource1">
                                        <Columns>
                                            <asp:BoundField HeaderText="Produit |منتج" DataField="Product.Name" meta:resourcekey="BoundFieldResource41" >
                                            
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Description du produit fabriqué | وصف المنتج المصنع" DataField="Description" meta:resourcekey="BoundFieldResource42" >
                                            
                                            </asp:BoundField>
                                            <asp:TemplateField HeaderText="Type de matière utilisée | نوع المادة المستخدمة" meta:resourcekey="TemplateFieldResource6">
                                                <ItemTemplate>
                                                    <asp:Repeater runat="server" ID="Repeater_Materials" DataSource='<%# Eval("Materials") %>'>
                                                        <ItemTemplate>[ <%# Eval("Name") %> ]</ItemTemplate>
                                                    </asp:Repeater>
                                                </ItemTemplate>
                                                
                                            </asp:TemplateField>
                                        </Columns>
                                        <EmptyDataRowStyle HorizontalAlign="Center" />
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
