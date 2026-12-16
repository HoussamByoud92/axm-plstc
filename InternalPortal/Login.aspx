<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="InternalPortal.Login" %>

<!DOCTYPE html>
<!-- 
Template Name: Metronic - Responsive Admin Dashboard Template build with Twitter Bootstrap 3.3.1
Version: 3.6.1
Author: KeenThemes
Website: http://www.keenthemes.com/
Contact: support@keenthemes.com
Follow: www.twitter.com/keenthemes
Like: www.facebook.com/keenthemes
Purchase: http://themeforest.net/item/metronic-responsive-admin-dashboard-template/4021469?ref=keenthemes
License: You must have a valid license purchased only from themeforest(the above link) in order to legally use the theme for your project.
-->
<!--[if IE 8]> <html lang="en" class="ie8 no-js"> <![endif]-->
<!--[if IE 9]> <html lang="en" class="ie9 no-js"> <![endif]-->
<!--[if !IE]><!-->
<html xmlns="https://www.w3.org/1999/xhtml">
<!--<![endif]-->
<!-- BEGIN HEAD -->
<head runat="server">
    <meta charset="utf-8" />
    <title>MIC SI Plastique | Authentification</title>
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta content="width=device-width, initial-scale=1.0" name="viewport" />
    <meta http-equiv="Content-type" content="text/html; charset=utf-8" />
    <meta content="" name="description" />
    <meta content="" name="author" />
    <!-- BEGIN GLOBAL MANDATORY STYLES -->
    <link href="https://fonts.googleapis.com/css?family=Open+Sans:400,300,600,700&subset=all" rel="stylesheet" type="text/css" />
    <link href="assets/global/plugins/font-awesome/css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="assets/global/plugins/simple-line-icons/simple-line-icons.min.css" rel="stylesheet" type="text/css" />
    <link href="assets/global/plugins/bootstrap/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="assets/global/plugins/uniform/css/uniform.default.css" rel="stylesheet" type="text/css" />
    <!-- END GLOBAL MANDATORY STYLES -->
    <!-- BEGIN PAGE LEVEL STYLES -->
    <link href="assets/global/plugins/select2/select2.css" rel="stylesheet" type="text/css" />
    <link href="assets/admin/pages/css/login3.css" rel="stylesheet" type="text/css" />
    <!-- END PAGE LEVEL SCRIPTS -->
    <!-- BEGIN THEME STYLES -->
    <link href="assets/global/css/components-rounded.css" id="style_components" rel="stylesheet" type="text/css" />
    <link href="assets/global/css/plugins.css" rel="stylesheet" type="text/css" />
    <link href="assets/admin/layout/css/layout.css" rel="stylesheet" type="text/css" />
    <link href="assets/admin/layout/css/themes/default.css" rel="stylesheet" type="text/css" id="style_color" />
    <link href="assets/admin/layout/css/custom.css" rel="stylesheet" type="text/css" />
    <!-- END THEME STYLES -->
    <link rel="shortcut icon" href="favicon.ico" />
