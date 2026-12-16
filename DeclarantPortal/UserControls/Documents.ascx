<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Documents.ascx.cs" Inherits="DeclarantPortal.UserControls.Documents" %>
<tr>
    <td class="hidden-xs" style="text-align: center;">Déclaration des impots |  التصريح الضريبي
    </td>
    <td>
        <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="FileUpload_Impots" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
        </asp:RequiredFieldValidator>
        <asp:RegularExpressionValidator ForeColor="Red" ControlToValidate="FileUpload_Impots" ValidationExpression="^.*\.(pdf|PDF|jpg|JPG|gif|GIF|jpeg|JPEG|bmp|BMP|png|PNG|doc|DOC|docx|DOCX)$" runat="server"
            ValidationGroup="ActivityDeclarationValidate" SetFocusOnError="true" Display="Dynamic">
                        <i class="fa fa-warning tooltips"></i>  Seuls les fichiers pdf/images/word sont autorisés
        </asp:RegularExpressionValidator>
        <asp:FileUpload ID="FileUpload_Impots" runat="server" CssClass="form-control" accept=".jpg , .JPG, .gif , .GIF , .jpeg , .JPEG , .bmp , .BMP , .png , .PNG , .pdf , .PDF, .doc, .DOC, .docx, .DOCX" />
    </td>
    <td>
        <button class="btn red delete" type="button" onclick="Reset_FileUpload_Impots();">
            <i class="fa fa-trash"></i>
        </button>
    </td>
</tr>
<tr>
    <td class="hidden-xs" style="text-align: center;">Statut | الأنظمة الأساسية
    </td>
    <td>
        <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="FileUpload_Statut" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
        </asp:RequiredFieldValidator>
        <asp:RegularExpressionValidator ForeColor="Red" ControlToValidate="FileUpload_Statut" ValidationExpression="^.*\.(pdf|PDF|jpg|JPG|gif|GIF|jpeg|JPEG|bmp|BMP|png|PNG|doc|DOC|docx|DOCX)$" runat="server"
            ValidationGroup="ActivityDeclarationValidate" SetFocusOnError="true" Display="Dynamic">
                        <i class="fa fa-warning tooltips"></i>  Seuls les fichiers pdf/images/word sont autorisés
        </asp:RegularExpressionValidator>
        <asp:FileUpload ID="FileUpload_Statut" runat="server" CssClass="form-control" accept=".jpg , .JPG, .gif , .GIF , .jpeg , .JPEG , .bmp , .BMP , .png , .PNG , .pdf , .PDF, .doc, .DOC, .docx, .DOCX" />
    </td>
    <td>
        <button id="btn-example-file-reset" class="btn red delete" type="button" onclick="Reset_FileUpload_Statut();">
            <i class="fa fa-trash"></i>
        </button>
    </td>
</tr>
<tr>
    <td class="hidden-xs" style="text-align: center;">Registre du commerce | السجل التجاري
    </td>
    <td>
        <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="FileUpload_Registre" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
        </asp:RequiredFieldValidator>
        <asp:RegularExpressionValidator ForeColor="Red" ControlToValidate="FileUpload_Registre" ValidationExpression="^.*\.(pdf|PDF|jpg|JPG|gif|GIF|jpeg|JPEG|bmp|BMP|png|PNG|doc|DOC|docx|DOCX)$" runat="server"
            ValidationGroup="ActivityDeclarationValidate" SetFocusOnError="true" Display="Dynamic">
                        <i class="fa fa-warning tooltips"></i>  Seuls les fichiers pdf/images/word sont autorisés
        </asp:RegularExpressionValidator>
        <asp:FileUpload ID="FileUpload_Registre" runat="server" CssClass="form-control" accept=".jpg , .JPG, .gif , .GIF , .jpeg , .JPEG , .bmp , .BMP , .png , .PNG , .pdf , .PDF, .doc, .DOC, .docx, .DOCX" />
    </td>
    <td>
        <button class="btn red delete" type="button" onclick="Reset_FileUpload_Registre();">
            <i class="fa fa-trash"></i>
        </button>
    </td>
