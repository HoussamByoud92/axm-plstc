<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LoginAr.aspx.cs" Inherits="DeclarantPortal.LoginAr" %>

<%@ Register Src="~/UserControls/Common/CaptchaControl.ascx" TagPrefix="uc1" TagName="CaptchaControl" %>
<!DOCTYPE html>
<html lang="fr" dir="ltr">
<head>
    <meta charset="utf-8">
    <title>MIC SI Plastique | Authentification</title>
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta content="width=device-width, initial-scale=1" name="viewport">
    <meta content="" name="description">
    <meta content="" name="author">
    <!-- BEGIN GLOBAL MANDATORY STYLES -->
    <link href="http://fonts.googleapis.com/css?family=Open+Sans:400,300,600,700&subset=all" rel="stylesheet" type="text/css">
    <link href="../../assets/global/plugins/font-awesome/css/font-awesome.min.css" rel="stylesheet" type="text/css">
    <link href="../../assets/global/plugins/simple-line-icons/simple-line-icons.min.css" rel="stylesheet" type="text/css">
    <link href="../../assets/global/plugins/bootstrap/css/bootstrap.min.css" rel="stylesheet" type="text/css">
    <link href="../../assets/global/plugins/uniform/css/uniform.default.css" rel="stylesheet" type="text/css">
    <!-- END GLOBAL MANDATORY STYLES -->
    <!-- BEGIN PAGE LEVEL PLUGIN STYLES -->
    <link href="../../assets/global/plugins/jqvmap/jqvmap/jqvmap.css" rel="stylesheet" type="text/css">
    <link href="../../assets/global/plugins/morris/morris.css" rel="stylesheet" type="text/css">
    <!-- END PAGE LEVEL PLUGIN STYLES -->
    <!-- BEGIN PAGE STYLES -->
    <link href="../../assets/admin/pages/css/tasks.css" rel="stylesheet" type="text/css" />
    <!-- END PAGE STYLES -->
    <!-- BEGIN THEME STYLES -->
    <!-- DOC: To use 'rounded corners' style just load 'components-rounded.css' stylesheet instead of 'components.css' in the below style tag -->
    <link href="../../assets/global/css/components-rounded.css" id="style_components" rel="stylesheet" type="text/css">
    <link href="../../assets/global/css/plugins.css" rel="stylesheet" type="text/css">
    <link href="../../assets/admin/layout3/css/layout.css" rel="stylesheet" type="text/css">
    <link href="../../assets/admin/layout3/css/themes/default.css" rel="stylesheet" type="text/css" id="style_color">
    <link href="../../assets/admin/layout3/css/custom.css" rel="stylesheet" type="text/css">
    <!-- END THEME STYLES -->
    <link rel="shortcut icon" href="favicon.ico">
    <style type="text/css">
        .video-container {
            height: 100%;
            width: 100%;
            position: relative;
        }

            .video-container video {
                width: 100%;
                height: 100%;
                position: absolute;
                object-fit: cover;
                z-index: 0;
            }

            /* Just styling the content of the div, the *magic* in the previous rules */
            .video-container .caption {
                z-index: 1;
                position: relative;
                text-align: center;
                color: #dc0000;
                padding: 10px;
            }

        .Zone {
            display: block;
            width: 100%;
            height: 34px;
            padding: 6px 12px;
            font-size: 14px;
            line-height: 1.42857143;
            color: #ffffff;
            background-color: rgba(0, 0, 0, .6);
            border-radius: 4px;
        }
    </style>
