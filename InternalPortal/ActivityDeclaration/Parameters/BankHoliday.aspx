<%@ Page Title="" Language="C#" Culture="fr-FR" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="BankHoliday.aspx.cs" Inherits="InternalPortal.ActivityDeclaration.Parameters.BankHoliday" %>

<%@ Register Src="~/UserControls/BankHolidayUC.ascx" TagPrefix="uc1" TagName="BankHolidayUC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlace_PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder_Breadcrumb" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder_Toolbar" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentPlaceHolder_PAGECONTENT" runat="server">
    <uc1:BankHolidayUC runat="server" id="BankHolidayUC" />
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
