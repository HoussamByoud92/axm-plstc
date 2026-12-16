<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ControllersAppointment.aspx.cs" Inherits="InternalPortal.ActivityDeclaration.Parameters.ControllersAppointment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_Toolbar" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <asp:UpdatePanel ID="UpdatePanel_Users" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="portlet light bg-inverse" runat="server" id="profileDiv">
                <div class="portlet-title">
                    <div class="caption">
                        <i class="icon-equalizer font-red-sunglo"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase">Liste des utilisateurs</span>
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
                                                <asp:DropDownList runat="server" ID="DropDownList_Delegations" CssClass="form-control"  AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="DropDownList_Delegations_SelectedIndexChanged">
                                                    <asp:ListItem Value="-1">--Sélectionner--</asp:ListItem>
                                                </asp:DropDownList>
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
                            <asp:GridView runat="server" ID="GridView_Users" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False" EmptyDataText="Aucun rôle n'est attribué" EmptyDataRowStyle-HorizontalAlign="Center"
                                CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="ID" BackColor="White">
                                <Columns>
                                    <asp:BoundField Visible="false" DataField="ID" />
                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Login">
                                        <ItemTemplate>
                                            <%#Eval("Login") %>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="removeRightPadding" />
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Nom">
                                        <ItemTemplate>
                                            <%#Eval("Name") %>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="removeRightPadding" />
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Email">
                                        <ItemTemplate>
                                            <%#Eval("Email") %>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="removeRightPadding" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Controlleur" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" CssClass="custom-control-input" ID="checkbox_delegate" Checked='<%#isController(Convert.ToInt32(Eval("ID")))%>' AutoPostBack="true"></asp:CheckBox>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataRowStyle HorizontalAlign="Center" />
                                <PagerStyle CssClass="pagination-ys" />
                            </asp:GridView>
                            <div class="form-actions left" id="div_SaveBankHolidays" runat="server">
                                <asp:LinkButton ID="LinkButton_Save" runat="server" OnClick="LinkButton_Save_Click" CssClass="btn green">
                              <i class="fa fa-check"></i>Sauvegarder les changements</asp:LinkButton>
                            </div>
                            <div class="row">
                                <div class="col-md-1"></div>
                                <div class="col-md-5">
                                </div>

                            </div>
                            <div class="row">
                                <div class="col-md-1">
                                </div>
                                <div class="col-md-5">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <script runat="server">
        protected bool isController(int id)
        {

            var isController = false;
            if (DelegateUsersViewState.FirstOrDefault(x => x.ID == id) != null)
            {
                isController = true;
            }
            return isController;
        }


    </script>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
    <script>
        $(function () {
            if ($('input[id$="DownloadHided"]').val() == "true") {

                __doPostBack();
            }
        });
    </script>
</asp:Content>
