<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CaptchaControl.ascx.cs" Inherits="InternalPortal.UserControls.CaptchaControl" %>
<div class="col-md-12">
    <asp:Image ID="Image_Captcha" runat="server" />
</div>
<div class="form-group" style="margin-top: 3px">
    <div class="col-md-12">
        <div class="input-group">
            <div class="input-group-prepend">
                <span class="input-group-text"><i class="fa fa-recycle"></i></span>
            </div>
            <asp:TextBox ID="TextBox_Captcha" runat="server" CssClass="form-control inputLoginP" AutoCompleteType="Disabled" type="input"></asp:TextBox>

        </div>
    </div>
    <asp:Label runat="server" ID="ErrorMessage" ForeColor="Red"></asp:Label>
</div>
<%--<div class="form-group" style="margin-top: 3px">
      <label class="control-label visible-ie8 visible-ie9">Login</label>
    <div class="input-icon">
    </div>
</div>--%>
