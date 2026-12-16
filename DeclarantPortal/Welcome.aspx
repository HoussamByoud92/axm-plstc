<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Welcome.aspx.cs" Inherits="DeclarantPortal.Welcome" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <title>MIC SI Plastique</title>
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta content="width=device-width, initial-scale=1.0" name="viewport" />
    <meta http-equiv="Content-type" content="text/html; charset=utf-8">
    <meta content="" name="description" />
    <meta content="" name="author" />
    <!-- BEGIN GLOBAL MANDATORY STYLES -->
    <link href="https://fonts.googleapis.com/css?family=Open+Sans:400,300,600,700&subset=all" rel="stylesheet" type="text/css" />
    <link href="../assets/global/plugins/font-awesome/css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../assets/global/plugins/simple-line-icons/simple-line-icons.min.css" rel="stylesheet" type="text/css" />
    <link href="../assets/global/plugins/bootstrap/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../assets/global/plugins/uniform/css/uniform.default.css" rel="stylesheet" type="text/css" />
    <link href="../assets/global/plugins/bootstrap-switch/css/bootstrap-switch.min.css" rel="stylesheet" type="text/css" />
    <!-- END GLOBAL MANDATORY STYLES -->
    <!-- BEGIN PAGE LEVEL STYLES -->
    <link rel="stylesheet" type="text/css" href="../assets/global/plugins/clockface/css/clockface.css" />
    <link rel="stylesheet" type="text/css" href="../assets/global/plugins/bootstrap-datepicker/css/datepicker3.css" />
    <link rel="stylesheet" type="text/css" href="../assets/global/plugins/bootstrap-timepicker/css/bootstrap-timepicker.min.css" />
    <link rel="stylesheet" type="text/css" href="../assets/global/plugins/bootstrap-colorpicker/css/colorpicker.css" />
    <link rel="stylesheet" type="text/css" href="../assets/global/plugins/bootstrap-daterangepicker/daterangepicker-bs3.css" />
    <link rel="stylesheet" type="text/css" href="../assets/global/plugins/bootstrap-datetimepicker/css/bootstrap-datetimepicker.min.css" />
    <link rel="stylesheet" type="text/css" href="../assets/global/plugins/select2/select2.css" />
    <link rel="stylesheet" type="text/css" href="../assets/global/plugins/datatables/plugins/bootstrap/dataTables.bootstrap.css" />
    <!-- END PAGE LEVEL STYLES -->
    <!-- BEGIN THEME STYLES -->
    <link href="../assets/global/css/components.css" id="style_components" rel="stylesheet" type="text/css" />
    <link href="../assets/global/css/plugins.css" rel="stylesheet" type="text/css" />
    <link href="../assets/admin/layout/css/layout.css" rel="stylesheet" type="text/css" />
    <link id="style_color" href="../assets/admin/layout/css/themes/darkblue.css" rel="stylesheet" type="text/css" />
    <link href="../assets/admin/layout/css/custom.css" rel="stylesheet" type="text/css" />
    <!-- END THEME STYLES -->
    <link rel="shortcut icon" href="favicon.ico" />

</head>

