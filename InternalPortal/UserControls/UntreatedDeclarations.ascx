<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UntreatedDeclarations.ascx.cs" Inherits="InternalPortal.UserControls.UntreatedDeclarations" %>
<asp:UpdatePanel runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <div class="portlet light bg-inverse" runat="server" id="ActivitiesDeclarationsToValidateDiv">
            <div class="portlet-title">
                <div class="caption">
                    <i class="icon-equalizer font-red-sunglo"></i>
                    <span class="caption-subject font-red-sunglo bold uppercase">Déclarations non traitées</span>
                    <span class="caption-helper"></span>
                </div>
            </div>
            <div class="portlet-body form">
                <div class="form-horizontal">
                    <div class="form-body">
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
                        <asp:GridView runat="server" ID="GridView_UntreatedDeclarations" PageSize="5" OnPageIndexChanging="GridView_UntreatedDeclarations_PageIndexChanging" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher" EmptyDataRowStyle-HorizontalAlign="Center"
                            CssClass="table table-striped table-bordered table-advance table-hover" BackColor="White" DataKeyNames="CodeOperator" AllowPaging="true" OnRowDataBound="GridView_UntreatedDeclarations_RowDataBound">
                            <Columns>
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
                                <asp:TemplateField HeaderText="Date maximum d’envoi de CI">
                                    <ItemTemplate>
                                        <%#((DateTime?)Eval("MaxDateForSendingCI")).HasValue ? ((((bool?)Eval("SendingCITimeout")).HasValue && ((bool?)Eval("SendingCITimeout")).Value) ? "<span class='label label-sm label-danger'>"+Eval("MaxDateForSendingCI") +"</span>" : Eval("MaxDateForSendingCI")) 
                                                : " " %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="FactoriesNumber" HeaderText="Nombres usines" />
                                <asp:BoundField DataField="StoresNumber" HeaderText="Nombre dépôt" />
                                <asp:TemplateField HeaderText="Statut" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <span class="label label-sm label-success"><%#Eval("StepName") %> </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <PagerStyle CssClass="pagination-ys" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
        <div class="portlet light bg-inverse" runat="server" id="Div1">
            <div class="portlet-title">
                <div class="caption">
                    <i class="icon-equalizer font-red-sunglo"></i>
                    <span class="caption-subject font-red-sunglo bold uppercase">Déclarations en cours de traitement</span>
                    <span class="caption-helper"></span>
                </div>
            </div>
            <div class="portlet-body form">
                <div class="form-horizontal">
                    <div class="form-body">
                        <div class="note note-info" style="background-color: #d9eaf445;">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="col-md-6">
                                            <asp:TextBox runat="server" ID="TextBox_KeyWord1" OnTextChanged="TextBox_KeyWord_TextChanged" AutoPostBack="true" placeholder="Mot clé : Nom société, propriétaire, RC, ICE" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-md-5">
                                            <div class="input-group input-large date-picker input-daterange" lang="fr" data-date="10/11/2012" data-date-format="dd/mm/yyyy">
                                                <asp:TextBox runat="server" ID="TextBox_FirstDate1" CssClass="form-control" ToolTip="Créée après" placeholder="Aprés"></asp:TextBox>
                                                <span class="input-group-addon">à</span>
                                                <asp:TextBox runat="server" ID="TextBox_EndDate1" CssClass="form-control" ToolTip="Créée avant" placeholder="Avant"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="clearfix">
                                            <asp:LinkButton ID="LinkButton_Search1" runat="server" OnClick="LinkButton_Search_Click" ToolTip="Rechercher" CssClass="btn btn-icon-only grey-cascade">
                                                 <i class="fa fa-search"></i>
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="LinkButton_Refresh1" runat="server" OnClick="LinkButton_Refresh1_Click" ToolTip="Rafraîchir" CssClass="btn btn-icon-only default">
                                                 <i class="fa fa-refresh"></i>
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <asp:GridView runat="server" ID="GridView_DeclarationsBeingProcessed" AllowSorting="true" OnSorting="GridView_DeclarationsBeingProcessed_Sorting" PageSize="5" OnPageIndexChanging="GridView_DeclarationsBeingProcessed_PageIndexChanging" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher" EmptyDataRowStyle-HorizontalAlign="Center"
                            CssClass="table table-striped table-bordered table-advance table-hover" BackColor="White" DataKeyNames="CodeOperator" AllowPaging="true" OnRowDataBound="GridView_DeclarationsBeingProcessed_RowDataBound">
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
                                <asp:TemplateField HeaderText="Date d’envoi du CI" SortExpression="CISendingDate">
                                    <ItemTemplate>
                                        <%#((DateTime?)Eval("CISendingDate")).HasValue ? Eval("CISendingDate") : "_" %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date de réception du CI" SortExpression="CIReceiptDate">
                                    <ItemTemplate>
                                        <%#((DateTime?)Eval("CIReceiptDate")).HasValue ? Eval("CIReceiptDate") : "_" %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                              <%--  <asp:TemplateField HeaderText="Date maximum prévue de prise de décision">
                                    <ItemTemplate>
                                        <%#((DateTime?)Eval("DecisionMakingDate")).HasValue ? ((((bool?)Eval("Timeout")).HasValue && ((bool?)Eval("Timeout")).Value) ? "<span class='label label-sm label-danger'>"+Eval("DecisionMakingDate") +"</span>" : Eval("DecisionMakingDate")) 
                                                : "_ <br/> <span class='help-block'>CI n'est pas encore reçu </span>" %>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>                      

                                 <asp:TemplateField HeaderText="Nombre de jours restants pour le traitement">
                                    <ItemTemplate>
                                        <%# ((((int?)Eval("NbreJours"))<=0 ) ? "<span class='label label-sm label-danger'>"+Eval("NbreJours") +"</span>" : Eval("NbreJours"))              %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                                <asp:TemplateField HeaderText="Statut" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" SortExpression="Statut">
                                    <ItemTemplate>
                                        <span class="label label-sm label-success"><%#Eval("DeducedStatus") %> </span>
                                        <tr visible="false" runat="server" id="trImages">
                                            <td visible="false" runat="server" id="tdImages2"></td>
                                            <td colspan="9" visible="false" runat="server" id="tdImages">
                                                <asp:GridView ID="GridView_Visits" runat="server" CssClass="table table-striped table-bordered table-hover"
                                                    AutoGenerateColumns="false" EmptyDataText="Aucune visite à afficher">
                                                    <Columns>
                                                        <asp:BoundField DataField="Name" HeaderText="Agent" />
                                                        <asp:BoundField DataField="VisitCreatedDate" HeaderText="Date d'initiation" />
                                                        <asp:BoundField DataField="ArabicName" HeaderText="Délégation" />
                                                        <asp:BoundField DataField="ExpectedReportDate" HeaderText="Date prévue de réception du rapport" />
                                                        <asp:BoundField DataField="RealReportDate" HeaderText="Date réel de réception du rapport" />
                                                        <asp:TemplateField HeaderText="Statut">
                                                            <ItemTemplate>
                                                                <span class="label label-sm label-success"><%#Eval("VisitStepName") %> </span>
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
                    </div>
                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
