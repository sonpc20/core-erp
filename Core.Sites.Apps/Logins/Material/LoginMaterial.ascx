<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LoginMaterial.ascx.cs" Inherits="Core.Sites.Apps.Logins.Material.LoginMaterial" %>
<div class="position-relative">
    <div class="authentication-wrapper authentication-basic container-p-y p-4 p-sm-0">
        <div class="authentication-inner py-6">
            <!-- Login -->
            <div class="card p-md-7 p-1">
                <!-- Logo -->
                <div class="app-brand justify-content-center mt-5">
                    <a href="index.html" class="app-brand-link gap-2"><img src="<%= PortalContext.GlobalConfig.Config.PageLoginConfig.Logo %>" style="height: <%= PortalContext.GlobalConfig.Config.PageLoginConfig.LogoHeight %>px;" /></a>
                </div>
                <!-- /Logo -->

                <div class="card-body mt-1">
                    <h4 class="mb-1"><%= PortalContext.GetLabel("Đăng nhập hệ thống") %></h4>
                    <p class="mb-5"><%= PortalContext.GetLabel("Stway người trợ lý thông minh đích thực") %></p>

                    <div id="formAuthentication" class="mb-5">
                        <div class="form-floating form-floating-outline mb-5 form-control-validation">
                            <input type="text" class="form-control" id="userName" name="RealUserName" placeholder="<%= PortalContext.GetLabel("Tài khoản") %>" autocomplete="nope" autofocus="autofocus" maxlength="100" autofocus value="<%= UserName %>" />
                            <label for="userName"><%= PortalContext.GetLabel("Tài khoản") %></label>
                        </div>
                        <div class="mb-5">
                            <div class="form-password-toggle form-control-validation">
                                <div class="input-group input-group-merge">
                                    <div class="form-floating form-floating-outline">
                                        <input type="password" id="password" class="form-control" name="RealPassword" placeholder="&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;" autocomplete="new-password" maxlength="150" aria-describedby="password" value="<%= Password %>" />
                                        <label for="password"><%= PortalContext.GetLabel("Mật khẩu") %></label>
                                    </div>
                                    <span class="input-group-text cursor-pointer"><i class="icon-base ri ri-eye-off-line icon-20px"></i></span>
                                </div>
                            </div>
                        </div>
                        <div class="mb-5">
                            <asp:Button runat="server" ID="btnLogin" OnClick="DoLogin" CssClass="btn btn-primary d-grid w-100" />
                        </div>
                    </div>

                    <p class="text-center mb-5">
                        <span><%= PortalContext.GetLabel("Giải pháp quản lý hiệu quả") %></span>
                        <a target="_blank" href="<%= PortalContext.GlobalConfig.Config.LinkDesignBy %>"><span><%= PortalContext.GlobalConfig.Config.DesignBy %></span></a>
                    </p>

                    <div class="divider my-5">
                        <div class="divider-text"><%=PortalContext.GetLabel("Liên kết") %></div>
                    </div>

                    <div class="d-flex justify-content-center gap-2">
                        <% if (PortalContext.GlobalConfig.Config.Link_Facebook.IsNotNull()) %><% { %><a href="<%= PortalContext.GlobalConfig.Config.Link_Facebook %>" class="btn btn-icon rounded-circle btn-text-facebook"><i class="icon-base ri ri-facebook-fill icon-18px"></i></a><% } %>
                        <% if (PortalContext.GlobalConfig.Config.Link_Linkedin.IsNotNull()) %><% { %><a href="<%= PortalContext.GlobalConfig.Config.Link_Linkedin %>" class="btn btn-icon rounded-circle btn-text-twitter"><i class="icon-base ri ri-twitter-fill icon-18px"></i></a><% } %>
                        <% if (PortalContext.GlobalConfig.Config.Link_GitHub.IsNotNull()) %><% { %><a href="<%= PortalContext.GlobalConfig.Config.Link_GitHub %>" class="btn btn-icon rounded-circle btn-text-github"><i class="icon-base ri ri-github-fill icon-18px"></i></a><% } %>
                        <% if (PortalContext.GlobalConfig.Config.Link_Google.IsNotNull()) %><% { %><a href="<%= PortalContext.GlobalConfig.Config.Link_Google %>" class="btn btn-icon btn-lg rounded-pill btn-text-google-plus"><i class="icon-base ri ri-google-fill icon-18px"></i></a><% } %>
                    </div>
                </div>
            </div>
            <!-- /Login -->
            <img alt="mask" src="/Web/Resources/material/vendor/img/illustrations/auth-basic-login-mask-light.png" class="authentication-image d-none d-lg-block"
                data-app-light-img="/Web/Resources/material/vendor/imgillustrations/auth-basic-login-mask-light.png"
                data-app-dark-img="/Web/Resources/material/vendor/imgillustrations/auth-basic-login-mask-dark.png" />
        </div>
    </div>
</div>
