<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ServicesAccompagnement.aspx.cs" Inherits="DeclarantPortal.ServicesAccompagnement" %>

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


        select {
            position: relative;
            width: 100%;
               height: 30px;
            display: flex;
            color: #ffffff;
            background-color: rgba(0, 0, 0, .6);
            border-radius: 0.25rem;
            overflow: hidden;
        }
    </style>
</head>
<body >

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

                            <a href="ServicesAccompagnementAr.aspx" style="text-decoration: none">العربية
                            </a>
                            <a href="ServicesAccompagnement.aspx" style="text-decoration: none">| Français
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
                        <li style="background-color: #DB8F1D">
                            <a href="ServicesDeclaration.aspx">Services</a>
                        </li>
                        <li class="active">
                            <a href="Reglementations.aspx">Réglementation</a>
                        </li>
                        <%--  <li class="active">
                            <a href="Login.aspx">Avis et annonces</a>
                        </li>--%>
                        <li class="active">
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
    <div class="page-container" style="background-color:white">
        <!-- BEGIN PAGE CONTENT -->
        <div class="page-content" style="background-color:white">
            <div class="container" style="background-color:white">
                <form class="" runat="server">
                    <table width="150%">
                        <tr>
                            <td style="width: 17%"></td>
                            <td style="width: 3%">&nbsp;                            </td>
                            <td style="width: 30%; background-color: #DB8F1D; color: white; font-size: medium" rowspan="6"> &nbsp;Pour plus de renseignements ou d’éclaircissements à propos de la déclaration de vos activités , vous pouvez aussi prendre contact avec la délégation du Ministère de l’Industrie et du Commerce la plus proche de votre société
                            </td>
                            <td style="width: 60%" rowspan="20">
                                <img src="images/carte.png" />
                            </td>
                        </tr>
                        <tr>
                            <td style="background-color: #444d58;height:30px"><a style="color: white" href="ServicesDeclaration.aspx"><b>Déclaration d’activité et registre </b>  </a></td>
                            <td>&nbsp; </td>
                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>

                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>

                        </tr>
                        <tr>
                            <td style="background-color: #DB8F1D;height:30px"><a style="color: white" href="ServicesAccompagnement.aspx"><b>Accompagnement</b> </a></td>
                            <td>&nbsp; </td>
                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                            <td>
                                <select id="Villes" style="form-control" onchange="afficher()">
                                    <option value="0">Ville</option>
                                    <option value="1">AGADIR</option>
                                    <option value="2">AL HOCEIMA</option>
                                    <option value="3">BENI MELLAL</option>
                                    <option value="4">BENSLIMANE</option>
                                    <option value="5">BOUJDOUR</option>
                                    <option value="6">CASABLANCA</option>
                                    <option value="7">DAKHLA</option>
                                    <option value="8">EL JADIDA</option>
                                    <option value="9">ERRACHIDIA</option>
                                    <option value="10">ESSAOUIRA</option>
                                    <option value="11">ES-SMARA</option>
                                    <option value="12">FES</option>
                                    <option value="13">KENITRA</option>
                                    <option value="14">KHEMISSET</option>
                                    <option value="15">KHOURIBGA</option>
                                    <option value="16">LAAYOUNE</option>
                                    <option value="17">MARRAKECH</option>
                                    <option value="18">MEKNES</option>
                                    <option value="19">MOHAMMEDIA</option>
                                    <option value="20">NADOR</option>
                                    <option value="21">OUARZAZATE</option>
                                    <option value="22">OUJDA</option>
                                    <option value="23">RABAT</option>
                                    <option value="24">SAFI</option>
                                    <option value="25">SETTAT</option>
                                    <option value="26">TANGER</option>
                                    <option value="27">TAZA</option>
                                    <option value="28">TETOUAN</option>
                                    <option value="29">TIZNIT</option>
                                </select>
                            </td>

                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>

                        </tr>
                        <tr>
                            <td colspan="3" style="font-size: medium">
                                <span id="villeville"></span>
                                <br />
                                <span id="telville"></span>
                                <br />
                                <span id="faxville"></span>
                                <br />
                                <span id="mailville"></span>
                                <br />
                                <span id="adresseville"></span>
                                <br />

                            </td>


                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>

                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>

                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>

                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>

                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>

                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>

                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>

                        </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>

                        </tr>

                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>

                        </tr> 
                       <tr>
                           <td>&nbsp; </td>
                           <td>&nbsp; </td>
                           <td>&nbsp; </td>

                       </tr>
                        <tr>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>
                            <td>&nbsp; </td>

                        </tr>
                       
                       
                    </table>
                </form>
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


        function afficher() {
            let MathScore = [
                ['', '', '', '', ''],
                ['AGADIR', '05 28 84 06 49', '05 28 84 13 31', 'moumarin@mcinet.gov.ma', 'RUE DES ADMINISTRATIONS PUBLICS CITE CHARAF IV N°116 - BP 39/S-'],
                ['AL HOCEIMA', '05 39 98 26 48', '05 39 98 44 34', 'aelchaal@mcinet.gov.ma', 'BOULEVARD ANDALOUSIMM HABBOUS 3EME ETAGE'],
                ['BENI MELLAL', '05 23 48 30 54', '05 23 48 12 98', 'acherradi@mcinet.gov.ma', 'QUARTIER ADMINISTRATIF BP 537'],
                ['BENSLIMANE', '05 23 29 11 90', '05 23 29 02 00', 'belouasfi@mcinetgov.ma', 'N°2, RUE ZIAIDA, BP 14'],
                ['BOUJDOUR', '05 28 89 62 50', '0528 88 02 23', 'benfal@mcinet.gov.ma', 'BOULEVARD HASSAN II'],
                ['CASABLANCA', '05 22 33 54 90', '05 22 70 30 29', 'samam@mcinet.gov.ma', 'Route de Nousser, Km 9,5 – OASIS, CASABLANCA'],
                ['DAKHLA', '05 28 89 70 87', '05 28 93 12 11', 'kiri@mcinet.gov.ma', 'HAY AL MASSIRA 1ER TRANCHE BOULEVARD EL MASJID'],
                ['EL JADIDA', '05 23 34 31 42', '05 23 34 12 45', 'mchayboub@mcinetgov.ma', 'BOULEVARD MOHAMED VBP 291.'],
                ['ERRACHIDIA', '05 35 57 21 75', '05 35 57 04 46', 'hamids@mcinet.gov.ma', 'N°44, LOT 1, BOUTALAMME'],
                ['ESSAOUIRA', '05 24 78 42 97', '05 24 47 48 44', 'ielkhatibi@mcinet.gov.ma', 'LOTISSEMENT N°34 QUARTIER DES DUNES'],
                ['ES-SMARA', '05 28 89 95 61', '05 28 88 85 30', 'bbenabdallah@mcinet.gov.ma', 'BP 71'],
                ['FES', '05 35 62 56 35', '05 35 62 66 43', 'halaoui@mcinet.gov.ma', '38, AVENUE LALLA HASSNA, BP 53A'],
                ['KENITRA', '05 37 37 19 61', '05 37 37 77 48', 'rahal@mcinet.gov.ma', 'BOULEVARD MED V, N°440, BP 234'],
                ['KHEMISSET', '05 37 55 00 53', '05 37 55 75 87', 'ahmeda@mcinet.gov.ma', 'HAY ESSALAM, RUE SI HAMID BOUBIA N°7'],
                ['KHOURIBGA', '05 23 49 23 78', '05 23 49 27 56', 'mbelmiloudi@mcinet.gov.ma', 'PLACE ISTIQLAL, IMM 89, APPT N°1 ET4'],
                ['LAAYOUNE', '05 28 89 44 43', '05 28 99 75 94', 'mbouarguan@mcinet.gov.ma', 'AVENUE ZERKTOUNI, N°141 BP 473'],
                ['MARRAKECH', '05 24 30 77 32', '05 24 30 61 89', 'mohamede@mcinet.gov.ma', 'CITE MOHAMMEDIA, DAOUDIAT, BP 1482'],
                ['MEKNES', '05 35 52 28 70', '05 35 52 2374', 'nasreddine@mcinet.gov.ma', 'PLACE DE L’UNITE AFRICAINE, BP S44'],
                ['MOHAMMEDIA', '05 23 32 41 97', '05 23 32 18 07', 'nmekkaoui@mcinet.gov.ma', '15, RUE EL JAHIDZ'],
                ['NADOR', '05 36 60 60 96', '05 36 32 01 93', 'jmoslih@mcinet.gov.ma', 'QUARTIER ADMINISTRATIF, RUE ZAEIR'],
                ['OUARZAZATE', '05 24 88 26 22', '05 24 88 52 65', 'mamiri@mcinet.gov.ma', 'N°1, AVENUE MOHAMED V, BP 305OUARZAZATE'],
                ['OUJDA', '05 36 68 42 01', '05 36 68 02 38', 'ykaadiri@mcinet.gov.ma', 'N°28 BOULEVARD OMAR ERRIFI, BP 729'],
                ['RABAT', '05 37 77 41 59', '05 37 77 18 85', 'messabar@mcinet.gov.ma', '21, Boulevard Doukkala- Quartier Aviation, Rabat'],
                ['SAFI', '05 24 46 33 31', '05 24 46 31 63', 'bmouatasim@mcinet.gov.ma', 'PLACE LAMARNE, BP 248'],
                ['SETTAT', '05 23 40 24 30', '05 23 72 02 39', 'abailich@mcinet.gov.ma', 'QUARTIER ADMINISTRATIF, BP 622'],
                ['TANGER', '05 39 94 60 26', '05 39 94 69 72', 'akhyad@mcinet.gov.ma', 'Angle Rue El Hariri et Ibn Taymia BP 1035 / TANGER'],
                ['TAZA', '05 35 67 34 09', '05 35 67 45 87', 'dinoune@mcinet.gov.ma', 'BP 314, TAZA PRINCIPALE'],
                ['TETOUAN', '05 39 96 52 66', '05 39 70 33 03', 'azzaoui@mcinet.gov.ma', '33, AVENUE MOHAMED V, BP 24'],
                ['TIZNIT', '05 28 86 29 48', '05 28 86 48 40', 'bbaadi@mcinet.gov.ma', 'QUARTIER YOUSSOUFIA, BP 419, VILLE NOUVELLE'],
            ];

            let index = document.getElementById("Villes").value;



            if (index > 0) {
                let sortieville = document.getElementById("villeville");
                sortieville.innerHTML = "Ville : " + MathScore[index][0];
                let sortietel = document.getElementById("telville");
                sortietel.innerHTML = "Téléphone  : " + MathScore[index][1];
                let sortiefax = document.getElementById("faxville");
                sortiefax.innerHTML = "Fax  : " + MathScore[index][2];
                let sortiemail = document.getElementById("mailville");
                sortiemail.innerHTML = "Email : " + MathScore[index][3];
                let sortieadresse = document.getElementById("adresseville");
                sortieadresse.innerHTML = "Adresse : " + MathScore[index][4];
            }
            else {

                let sortieville = document.getElementById("villeville");
                sortieville.innerHTML = "";
                let sortietel = document.getElementById("telville");
                sortietel.innerHTML = "";
                let sortiefax = document.getElementById("faxville");
                sortiefax.innerHTML = "";
                let sortiemail = document.getElementById("mailville");
                sortiemail.innerHTML = "";
                let sortieadresse = document.getElementById("adresseville");
                sortieadresse.innerHTML = "";

            }

        }
    </script>
    <!-- END JAVASCRIPTS -->


</body>
</html>
