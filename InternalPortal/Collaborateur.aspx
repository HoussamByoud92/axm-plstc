<%@ Page Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Collaborateur.aspx.cs" Inherits="InternalPortal.Collaborateur" %>


<%--<%@ MasterType VirtualPath="~/MasterPage.Master" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb">
        <li>
            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx">Accueil</a>
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <!-- BEGIN PAGE CONTENT-->
    <div class="row">
        <div class="col-md-12">
            <div class="tabbable tabbable-custom">

                <div class="tab-content">


                    <asp:UpdatePanel runat="server">
                        <ContentTemplate>
                            <div class="portlet box grey-cascade">
                                <div class="portlet-title">
                                    <div class="caption">
                                        <i class="fa fa-users"></i>
                                        Liste Collaborateurs
                                    </div>
                                    <div class="tools">
                                        <a href="javascript:;" class="collapse"></a>
                                        <asp:LinkButton ToolTip="refresh" runat="server" CssClass="fa fa-refresh font-grey-steel " ID="Button_refresh" OnClick="Button_refresh_Click" />
                                        <%--<a href="javascript:;" class="reload"></a>--%>
                                    </div>
                                </div>
                                <div class="portlet-body">
                                    <div class="table-toolbar">
                                        <div class="row">
                                            <div class="col-md-6">
                                                <div class="btn-group">
                                                    <asp:LinkButton ID="AjouterCollaborator" CssClass="btn default blue-hoki-stripe" runat="server"
                                                        OnClick="AjouterCollaborator_Click">Ajout collaborateur <i class="fa fa-plus"></i></asp:LinkButton>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <asp:GridView runat="server" ID="GridView_Collaborateur" AutoGenerateColumns="false" DataKeyNames="ID" CssClass="gvdatatableth table table-striped table-bordered table-hover">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Actif">
                                                <ItemTemplate>
                                                    <asp:CheckBox Enabled="False" DataField="IsActive" CssClass="mycheckbox" ID="ActifCheckBox" runat="server" Checked='<%# Eval("IsActive").ToString().ToUpper().Equals("TRUE") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Name" HeaderText="Nom/Prenom" />
                                            <asp:BoundField DataField="Login" HeaderText="Login" />
                                            <asp:BoundField DataField="EI" HeaderText="Entité" Visible="false" />
                                            <asp:BoundField DataField="Delegation.Name" HeaderText="Délégation" />

                                            <asp:BoundField DataField="Email" HeaderText="Email" />
                                            <asp:TemplateField HeaderText="Action" Visible="true">
                                                <ItemTemplate>
                                                    <asp:LinkButton ToolTip="Modifier" CommandArgument='<%#Eval("ID") %>' runat="server" CssClass="glyphicon glyphicon-edit font-green-haze" ID="Button_ModifierCollaborateur" OnClick="Button_ModifierCollaborateur_Click" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="modal fade" id="popupAjouterCollaborator" tabindex="-1" data-backdrop="static" aria-hidden="true" style="display: none;">
                                <div class="modal-dialog modal-lg">
                                    <asp:UpdatePanel ID="upModalCompanySpecific" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="portlet box grey-cascade">
                                                <div class="portlet-title">
                                                    <div class="caption">
                                                        <i class="glyphicon glyphicon-user"></i>
                                                        Ajout Collaborateur
                                                    </div>
                                                    <div class="tools">
                                                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                                                    </div>
                                                </div>
                                                <div class="portlet-body form">
                                                    <div class="form-body">
                                                        <div class="row">
                                                            <div class="col-md-6">
                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">Délégation<span class="required">*</span></label>
                                                                    <div class="col-md-7">
                                                                        <asp:DropDownList ID="DDLEntitie_Ajout" runat="server" CssClass="form-control input-sm select2me" Enabled="true"
                                                                            DataTextField="Name" DataValueField="Id">
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <%--    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="DDLEntitie_Ajout"
                                                                                ValidationGroup="NewCollaborateur" ErrorMessage="*" InitialValue="-1"></asp:RequiredFieldValidator>--%>
                                                                    </div>
                                                                </div>
                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">Nom et Prénom<span class="required">*</span></label>
                                                                    <div class="col-md-7">
                                                                        <asp:TextBox ID="TextBox_NomAjout" runat="server" CssClass="form-control input-sm" ValidationGroup="NewCollaborateur" MaxLength="30"></asp:TextBox>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="TextBox_NomAjout"
                                                                            ValidationGroup="NewCollaborateur" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                                    </div>
                                                                </div>

                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">E-mail<span class="required">*</span></label>
                                                                    <div class="col-md-7">
                                                                        <asp:TextBox ID="TextBox_EmailAjout" runat="server" CssClass="form-control input-sm" ValidationGroup="NewCollaborateur" MaxLength="30"></asp:TextBox>
                                                                        <asp:RegularExpressionValidator Display="Dynamic" ID="RegularExpressionValidator2" runat="server" ValidationGroup="NewCollaborateur" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ForeColor="Red" ControlToValidate="TextBox_EmailAjout" ErrorMessage="Adresse email non valide"></asp:RegularExpressionValidator>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="TextBox_EmailAjout"
                                                                            ValidationGroup="NewCollaborateur" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                                    </div>
                                                                </div>
                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">Login<span class="required">*</span></label>
                                                                    <div class="col-md-7">
                                                                        <asp:TextBox ID="TextBox_Login" runat="server" CssClass="form-control input-sm" ValidationGroup="NewCollaborateur"></asp:TextBox>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="TextBox_Login"
                                                                            ValidationGroup="NewCollaborateur" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                                    </div>
                                                                </div>
                                                              

                                                            </div>
                                                            <div class="col-md-6">
                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">mot de passe<span class="required">*</span></label>
                                                                    <div class="col-md-7">
                                                                        <asp:TextBox ID="TextBox_Password" runat="server" CssClass="form-control input-sm" ValidationGroup="NewCollaborateur" MaxLength="30"></asp:TextBox>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator_TextBox_Password" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="TextBox_Password"
                                                                            ValidationGroup="NewCollaborateur" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                                    </div>
                                                                </div>
                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">Confirmez mot de passe<span class="required">*</span></label>
                                                                    <div class="col-md-7">
                                                                        <asp:TextBox ID="TextBox_ConfermerPassword" runat="server" CssClass="form-control input-sm" ValidationGroup="NewCollaborateur" MaxLength="30"></asp:TextBox>
                                                                        <asp:CompareValidator ID="ComparePassword" ControlToValidate="TextBox_ConfermerPassword" ControlToCompare="TextBox_Password" runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="NewCollaborateur" ErrorMessage="Mots de passe ne correspondent pas!"></asp:CompareValidator>
                                                                    </div>
                                                                    <div class="col-xs-1">
                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="TextBox_ConfermerPassword"
                                                                            ValidationGroup="NewCollaborateur" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                                    </div>
                                                                </div>

                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">Actif</label>
                                                                    <div class="col-md-7">
                                                                        <asp:CheckBox ID="CheckBoxActif" runat="server" Text=""></asp:CheckBox>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                    </div>
                                                                </div>

                                                            </div>

                                                              <div class="col-md-12">
                                                                    <div class="row form-group">
                                                                    <label class="control-label col-md-2">Rôles<span class="required">*</span></label>
                                                                   <div class="col-md-9" style="background-color:beige">
                                                                        <%--    <asp:ListBox ID="ListRole" Width="400" data-placeholder="Sélectionnez une valeur" CssClass="form-control select2me" SelectionMode="Multiple" runat="server" DataTextField="Name" DataValueField="ID">
                                                                            <asp:ListItem Selected="True" Text="Sélectionnez une valeur" Value="-1"></asp:ListItem>
                                                                        </asp:ListBox>--%>
                                                                        <asp:CheckBoxList ID="ListRole" DataTextField="Name" Width="100%" DataValueField="ID" runat="server" Style="margin-top: 5px"
                                                                            RepeatColumns="3"
                                                                            RepeatDirection="Horizontal">
                                                                        </asp:CheckBoxList>
                                                                    </div>
                                                                </div>
                                                                    </div>
                                                        </div>

                                                    </div>
                                                    <div class="form-actions right">
                                                        <asp:Label runat="server" ID="ErrorMessage" ForeColor="Red" Visible="false"></asp:Label>
                                                        <button class="btn btn-sm default" data-dismiss="modal" aria-hidden="true">Fermer</button>
                                                        <asp:LinkButton ID="LinkButton_SubmitCollaborateur" runat="server" CssClass="btn btn-sm blue" OnClick="LinkButton_SubmitCollaborateur_Click" ValidationGroup="NewCollaborateur">
                                                            <i class="fa fa-pencil"></i>
                                                             Enregistrer
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="modal fade" id="popupModifierCollaborator" tabindex="-1" data-backdrop="static" aria-hidden="true" style="display: none;">
                                <div class="modal-dialog modal-lg">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="portlet box grey-cascade">
                                                <div class="portlet-title">
                                                    <div class="caption">
                                                        <i class="glyphicon glyphicon-user"></i>
                                                        Modifier Collaborateur
                                                    </div>
                                                    <div class="tools">
                                                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                                                    </div>
                                                </div>
                                                <asp:HiddenField ID="HiddenField1" runat="server" />
                                                <div class="portlet-body form">
                                                    <div class="form-body">
                                                        <div class="row">
                                                            <div class="col-md-6">
                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">Délégation<span class="required">*</span></label>
                                                                    <div class="col-md-7">
                                                                        <asp:DropDownList ID="DDLModEntitie" runat="server" CssClass="form-control input-sm select2me" Enabled="true" DataTextField="Name" DataValueField="ID"></asp:DropDownList>
                                                                    </div>
                                                                    <div class="col-xs-1">
                                                                        <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="DDLModEntitie"
                                                                                ValidationGroup="ModCollaborateur" ErrorMessage="*" InitialValue="-1"></asp:RequiredFieldValidator>--%>
                                                                    </div>
                                                                </div>
                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">Nom et Prénom</label>
                                                                    <div class="col-md-7">
                                                                        <asp:TextBox ID="TextBox_ModNom" runat="server" CssClass="form-control input-sm" ValidationGroup="ModCollaborateur" MaxLength="30"></asp:TextBox>
                                                                    </div>
                                                                    <div class="col-xs-1">
                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator_ModCollaborateur" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="TextBox_ModNom"
                                                                            ValidationGroup="ModCollaborateur" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                                    </div>
                                                                </div>

                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">E-mail<span class="required">*</span></label>
                                                                    <div class="col-md-7">
                                                                        <asp:TextBox ID="TextBox_ModEmail" runat="server" CssClass="form-control input-sm" ValidationGroup="ModCollaborateur" MaxLength="30"></asp:TextBox>
                                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ValidationGroup="ModCollaborateur" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ForeColor="Red" ControlToValidate="TextBox_ModEmail" ErrorMessage="Adresse email non valide"></asp:RegularExpressionValidator>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="TextBox_ModEmail"
                                                                            ValidationGroup="ModCollaborateur" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                                    </div>
                                                                </div>
                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">Login<span class="required">*</span></label>
                                                                    <div class="col-md-7">
                                                                        <asp:TextBox ID="TextBox_ModLogin" runat="server" CssClass="form-control input-sm" ValidationGroup="ModCollaborateur" ReadOnly="true"></asp:TextBox>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="TextBox_ModLogin"
                                                                            ValidationGroup="ModCollaborateur" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                                    </div>
                                                                </div>


                                                                
                                                            </div>
                                                            <div class="col-md-6">
                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">mot de passe</label>
                                                                    <div class="col-md-7">
                                                                        <asp:TextBox ID="TextBox_ModPW" runat="server" CssClass="form-control input-sm" MaxLength="30"></asp:TextBox>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                    </div>
                                                                </div>
                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">Confirmez mot de passe</label>
                                                                    <div class="col-md-7">
                                                                        <asp:TextBox ID="TextBox_ConfermerModPassword" ValidationGroup="ModCollaborateur" runat="server" CssClass="form-control input-sm" MaxLength="30"></asp:TextBox>
                                                                        <asp:CompareValidator ID="CompareValidatorMOD" ValidationGroup="ModCollaborateur" ControlToValidate="TextBox_ModPW" ControlToCompare="TextBox_ConfermerModPassword" runat="server" Display="Dynamic" ForeColor="Red" ErrorMessage="Mots de passe ne correspondent pas!"></asp:CompareValidator>
                                                                    </div>
                                                                    <div class="col-md-1">
                                                                    </div>
                                                                </div>

                                                                <div class="row form-group">
                                                                    <label class="control-label col-md-4">Actif</label>
                                                                    <div class="col-md-7">
                                                                        <asp:CheckBox ID="CheckBoxActifMod" runat="server" Text=""></asp:CheckBox>

                                                                    </div>
                                                                    <div class="col-md-1">
                                                                    </div>
                                                                </div>

                                                            </div>
                                                              <div class="col-md-12">
                                                                  <div class="row form-group"  >
                                                                    <label class="control-label col-md-2">Rôles<span class="required">*</span></label>
                                                                    <div class="col-md-9" style="background-color:beige">
                                                                        <%--    <asp:ListBox ID="ListBoxRoleMod" Width="400" data-placeholder="Sélectionnez une valeur" CssClass="form-control select2" SelectionMode="Multiple" runat="server" DataTextField="Name" DataValueField="ID">
                                                                            <asp:ListItem Selected="True" Text="Sélectionnez une valeur" Value="-1"></asp:ListItem>
                                                                        </asp:ListBox>--%>
                                                                        <asp:CheckBoxList ID="ListBoxRoleMod" DataTextField="Name" Width="100%" DataValueField="ID" runat="server" Style="margin-top: 5px"
                                                                            RepeatColumns="3"
                                                                            RepeatDirection="Horizontal">
                                                                        </asp:CheckBoxList>
                                                                    </div>
                                                                </div>
                                                                   </div>
                                                        </div>

                                                    </div>
                                                    <div class="form-actions right">
                                                        <asp:Label runat="server" ID="ErrorModMessage" ForeColor="Red" Visible="false"></asp:Label>
                                                        <button class="btn btn-sm default" data-dismiss="modal" aria-hidden="true">Fermer</button>
                                                        <asp:LinkButton ID="LinkButton_ModCollaborateur_Click" runat="server" CssClass="btn btn-sm blue" OnClick="LinkButton_ModCollaborateur_Click_Click" ValidationGroup="ModCollaborateur">
                                             <i class="fa fa-pencil"></i>
                                                  Enregistrer
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="modal fade" id="popupSupprimerCollaborateur" tabindex="-1" data-backdrop="static" aria-hidden="true" style="display: none;">
                                <div class="modal-dialog modal-lg">
                                    <asp:UpdatePanel ID="PanelPremierSuppression" runat="server">
                                        <ContentTemplate>
                                            <div class="portlet box red-pink" style="width: 600px; padding: 200px; margin-left: 200px">
                                                <div class="portlet-title">
                                                    <div class="caption">
                                                        Confirmation
                                                    </div>
                                                </div>
                                                <div class="portlet-body form">
                                                    <div class="form-body">
                                                        <div class="row" style="margin-left: 8px; margin-bottom: 20px;">
                                                            <%--<asp:Image ID="Image3" ImageUrl="/Images/téléchargement.jpg" runat="server" Width="18px" Height="18px" />--%>
                                                               Êtes-vous sûr de vouloir supprimer cet élément ?
                                                        </div>
                                                    </div>
                                                    <div class="form-actions right">
                                                        <asp:LinkButton ID="LBPremierConfirmerSuppression" runat="server" OnClick="LBPremierConfirmerSuppression_Click" CssClass="btn btn-primary btn-sm btn-annuler" Width="60px">
                                                               Oui</asp:LinkButton>
                                                        <asp:LinkButton ID="LBAnnulerPremierSuppression" runat="server" CssClass="btn btn-sm default btn-annuler" Width="70px">
                                                             <i class="fa fa-close">Annuler</i></asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="modal fade" id="ModalPopupImpossibleSuppression" tabindex="-1" data-backdrop="static" aria-hidden="true" style="display: none;">
                                <div class="modal-dialog modal-lg">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <div class="portlet box red-pink" style="width: 600px; padding: 200px; margin-left: 200px">
                                                <div class="portlet-title">
                                                    <div class="caption">
                                                        Erreur
                                                    </div>
                                                </div>
                                                <div class="portlet-body form">
                                                    <div class="form-body">
                                                        <div class="row" style="margin-left: 8px; margin-bottom: 20px;">
                                                            <asp:Image ID="Image2" ImageUrl="images/ID-10061459-300x300.jpg" runat="server" Width="18px" Height="18px" />
                                                            Impossible de supprimer cet élément
                                                        </div>
                                                    </div>
                                                    <div class="form-actions right">
                                                        <asp:LinkButton ID="LinkButton2" runat="server" CssClass="btn btn-sm default btn-annuler" Width="70px">
                                                        <i class="fa fa-close"> OK</i></asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                </div>
            </div>
        </div>
    </div>
    <!-- END PAGE CONTENT-->
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
    <script type="text/javascript">

</script>
</asp:Content>
