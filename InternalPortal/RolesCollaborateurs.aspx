<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="RolesCollaborateurs.aspx.cs" Inherits="BackOfficeDFP.Web.Groupes.RolesCollaborateurs" %>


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
    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="portlet box grey-cascade">
                <div class="portlet-title">
                    <div class="caption">
                        <i class="glyphicon glyphicon-globe"></i>
                        Rôles de collaborateurs
                    </div>
                    <div class="tools">
                        <a href="javascript:;" class="collapse"></a>
                        <a title="refresh" class="fa fa-refresh font-grey-steel" href="javascript:refreshPage();"></a>
                        <%--<a href="javascript:;" class="reload"></a>--%>
                    </div>
                </div>
                <div class="portlet-body form">
                    <div class="form-body">
                        <div class="form-group">

                          
                            <div class="row" style="margin-top:15px">
                                <%--                                <div class="col-md-1"></div>--%>
                                <div class="col-md-2" >
                                    <asp:Literal runat="server" Text="Rôles"/>
                                </div>
                                <div class="col-md-8">
                                    <div class="input-group">
                                        <span class="input-group-addon">
                                            <i class="glyphicon glyphicon-globe"></i>
                                        </span>
                                        <asp:DropDownList ID="DDLRoles" runat="server" CssClass="form-control input-sm select2me" AppendDataBoundItems="true" data-placeholder="Choisir..." AutoPostBack="true" OnSelectedIndexChanged="DDLRoles_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-1">
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" ControlToValidate="DDLRoles" runat="server" ValidationGroup="enregistrerUserGroupe" Text="*" ForeColor="Red" InitialValue="-1"></asp:RequiredFieldValidator>
                                </div>
                                <div class="col-md-2" style="display: none">
                                    <a class="pull-right btn default blue-hoki-stripe" href="javascript:ShowAddModel();">Nouveau <i class="fa fa-plus"></i></a>
                                </div>
                            </div>
                        </div>
                        <hr />
                        <div class="form-group">
                            <div class="row margin-bottom-10">
                                <div class="col-md-2 text-right align-middle">
                                </div>
                                <div class="col-md-4">
                                    <asp:TextBox ID="SearchSourceText" runat="server" placeholder="Recherche " CssClass="form-control input-sm">
                                    </asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                </div>
                                <div class="col-md-4">
                                    <asp:TextBox ID="SearchDestinationText" runat="server" placeholder="Recherche " CssClass="form-control input-sm">
                                    </asp:TextBox>
                                </div>
                            </div>
                            <div class="row">
                                <label class="control-label col-md-2" style="text-align: right; margin-top: 8px;"><i class="glyphicon glyphicon-user"></i>Choisissez collaborateur</label>
                                <div class="col-md-4">
                                    <asp:ListBox ID="LBCollaborateurSource" CssClass="ms-list" runat="server" Style="display: none" Rows="11" />
                                    <select id="LBCollaborateurSourceShown" class="ms-list" style="width: 100%; overflow-x: auto;" size="20"></select>
                                </div>
                                <div class="col-md-1">
                                    <div class="row" style="margin-top: 50px; margin-left: 10px; right: 22px;">
                                        <div class="row">
                                            <div class="col-md-12">
                                                <asp:LinkButton ID="lbRight" runat="server" OnClick="lbRight_Click">
                                                    <i class="fa fa-chevron-left fa-2x"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="row" style="height: 15px;">
                                            <div class="col-md-12"></div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">
                                                <asp:LinkButton ID="lbLeft" runat="server" OnClick="lbLeft_Click">
                                                    <i class="fa fa-chevron-right fa-2x"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <asp:ListBox ID="LBCollaborateurDestination" CssClass="ms-list" runat="server" Style="display: none" Rows="11" />
                                    <select id="LBCollaborateurDestinationShown" class="ms-list" style="width: 100%; overflow-x: auto;" size="20"></select>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="form-actions right">
                        <asp:Button ID="BtAnnulerAjouet" CssClass="btn btn-sm default" runat="server" Text="Annuler" OnClick="BtAnnulerAjouet_Click" />
                        <asp:LinkButton ID="BtEnregistrerUserGroupe" CssClass="btn btn-sm blue" ValidationGroup="enregistrerUserGroupe"
                            OnClick="BtEnregistrerUserRole_Click" runat="server"
                            UseSubmitBehavior="false"><i class="fa fa-pencil"></i> Enregistrer</asp:LinkButton>
                    </div>
                </div>
            </div>
            <div class="modal fade" id="popupAjouter" tabindex="-1" data-backdrop="static" aria-hidden="true" style="display: none;">
                <div class="modal-dialog modal-lg">
                    <div class="portlet box grey-cascade" style="width: 600px; padding: 200px; margin-left: 200px">
                        <div class="portlet-title">
                            <div class="caption">
                                <i class="glyphicon glyphicon-eye-open"></i>
                                Nouveau 
                            </div>
                            <div class="tools">
                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                            </div>
                        </div>
                        <div class="portlet-body form">
                            <div class="form-body">
                                <div class="form-group">
                                    <div class="row">
                                        <label class="control-label col-md-5">Nom du rôle<span class="required">*</span></label>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-11">
                                            <asp:TextBox ID="TextBox_Newlibelle" runat="server" CssClass="form-control input-sm" ValidationGroup="New" MaxLength="240"></asp:TextBox>
                                        </div>
                                        <div class="col-xs-1">
                                            <asp:RequiredFieldValidator runat="server" Display="Dynamic" ErrorMessage="*" ForeColor="Red" ControlToValidate="TextBox_Newlibelle"
                                                ValidationGroup="New"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="form-actions right">
                                <asp:Label runat="server" ID="ErrorMessage" ForeColor="Red" Visible="false"></asp:Label>
                                <button class="btn btn-sm default" data-dismiss="modal" aria-hidden="true">Fermer</button>
                                <asp:LinkButton ID="LinkButton_Submit" runat="server" CssClass="btn btn-sm blue" OnClick="LinkButton_Submit_Click" ValidationGroup="New">
                                             <i class="fa fa-pencil"></i>
                                                  Enregistrer
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
    <script type="text/javascript">
        function ShowAddModel() {
            $('#<%= TextBox_Newlibelle.ClientID %>').val('');
            $('#<%= ErrorMessage.ClientID %>').val('');
            $('#<%= ErrorMessage.ClientID %>').hide();
            $('#popupAjouter').modal('show');
        }

        function _search(source, shown, input) {
            document.getElementById(source).value = null;

            var list = Array.apply(null, document.getElementById(source).options);
            var searchText = $('#' + input).val().toLowerCase();
            //var newOptions = list.filter(function (o) { return o.text.toLowerCase().includes(searchText); });
            var newOptions = list.filter(function (o) { return o.text.toLowerCase().indexOf(searchText) > -1; });

            var $el = $("#" + shown);
            $el.empty(); // remove old options
            $.each(newOptions, function (i, v) {
                $el.append($("<option></option>")
                    .attr("value", v.value).text(v.text));
            });
        }
        function ApplySuperSearch(source, shown, input) {
            _search(source, shown, input);
            $('#' + input).on('keyup change', function () { _search(source, shown, input); });

            $('#' + shown).change(function () {
                var selected = document.getElementById(shown).value;
                document.getElementById(source).value = selected;
            });
        };
        function _do(sender, args) {
            ApplySuperSearch('<%= LBCollaborateurSource.ClientID %>',
                'LBCollaborateurSourceShown',
                '<%= SearchSourceText.ClientID %>');
            ApplySuperSearch('<%= LBCollaborateurDestination.ClientID %>',
                'LBCollaborateurDestinationShown',
                '<%= SearchDestinationText.ClientID %>');
        }
        $(document).ready(_do);
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(_do);
    </script>
</asp:Content>