</head>
<!-- END HEAD -->
<!-- BEGIN BODY -->
<body class="login">
    <form id="form2" runat="server">
        <!-- BEGIN LOGO -->
        <div class="logo" style="margin-bottom: 0; margin-top: 0">
            <a href="index.html">
                <%--  <img src="assets/admin/layout3/img/logo-big.png" alt="" />     --%>
                <img src="images/mci.png" />
            </a>
        </div>
        <!-- END LOGO -->
        <!-- BEGIN SIDEBAR TOGGLER BUTTON -->
        <%-- <div class="menu-toggler sidebar-toggler">
        </div>--%>
        <!-- END SIDEBAR TOGGLER BUTTON -->
        <!-- BEGIN LOGIN -->
        <div class="content" style="width: 400px;">
            <!-- BEGIN LOGIN FORM -->
            <div class="login-form">
                <h3 class="form-title" style="margin-bottom: 40px;">
                    <span>Connectez-vous à votre compte</span>
                </h3>
                <div class="alert alert-danger" visible="false" runat="server" id="Alert_IncorrectEmailOrPassword">
                </div>
                <div class="alert alert-danger" visible="false" runat="server">
                    <button class="close" data-close="alert"></button>
                    <span>Entrez votre e-mail et votre mot de passe. </span>
                </div>
                <div class="form-group">
                    <asp:RequiredFieldValidator runat="server" ValidationGroup="LoginValidate" Display="Dynamic" ControlToValidate="TextBox_Login" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <label class="control-label visible-ie8 visible-ie9">Login</label>
                    <div class="input-icon">
                        <i class="fa fa-user"></i>
                        <asp:TextBox runat="server" ID="TextBox_Login" CssClass="form-control placeholder-no-fix" placeholder="Login"></asp:TextBox>
                    </div>
                </div>
                <div class="form-group">
                    <asp:RequiredFieldValidator runat="server" ValidationGroup="LoginValidate" Display="Dynamic" ControlToValidate="TextBox_Password" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <label class="control-label visible-ie8 visible-ie9">Mot de passe</label>
                    <div class="input-icon">
                        <i class="fa fa-lock"></i>
                        <asp:TextBox runat="server" ID="TextBox_Password" CssClass="form-control placeholder-no-fix" TextMode="Password" placeholder="Mot de passe .. كلمة السر"></asp:TextBox>
                    </div>
                </div>
                <div class="form-actions">
                    <label class="checkbox">
                        <%--<input type="checkbox" name="remember" value="1" />
                        Remember me--%>
                    </label>
                    <asp:Image ID="SecurityCaptchaImage" runat="server" AlternateText="Code de securite / رمز التحقق" />
                    <asp:Label runat="server" AssociatedControlID="SecurityCaptchaInput" Text="Code de securite / رمز التحقق" />
                    <asp:TextBox ID="SecurityCaptchaInput" runat="server" MaxLength="6" CssClass="form-control" autocomplete="off" />
                    <asp:LinkButton runat="server" ID="LinkButton_Login" OnClick="LinkButton_Login_Click" ValidationGroup="LoginValidate" CssClass="btn green-haze pull-right">
                         Connexion<i class="m-icon-swapright m-icon-white"></i>
                    </asp:LinkButton>
                    <br />
                    <br />
                </div>
                <div class="forget-password">
                    <h4>
                        <span>Mot de passe oublié ?</span>
                    </h4>
                    <p>
                        Pas de soucis, cliquez sur le lien ci-dessous pour réinitialiser votre mot de passe.
                    </p>
                    <p><a href="javascript:;" id="forget-password">Réinitialiser le mot de passe</a></p>
                </div>
            </div>
            <!-- END LOGIN FORM -->
            <!-- BEGIN FORGOT PASSWORD FORM -->
            <div class="forget-form">
                <h3 style="font-size: 20px;">Mot de passe oublié ?
                </h3>
                <div class="alert alert-danger" visible="false" runat="server" id="Div_ResetPasswordAlert">
                </div>
                <div>
                    <p>
                        Entrez votre adresse e-mail ci-dessous pour réinitialiser votre mot de passe.
                    </p>
                </div>
                <br />
                <div class="form-group">
                    <asp:RequiredFieldValidator runat="server" ValidationGroup="ResetPasswordValidate" Display="Dynamic" ControlToValidate="TextBox_EmailForResetPassword" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
                    </asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="ResetPasswordValidate" Display="Dynamic"
                        ControlToValidate="TextBox_EmailForResetPassword"
                        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">
                        <i class="fa fa-warning tooltips"></i> Email invalide
                    </asp:RegularExpressionValidator>
                    <div class="input-icon">
                        <i class="fa fa-envelope"></i>
                        <asp:TextBox runat="server" ID="TextBox_EmailForResetPassword" CssClass="form-control placeholder-no-fix" placeholder="Email .. البريد الإلكتروني"></asp:TextBox>
                    </div>
                </div>
                <div class="form-actions">
                    <button type="button" id="back-btn" class="btn">
                        <i class="m-icon-swapleft"></i>Retourner
                    </button>
                    <asp:LinkButton runat="server" ID="LinkButton_ValidateResetPassword" ValidationGroup="ResetPasswordValidate" OnClick="LinkButton_ValidateResetPassword_Click" CssClass="btn green-haze pull-right">
                         Soumettre <i class="m-icon-swapright m-icon-white"></i>
                    </asp:LinkButton>
                </div>
            </div>
            <!-- END FORGOT PASSWORD FORM -->
            <div id="LoginInformationModal" class="modal fade" tabindex="-1" role="dialog" aria-labelledby="myModalLabelLogin" aria-hidden="true">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                            <h4 class="modal-title" style="">Succès
                            </h4>
                        </div>
                        <div class="modal-body" style="text-align: center">
                            <img src="images/Success.jpg" />
                            <h4 id="LoginInformationModalMessage" runat="server">!</h4>
                        </div>
                        <div class="modal-footer">
                            <button type="button" onclick="window.location = 'Login.aspx';" class="btn blue">OK</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <!-- END LOGIN -->
        <!-- BEGIN COPYRIGHT -->
        <div class="copyright">
            2024 &copy; MIC SI PLASTIQUE.
        </div>
        <!-- END COPYRIGHT -->
        <!-- BEGIN JAVASCRIPTS(Load javascripts at bottom, this will reduce page load time) -->
        <!-- BEGIN CORE PLUGINS -->
        <!--[if lt IE 9]>