<body class="page-header-fixed page-quick-sidebar-over-content page-full-width">
    <form id="form1" runat="server">
        <!-- BEGIN HEADER -->
        <div class="page-header navbar navbar-fixed-top">
            <!-- BEGIN HEADER INNER -->
            <div class="page-header-inner">
                <!-- BEGIN LOGO -->
                 <div class="page-logo" style="margin-right: 60px;">
                    <a href="../Accueil.aspx" style="margin-top: 0px">
                        <%-- <img src="../assets/admin/layout/img/logo.png" alt="logo" class="logo-default" />--%>
                        <img src="<%= ResolveUrl("~/images/mci.png")%>" alt="logo" class="logo-default" style="margin-top: 0px; max-height: 100%; width: 266px"/>
                    </a>
                </div>
                <!-- END LOGO -->
                <!-- BEGIN HORIZANTAL MENU -->
                <!-- DOC: Apply "hor-menu-light" class after the "hor-menu" class below to have a horizontal menu with white background -->
                <!-- DOC: This is desktop version of the horizontal menu. The mobile version is defined(duplicated) sidebar menu below. So the horizontal menu has 2 seperate versions -->
                <div class="hor-menu hor-menu-light hidden-sm hidden-xs">
                    <ul class="nav navbar-nav">
                        <!-- DOC: Remove data-hover="dropdown" and data-close-others="true" attributes below to disable the horizontal opening on mouse hover -->
                        <li class="classic-menu-dropdown" id="AccueilLink">
                            <a href="../Welcome.aspx"><asp:Literal ID="Literal7" runat="server" Text="Accueil | الرئيسية" meta:resourcekey="Literal7Resource1" ></asp:Literal> <%--<span class="selected"></span>--%>
                            </a>                            
                        </li>
                        <li class="classic-menu-dropdown" id="MenuLink">
                            <a href="../Menu.aspx"><asp:Literal ID="Literal1" runat="server" Text="Menu | القائمة" meta:resourcekey="Literal1Resource1" ></asp:Literal>
                            </a>
                        </li>
                        <li class="classic-menu-dropdown" id="DownloadLink">
                            <a href="../Download.aspx"><asp:Literal ID="Literal2" runat="server" Text="Téléchargement | تحميل" meta:resourcekey="Literal2Resource1" ></asp:Literal>
                            </a>
                        </li>
                        <li class="classic-menu-dropdown" id="LoginLink">
                            <a href="../Login.aspx"><asp:Literal ID="Literal3" runat="server" Text="Connexion | تسجيل الدخول" meta:resourcekey="Literal3Resource1" ></asp:Literal>
                            </a>
                        </li>
                         <li class="classic-menu-dropdown" id="ContactLink">
                            <a href="../Contact.aspx"><asp:Literal ID="Literal4" runat="server" Text="Contact | اتصال" meta:resourcekey="Literal4Resource1" ></asp:Literal>
                            </a>
                        </li>
                    </ul>
                </div>
                <!-- END HORIZANTAL MENU -->

                <!-- BEGIN RESPONSIVE MENU TOGGLER -->
                <a href="javascript:;" class="menu-toggler responsive-toggler" data-toggle="collapse" data-target=".navbar-collapse"></a>
                <!-- END RESPONSIVE MENU TOGGLER -->

            </div>
            <!-- END HEADER INNER -->
        </div>
        <!-- END HEADER -->
        <div class="clearfix">
        </div>
        <!-- BEGIN CONTAINER -->
        <div class="page-container">
            <!-- BEGIN SIDEBAR -->
            <div class="page-sidebar-wrapper">
                <!-- BEGIN HORIZONTAL RESPONSIVE MENU -->
                <!-- DOC: Set data-auto-scroll="false" to disable the sidebar from auto scrolling/focusing -->
                <!-- DOC: Change data-auto-speed="200" to adjust the sub menu slide up/down speed -->
                <div class="page-sidebar navbar-collapse collapse">
                    <ul class="page-sidebar-menu" data-slide-speed="200" data-auto-scroll="true">
                        <!-- DOC: To remove the search box from the sidebar you just need to completely remove the below "sidebar-search-wrapper" LI element -->
                        <!-- DOC: This is mobile version of the horizontal menu. The desktop version is defined(duplicated) in the header above -->
                        <li class="active">
                            <a href="index.html"><asp:Literal ID="Literal6" runat="server" Text="Dashboard | الرئيسية" meta:resourcekey="Literal6Resource1" ></asp:Literal> <span class="selected"></span>
                            </a>
                        </li>
                    </ul>
                </div>
                <!-- END HORIZONTAL RESPONSIVE MENU -->
            </div>
            <!-- END SIDEBAR -->
            <!-- BEGIN CONTENT -->
            <div class="page-content-wrapper">
                <div class="page-content">
                    <!-- BEGIN SAMPLE PORTLET CONFIGURATION MODAL FORM-->
                    <div class="modal fade" id="portlet-config" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>
                                    <h4 class="modal-title">Modal title</h4>
                                </div>
                                <div class="modal-body">
                                    Widget settings form goes here
                                </div>
                                <div class="modal-footer">
                                    <button type="button" class="btn blue">Save changes</button>
                                    <button type="button" class="btn default" data-dismiss="modal">Close</button>
                                </div>
                            </div>
                            <!-- /.modal-content -->
                        </div>
                        <!-- /.modal-dialog -->
                    </div>
                    <!-- /.modal -->
                    <!-- END SAMPLE PORTLET CONFIGURATION MODAL FORM-->

                    <!-- BEGIN PAGE HEADER-->
                    <%--  <asp:ContentPlaceHolder ID="ContentPlace_PageTitle" runat="server">
                    </asp:ContentPlaceHolder>--%>
                    <div class="row margin-bottom-20">
                        <div class="col-md-3"></div>
                        <div class="col-md-6">
                            <img src="images/Logo-MICEVN.png" width="100%" />
                        </div>
                    </div>
                    <div class="page-bar">
                        <ul class="page-breadcrumb">
                            <li>
                                <i class="fa fa-home"></i>
                                <a href="index.html"><asp:Literal ID="Literal9" runat="server" Text="Accueil | الرئيسية" meta:resourcekey="Literal9Resource1" ></asp:Literal></a>
                            </li>
                        </ul>
                      
                        <div class="page-toolbar">
                           
                        </div>
                    </div>
                  

                 
                    <div class="row" style="margin-right: 20px; margin-left: 20px; margin-top: 30px">
                        <div class="col-md-12 col-sm-12 article-block">
                            <div class="row">
                                <div class="col-md-5 blog-img blog-tag-data">
                                    <img src="images/plastics-erp-software.jpg" alt="" class="img-responsive">
                                </div>
                                <div class="col-md-7 blog-article">
                                    <h3>
                                        <span style="color: #5b9bd1;">
