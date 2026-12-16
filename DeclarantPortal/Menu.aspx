<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="DeclarantPortal.Menu" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>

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
    <!-- BEGIN PAGE LEVEL STYLES -->
    <link rel="stylesheet" type="text/css" href="../../assets/global/plugins/jstree/dist/themes/default/style.min.css" />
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
       
        <div class="page-header navbar navbar-fixed-top">
          
            <div class="page-header-inner">
             
                <div class="page-logo" style="margin-right: 60px;">
                    <a href="../Accueil.aspx" style="margin-top: 0px">                      
                        <img src="<%= ResolveUrl("~/images/mci.png")%>" alt="logo" class="logo-default" style="margin-top: 0px; max-height: 100%; width: 266px"/>
                    </a>
                </div>              
                <div class="hor-menu hor-menu-light hidden-sm hidden-xs">
                    <ul class="nav navbar-nav">
                        <!-- DOC: Remove data-hover="dropdown" and data-close-others="true" attributes below to disable the horizontal opening on mouse hover -->
                        <li class="classic-menu-dropdown" id="AccueilLink">
                            <a href="../Welcome.aspx"><asp:Literal ID="Literal7" runat="server" Text="Accueil | الرئيسية" meta:resourcekey="Literal7Resource1" ></asp:Literal> <%--<span class="selected"></span>--%>
                            </a>                            
                        </li>
                        <li class="classic-menu-dropdown" id="MenuLink">
                            <a href="../Menu.aspx"><asp:Literal ID="Literal1" runat="server" Text="Menu | القائمة " meta:resourcekey="Literal1Resource1" ></asp:Literal>
                            </a>
                        </li>
                        <li class="classic-menu-dropdown" id="DownloadLink">
                            <a href="../Download.aspx"><asp:Literal ID="Literal2" runat="server" Text="Téléchargement | تحميل " meta:resourcekey="Literal2Resource1" ></asp:Literal>
                            </a>
                        </li>
                        <li class="classic-menu-dropdown" id="LoginLink">
                            <a href="../Login.aspx"><asp:Literal ID="Literal3" runat="server" Text="Connexion | تسجيل الدخول " meta:resourcekey="Literal3Resource1" ></asp:Literal>
                            </a>
                        </li>
                         <li class="classic-menu-dropdown" id="ContactLink">
                            <a href="../Contact.aspx"><asp:Literal ID="Literal4" runat="server" Text="Contact | اتصال " meta:resourcekey="Literal4Resource1" ></asp:Literal>
                            </a>
                        </li>
                    </ul>
                </div>              
                <a href="javascript:;" class="menu-toggler responsive-toggler" data-toggle="collapse" data-target=".navbar-collapse"></a>             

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
                                <a href="index.html"><asp:Literal ID="Literal5" runat="server" Text="Accueil | الرئيسية" meta:resourcekey="Literal5Resource1" ></asp:Literal></a>
                                <i class="fa fa-angle-right"></i>
                            </li>
                            <li>
                                <a href="#" runat="server" id="SecondA"><asp:Literal ID="Literal8" runat="server" Text="Menu | القائمة" meta:resourcekey="Literal8Resource1" ></asp:Literal></a>
                            </li>
                        </ul>
                        <div class="page-toolbar">
                           
                        </div>
                    </div>
                    <!-- END PAGE HEADER-->
                    <!-- BEGIN PAGE CONTENT-->
                    <div class="row" style="margin-right: 20px; margin-left: 20px;">
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="note note-info">
                                <h3 class="block"><asp:Literal ID="Literal9" runat="server" Text="Information" meta:resourcekey="Literal9Resource1" ></asp:Literal><span style="direction: rtl; float: right">
                                    <asp:Literal ID="Literal10" runat="server" Text="للعلم" meta:resourcekey="Literal10Resource1" ></asp:Literal>                                    </span></h3>
                                <p><asp:Literal ID="Literal11" runat="server" Text="Pour accéder aux différentes rubriques du menu ci-dessous, Veuillez-vous authentifier, si vous avez un compte, ou bien créer le." meta:resourcekey="Literal11Resource1" ></asp:Literal>
                                    <span style="direction: rtl; float: right">
                                        <asp:Literal ID="Literal12" runat="server" Text="للتمكن من ولوج مختلف عناصر القائمة التالية ، يرجى تسجيل الدخول ، إذا كان لديك حساب ، أو قم بإنشاء الحساب" meta:resourcekey="Literal12Resource1" ></asp:Literal></span>
                                </p>
                            </div>
                        </div>
                    </div>              
                    <div class="row">
                        <div class="col-md-12">
                            <div class="portlet grey-cararra box">
                                <div class="portlet-title">
                                    <div class="caption">
                                        <i class="icon-equalizer font-red-sunglo"></i>
                                        <span class="caption-subject font-red-sunglo bold uppercase"><asp:Literal ID="Literal13" runat="server" Text="Déclaration de l'activité" meta:resourcekey="Literal13Resource1" ></asp:Literal></span>
                                        <span class="caption-helper"></span>
                                    </div>
                                    <div class="caption" style="float: right; direction: rtl;">
                                        <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                        <span class="caption-subject font-red-sunglo bold uppercase"><asp:Literal ID="Literal14" runat="server" Text="التصريح بالنشاط" meta:resourcekey="Literal14Resource1" ></asp:Literal></span>
                                        <span class="caption-helper"></span>
                                    </div>
                                </div>
                                <div class="portlet-body">                                  
                                    <div class="row" style="margin-top: 20px;">
                                        <div class="col-sm-12 col-md-3">
                                            <div class="thumbnail">
                                                <a href="Login.aspx">
                                                    <img src="images/Distributeur mp 2.jpg" alt="" style="width: 100%; height: 150px;">
                                                </a>
                                                <div class="caption" style="margin-bottom: 20px;">
                                                    <h4 style="font-size: 16px;"><asp:Literal ID="Literal15" runat="server" Text="Importateurs distributeurs de la matière première en plastique" meta:resourcekey="Literal15Resource1" ></asp:Literal>
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal16" runat="server" Text="المستوردين، الموزعين للمادة الأولية البلاستيكية" meta:resourcekey="Literal16Resource1" ></asp:Literal></span></h4>
                                                    <p>
                                                    </p>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-sm-12 col-md-3">
                                            <div class="thumbnail">
                                                <a href="Login.aspx">
                                                    <img src="images/Importateur exportateur sacs 2.jpg" alt="" style="width: 100%; height: 150px;">
                                                </a>
                                                <div class="caption" style="margin-bottom: 20px;">
                                                    <h4 style="font-size: 16px;"><asp:Literal ID="Literal17" runat="server" Text="Importateurs et exportateurs des sacs en plastique" meta:resourcekey="Literal17Resource1" ></asp:Literal>
                                                            <span style="direction: rtl; float: right"><asp:Literal ID="Literal18" runat="server" Text="مستوردي و مصدري الأكياس البلاستيكية" meta:resourcekey="Literal18Resource1" ></asp:Literal></span></h4>
                                                    <p>
                                                    </p>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-sm-12 col-md-3">
                                            <div class="thumbnail">
                                                <a href="Login.aspx">
                                                    <img src="images/recycleur 2.jpg" alt="" style="width: 100%; height: 150px;">
                                                </a>
                                                <div class="caption" style="margin-bottom: 20px;">
                                                    <h4 style="font-size: 16px;"><asp:Literal ID="Literal19" runat="server" Text="Recycleurs des matières en plastique" meta:resourcekey="Literal19Resource1" ></asp:Literal><span style="direction: rtl; float: right">
                                                        <asp:Literal ID="Literal20" runat="server" Text="المدورين للمادة البلاستيكية" meta:resourcekey="Literal20Resource1" ></asp:Literal></span></h4>
                                                    <p>
                                                    </p>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-sm-12 col-md-3">
                                            <div class="thumbnail">
                                                <a href="Login.aspx">
                                                    <img src="images/Transformateur 3.jpg" alt="" style="width: 100%; height: 150px;">
                                                </a>
                                                <div class="caption" style="margin-bottom: 20px;">
                                                    <h4 style="font-size: 16px;"><asp:Literal ID="Literal21" runat="server" Text="Transformateurs de la matière première plastique" meta:resourcekey="Literal21Resource1" ></asp:Literal>
                                                        <span style="direction: rtl; float: right">
                                                            <asp:Literal ID="Literal22" runat="server" Text="المحولين للمادة الأولية البلاستيكية" meta:resourcekey="Literal22Resource1" ></asp:Literal>
                                                        </span></h4>
                                                    <p>
                                                    </p>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="portlet grey-cararra box">
                                <div class="portlet-title">
                                    <div class="caption">
                                        <i class="icon-equalizer font-red-sunglo"></i>
                                        <span class="caption-subject font-red-sunglo bold uppercase"><asp:Literal ID="Literal23" runat="server" Text="Registre" meta:resourcekey="Literal23Resource1" ></asp:Literal></span>
                                        <span class="caption-helper"></span>
                                    </div>
                                    <div class="caption" style="float: right; direction: rtl;">
                                        <i class="icon-equalizer font-red-sunglo" style="float: right; margin-left: 5px; margin-right: 0px;"></i>
                                        <span class="caption-subject font-red-sunglo bold uppercase"><asp:Literal ID="Literal24" runat="server" Text="سجل" meta:resourcekey="Literal24Resource1" ></asp:Literal></span>
                                        <span class="caption-helper"></span>
                                    </div>
                                </div>
                                <div class="portlet-body">
                                    <div class="row">
                                        <div class="col-md-6">
                                            <h4><asp:Literal ID="Literal25" runat="server" Text="Fabricants et importateurs des sacs en plastique industriel | مصنعي و مستوردي الأكياس البلاستيكية ذات الإستعمال الصناعي" meta:resourcekey="Literal25Resource1" ></asp:Literal> </h4>
                                        </div>
                                        <div class="col-md-6">
                                            <h4><asp:Literal ID="Literal26" runat="server" Text="Utilisateurs des sacs en plastique industriel | مستعملي الأكياس البلاستيكية ذات الإستعمال الصناعي" meta:resourcekey="Literal26Resource1" ></asp:Literal></h4>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="tiles">
                                                <a href="Login.aspx">
                                                    <div class="tile double  bg-blue-hoki">
                                                        <div class="tile-body">
                                                            <i class="fa fa-bell-o"></i>
                                                        </div>
                                                        <div class="tile-object">
                                                            <div class="name">
                                                               <asp:Literal ID="Literal27" runat="server" Text="Quantité importée et fabriquée" meta:resourcekey="Literal27Resource1" ></asp:Literal> 
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal28" runat="server" Text="الكمية المستوردة والمصنعة" meta:resourcekey="Literal28Resource1" ></asp:Literal></span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </a>
                                                <a href="Login.aspx">
                                                    <div class="tile double  bg-red-sunglo">
                                                        <div class="tile-body">
                                                            <i class="fa fa-calendar"></i>
                                                        </div>
                                                        <div class="tile-object">
                                                            <div class="name">
                                                               <asp:Literal ID="Literal29" runat="server" Text="Suivi des importations" meta:resourcekey="Literal29Resource1" ></asp:Literal> 
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal30" runat="server" Text="تتبع عمليات الاستيراد" meta:resourcekey="Literal30Resource1" ></asp:Literal></span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </a>
                                                <a href="Login.aspx">
                                                    <div class="tile double  bg-green-turquoise">
                                                        <div class="tile-body">
                                                            <i class="fa fa-calendar"></i>
                                                        </div>
                                                        <div class="tile-object">
                                                            <div class="name">
                                          <asp:Literal ID="Literal31" runat="server" Text="Suivi de la fabrication" meta:resourcekey="Literal31Resource1" ></asp:Literal> 
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal32" runat="server" Text="تتبع عمليات التصنيع" meta:resourcekey="Literal32Resource1" ></asp:Literal></span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </a>
                                                <a href="Login.aspx">
                                                    <div class="tile double  bg-yellow-saffron">
                                                        <div class="tile-body">
                                                            <i class="fa fa-calendar"></i>
                                                        </div>
                                                        <div class="tile-object">
                                                            <div class="name">
                                                              <asp:Literal ID="Literal33" runat="server" Text="Suivi des importations" meta:resourcekey="Literal33Resource1" ></asp:Literal>  
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal34" runat="server" Text="تتبع عمليات الاستيراد" meta:resourcekey="Literal34Resource1" ></asp:Literal></span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </a>
                                                <a href="Login.aspx">
                                                    <div class="tile double bg-blue-madison">
                                                        <div class="tile-body">
                                                            <i class="fa fa-briefcase"></i>
                                                        </div>
                                                        <div class="tile-object">
                                                            <div class="name">
                                                               <asp:Literal ID="Literal35" runat="server" Text="Total des opérations de vente" meta:resourcekey="Literal35Resource1" ></asp:Literal> 
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal36" runat="server" Text="مجموع عمليات البيع" meta:resourcekey="Literal36Resource1" ></asp:Literal></span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </a>
                                                <a href="Login.aspx">
                                                    <div class="tile double bg-purple-studio">
                                                        <div class="tile-body">
                                                            <i class="fa fa-shopping-cart"></i>
                                                        </div>
                                                        <div class="tile-object">
                                                            <div class="name">
                                                              <asp:Literal ID="Literal37" runat="server" Text="Stock final" meta:resourcekey="Literal37Resource1" ></asp:Literal>  
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal38" runat="server" Text="لمخزون النهائي" meta:resourcekey="Literal38Resource1" ></asp:Literal>ا</span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </a>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="tiles">
                                                <a href="Login.aspx">
                                                    <div class="tile bg-green-meadow">
                                                        <div class="tile-body">
                                                            <i class="fa fa-shopping-cart"></i>
                                                        </div>
                                                        <div class="tile-object">
                                                            <div class="name">
                                                              <asp:Literal ID="Literal39" runat="server" Text="Stock final" meta:resourcekey="Literal39Resource1" ></asp:Literal>  
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal40" runat="server" meta:resourcekey="Literal40Resource1" ></asp:Literal>المخزون النهائي</span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </a>
                                                <a href="Login.aspx">
                                                    <div class="tile image double">
                                                        <div class="tile-body">
                                                            <img src="../../images/OIP.jpg" alt="">
                                                        </div>
                                                        <div class="tile-object">
                                                            <div class="number">
                                                              <asp:Literal ID="Literal41" runat="server" Text="Sacs industriels importés" meta:resourcekey="Literal41Resource1" ></asp:Literal>   &nbsp;
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal42" runat="server" Text="الأكياس الصناعية المستوردة" meta:resourcekey="Literal42Resource1" ></asp:Literal></span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </a>
                                                <a href="Login.aspx">
                                                    <div class="tile bg-green">
                                                        <div class="tile-body">
                                                            <i class="fa fa-group"></i>
                                                        </div>
                                                        <div class="tile-object">
                                                            <div class="name">
                                                              <asp:Literal ID="Literal43" runat="server" Text="Achats locaux" meta:resourcekey="Literal43Resource1" ></asp:Literal>   &nbsp;
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal44" runat="server" Text="المشتريات المحلية" meta:resourcekey="Literal44Resource1" ></asp:Literal></span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </a>
                                                <a href="Login.aspx">
                                                    <div class="tile double bg-grey-cascade">
                                                        <div class="tile-body">
                                                            <img src="../../images/Conditionnement.jpg" alt="" width="80" height="160" class="pull-right">
                                                            <p>
                                                             <asp:Literal ID="Literal45" runat="server" Text="Consommation pour le conditionnement" meta:resourcekey="Literal45Resource1" ></asp:Literal>   
                                                        &nbsp;
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal46" runat="server" Text="استهلاك للتغليف" meta:resourcekey="Literal46Resource1" ></asp:Literal></span>
                                                            </p>
                                                        </div>
                                                    </div>
                                                </a>
                                                <a href="Login.aspx">
                                                    <div class="tile double bg-red-intense">
                                                        <div class="tile-body">
                                                            <i class="icon-handbag"></i>
                                                        </div>
                                                        <div class="tile-object">
                                                            <div class="name">
                                                               <asp:Literal ID="Literal47" runat="server" Text="Consommation par produit fini conditionné" meta:resourcekey="Literal47Resource1" ></asp:Literal>   &nbsp;
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal48" runat="server" Text="استهلاك لكل منتوج نهائي" meta:resourcekey="Literal48Resource1" ></asp:Literal></span>
                                                            </div>

                                                        </div>
                                                    </div>
                                                </a>
                                                <a href="Login.aspx">
                                                    <div class="tile double bg-blue-steel">
                                                        <div class="tile-body">
                                                            <i class="fa fa-calendar"></i>
                                                        </div>
                                                        <div class="tile-object">
                                                            <div class="name">
                                                              <asp:Literal ID="Literal49" runat="server" Text="Suivi des importations" meta:resourcekey="Literal49Resource1" ></asp:Literal>   &nbsp;
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal50" runat="server" Text="تتبع عمليات الاستيراد" meta:resourcekey="Literal50Resource1" ></asp:Literal></span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </a>
                                                <a href="Login.aspx">
                                                    <div class="tile double bg-yellow-lemon">
                                                        <div class="tile-body">
                                                            <i class="fa fa-calendar"></i>
                                                        </div>
                                                        <div class="tile-object">
                                                            <div class="name">
                                                            <asp:Literal ID="Literal51" runat="server" Text="Suivi des achats locaux" meta:resourcekey="Literal51Resource1" ></asp:Literal>     &nbsp;
                                                        <span style="direction: rtl; float: right"><asp:Literal ID="Literal52" runat="server" Text="تتبع عمليات الاقتناء المحلي" meta:resourcekey="Literal52Resource1" ></asp:Literal></span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </a>
                                            </div>
                                        </div>
                                    </div>
                                </div>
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
        <script src="../assets/global/plugins/jstree/dist/jstree.min.js"></script>
        <script src="../assets/global/plugins/jquery.pulsate.min.js" type="text/javascript"></script>
        <script src="../assets/global/plugins/jquery-bootpag/jquery.bootpag.min.js" type="text/javascript"></script>
        <script src="../assets/global/plugins/holder.js" type="text/javascript"></script>
        <!-- END PAGE LEVEL PLUGINS -->
        <script src="../assets/admin/pages/scripts/ui-tree.js"></script>
        <script src="../assets/global/scripts/metronic.js" type="text/javascript"></script>
        <script src="../assets/admin/layout/scripts/layout.js" type="text/javascript"></script>
        <script src="../assets/admin/layout/scripts/quick-sidebar.js" type="text/javascript"></script>
        <script src="../assets/admin/layout/scripts/demo.js" type="text/javascript"></script>
        <script src="../assets/admin/pages/scripts/table-managed.js"></script>
        <script src="../../assets/admin/pages/scripts/ui-general.js" type="text/javascript"></script>
        <script>
            jQuery(document).ready(function () {
                Metronic.init(); // init metronic core components
                Layout.init(); // init current layout
                QuickSidebar.init(); // init quick sidebar
                Demo.init(); // init demo features
                UITree.init();
                UIGeneral.init();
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

