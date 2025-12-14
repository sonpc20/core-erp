<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FormUpdateUser.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Users.FormUpdateUser" %>

<%= TextBox(f => f.UserName,    114, ip => ip.Options(op => op.Enabled(false))) %>
<%= TextBox(f => f.FullName,    114, ip => ip.Options(op => op.Enabled(false))) %>
<%= TextBox(f => f.Email,       114, ip => ip.Options(op => op.Enabled(false))) %>
<%= TextBox(f => f.Mobile,      114, ip => ip.Options(op => op.Enabled(false))) %>
<%= Image  (f => f.Avatar,      114, ip => ip.Enabled(false).Width(50)) %>
                                
<%= TextBox(f => f.OldPassword, 114, ip => ip.Options(op => op.Type(TextBoxType.Password)), ln => ln.Require(PortalContext.Session.IAccountInfo.NeedChangePassword)) %>
<%= TextBox(f => f.Password,    114, ip => ip.Options(op => op.Type(TextBoxType.Password)), ln => ln.Require(PortalContext.Session.IAccountInfo.NeedChangePassword)) %>
<%= TextBox(f => f.RePassword,  114, ip => ip.Options(op => op.Type(TextBoxType.Password)), ln => ln.Require(PortalContext.Session.IAccountInfo.NeedChangePassword).TextLabel("Xác nhận")) %>