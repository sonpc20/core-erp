<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LoginFormV3.ascx.cs" Inherits="Core.Sites.Apps.Logins.FormV3.LoginFormV3" %>
<style>
    .toggle-box::before
    {
        background: <%= BgBrand %>;
    }

    .left-title { margin-left: 20px !important }
    @media only screen and (max-width: 767px)
    {
        .container { width: 428px; height: calc(100vh - 0px); margin: 0px; border-radius: 0px }
        .left-title { text-align: center; margin-left: 0px !important }
        .form-box { padding: 20px; display:unset }
    }
</style>

<% if (BgButton.IsNotNull()) %>
<% { %>
<style>
    input[type=submit] { background: <%= BgButton %> !important }
</style>
<% } %>

<div class="container">
    <div class="form-box login">
        <div style="width: 100%">
            <div class="logo-2"><a><img src="<%= PortalContext.GlobalConfig.Config.PageLoginConfig.Logo %>" style="height: <%= PortalContext.GlobalConfig.Config.PageLoginConfig.LogoHeight %>px;" /></a></div>
            <h1 style="font-family:sans-serif; font-size: 32px"><%= PortalContext.GetLabel("Đăng nhập hệ thống") %></h1>
            <div class="input-box">
                <input type="email" name="RealUserName" placeholder="<%= PortalContext.GetLabel("Tài khoản") %>" required="" autocomplete="nope" autofocus="autofocus" maxlength="100" value="<%= UserName %>" />
                <i class='bx bxs-user'></i>
            </div>
            <div class="input-box">
                <input type="password" name="RealPassword" placeholder="<%= PortalContext.GetLabel("Mật khẩu") %>" required="" autocomplete="new-password" maxlength="150" value="<%= Password %>" />
                <i class='bx bxs-lock-alt' ></i>
            </div>
            <asp:Button runat="server" ID="btnLogin" OnClick="DoLogin" CssClass="btn" />
            <p><%= PortalContext.GetLabel("Giải pháp quản lý hiệu quả") %></p>
            <div class="social-icons">
                <% if (PortalContext.GlobalConfig.Config.Link_Google.IsNotNull()) %><% { %><a target="_blank" href="<%= PortalContext.GlobalConfig.Config.Link_Google %>"><i class='bx bxl-google'></i></a><% } %>
                <% if (PortalContext.GlobalConfig.Config.Link_Facebook.IsNotNull()) %><% { %><a target="_blank" href="<%= PortalContext.GlobalConfig.Config.Link_Facebook %>"><i class='bx bxl-facebook'></i></a><% } %>
                <% if (PortalContext.GlobalConfig.Config.Link_GitHub.IsNotNull()) %><% { %><a target="_blank" href="<%= PortalContext.GlobalConfig.Config.Link_GitHub %>"><i class='bx bxl-github'></i></a><% } %>
                <% if (PortalContext.GlobalConfig.Config.Link_Linkedin.IsNotNull()) %><% { %><a target="_blank" href="<%= PortalContext.GlobalConfig.Config.Link_Linkedin %>"><i class='bx bxl-linkedin'></i></a><% } %>
            </div>
        </div>
    </div>

    <div class="toggle-box">
        <div class="toggle-panel toggle-left">
            <h1 class="left-title" style="font-size: 27px"><%= PortalContext.GlobalConfig.Config.PageLoginConfig.LoginTitle %></h1>
            <p>All Rights Reserved | Design by</p>
            <a class="btn register-btn" style="text-align:center; line-height: 42px" target="_blank" href="<%= PortalContext.GlobalConfig.Config.LinkDesignBy %>"><%= PortalContext.GlobalConfig.Config.DesignBy %></a>
        </div>
    </div>
</div>