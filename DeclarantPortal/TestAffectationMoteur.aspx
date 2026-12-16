<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage2.Master" CodeBehind="TestAffectationMoteur.aspx.cs" Inherits="DeclarantPortal.TestAffectationMoteur" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>
<%@ MasterType VirtualPath="~/MasterPage.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title"></h3>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb">
        <li>            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx"><asp:Literal ID="Literal5" runat="server" Text="Accueil | الصفحة الرئيسية" meta:resourcekey="Literal5Resource1"></asp:Literal></a>
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <div class="portlet light bg-inverse">
        <div class="portlet-title">
            <div class="caption">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase"><asp:Literal ID="Literal1" runat="server" Text="Traitement | المعالجة" meta:resourcekey="Literal1Resource1"></asp:Literal></span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="row">
                                <div class="col-md-2"></div>
                                <div class="col-md-8">
                                    <div class="form-group">
                                        <label class="control-label"><asp:Literal ID="Literal2" runat="server" Text="InstanceId | رقم" meta:resourcekey="Literal2Resource1"></asp:Literal></label>
                                        <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ValidationGroup="Validate" Display="Dynamic" ControlToValidate="TextBox_InstanceId" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource1">
                                            <i class="fa fa-warning tooltips"></i>
                                        </asp:RequiredFieldValidator>
                                        <asp:TextBox ID="TextBox_InstanceId" runat="server" CssClass="form-control" meta:resourcekey="TextBox_InstanceIdResource1"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-2"></div>
                                <div class="col-md-8">
                                    <div class="form-group">
                                        <label class="control-label"><asp:Literal ID="Literal3" runat="server" Text="Commentaire | تعليق " meta:resourcekey="Literal3Resource1"></asp:Literal></label>
                                        <asp:RequiredFieldValidator SetFocusOnError="True" runat="server" ValidationGroup="Validate" Display="Dynamic" ControlToValidate="TextBox_InstanceId" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource2">
                                            <i class="fa fa-warning tooltips"></i>
                                        </asp:RequiredFieldValidator>
                                        <asp:TextBox ID="TextBox_Comment" TextMode="MultiLine" Rows="3" runat="server" CssClass="form-control" meta:resourcekey="TextBox_CommentResource1"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-2"></div>
                                <div class="col-md-8">
                                    <div class="form-group">
                                        <label class="control-label"><asp:Literal ID="Literal6" runat="server" Text="Action | الاجراءات" meta:resourcekey="Literal6Resource1"></asp:Literal> </label>
                                        <asp:RequiredFieldValidator runat="server" SetFocusOnError="True" ValidationGroup="Validate" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_Action" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource3">
                                            <i class="fa fa-warning tooltips"></i>
                                        </asp:RequiredFieldValidator>
                                        <asp:DropDownList runat="server" ID="DropDownList_Action" CssClass="form-control" AppendDataBoundItems="True" meta:resourcekey="DropDownList_ActionResource1">
                                            <asp:ListItem Value="-1" meta:resourcekey="ListItemResource1">--Sélectionner | اختر--</asp:ListItem>
                                            <asp:ListItem Value="SendForCorrection" meta:resourcekey="ListItemResource2">Envoyer pour correction | أرسل للتصحيح</asp:ListItem>
                                            <asp:ListItem Value="Validate" meta:resourcekey="ListItemResource3">Valider la déclaration | تحقق من صحة الإعلان</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-2"></div>
                                <div class="col-md-2">
                                    <asp:LinkButton runat="server" ValidationGroup="Validate" ID="LinkButton_Validate" CssClass="btn blue btn-block" OnClick="LinkButton_Validate_Click" meta:resourcekey="LinkButton_ValidateResource1"><asp:Literal ID="Literal4" runat="server" Text="Valider | اضافة" meta:resourcekey="Literal4Resource1"></asp:Literal>
</asp:LinkButton>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
</asp:Content>
