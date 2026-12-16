<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReglementationsAr.aspx.cs" Inherits="DeclarantPortal.ReglementationsAr" %>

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
                     <center>   <img src="authentication/imgs/logo2023.png" alt="logo" /></center>

                    </div>

                    <!-- BEGIN TOP NAVIGATION MENU -->
                    <div class="col-md-2">
                        <br />
                        <ul style="font-size: 11px; font-family: Arial">

                            <a href="ReglementationsAr.aspx" style="text-decoration: none">العربية
                            </a>
                            <a href="Reglementations.aspx" style="text-decoration: none">| Français
                            </a>

                        </ul>
                    </div>
                    <!-- END TOP NAVIGATION MENU -->

                </div>
            </div>
        </div>
        <!-- END HEADER TOP -->
         <div class="page-header-menu" style="direction: rtl;text-align: center;float:right;width:100%">
            <div class="container" style="direction: rtl; text-align: center;float:right">            
                <div class="hor-menu" style="direction: rtl; text-align: center;float:right">
                    <ul class="nav navbar-nav">
                       
                        <li class="active">
                            <a href="ContactsAr.aspx">اتصال</a>
                        </li>
                        <li style="background-color: #DB8F1D">
                            <a href="ReglementationsAr.aspx">النصوص التشريعية</a>
                        </li>
                        <li  class="active">
                            <a href="ServicesDeclarationAr.aspx">خدمات</a>
                        </li>
                        <li class="active">
                            <a href="LoginAr.aspx">الرئيسية</a>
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
        <%--  <!-- BEGIN PAGE HEAD -->
        <div class="page-head">
            <div class="row">
                <div class="col-md-2"></div>
                <div class="col-md-3" style="height: 60px;">
                    <div class="page-title" style="padding: 0; top: 60%; position: absolute;">
                        <h1>Accueil <small>>Authentification</small></h1>
                    </div>
                    <!-- END PAGE TITLE -->
                    <!-- BEGIN PAGE TOOLBAR -->
                    <div class="page-toolbar">
                    </div>
                    <!-- END PAGE TOOLBAR -->
                </div>
                <div class="col-md-7">
                    <div style="width: 100%;">
                        <img src="authentication/imgs/logo2023.png" alt="logo" class="logo-default" width="300px" />
                    </div>
                </div>
            </div>


        </div>
        <!-- END PAGE HEAD -->--%>
        <!-- BEGIN PAGE CONTENT -->
        <div class="page-content video-container">

            <div class="container">
                <!-- BEGIN PAGE BREADCRUMB -->
                <ul class="page-breadcrumb breadcrumb hide">
                    <li>
                        <a href="#">Home</a><i class="fa fa-circle"></i>
                    </li>
                    <li class="active">Dashboard
                    </li>
                </ul>
                <!-- END PAGE BREADCRUMB -->
                <!-- BEGIN PAGE CONTENT INNER -->
                <div class="row margin-top-10">


                    <table   border="0" bordercolor="#333333" width="100%" style="text-align: right; background-color: white;border-spacing: 15px;">

                        <tr style="background-color: #444d58">
                            <td style="color: white; font-size: medium; width: 10%; align-content: center">الفرنسية</td>
                            <td style="color: white; font-size: medium; width: 10%; align-content: center">العربية</td>
                            <td style="height: 50px"></td>
                             <td style="height: 50px"></td>
                        </tr>
                        <tr>
                            <td><a href="Reglementation/f1.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td><a href="Reglementation/a1.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td style="height: 50px">ظهير شريف رقم 1-19-126 صادر في 16 ربيع الآخر 1441 (13 ديسمبر 2019) بإصدار القانون رقم 57-18 بتعديل وتتميم القانون رقم 77-15</td>
                             <td rowspan="10" style="width: 20px">&nbsp; </td>
                        </tr>
                        <tr>
                            <td><a href="Reglementation/f2.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td><a href="Reglementation/a2.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td style="height: 50px">ظهير شريف رقم 1.15.148 صادر في 25 من صفر 1437 (7 ديسمبر 2015) بإصدار القانون رقم 77.15 القاضي بمنع صنع الأكياس من مادة البلاستيك واستيرادها وتصديرها وتسويقها واستعمالها</td>
                        </tr>
                        <tr>


                            <td><a href="Reglementation/f3.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td><a href="Reglementation/a3.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td style="height: 50px">مرسوم رقم 174.16.2 صادر في 25 جمادى الآخرة 1437 (4 أبريل 2016) يتعلق بتطبيق بعض أحكام القانون رقم 15.77 المتعلق بمنع تصنيع واستيراد وتصدير وتسويق واستعمال الأكياس البلاستيكي</td>
                        </tr>
                        <tr>


                            <td><a href="Reglementation/f4.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                           
                            <td><a href="Reglementation/a4.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td> 
                            <td style="height: 50px">مرسوم رقم 641-20-2 صادر في 23 ربيع الآخر 1442 (9 ديسمبر 2020) يعدل ويكمل المرسوم رقم 174-16-2 مؤرخ في 25 جمادى الآخرة 1437 (4 أبريل 2016) المتخذ لتطبيق بعض أحكام القانون رقم 77-15</td>
                        </tr>
                        <tr>


                            <td><a href="Reglementation/f5.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td><a href="Reglementation/a5.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td style="height: 50px">القرارات لتطبيق أحكام المرسوم رقم 2.16.74 تاريخ 4 أبريل 2016 (نسخة 27 يونيو 2016) </td>
                        </tr>
                        <tr>


                            <td><a href="Reglementation/f6.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td><a href="Reglementation/a6.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td style="height: 50px">القرارات لتطبيق أحكام المرسوم رقم 2.16.74 تاريخ 4 أبريل 2016 (نسخة 17 أكتوبر 2016)</td>
                        </tr>
                        <tr>
                            <td></td>
                            <td><a href="Reglementation/a7.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td style="height: 50px">القرارات المشتركة لتطبيق أحكام المرسوم رقم 2.20.641 تاريخ 9 ديسمبر 2020 </td>

                        </tr>
                        <tr>
                            <td></td>

                            <td><a href="Reglementation/a8.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td style="height: 50px">قرار لوزير الصناعة والتجارة بتطبيق مقتضيات المادة 3.1 من المرسوم رقم 2.16.174</td>
                        </tr>
                        <tr>
                            <td></td>

                            <td><a href="Reglementation/a9.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td style="height: 50px">قرار لوزير الصناعة والتجارة بتطبيق مقتضيات المادة 2.1 من المرسوم رقم 2.16.174 </td>
                        </tr>
                        <tr>
                            <td></td>

                            <td><a href="Reglementation/a10.pdf">
                                <img width="50" height="50" src="images/pdf.png" />
                            </a>.</td>
                            <td style="height: 50px">قرار لوزير الصناعة والتجارة بتطبيق مقتضيات المادة 2.3 من المرسوم رقم 2.16.174 </td>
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
                <div class="col-md-12 col-sm-12 col-xs-12 footer-block" style="direction: rtl; text-align: center;float:right">
                <%--    <h2>المملكة المغربية</h2>--%>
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
