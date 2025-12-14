<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LoginFormV2.ascx.cs" Inherits="Core.Sites.Apps.Logins.FormV2.LoginFormV2" %>
<div class="login-2">
    <div class="container" id="container">
        <div class="form-container sign-in-container">
            <div class="form" style="width: 100%">
                <h1 style="font-size: 25px; margin-bottom: 25px"><%= PortalContext.GetLabel("Đăng nhập hệ thống") %></h1>

                <input type="email" name="RealUserName" placeholder="<%= PortalContext.GetLabel("Tài khoản") %>" required="" autocomplete="nope" autofocus="autofocus" maxlength="100" value="<%= UserName %>" />
                <input type="password" name="RealPassword" placeholder="<%= PortalContext.GetLabel("Mật khẩu") %>" required="" autocomplete="new-password" maxlength="150" value="<%= Password %>" />
                <asp:Button runat="server" ID="btnLogin" OnClick="DoLogin" />
                <div class="social-container">
                    <% if (PortalContext.GlobalConfig.Config.Link_Facebook.IsNotNull()) %><% { %><a target="_blank" href="PortalContext.GlobalConfig.Config.Link_Facebook" class="social"><i class="fab fa-facebook-f"></i></a><% } %>
                    <% if (PortalContext.GlobalConfig.Config.Link_Google.IsNotNull()) %><% { %><a target="_blank" href="<%= PortalContext.GlobalConfig.Config.Link_Google %>" class="social"><i class="fab fa-google-plus-g"></i></a><% } %>
                    <% if (PortalContext.GlobalConfig.Config.Link_Linkedin.IsNotNull()) %><% { %><a target="_blank" href="PortalContext.GlobalConfig.Config.Link_Linkedin" class="social"><i class="fab fa-linkedin-in"></i></a><% } %>
                </div>
                <a href="<%= PortalContext.GlobalConfig.Config.LinkDesignBy %>" target="_blank"><%= PortalContext.GetLabel("Giải pháp quản lý hiệu quả") %></a>
            </div>
        </div>
        <div class="overlay-container">
            <div class="overlay">

                <div class="overlay-panel overlay-right">
                    <h1 style="font-size: 19px"><%= PortalContext.GlobalConfig.Config.PageLoginConfig.LoginTitle %></h1>
                    <p>All Rights Reserved | Design by</p>
                    <a class="ghost" style="text-align: center; line-height: 42px" target="_blank" href="<%= PortalContext.GlobalConfig.Config.LinkDesignBy %>"><%= PortalContext.GlobalConfig.Config.DesignBy %></a>
                </div>
            </div>
        </div>
    </div>
</div>