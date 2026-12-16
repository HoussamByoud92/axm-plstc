<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="DownloadsList.aspx.cs" Inherits="InternalPortal.ActivityDeclaration.Parameters.DownloadsList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb">
        <li>
            <i class="fa fa-download"></i>
            <a href="DownloadsList.aspx">Liste des téléchargements</a>
        </li>
    </ul>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_Toolbar" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">

    <asp:UpdatePanel ID="UpdatePanel_DownloadsList" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="portlet light bg-inverse" runat="server" id="profileDiv">
                <div class="portlet-title">
                    <div class="caption">
                        <i class="icon-equalizer font-red-sunglo"></i>
                        <span class="caption-subject font-red-sunglo bold uppercase">Liste des téléchargements</span>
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
                                    <asp:GridView runat="server" ID="GridView_Documents" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" EmptyDataText="Aucun rôle n'est attribué" EmptyDataRowStyle-HorizontalAlign="Center"
                                        OnRowCommand="GridView_Documents_RowCommand" CssClass="table table-striped table-bordered table-advance table-hover" DataKeyNames="Id" BackColor="White">
                                        <Columns>
                                            <asp:TemplateField ItemStyle-CssClass="removeRightPadding" HeaderText="Document">
                                                <ItemTemplate>
                                                    <%#Eval("Name") %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Actions" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="LinkButton_DeleteDocument" runat="server" ToolTip="Supprimer" CssClass="btn btn-icon-only red" CommandName="DeleteDocument" CommandArgument='<%# Container.DataItemIndex %>'>
                                     <i class="fa fa-trash"></i>
                                                    </asp:LinkButton>
                                                    <asp:LinkButton ID="LinkButton_DownloadDocument" runat="server" ToolTip="Télécharger" CssClass="btn btn-icon-only default" CommandName="DownloadDocument" CommandArgument='<%# Container.DataItemIndex %>'>
                                     <i class="fa fa-download"></i>
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <PagerStyle CssClass="pagination-ys" />
                                    </asp:GridView>
                                </div>

                            </div>
                            <br />
                            <div class="row">
                                <div class="col-md-1"></div>
                                <div class="col-md-5">
                                    <label class="control-label" style="margin-bottom: 0px">Nouveau téléchargement</label>
                                    <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddDocument" Display="Dynamic" ControlToValidate="FileUpload_Document" ForeColor="Red">
                                            <i class="fa fa-warning tooltips"></i>
                                    </asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ForeColor="Red" ControlToValidate="FileUpload_Document" ValidationExpression="^.*\.(pdf|PDF|jpg|JPG|gif|GIF|jpeg|JPEG|bmp|BMP|png|PNG|doc|DOC|docx|DOCX)$" runat="server"
                                        ValidationGroup="AddDocument" SetFocusOnError="true" Display="Dynamic">
                                            <i class="fa fa-warning tooltips"></i>  Seuls les fichiers pdf/images/word sont autorisés
                                    </asp:RegularExpressionValidator>
                                    <asp:CustomValidator runat="server"
                                        ControlToValidate="FileUpload_Document"
                                        ClientValidationFunction="checkfilesize"
                                        ValidationGroup="AddDocument" ForeColor="Red">
                                            <i class="fa fa-warning tooltips"></i> La taille doit être inférieure à 10Mo.
                                    </asp:CustomValidator>
                                </div>
                            </div>
                            <asp:UpdatePanel ID="UpdatePanel_FileUpload" runat="server" UpdateMode="Conditional">
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="LinkButton_NewDocument" />
                                </Triggers>
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-md-1"></div>
                                        <div class="col-md-5">
                                            <asp:FileUpload ID="FileUpload_Document" runat="server" CssClass="form-control" accept=".jpg , .JPG, .gif , .GIF , .jpeg , .JPEG , .bmp , .BMP , .png , .PNG , .pdf , .PDF, .doc, .DOC, .docx, .DOCX" />
                                        </div>
                                        <div class="col-md-1">
                                            <asp:LinkButton ID="LinkButton_NewDocument" runat="server" CausesValidation="false" ValidationGroup="AddDocument" ToolTip="Ajouter le document | أضف الوثيقة" CssClass="btn btn-icon-only green" OnClick="LinkButton_NewDocument_Click">
                                            <i class="fa fa-plus"></i>
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="row">
                                        <div class="col-md-1"></div>
                                        <div class="col-md-5">
                                            <div class="form-group">
                                                <label class="control-label">Description du fichier</label>
                                                <asp:TextBox ID="TextBox_Desciption" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                </ContentTemplate>
                            </asp:UpdatePanel>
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
