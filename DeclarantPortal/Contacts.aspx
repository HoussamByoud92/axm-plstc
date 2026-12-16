<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Contacts.aspx.cs" Inherits="DeclarantPortal.Contacts" %>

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
    </style>
</head>
<body>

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

                            <a href="ContactsAr.aspx" style="text-decoration: none">العربية
                            </a>
                            <a href="Contacts.aspx" style="text-decoration: none">| Français
                            </a>

                        </ul>
                    </div>
                    <!-- END TOP NAVIGATION MENU -->

                </div>
            </div>
        </div>
        <!-- END HEADER TOP -->
        <!-- BEGIN HEADER MENU -->
        <div class="page-header-menu">
            <div class="container">
                <!-- BEGIN HEADER SEARCH BOX -->
                <%--  <form class="search-form" action="Login.aspx" method="GET">
                    <div class="input-group">
                        <input type="text" class="form-control" placeholder="Recherche" name="query">
                        <span class="input-group-btn">
                            <a href="javascript:;" class="btn submit"><i class="icon-magnifier"></i></a>
                        </span>
                    </div>
                </form>--%>
                <!-- END HEADER SEARCH BOX -->
                <!-- BEGIN MEGA MENU -->
                <!-- DOC: Apply "hor-menu-light" class after the "hor-menu" class below to have a horizontal menu with white background -->
                <!-- DOC: Remove data-hover="dropdown" and data-close-others="true" attributes below to disable the dropdown opening on mouse hover -->
                <div class="hor-menu">
                    <ul class="nav navbar-nav">
                        <li class="active">
                            <a href="Login.aspx">Accueil</a>
                        </li>
                        <li class="active">
                            <a href="ServicesDeclaration.aspx">Services</a>
                        </li>
                        <li class="active">
                            <a href="Reglementations.aspx">Réglementation</a>
                        </li>
                        <%--  <li class="active">
                            <a href="Login.aspx">Avis et annonces</a>
                        </li>--%>
                        <li style="background-color: #DB8F1D">
                            <a href="Contacts.aspx">Contacts</a>
                        </li>
                    </ul>
                </div>
                <!-- END MEGA MENU -->
            </div>
        </div>
        <!-- END HEADER MENU -->
    </div>
    <!-- END HEADER -->
    <!-- BEGIN PAGE CONTAINER -->
    <div class="page-container">
      
        <div class="page-content">

            <div class="container">

                <!-- END PAGE BREADCRUMB -->
                <!-- BEGIN PAGE CONTENT INNER -->
                <div class="row margin-top-10">
                    <table>
                        <tr>
                            <td style="width: 20px; background-color: #444d58"></td>
                            <td style="width: 10%"></td>
                            <td>
                                <div class="col-md-12" style="text-align: left">
                                    <!-- Google Map -->
                                    <div class="row">

                                        <div class="col-md-12">

                                            <strong>
                                                <asp:Literal ID="Literal2" runat="server" Text="" meta:resourcekey="Literal11Resource1">

                                                <font size="3">Direction de la Coordination et du Suivi de <br /> l’Action des Services Déconcentrés (DCSASD)</font>
                                                </asp:Literal>
                                            </strong>
                                            <br />
                                            <br />
                                            <address>
                                                <strong>
                                                    <asp:Literal ID="Literal11" runat="server" Text="Adresse : " meta:resourcekey="Literal11Resource1"></asp:Literal>
                                                </strong>


                                                <asp:Literal ID="Literal10" runat="server" Text="1, Avenue Tadla Quartier Mabella, Rabat" meta:resourcekey="Literal10Resource1"></asp:Literal>

                                            </address>
                                            <address>
                                                <strong>
                                                    <asp:Literal ID="Literal13" runat="server" Text="Téléphone  :" meta:resourcekey="Literal13Resource1"></asp:Literal></strong>
                                                +212 (0) 5 37 65 17 13
                                            </address>
                                            <address>
                                                <strong>
                                                    <asp:Literal ID="Literal1" runat="server" Text="Fax   :" meta:resourcekey="Literal13Resource1"></asp:Literal></strong>
                                                +212 (0) 5 37 65 04 17
                                            </address>
                                            <address>
                                                <strong>
                                                    <asp:Literal ID="Literal12" runat="server" Text="Email :" meta:resourcekey="Literal12Resource1"></asp:Literal></strong>
                                                <a href="mailto:#"><font color="black">splastic@mcinet.gov.ma </font></a>
                                            </address>


                                        </div>
                                    </div>

                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td></td>
                            <td>
                                    <br />
                                <a  href="https://web.facebook.com/miciengov" target="_blank">
                                    <img width="20" height="25" src="images/1.png" />
                                </a>
                         &nbsp; &nbsp;
                                <a href="http://instagram.com/mcinet.gov.ma" target="_blank">
                                    <img width="20" height="25" src="images/2.png" />
                                </a>
                         &nbsp; &nbsp;
                                <a href="https://www.youtube.com/c/IndustrieMaroc" target="_blank">
                                    <img width="20" height="25" src="images/3.png" />
                                </a>
                         &nbsp; &nbsp;
                                <a href="https://x.com/mcinetgov_ma" target="_blank">
                                    <img width="20" height="25" src="images/4.png" />
                                </a>
                         &nbsp; &nbsp;
                                <a href="https://www.linkedin.com/company/miicen" target="_blank">
                                    <img width="20" height="25" src="images/5.png" />
                                </a>


                            </td>
                        </tr>
                    </table>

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
                <div class="col-md-12 col-sm-12 col-xs-12 footer-block" style="text-align: center;">
                    <%--   <h2>Royaume du Maroc</h2>--%>
                    <p>
                        2024© copyright | Royaume du Maroc Ministère de I'lndustrie et du 

                        <br />
                        Commerce - Tous droits réservés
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
