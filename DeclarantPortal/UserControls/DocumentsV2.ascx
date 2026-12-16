<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DocumentsV2.ascx.cs" Inherits="DeclarantPortal.UserControls.DocumentsV2" %>
<asp:UpdatePanel ID="UpdatePanel_Images" runat="server" UpdateMode="Conditional">
    <Triggers>
        <asp:PostBackTrigger ControlID="LinkButton_NewDocument" />
    </Triggers>
    <ContentTemplate>
        <div class="row" style="margin-bottom: 10px;">
            <div class="col-md-1"></div>
            <div class="col-md-10">
                <asp:CustomValidator ID="CV_DocumentsIncmplets" runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="ActivityDeclarationValidate"
                    ClientValidationFunction="CustomValidator_DocumentsIncmplets">
                    <i class="fa fa-warning tooltips"></i> <span runat="server" id="S_CV_DocumentsIncmplets"></span>
                </asp:CustomValidator>
            </div>        </div>
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-10">
                <asp:GridView ID="GridView_Documents" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" EmptyDataText="" EmptyDataRowStyle-HorizontalAlign="Center"
                    CssClass="table table-striped table-bordered table-advance table-hover" OnRowDataBound="GridView_Documents_RowDataBound" DataKeyNames="PathOnServer" OnRowCommand="GridView_Documents_RowCommand">
                    <Columns>
                        <asp:BoundField   HeaderStyle-CssClass="text-center" DataField="Name" />
                        <asp:TemplateField HeaderText="Conformité"  HeaderStyle-CssClass="text-center" Visible="false">
                            <ItemTemplate>
                                 <%# ((bool?)Eval("IsConforme")).HasValue ? ((((bool?)Eval("IsConforme")).Value) ? "<span class='label label-sm label-success'> Conforme </span>" : "<span class='label label-sm label-danger'> Non conforme </span>"):"_" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                           <asp:BoundField   HeaderText="" HeaderStyle-CssClass="text-center" DataField="Commentaire" Visible="false">                           
                        </asp:BoundField>
                        <asp:TemplateField HeaderText=""  HeaderStyle-CssClass="text-center">
                            <ItemTemplate>
                                <asp:LinkButton ID="LinkButton_DeleteDocument" runat="server" Visible="true"  CssClass="btn btn-icon-only red" CommandName="DeleteDocument" CommandArgument='<%# Container.DataItemIndex %>'>
                                                  <i class="fa fa-trash"></i>
                                </asp:LinkButton>
                                <asp:LinkButton ID="LinkButton_DownloadDocument" runat="server" CssClass="btn btn-icon-only default" CommandName="DownloadDocument" CommandArgument='<%# Container.DataItemIndex %>'>
                                                  <i class="fa fa-download"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <div id="div_AddDocument" runat="server">
            <div class="row">
                <div class="col-md-1"></div>
                <div class="col-md-4">
                    <div class="form-group">
                        <label class="control-label" style="margin-bottom: 0px" runat="server" id="label_type"></label>
                        <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                        <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="AddDocument" Display="Dynamic" InitialValue="-1" ControlToValidate="DropDownList_DocumentsType" ForeColor="Red">
                                <i class="fa fa-warning tooltips"></i>
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-5">
                    <div class="form-group">
                        <label class="control-label" style="margin-bottom: 0px" runat="server" id="label_doc"></label>
                        <%--<label class="control-label" style="margin-bottom: 0px; direction: rtl; float: right"></label>--%>
                        <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="AddDocument" Display="Dynamic" ControlToValidate="FileUpload_Document" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i>
                        </asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ForeColor="Red" ControlToValidate="FileUpload_Document" ValidationExpression="^.*\.(pdf|PDF|jpg|JPG|gif|GIF|jpeg|JPEG|bmp|BMP|png|PNG|doc|DOC|docx|DOCX)$" runat="server"
                            ValidationGroup="AddDocument" SetFocusOnError="true" Display="Dynamic">
                        <i class="fa fa-warning tooltips"></i>  <span runat="server" id="S_RE_doc"></span> 
                        </asp:RegularExpressionValidator>
                        <asp:CustomValidator runat="server"
                            ControlToValidate="FileUpload_Document"
                            ClientValidationFunction="checkfilesize"
                            ValidationGroup="AddDocument" ForeColor="Red">
                        <i class="fa fa-warning tooltips"></i> <span runat="server" id="S_cv_doc"></span> 
                        </asp:CustomValidator>
                    </div>
                </div>
                <div class="col-md-1">
                    <div class="form-group">
                        <label class="control-label" style="display: none"></label>
                        <label class="control-label" style="direction: rtl; float: right; display: none"></label>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-1"></div>
                <div class="col-md-4">
                    <asp:DropDownList runat="server" CssClass="form-control" ID="DropDownList_DocumentsType">
                    </asp:DropDownList>
                </div>
                <div class="col-md-5">
                    <asp:FileUpload ID="FileUpload_Document" runat="server" CssClass="form-control" accept=".jpg , .JPG, .gif , .GIF , .jpeg , .JPEG , .bmp , .BMP , .png , .PNG , .pdf , .PDF, .doc, .DOC, .docx, .DOCX" />
                </div>
                <div class="col-md-1">
                    <asp:LinkButton ID="LinkButton_NewDocument" runat="server" ValidationGroup="AddDocument" CssClass="btn btn-icon-only green" OnClick="LinkButton_NewDocument_Click">
                              <i class="fa fa-plus"></i>
                    </asp:LinkButton>
                </div>
            </div>
        </div>
        <br />
        <div class="row">
            <div class="col-md-1"></div>
            <div class="col-md-10">
                <div class="list-group-item" style="background-color: #d9eaf445; border-color: #2b364300;">
                    <div class="row" runat="server" id="ShowEngagement">                     
                        <div class="col-md-12">
                            <div class="clearfix margin-top-10">
                                <span class="label label-success" runat="server" id="S_note">NOTE: </span>
                                <u>
                                <li> <span runat="server" id="s_EH"></span>  <code>
                                    <asp:LinkButton ID="LinkButton_commitmentToHonor" OnClick="LinkButton_commitmentToHonor_Click" runat="server" ToolTip="Télécharger">
                                                  <i class="fa fa-download"></i> <span runat="server" id="s_ici"></span> 
                                    </asp:LinkButton></code> <span runat="server" id="s_signe"></span></li>
                                    <li> <span runat="server" id="SpanMessage"></span></li>
                                </u>
                       <%-- <br />
                                يمكنك تنزيل الالتزام بالشرف <code>
                                    <asp:LinkButton ID="LinkButton_commitmentToHonor2" OnClick="LinkButton_commitmentToHonor_Click" runat="server" ToolTip="Télécharger">
                                                  <i class="fa fa-download"></i> هنا
                                    </asp:LinkButton>
                                </code>، يجب عليك التوقيع عليه ، ثم مسحه ضوئيًا ثم إضافته إلى قائمة المستندات المطلوبة--%>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
<script>

    function CustomValidator_DocumentsIncmplets(sender, args) {

        args.IsValid = true;

        var listeDocumentsRequis = document.getElementById('<%= DropDownList_DocumentsType.ClientID %>');

        $.each(listeDocumentsRequis, function (index, element) {
            //console.log(index + ' : ' + $(element).val());
            if ($(element).val() != '-1') {
                args.IsValid = false;
            }
        });
    }

    function checkfilesize(source, arguments) {
        arguments.IsValid = false;

        var uploadedFile = document.getElementById('<%=FileUpload_Document.ClientID %>');
        var size = uploadedFile.files[0].size;
        if (size > 10000000) {
            arguments.IsValid = false;
        }
        else {
            arguments.IsValid = true;
        }
    }

    function ValidateThirdTab() {
        validator = document.getElementById('<%= CV_DocumentsIncmplets.ClientID %>');
        return validator.isvalid;
    }
  
</script>