<asp:Literal ID="Literal5" runat="server" Text="Bienvenue au portail des procédures administratives de déclaration en vertu de la loi 57.18" meta:resourcekey="Literal5Resource1"></asp:Literal>
 </span>
                                    </h3>
                                    <h3>
                                        <span style="direction: rtl; float: right; color: #5b9bd1;">
                                            <asp:Literal ID="Literal8" runat="server" Text="مرحبا بكم في بوابة المساطر الإدارية للتصريح طبقا للقانون 57.18" meta:resourcekey="Literal8Resource1"></asp:Literal>
                                            </span>
                                    </h3>
                                    <div class="row"></div>
                                    <br />
                                    <p>
                                        <asp:Literal ID="Literal10" runat="server" Text="Système de déclaration des activités, des bilans de transformation, de recyclage des matières en plastique, de distribution de la matière première en plastique et de l'importation et de l'exportation des sacs en plastiques régies par la loi 57.18 modifiant et complétant la loi 77." meta:resourcekey="Literal10Resource1"></asp:Literal>
                                        
                                    </p>
                                    <p style="direction: rtl; float: left">
                                        <asp:Literal ID="Literal11" runat="server" Text="النظام المعلوماتي للتصريح بأنشطة تحويل و تدوير المواد البلاستيكية و استيراد المواد الأولية البلاستيكية و تصدير أو استيراد الأكياس البلاستيكية المنصوص عليها في القانون 57.18" meta:resourcekey="Literal11Resource1"></asp:Literal>

                                    </p>
                                    <ul class="list-inline ">
                                        <li>
                                            <img alt="" src="../../images/téléchargement%20(1).png">
                                        </li>
                                        <li>
                                            <img alt="" src="../../images/unnamed.jpg">
                                        </li>
                                    </ul>
                                </div>
                            </div>
                            <hr>
                        </div>
                    </div>
                    <br />
                    <br />
                    <div class="row" style="margin-right: 20px; margin-left: 20px;">
                        <div class="col-md-12">
                            <h1 class="page-title" style="text-align: center;">
                                <span class="caption-subject font-green-sharp bold ">
                                     <asp:Literal ID="Literal12" runat="server" Text="Déclaration de l'activité" meta:resourcekey="Literal12Resource1"></asp:Literal>
                                    </span>
                            </h1>
                            <br />
                            <br />
                        </div>
                        <div class="col-md-3 blog-img blog-tag-data">
                            <img src="images/Transformateur 1.jpg" width="100%" height="170" />
                            <div style="color: #5a7391; font-size: 20px; font-weight: 600; margin-bottom: 7px; text-align: center;">
                                 <asp:Literal ID="Literal13" runat="server" Text="Transformateurs de la matière première plastique" meta:resourcekey="Literal13Resource1"></asp:Literal>                                
                            </div>
                            <div style="color: #5a7391; font-size: 20px; font-weight: 600; margin-bottom: 7px; text-align: center;">
                                 <asp:Literal ID="Literal14" runat="server" Text="محولي المادة الخام البلاستيكية" meta:resourcekey="Literal14Resource1"></asp:Literal>                                 
                            </div>
                        </div>
                        <div class="col-md-3 blog-img blog-tag-data">
                            <img src="images/Recycleur 3.jpg" width="100%" height="170" />
                            <div style="color: #5a7391; font-size: 20px; font-weight: 600; margin-bottom: 7px; text-align: center;">
                                 <asp:Literal ID="Literal15" runat="server" Text="Recycleurs des matières en plastique" meta:resourcekey="Literal15Resource1"></asp:Literal>                                
                            </div>
                            <div style="color: #5a7391; font-size: 20px; font-weight: 600; margin-bottom: 7px; text-align: center;">
                                 <asp:Literal ID="Literal16" runat="server" Text="مدوري المواد البلاستيكية" meta:resourcekey="Literal16Resource1"></asp:Literal>                                 
                            </div>
                        </div>
                        <div class="col-md-3 blog-img blog-tag-data">
                            <img src="images/Distributeur mp 3.jpg" width="100%" height="170" />
                            <div style="color: #5a7391; font-size: 20px; font-weight: 600; margin-bottom: 7px; text-align: center;">
                                 <asp:Literal ID="Literal17" runat="server" Text="Distributeurs de la matière première en plastique" meta:resourcekey="Literal17Resource1"></asp:Literal>                                
                            </div>
                            <div style="color: #5a7391; font-size: 20px; font-weight: 600; margin-bottom: 7px; text-align: center;">
                                 <asp:Literal ID="Literal18" runat="server" Text="موزعي المادة الخام البلاستيكية" meta:resourcekey="Literal18Resource1"></asp:Literal>                                
                            </div>
                        </div>
                        <div class="col-md-3 blog-img blog-tag-data">
                            <img src="images/Importateur et exportateurs sacs.jpg" width="100%" height="170" />
                            <div style="color: #5a7391; font-size: 20px; font-weight: 600; margin-bottom: 7px; text-align: center;">
                                 <asp:Literal ID="Literal19" runat="server" Text="Importateurs ou exportateurs des sacs en plastique" meta:resourcekey="Literal19Resource1"></asp:Literal>                                
                            </div>
                            <div style="color: #5a7391; font-size: 20px; font-weight: 600; margin-bottom: 7px; text-align: center;">
                                 <asp:Literal ID="Literal20" runat="server" Text="مستوردي او مصدري الأكياس البلاستيكية" meta:resourcekey="Literal20Resource1"></asp:Literal>                                
                            </div>
                        </div>
                    </div>
                    <!-- END PAGE CONTENT-->
                </div>
            </div>
            <!-- END CONTENT -->

        </div>
        <!-- END CONTAINER -->
        <!-- BEGIN FOOTER -->
        <div class="page-footer">
            <div class="page-footer-inner">
                2020 &copy; MIC SI PLASTIQUE.
            </div>
            <div class="scroll-to-top">
                <i class="icon-arrow-up"></i>
            </div>
        </div>
        <!-- END FOOTER -->
        <!-- BEGIN JAVASCRIPTS(Load javascripts at bottom, this will reduce page load time) -->
        <!-- BEGIN CORE PLUGINS -->
        <!--[if lt IE 9]>