<script src="assets/global/plugins/respond.min.js"></script>
<script src="assets/global/plugins/excanvas.min.js"></script> 
<![endif]-->
        <script src="assets/global/plugins/jquery.min.js" type="text/javascript"></script>
        <script src="assets/global/plugins/jquery-migrate.min.js" type="text/javascript"></script>
        <script src="assets/global/plugins/bootstrap/js/bootstrap.min.js" type="text/javascript"></script>
        <script src="assets/global/plugins/jquery.blockui.min.js" type="text/javascript"></script>
        <script src="assets/global/plugins/uniform/jquery.uniform.min.js" type="text/javascript"></script>
        <script src="assets/global/plugins/jquery.cokie.min.js" type="text/javascript"></script>
        <!-- END CORE PLUGINS -->
        <!-- BEGIN PAGE LEVEL PLUGINS -->
        <script src="assets/global/plugins/jquery-validation/js/jquery.validate.min.js" type="text/javascript"></script>
        <script type="text/javascript" src="assets/global/plugins/select2/select2.min.js"></script>
        <!-- END PAGE LEVEL PLUGINS -->
        <!-- BEGIN PAGE LEVEL SCRIPTS -->
        <script src="assets/global/scripts/metronic.js" type="text/javascript"></script>
        <script src="assets/admin/layout/scripts/layout.js" type="text/javascript"></script>
        <script src="assets/admin/layout/scripts/demo.js" type="text/javascript"></script>
        <script src="assets/admin/pages/scripts/login.js" type="text/javascript"></script>
        <!-- END PAGE LEVEL SCRIPTS -->
        <script>
            jQuery(document).ready(function () {
                Metronic.init(); // init metronic core components
                Layout.init(); // init current layout
                Login.init();
                Demo.init();
            });


            function ShowRestPasswordFrom() {
                jQuery('.login-form').hide();
                jQuery('.forget-form').show();
            }

            function ShowRestPasswordFormAndModal() {
                jQuery('.login-form').hide();
                jQuery('.forget-form').show();
                $('#LoginInformationModal').modal();
            }

            function ShowSignUpaForm() {
                jQuery('.login-form').hide();
                jQuery('.register-form').show();
            }

            function ShowSignUpaFormAndModal() {
                jQuery('.login-form').hide();
                jQuery('.register-form').show();
                $('#LoginInformationModal').modal();
            }

            function redirect(lien) {

                window.location.href = lien;

            }
        </script>
        <!-- END JAVASCRIPTS -->
    </form>
</body>
<!-- END BODY -->
</html>