</head>
<body class="login">
    <!-- BEGIN HEADER -->
    <div class="page-header">
        <!-- BEGIN HEADER TOP -->
        <div class="page-header-top" style="height: 100px">
            <div class="container">
                <div class="row">

                    <!-- BEGIN LOGO -->
                    <div class="col-md-2">
                        <a href="Login.aspx">
                            <img src="authentication/imgs/logomika.png" alt="logo" class="logo-default" style="margin-top: 0" /></a>

                    </div>
                    <!-- END LOGO -->
                    <div class="col-md-8">
                        <center>
                            <img src="authentication/imgs/logo2023.png" alt="logo" /></center>

                    </div>

                    <!-- BEGIN TOP NAVIGATION MENU -->
                    <div class="col-md-2">
                        <br />
                        <ul style="font-size: 11px; font-family: Arial">

                            <a href="loginAr.aspx" style="text-decoration: none">العربية
                            </a>
                            <a href="login.aspx" style="text-decoration: none">| Français
                            </a>

                        </ul>
                    </div>
                    <!-- END TOP NAVIGATION MENU -->

                </div>
            </div>
        </div>
        <!-- END HEADER TOP -->
        <!-- BEGIN HEADER MENU -->
        <div class="page-header-menu" style="direction: rtl; text-align: center; float: right; width: 100%">
            <div class="container" style="direction: rtl; text-align: center; float: right">

                <div class="hor-menu" style="direction: rtl; text-align: center; float: right">
                    <ul class="nav navbar-nav">
                        <li>
                            <a href="#">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</a>
                        </li>
                        <li class="active">
                            <a href="ContactsAr.aspx">اتصال</a>
                        </li>
                        <li class="active">
                            <a href="ReglementationsAr.aspx">النصوص التشريعية</a>
                        </li>
                        <li class="active">
                            <a href="ServicesDeclarationAr.aspx">خدمات</a>
                        </li>
                        <li style="background-color: #DB8F1D">
                            <a href="LoginAr.aspx">الرئيسية</a>
                        </li>

                    </ul>
                </div>
                <!-- END MEGA MENU -->


                <%--   <form class="search-form" action="LoginAr.aspx" method="GET">
                    <div class="input-group" >
                        <input type="text" class="form-control" style="color:white" placeholder="بحث" name="query">
                        <span class="input-group-btn">
                            <a href="javascript:;" class="btn submit"><i class="icon-magnifier"></i></a>
                        </span>
                    </div>
                </form>--%>
            </div>
        </div>
        <!-- END HEADER MENU -->
    </div>
    <!-- END HEADER -->
    <!-- BEGIN PAGE CONTAINER -->
    <div class="page-container" style="direction: rtl">
        <!-- BEGIN PAGE CONTENT -->
        <div class="page-content video-container" style="direction: rtl">
            <video autoplay muted loop>
                <source src="authentication/imgs/video.mp4" type="video/mp4" />
            </video>
            <div class="container" style="direction: rtl">
                <!-- BEGIN PAGE CONTENT INNER -->
                <div class="row margin-top-10" style="direction: rtl">


                    <div class="col-md-6 col-sm-12">

                        <form class="" runat="server" style="margin-top: 100px; background-color: #f0f8ff7d; width: 330px;">
                            <asp:Panel ID="Panel1" runat="server" DefaultButton="Button_Authenticate">
                                <div class="row">
                                    <asp:Label runat="server" ID="lblErreur" ForeColor="Red" Text="Identifiant incorrect" Visible="false" />
                                </div>
                                <div class="alert alert-danger" visible="false" runat="server" id="Alert_IncorrectEmailOrPassword">
                                </div>
                                <div class="alert alert-danger" visible="false" runat="server">
                                    <button class="close" data-close="alert"></button>
                                    <span>Entrez votre e-mail et votre mot de passe. </span>
                                </div>
                                <div class="form-group">
                                    <div class="col-md-12">
                                        <br />
                                        <%-- <label><b>اسم المستخدم</b></label>--%>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" Display="Dynamic" ControlToValidate="TextBox_Email" runat="server" ValidationGroup="LoginValidate" ForeColor="Red" SetFocusOnError="true">
                                       <i class="fa fa-exclamation-triangle"></i>
                                        </asp:RequiredFieldValidator>
                                        <div class="input-group">
                                            <%-- <div class="input-group-prepend">
                                                <span class="input-group-text"><i class="fa fa-user"></i></span>
                                            </div>--%>
                                            <asp:TextBox ID="TextBox_Email" placeholder="اسم المستخدم" Text="" runat="server" CssClass="Zone" type="input" Width="300px" />
                                        </div>
                                        <br />
                                        <%-- <small class="text-muted"><b>الرجاء إدخال اسم المستخدم الخاص بك</b>
                                        </small>--%>
                                    </div>
                                </div>
                                <div class="form-group">
                                    <div class="col-md-12">
                                        <%--   <label><b>كلمة المرور</b></label>--%>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="TextBox_Password" runat="server" ValidationGroup="LoginValidate" ForeColor="Red" SetFocusOnError="true">
                                        <i class="fa fa-exclamation-triangle"></i>
                                        </asp:RequiredFieldValidator>
                                        <div class="input-group">
                                            <%--   <div class="input-group-prepend">
                                                <span class="input-group-text"><i class="fa fa-lock"></i></span>
                                            </div>--%>
                                            <asp:TextBox runat="server" placeholder="كلمة المرور" ID="TextBox_Password" CssClass="Zone" type="password"
                                                autocomplete="off" name="password" Width="300px" />
                                        </div>
                                        <br />
                                        <%--      <small class="text-muted"><b>ادخل كلمة المرور</b>
                                        </small>--%>
                                    </div>
                                </div>
                                <div>
                                    <uc1:CaptchaControl runat="server" ID="CaptchaControl1" Visible="false" />
                                </div>
                                <div>
                                    <div runat="server" id="AlertPanel" visible="False">
                                        <div class="alert alert-danger display-hide">
                                            <button class="close" data-close="alert"></button>
                                            <asp:Label runat="server" ID="ErrorMessage"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                           
                            <div class="col-md-6">

                                <asp:Image ID="SecurityCaptchaImage" runat="server" AlternateText="Code de securite / رمز التحقق" />

                                <asp:Label runat="server" AssociatedControlID="SecurityCaptchaInput" Text="Code de securite / رمز التحقق" />

                                <asp:TextBox ID="SecurityCaptchaInput" runat="server" MaxLength="6" CssClass="form-control" autocomplete="off" />

                                <asp:Button ID="Button_Authenticate" runat="server" class="btn btn-primary" Style="background-color: rgba(0, 0, 0, .6);" Text="تسجيل الدخول"
                                    ValidationGroup="LoginValidate" UseSubmitBehavior="false" OnClick="Button_Authenticate_Click" Width="100%" />

                            </div>
                            <div class="col-md-6">

                                <div class="forget-password">

                                    <p><a href="javascript:;" id="forget-password" style="color: white">نسيت كلمة السر ؟</a></p>
                                </div>
                                <div class="create-account">
                                    <p>
                                        <a href="javascript:;" id="register-btn" style="color: white">إنشاء حساب</a>
                                    </p>
                                </div>
                            </div>
                            
                            <!-- END LOGIN FORM -->
                        
                             </asp:Panel>
                            
                            
                            
                            
                            
                            
                            
                            <!-- BEGIN FORGOT PASSWORD FORM -->
                            <div class="forget-form" style="display: none">
                                <div class="form-group">
                                    <div class="alert alert-danger" visible="false" runat="server" id="Div_ResetPasswordAlert"></div>
                                    <div>
                                        <p>
                                            &nbsp;أدخل عنوان بريدك الإلكتروني أدناه لإعادة تعيين كلمة المرور الخاصة بك                  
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
                                            <asp:TextBox runat="server" ID="TextBox_EmailForResetPassword" CssClass="form-control placeholder-no-fix" placeholder=" .. البريد الإلكتروني"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="form-actions">
                                        <button type="button" id="back-btn" class="btn">
                                            <i class="m-icon-swapleft"></i>الغاء 
                                        </button>
                                        <asp:LinkButton runat="server" ID="LinkButton_ValidateResetPassword" ValidationGroup="ResetPasswordValidate" OnClick="LinkButton_ValidateResetPassword_Click" CssClass="btn green-haze pull-right">
                         ارسال   <i class="m-icon-swapright m-icon-white"></i>
                                        </asp:LinkButton>

                                    </div>
                                </div>
                            </div>
                            <!-- END FORGOT PASSWORD FORM -->
                            <!-- BEGIN REGISTRATION FORM -->
                            <div class="register-form" style="display: none">
                                <div class="form-group">
                                    <p>
                                        &nbsp;أدخل تفاصيل حسابك أدناه                     
                                    </p>
                                    <br />
                                    <div class="form-group">
                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="SignUpValidate" Display="Dynamic" ControlToValidate="TextBox_SignUpFullName" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
                                        </asp:RequiredFieldValidator>
                                        <label class="control-label visible-ie8 visible-ie9">Nom complet</label>
                                        <div class="input-icon">
                                            <i class="fa fa-font"></i>
                                            <asp:TextBox runat="server" ID="TextBox_SignUpFullName" CssClass="form-control placeholder-no-fix" placeholder=" .. الاسم بالكامل"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="SignUpValidate" Display="Dynamic" ControlToValidate="TextBox_SignUpEmail" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
                                        </asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator runat="server" ForeColor="Red" ValidationGroup="SignUpValidate" Display="Dynamic"
                                            ControlToValidate="TextBox_SignUpEmail"
                                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">
                        <i class="fa fa-warning tooltips"></i> Email invalide 
                                        </asp:RegularExpressionValidator>
                                      <%--  <asp:CustomValidator ID="CustomValidator_UniqueEmail" runat="server" ValidationGroup="SignUpValidate" ControlToValidate="TextBox_SignUpEmail" OnServerValidate="CustomValidator_UniqueEmail_ServerValidate" ForeColor="Red" Display="Dynamic" SetFocusOnError="true">
                        <i class="fa fa-warning tooltips"></i> Cette adresse e-mail est déjà utilisée, essayez une autre adresse
                                        </asp:CustomValidator>--%>
                                        <!--ie8, ie9 does not support html5 placeholder, so we just show field title for that-->
                                        <label class="control-label visible-ie8 visible-ie9">Email</label>
                                        <div class="input-icon">
                                            <i class="fa fa-envelope"></i>
                                            <asp:TextBox runat="server" ID="TextBox_SignUpEmail" CssClass="form-control placeholder-no-fix" placeholder=" .. البريد الإلكتروني"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="SignUpValidate" Display="Dynamic" ControlToValidate="TextBox_SignUpPassword" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
                                        </asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator Display="Dynamic" ID="RegularExpressionValidator_PasswordLength" ErrorMessage="Mot de passe trop court (minimum 8)" ForeColor="Red"
                                            ValidationExpression="^[\s\S]{8,30}$" ControlToValidate="TextBox_SignUpPassword" runat="server" ValidationGroup="SignUpValidate">
                        <br />Mot de passe trop court (minimum 8)
                                        </asp:RegularExpressionValidator>
                                        <asp:RegularExpressionValidator Display="Dynamic" ID="RegularExpressionValidator_StrongPassword" ErrorMessage="Mot de passe doit contenir des lettres des chiffres et des caractères spéciaux" ForeColor="Red"
                                            ValidationExpression="(?=^.{0,30}$)(?=.*\d)(?=.*[a-zA-Z])(?=.*[!@#$%^&*()_+}{:;'?/>.<,])(?!.*\s).*$" ControlToValidate="TextBox_SignUpPassword" runat="server" ValidationGroup="SignUpValidate">
                        <br />Mot de passe doit contenir des lettres des chiffres et des caractères spéciaux
                                        </asp:RegularExpressionValidator>
                                        <label class="control-label visible-ie8 visible-ie9">Mot de passe</label>
                                        <div class="input-icon">
                                            <i class="fa fa-lock"></i>
                                            <asp:TextBox runat="server" ID="TextBox_SignUpPassword" CssClass="form-control placeholder-no-fix" TextMode="Password" placeholder=" .. كلمة المرور"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <asp:CompareValidator Display="Dynamic" ForeColor="Red" runat="server" ControlToValidate="TextBox_SignUpPassword" ControlToCompare="TextBox_SignUpConfirmPassword" Operator="Equal" ValidationGroup="SignUpValidate">
                          Les mots de passe ne sont pas semblable
                                        </asp:CompareValidator>
                                        <label class="control-label visible-ie8 visible-ie9">Retaper votre mot de passe</label>
                                        <div class="controls">
                                            <div class="input-icon">
                                                <i class="fa fa-check"></i>
                                                <asp:TextBox runat="server" ID="TextBox_SignUpConfirmPassword" CssClass="form-control placeholder-no-fix" TextMode="Password" placeholder="..أعد كتابة كلمة المرور الخاصة بك"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <div id="register_tnc_error">
                                        </div>
                                    </div>
                                    <div class="form-actions">
                                        <button id="register-back-btn" type="button" class="btn">
                                            <i class="m-icon-swapleft"></i>الغاء
                                        </button>
                                        <asp:LinkButton ID="LinkButton_SignUp" ValidationGroup="SignUpValidate" runat="server" OnClick="LinkButton_SignUp_Click" CssClass="btn green-haze pull-right">
                        تسجيل  <i class="m-icon-swapright m-icon-white"></i>
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                            <!-- END REGISTRATION FORM -->
                            <div id="LoginInformationModal" class="modal fade" tabindex="-1" role="dialog" aria-labelledby="myModalLabelLogin" aria-hidden="true">
                                <div class="modal-dialog">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                            <h4 class="modal-title" style="">Succès
                                <span style="direction: rtl; float: right; margin-right: 10px;">نجاح</span>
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


                           


                            <div class="col-md-12">
                                 <br /> <br /> <br /> <br /> <br /> <br /> <br /> <br /> 
                                <div class="forget-password">

                                    <p style="color: white">مديرية التنسيق و تتبع نشاط المصالح اللاممركزة</p>
                                    <p style="color: white">العنوان : 1شارع تادلة حي مابيلا الرباط</p>
                                    <p style="color: white">الهاتف : 002120537651713</p>
                                    <p style="color: white">الفاكس : 00212537650417</p>
                                    <p style="color: white">البريد الالكتروني : splastic@mcinet.gov.ma</p>

                                </div>

                            </div>
                        </form>
                    </div>
                    <div class="col-md-2 col-sm-12"></div>

                    <div class="col-md-4 col-sm-12" style="direction: rtl">
                        <div class="row" style="direction: rtl">
                            <div class="col-md-12">
                                <b style="color: white">مرحبًا بكم في بوابة الإعلان عبر الإنترنت للأنشطة وتقييمات مواد البلاستيك وفقًا للقانون 57-18</b>
                            </div>
                            <div class="col-md-12">
                                <img src="authentication/imgs/plastic1.png" style="width: 100%;" />
                            </div>
                            <div class="col-md-12">
                                <iframe width="100%" src="https://www.youtube.com/embed/pA9OXj0Li8s" title="YouTube video player" frameborder="0" allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share" allowfullscreen></iframe>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- END PAGE CONTENT INNER -->
            </div>
        </div>
        <!-- END PAGE CONTENT -->
    </div>
    <!-- END PAGE CONTAINER -->
    <!-- BEGIN PRE-FOOTER -->
    <div class="page-prefooter">
        <div class="container">
            <div class="row">
                <div class="col-md-12 col-sm-12 col-xs-12 footer-block" style="direction: rtl; text-align: center; float: right">
                    <%--    <h2>المملكة المغربية</h2>--%>
                    <h2>
                        <a href="https://web.facebook.com/miciengov" target="_blank">
                            <img width="20" height="25" src="images/1.png" />
                        </a>
                        &nbsp;
                                <a href="http://instagram.com/mcinet.gov.ma" target="_blank">
                                    <img width="20" height="25" src="images/2.png" />
                                </a>
                        &nbsp;
                                <a href="https://www.youtube.com/c/IndustrieMaroc" target="_blank">
                                    <img width="20" height="25" src="images/3.png" />
                                </a>
                        &nbsp;
                                <a href="https://x.com/mcinetgov_ma" target="_blank">
                                    <img width="20" height="25" src="images/4.png" />
                                </a>
                        &nbsp;
                                <a href="https://www.linkedin.com/company/miicen" target="_blank">
                                    <img width="20" height="25" src="images/5.png" />
                                </a>

                    </h2>
                    <p>
                        2024 ©حقوق النشر |  المملكة المغربية وزارة الصناعة والتجارة 
                        <br />
                        جميع الحقوق محفوظة 

                    </p>
                </div>
            </div>
        </div>
    </div>
    <!-- END PRE-FOOTER -->
    <!-- BEGIN FOOTER -->

    <div class="scroll-to-top">
        <i class="icon-arrow-up"></i>
    </div>
    <!-- END FOOTER -->
    <!-- BEGIN JAVASCRIPTS (Load javascripts at bottom, this will reduce page load time) -->
    <!-- BEGIN CORE PLUGINS -->
    <!--[if lt IE 9]>
<script src="../../assets/global/plugins/respond.min.js"></script>
<script src="../../assets/global/plugins/excanvas.min.js"></script> 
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

    </script>
    <!-- END JAVASCRIPTS -->


</body>
</html>
