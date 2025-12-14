<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LoginAiDuLich.ascx.cs" Inherits="Core.Sites.Apps.Logins.AiDuLich.LoginAiDuLich" %>
<div class="login-2">
    <div class="container">
        <div class="row">
            <div class="col-lg-12">
                <div class="form-section">
                    <div class="logo-2"><a><img src="/Logins/AiDuLich/logo.png" style="height: unset; width: 100%" /></a></div>
                    <h3><%= PortalContext.GetLabel("Đăng nhập hệ thống") %></h3>                            
                    <div class="form-group form-box">                                    
                        <input type="text" class="input-text" name="RealUserName" placeholder="<%= PortalContext.GetLabel("Tài khoản") %>" autocomplete="nope" autofocus="autofocus" maxlength="100" value="<%= UserName %>" />
                        <i class="flaticon-mail-2"></i>
                    </div>
                    <div class="form-group form-box">
                        <input type="password" class="input-text" name="RealPassword" placeholder="<%= PortalContext.GetLabel("Mật khẩu") %>" autocomplete="new-password" maxlength="150" value="<%= Password %>" />                                    
                        <i class="flaticon-password"></i>
                    </div>
                    <div class="form-group mb-0 clearfix">
                        <asp:Button runat="server" ID="btnLogin" OnClick="DoLogin" CssClass="btn-md btn-theme float-left" />
                        <a class="forgot-password"><%= PortalContext.GetLabel("Giải pháp quản lý hiệu quả") %></a>
                    </div>
                    <div class="clearfix"></div>
                </div>
            </div>
        </div>
    </div>
</div>