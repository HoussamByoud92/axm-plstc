<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DeclarationSentForCorrection.ascx.cs" Inherits="DeclarantPortal.UserControls.DeclarationSentForCorrection" %>

    <div class="note note-info" style="background-color: #d9eaf445;">
        <div class="row">
            <div class="col-md-12">
                <div class="row">
                    <div class="col-md-6">
                        <asp:TextBox runat="server" ID="TextBox_KeyWord" OnTextChanged="TextBox_KeyWord_TextChanged" AutoPostBack="true" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-5">
                        <div class="input-group input-large date-picker input-daterange" lang="fr" data-date="10/11/2012" data-date-format="dd/mm/yyyy">
                            <asp:TextBox runat="server" ID="TextBox_FirstDate" CssClass="form-control"></asp:TextBox>
                            <span class="input-group-addon" runat="server" id="s1"></span>
                            <asp:TextBox runat="server" ID="TextBox_EndDate" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="clearfix">
                        <asp:LinkButton ID="LinkButton_Search" runat="server" OnClick="LinkButton_Search_Click" CssClass="btn btn-icon-only grey-cascade">
                         <i class="fa fa-search"></i>
                    </asp:LinkButton>
                        <asp:LinkButton ID="LinkButton_Refresh" runat="server" OnClick="LinkButton_Refresh_Click" CssClass="btn btn-icon-only default">
                         <i class="fa fa-refresh"></i>
                    </asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <br />
<%--<div  id="DeclarationSentForCorrectioncaption2" runat="server">--%>
    <asp:GridView runat="server" ID="GridView_Declarations" PageSize="5" OnPageIndexChanging="GridView_Declarations_PageIndexChanging" AutoGenerateColumns="false" EmptyDataRowStyle-HorizontalAlign="Center"
        CssClass="table table-striped table-bordered table-advance table-hover" BackColor="White" DataKeyNames="InstanceId" AllowPaging="true" OnRowDataBound="GridView_Declarations_RowDataBound">
        <Columns>
            <asp:TemplateField   HeaderStyle-CssClass="text-center">
                <ItemTemplate>
                    <%#Eval("TypeOperatorName") %>
                    <br />
                    <%#Eval("TypeOperatorArabicName") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="CreatedDate" DataFormatString="{0:dd/MM/yyyy}"   HeaderStyle-CssClass="text-center" />
            <asp:BoundField DataField="CompanyName"   HeaderStyle-CssClass="text-center"/>
            <asp:BoundField DataField="UnifiedIdentificationNumberOfCompany"   HeaderStyle-CssClass="text-center"/>
            <asp:BoundField DataField="CommercialRegistrationNum"   HeaderStyle-CssClass="text-center"/>
            <asp:TemplateField  HeaderStyle-CssClass="text-center">
                <ItemTemplate>
                    <span class="label label-sm label-success"><%#Eval("StepName") %> </span>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <PagerStyle CssClass="pagination-ys" />
    </asp:GridView>
<%--</div>--%>
