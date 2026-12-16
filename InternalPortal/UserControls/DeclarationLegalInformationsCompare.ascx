<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DeclarationLegalInformationsCompare.ascx.cs" Inherits="InternalPortal.UserControls.DeclarationLegalInformationsCompare" %>
<div class="row">
    <div class="col-md-1"></div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">M/Mme</label>
            <asp:TextBox ID="TextBox_CompanyName" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Et le représentant légal de la société</label>
            <asp:TextBox ID="TextBox_AbbreviationCompanyName" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
</div>
<div class="row">
    <div class="col-md-1"></div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Titulaire de la Carte Nationale N</label>
            <asp:TextBox ID="TextBox_NameOfCompanyOwner" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Numéro d'ICE</label>
            <asp:TextBox ID="TextBox_UnifiedIdentificationNumberOfCompany" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
</div>
<div class="row">
    <div class="col-md-1"></div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Numéro du RC</label>
            <asp:TextBox ID="TextBox_CommercialRegistrationNum" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Date de création</label>
            <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                <asp:TextBox ID="TextBox_CreationDateCompany" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                <span class="input-group-btn">
                    <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                </span>
            </div>
        </div>
    </div>
</div>
<div class="row">
    <div class="col-md-1"></div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Date début d'activité</label>
            <div class="input-group date date-picker" data-date-format="dd/mm/yyyy" lang="fr">
                <asp:TextBox ID="TextBox_DateOfStartActivity" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                <span class="input-group-btn">
                    <button class="btn default" type="button"><i class="fa fa-calendar"></i></button>
                </span>
            </div>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Nombre d'emplois</label>
            <asp:TextBox ID="TextBox_NumberOfJobPositions" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
</div>
<div class="row">
    <div class="col-md-1"></div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Capital</label>
            <asp:TextBox ID="TextBox_Capital" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Statut juridique</label>
            <asp:TextBox ID="TextBox_LegalSystem" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
</div>
<div class="row">
    <div class="col-md-1"></div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Adresse siége social</label>
            <asp:TextBox ID="TextBox_SocialHeadquarters" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Téléphone de l’entreprise</label>
            <asp:TextBox ID="TextBox_NumTel" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
</div>
<div class="row">
    <div class="col-md-1"></div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Personne responsable</label>
            <asp:TextBox ID="TextBox_ResponsiblePerson" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Téléphone de la personne responsable</label>
            <asp:TextBox ID="TextBox_NumTelResponsiblePerson" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
</div>
<div class="row">
    <div class="col-md-1"></div>
    <div class="col-md-5">
        <div class="form-group">
            <label class="control-label">Adresse e-mail</label>
            <asp:TextBox ID="TextBox_Email" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
        </div>
    </div>
</div>
<div class="row">
    <div class="col-md-12" runat="server" id="div_Store" visible="false">
        <h4>
            <span>Position GPS du dépôt</span>
        </h4>
        <div class="col-md-12">
            <div class="col-md-12">
                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                    <br />
                    <div class="row">
                        <div class="col-md-12">
                            <asp:GridView runat="server" ID="GridView_Stores" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher" EmptyDataRowStyle-HorizontalAlign="Center"
                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" BackColor="White">
                                <Columns>
                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Nom du dépôt">
                                        <ItemTemplate>
                                            <%#Eval("Name") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Région">
                                        <ItemTemplate>
                                            <%#Eval("Region.CompoundName") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Province/Préfecture">
                                        <ItemTemplate>
                                            <%#Eval("Province.CompoundName") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Commune/Ville">
                                        <ItemTemplate>
                                            <%#Eval("Commune.CompoundName") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Adresse">
                                        <ItemTemplate>
                                            <%#Eval("Headquarters") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Latitude décimale" ItemStyle-CssClass="removeRightPadding">
                                        <ItemTemplate>
                                            <%#Eval("Latitude") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Longitude décimale" ItemStyle-CssClass="removeRightPadding">
                                        <ItemTemplate>
                                            <%#Eval("Longitude") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Usine pricipale?" ItemStyle-CssClass="removeRightPadding" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%# !bool.Parse(Eval("IsPrincipal").ToString()) ? "<div class='badge badge-danger'>Non</div>" :  "<div class='badge badge-success'>Oui</div>"  %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pagination-ys" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="col-md-12" runat="server" id="div_Factory" visible="false">
        <h4>
            <span>Position GPS de l'usine</span>
        </h4>
        <div class="col-md-12">
            <div class="col-md-12">
                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                    <br />
                    <div class="row">
                        <div class="col-md-12">
                            <asp:GridView runat="server" ID="GridView_Factories" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucune information à afficher" EmptyDataRowStyle-HorizontalAlign="Center"
                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" BackColor="White">
                                <Columns>
                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Nom de l'usine">
                                        <ItemTemplate>
                                            <%#Eval("Name") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Région">
                                        <ItemTemplate>
                                            <%#Eval("Region.CompoundName") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Province/Préfecture">
                                        <ItemTemplate>
                                            <%#Eval("Province.CompoundName") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Commune/Ville">
                                        <ItemTemplate>
                                            <%#Eval("Commune.CompoundName") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Adresse">
                                        <ItemTemplate>
                                            <%#Eval("Headquarters") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Latitude décimale" ItemStyle-CssClass="removeRightPadding">
                                        <ItemTemplate>
                                            <%#Eval("Latitude") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Longitude décimale" ItemStyle-CssClass="removeRightPadding">
                                        <ItemTemplate>
                                            <%#Eval("Longitude") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Usine pricipale?" ItemStyle-CssClass="removeRightPadding" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%# !bool.Parse(Eval("IsPrincipal").ToString()) ? "<div class='badge badge-danger'>Non</div>" :  "<div class='badge badge-success'>Oui</div>"  %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pagination-ys" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>

