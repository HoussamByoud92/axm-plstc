<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage2.Master" CodeBehind="MyProfile.aspx.cs" Inherits="DeclarantPortal.MyProfile" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>
<%@ MasterType VirtualPath="~/MasterPage2.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
    <h3 class="page-title"><small></small></h3>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
    <ul class="page-breadcrumb" id="ulBreadcrumb" runat="server">
        <li>
            <i class="fa fa-home"></i>
            <a href="../Accueil.aspx">  <asp:Literal ID="Literal1" runat="server" Text="Accueil | الرئيسية" meta:resourcekey="Literal1Resource1"></asp:Literal> </a>
            <i class="fa fa-angle-right"></i>
        </li>
        <li>
            <a href="#"><asp:Literal ID="Literal2" runat="server" Text="Mon profil | ملفي" meta:resourcekey="Literal2Resource1"></asp:Literal> </a>
        </li>
    </ul>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="ContentPlaceHolder_Toolbar"></asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <div class="portlet light bg-inverse">
        <div class="portlet-title">
            <div class="caption">
                <i class="icon-equalizer font-red-sunglo"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">
                    <asp:Literal ID="Literal3" runat="server" Text="Changement du mot de passe" meta:resourcekey="Literal3Resource1"></asp:Literal>
                    </span>
                <span class="caption-helper"></span>
            </div>
            <div class="caption" style="float: right; direction: rtl;">
                <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                <span class="caption-subject font-red-sunglo bold uppercase">
                    <asp:Literal ID="Literal4" runat="server" Text="تغيير كلمة المرور" meta:resourcekey="Literal4Resource1"></asp:Literal></span>
                <span class="caption-helper"></span>
            </div>
        </div>
        <div class="portlet-body form">
            <div class="form-horizontal">
                <div class="form-body">
                    <div class="form-group">
                        <label class="col-md-3 control-label"><asp:Literal ID="Literal5" runat="server" Text="Ancien mot de passe | كلمة المرور القديمة" meta:resourcekey="Literal5Resource1"></asp:Literal></label>
                        <div class="col-md-8">
                            <asp:RequiredFieldValidator runat="server" ValidationGroup="UpdatePassword" Display="Dynamic" ControlToValidate="TextBox_OldPassword" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource1">
                                 <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:TextBox runat="server" TextMode="Password" ID="TextBox_OldPassword" class="form-control" placeholder="Ancien mot de passe .. كلمة المرور القديمة" meta:resourcekey="TextBox_OldPasswordResource1"></asp:TextBox>
                            <span class="help-block"><asp:Literal ID="Literal6" runat="server" Text="Taper le mot de passe actuel..أدخل كلمة المرور الحالية" meta:resourcekey="Literal6Resource1"></asp:Literal> </span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-md-3 control-label"><asp:Literal ID="Literal7" runat="server" Text="Nouveau mot de passe | كلمة المرور الجديدة" meta:resourcekey="Literal7Resource1"></asp:Literal></label>
                        <div class="col-md-8">
                            <asp:RequiredFieldValidator runat="server" ValidationGroup="UpdatePassword" Display="Dynamic" ControlToValidate="TextBox_Password" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource2">
                                 <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator Display="Dynamic" ID="RegularExpressionValidator_PasswordLength" ErrorMessage="Mot de passe trop court (minimum 8)" ForeColor="Red"
                                ValidationExpression="^[\s\S]{8,30}$" ControlToValidate="TextBox_Password" runat="server" ValidationGroup="UpdatePassword" meta:resourcekey="RegularExpressionValidator_PasswordLengthResource1">
                        <br /><asp:Literal ID="Literal8" runat="server" Text="Mot de passe trop court (minimum 8) .. كلمة المرور قصيرة جدًا (الحد الأدنى 8)" meta:resourcekey="Literal8Resource1"></asp:Literal>
                            
</asp:RegularExpressionValidator>
                            <asp:RegularExpressionValidator Display="Dynamic" ID="RegularExpressionValidator_StrongPassword" ErrorMessage="Mot de passe doit contenir des lettres des chiffres et des caractères spéciaux" ForeColor="Red"
                                ValidationExpression="(?=^.{0,30}$)(?=.*\d)(?=.*[a-zA-Z])(?=.*[!@#$%^&*()_+}{:;'?/>.<,])(?!.*\s).*$" ControlToValidate="TextBox_Password" runat="server" ValidationGroup="UpdatePassword" meta:resourcekey="RegularExpressionValidator_StrongPasswordResource1">
                        <br /><asp:Literal ID="Literal9" runat="server" Text="Mot de passe doit contenir des lettres des chiffres et des caractères spéciaux .. يجب أن تحتوي كلمة المرور على أحرف وأرقام وأحرف خاصة" meta:resourcekey="Literal9Resource1"></asp:Literal>
                            
</asp:RegularExpressionValidator>

                            <asp:TextBox runat="server" TextMode="Password" ID="TextBox_Password" class="form-control" placeholder="Nouveau mot de passe .. كلمة المرور الجديدة" meta:resourcekey="TextBox_PasswordResource1"></asp:TextBox>
                            <span class="help-block"><asp:Literal ID="Literal10" runat="server" Text="Taper le nouveau mot de passe..أدخل كلمة المرور الجديدة" meta:resourcekey="Literal10Resource1"></asp:Literal> </span>

                            <asp:RequiredFieldValidator runat="server" ValidationGroup="UpdatePassword" Display="Dynamic" ControlToValidate="TextBox_Password2" ForeColor="Red" meta:resourcekey="RequiredFieldValidatorResource3">
                                 <i class="fa fa-warning tooltips"></i>
                            </asp:RequiredFieldValidator>

                            <asp:TextBox runat="server" TextMode="Password" ID="TextBox_Password2" class="form-control" placeholder="Nouveau mot de passe .. كلمة المرور الجديدة" meta:resourcekey="TextBox_Password2Resource1"></asp:TextBox>
                            <span class="help-block"><asp:Literal ID="Literal11" runat="server" Text="Retaper le nouveau mot de passe..أعد إدخال كلمة المرورالجديدة " meta:resourcekey="Literal11Resource1"></asp:Literal></span>
                            <asp:CompareValidator ID="CompareValidator1" runat="server" ForeColor="Red" ErrorMessage="Mots de passes ne se correspondent pas" Display="Dynamic" ValidationGroup="UpdatePassword"
                                ControlToValidate="TextBox_Password" ControlToCompare="TextBox_Password2" meta:resourcekey="CompareValidator1Resource1">
                              <asp:Literal ID="Literal12" runat="server" Text="Mots de passes ne se correspondent pas .. كلمتي المرور غير متطابقة" meta:resourcekey="Literal12Resource1"></asp:Literal>  
                            
</asp:CompareValidator>
                        </div>
                    </div>
                </div>
                <div class="form-actions">
                    <div class="row">
                        <div class="col-md-offset-3 col-md-9">
                            <asp:LinkButton runat="server" ID="LinkButton_Update" class="btn green" OnClick="LinkButton_Update_Click">
                                <asp:Literal ID="Literal13" runat="server" Text="Soumettre | إرسال" meta:resourcekey="Literal13Resource1"></asp:Literal>
</asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_Footer" runat="server">
</asp:Content>