</tr>
<tr>
    <td class="hidden-xs" style="text-align: center;">Sécurité sociale CNSS | الضمان الاجتماعي
    </td>
    <td>
        <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="FileUpload_CNSS" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
        </asp:RequiredFieldValidator>
        <asp:RegularExpressionValidator ForeColor="Red" ControlToValidate="FileUpload_CNSS" ValidationExpression="^.*\.(pdf|PDF|jpg|JPG|gif|GIF|jpeg|JPEG|bmp|BMP|png|PNG|doc|DOC|docx|DOCX)$" runat="server"
            ValidationGroup="ActivityDeclarationValidate" SetFocusOnError="true" Display="Dynamic">
                        <i class="fa fa-warning tooltips"></i>  Seuls les fichiers pdf/images/word sont autorisés
        </asp:RegularExpressionValidator>
        <asp:FileUpload ID="FileUpload_CNSS" runat="server" CssClass="form-control" accept=".jpg , .JPG, .gif , .GIF , .jpeg , .JPEG , .bmp , .BMP , .png , .PNG , .pdf , .PDF, .doc, .DOC, .docx, .DOCX" />
    </td>
    <td>
        <button class="btn red delete" type="button" onclick="Reset_FileUpload_CNSS();">
            <i class="fa fa-trash"></i>
        </button>
    </td>
</tr>
<tr>
    <td class="hidden-xs" style="text-align: center;">ICE | شهادة التعريف الموحد
    </td>
    <td>
        <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="ActivityDeclarationValidate" Display="Dynamic" ControlToValidate="FileUpload_ICE" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
        </asp:RequiredFieldValidator>
        <asp:RegularExpressionValidator ForeColor="Red" ControlToValidate="FileUpload_ICE" ValidationExpression="^.*\.(pdf|PDF|jpg|JPG|gif|GIF|jpeg|JPEG|bmp|BMP|png|PNG|doc|DOC|docx|DOCX)$" runat="server"
            ValidationGroup="ActivityDeclarationValidate" SetFocusOnError="true" Display="Dynamic">
                        <i class="fa fa-warning tooltips"></i>  Seuls les fichiers pdf/images/word sont autorisés
        </asp:RegularExpressionValidator>
        <asp:FileUpload ID="FileUpload_ICE" runat="server" CssClass="form-control" accept=".jpg , .JPG, .gif , .GIF , .jpeg , .JPEG , .bmp , .BMP , .png , .PNG , .pdf , .PDF, .doc, .DOC, .docx, .DOCX" />
    </td>
    <td>
        <button class="btn red delete" type="button" onclick="Reset_FileUpload_ICE();">
            <i class="fa fa-trash"></i>
        </button>
    </td>
</tr>


<script>
    function Reset_FileUpload_Impots() {
        var fu = document.getElementById("<%= FileUpload_Impots.ClientID %>");
        if (fu != null) {
            try {
                fu.setAttribute("type", "input");
                fu.setAttribute("type", "file");
            }
            catch (ex) {
                fu.outerHTML = fu.outerHTML;
            }
        }
    }
    function Reset_FileUpload_Statut() {
        var fu = document.getElementById("<%= FileUpload_Statut.ClientID %>");
        if (fu != null) {
            try {
                fu.setAttribute("type", "input");
                fu.setAttribute("type", "file");
            }
            catch (ex) {
                fu.outerHTML = fu.outerHTML;
            }
        }
    }
    function Reset_FileUpload_Registre() {
        var fu = document.getElementById("<%= FileUpload_Registre.ClientID %>");
        if (fu != null) {
            try {
                fu.setAttribute("type", "input");
                fu.setAttribute("type", "file");
            }
            catch (ex) {
                fu.outerHTML = fu.outerHTML;
            }
        }
    }
    function Reset_FileUpload_CNSS() {
        var fu = document.getElementById("<%= FileUpload_CNSS.ClientID %>");
        if (fu != null) {
            try {
                fu.setAttribute("type", "input");
                fu.setAttribute("type", "file");
            }
            catch (ex) {
                fu.outerHTML = fu.outerHTML;
            }
        }
    }
    function Reset_FileUpload_ICE() {
        var fu = document.getElementById("<%= FileUpload_ICE.ClientID %>");
        if (fu != null) {
            try {
                fu.setAttribute("type", "input");
                fu.setAttribute("type", "file");
            }
            catch (ex) {
                fu.outerHTML = fu.outerHTML;
            }
        }
    }
   
</script>