<script src="../assets/global/plugins/respond.min.js"></script>
<script src="../assets/global/plugins/excanvas.min.js"></script> 
<![endif]-->
        <script src="../assets/global/plugins/jquery.min.js" type="text/javascript"></script>
        <script src="../assets/global/plugins/jquery-migrate.min.js" type="text/javascript"></script>
        <!-- IMPORTANT! Load jquery-ui-1.10.3.custom.min.js before bootstrap.min.js to fix bootstrap tooltip conflict with jquery ui tooltip -->
        <script src="../assets/global/plugins/jquery-ui/jquery-ui-1.10.3.custom.min.js" type="text/javascript"></script>
        <script src="../assets/global/plugins/bootstrap/js/bootstrap.min.js" type="text/javascript"></script>
        <script src="../assets/global/plugins/bootstrap-hover-dropdown/bootstrap-hover-dropdown.min.js" type="text/javascript"></script>
        <script src="../assets/global/plugins/jquery-slimscroll/jquery.slimscroll.min.js" type="text/javascript"></script>
        <script src="../assets/global/plugins/jquery.blockui.min.js" type="text/javascript"></script>
        <script src="../assets/global/plugins/jquery.cokie.min.js" type="text/javascript"></script>
        <script src="../assets/global/plugins/uniform/jquery.uniform.min.js" type="text/javascript"></script>
        <script src="../assets/global/plugins/bootstrap-switch/js/bootstrap-switch.min.js" type="text/javascript"></script>
        <!-- END CORE PLUGINS -->
        <!-- BEGIN PAGE LEVEL PLUGINS -->
        <script type="text/javascript" src="../assets/global/plugins/bootstrap-datepicker/js/bootstrap-datepicker.js"></script>
        <script type="text/javascript" src="../assets/global/plugins/bootstrap-timepicker/js/bootstrap-timepicker.min.js"></script>
        <script type="text/javascript" src="../assets/global/plugins/clockface/js/clockface.js"></script>
        <script type="text/javascript" src="../assets/global/plugins/bootstrap-daterangepicker/moment.min.js"></script>
        <script type="text/javascript" src="../assets/global/plugins/bootstrap-daterangepicker/daterangepicker.js"></script>
        <script type="text/javascript" src="../assets/global/plugins/bootstrap-colorpicker/js/bootstrap-colorpicker.js"></script>
        <script type="text/javascript" src="../assets/global/plugins/bootstrap-datetimepicker/js/bootstrap-datetimepicker.min.js"></script>
        <script type="text/javascript" src="../assets/global/plugins/select2/select2.min.js"></script>
        <script type="text/javascript" src="../assets/global/plugins/datatables/media/js/jquery.dataTables.min.js"></script>
        <script type="text/javascript" src="../assets/global/plugins/datatables/plugins/bootstrap/dataTables.bootstrap.js"></script>
        <!-- END PAGE LEVEL PLUGINS -->
        <script src="../assets/global/scripts/metronic.js" type="text/javascript"></script>
        <script src="../assets/admin/layout/scripts/layout.js" type="text/javascript"></script>
        <script src="../assets/admin/layout/scripts/quick-sidebar.js" type="text/javascript"></script>
        <script src="../assets/admin/layout/scripts/demo.js" type="text/javascript"></script>
        <script src="../assets/admin/pages/scripts/table-managed.js"></script>
        <script>
            jQuery(document).ready(function () {
                Metronic.init(); // init metronic core components
                Layout.init(); // init current layout
                QuickSidebar.init(); // init quick sidebar
                Demo.init(); // init demo features
                // ComponentsPickers.init();
            });
        </script>
        <!-- END JAVASCRIPTS -->
        <script type="text/javascript">         
            $(document).ready(function () {
                if (location.pathname.indexOf("Welcome.aspx") > -1) { $('#AccueilLink').attr('class', 'active').append("<span class='selected'></span>") }
                else if (location.pathname.indexOf("Menu.aspx") > -1) { $('#MenuLink').attr('class', 'active').append("<span class='selected'></span>"); }
                else if (location.pathname.indexOf("Contact.aspx") > -1) { $('#ContactLink').attr('class', 'active').append("<span class='selected'></span>"); }
                else if (location.pathname.indexOf("Download.aspx") > -1) { $('#DownloadLink').attr('class', 'active').append("<span class='selected'></span>"); }

            });

            function StartingRequest() {
                Metronic.blockUI({
                    boxed: true, message: 'Traitement en cours...'
                });
            }
            function FinishedDownloadingPage() {
                $('.date-picker').datepicker({
                    rtl: Metronic.isRTL(),
                    autoclose: true,
                    language: 'fr'
                });

                Metronic.unblockUI();
            }
            Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(StartingRequest);
            Sys.WebForms.PageRequestManager.getInstance().add_pageLoaded(FinishedDownloadingPage);

        </script>
        <%-- <asp:ContentPlaceHolder ID="ContentPlaceHolder_Footer" runat="server">
        </asp:ContentPlaceHolder>--%>
    </form>
</body>
</html>
