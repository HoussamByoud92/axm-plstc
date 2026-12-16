<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="MyProfile.aspx.cs" Inherits="InternalPortal.MyProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb">
        <li>
            <i class="fa fa-profile"></i>
            <a href="../MyProfile.aspx">Profile</a>
        </li>
    </ul>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_Toolbar" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">

    <asp:UpdatePanel ID="UpdatePanel_Profile" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="portlet light bg-inverse" runat="server" id="profileDiv">
                <div class="portlet-title">
                    <div class="caption">
                        <i class="icon-equalizer font-red-sunglo"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase">Profile</span>
                        <span class="caption-helper"></span>
                    </div>
                </div>
                <div class="portlet-body form">
                    <div class="form-horizontal">
                        <div class="form-body">
                            <br />
                            <div class="row">
                                <div class="col-md-1"></div>
                                <div class="col-md-5">
                                    <div class="form-group">
                                        <label class="control-label">Nom</label>
                                        <asp:TextBox ID="TextBox_name" runat="server" ReadOnly="true" CssClass="form-control"> </asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-1"></div>
                                <div class="col-md-5">
                                    <div class="form-group">
                                        <label class="control-label">Login</label>
                                        <asp:TextBox ID="TextBox_login" runat="server" ReadOnly="true" CssClass="form-control"> </asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-1"></div>
                                <div class="col-md-5">
                                    <div class="form-group">
                                        <label class="control-label">Email</label>
                                        <asp:TextBox ID="TextBox_email" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>

                            </div>
                            <br />
                            <div class="row">
                                <div class="col-md-1"></div>
                                <div class="col-md-5">
                                    <asp:GridView runat="server" ID="GridView_Roles" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucun rôle n'est attribué" EmptyDataRowStyle-HorizontalAlign="Center"
                                        CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" BackColor="White">
                                        <Columns>
                                            <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Role(s)">
                                                <ItemTemplate>
                                                    <%#Eval("Name") %>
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
        </ContentTemplate>
    </asp:UpdatePanel>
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
