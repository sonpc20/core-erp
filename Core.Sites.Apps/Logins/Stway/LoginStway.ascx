<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LoginStway.ascx.cs" Inherits="Core.Sites.Apps.Logins.Stway.LoginStway" %>
<h1 style="text-transform:uppercase"><%= PortalContext.GlobalConfig.Config.PageLoginConfig.LoginTitle %></h1>

<div class="w3layoutscontaineragileits">
<h2><%= PortalContext.GetLabel("Đăng nhập hệ thống") %></h2>
	<form action="#" method="post">		
		<input type="email" name="RealUserName" placeholder="<%= PortalContext.GetLabel("Tài khoản") %>" required="" autocomplete="nope" autofocus="autofocus" maxlength="100" value="<%= UserName %>" />
		<input type="password" name="RealPassword" placeholder="<%= PortalContext.GetLabel("Mật khẩu") %>" required="" autocomplete="new-password" maxlength="150" value="<%= Password %>" />
<%--		<ul class="agileinfotickwthree">
			<li>
				<input type="checkbox" id="brand1" value="">
				<label for="brand1"><span></span>Remember me</label>
				<a href="#">Forgot password?</a>
			</li>
		</ul>--%>
		<div class="aitssendbuttonw3ls">
			<asp:Button runat="server" ID="btnLogin" OnClick="DoLogin" />
			<p> <%= PortalContext.GetLabel("Giải pháp quản lý hiệu quả") %> <span>→</span> <a class="w3_play_icon1" target="_blank" href="<%= PortalContext.GlobalConfig.Config.LinkDesignBy %>"> <%= PortalContext.GlobalConfig.Config.CompanyName %></a></p>
			<div class="clear"></div>
		</div>
	</form>
</div>
	
<div class="w3footeragile">
	<p> &copy; <%= DateTime.Today.Year %> <%= PortalContext.GlobalConfig.Config.CopyRight %>. All Rights Reserved | Design by <a href="<%= PortalContext.GlobalConfig.Config.LinkDesignBy %>" target="_blank"><%= PortalContext.GlobalConfig.Config.DesignBy %></a></p>
</div>