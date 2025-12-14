<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FormLogin.ascx.cs" Inherits="Core.Sites.Apps.Web.Controls.FormLogin" %>

<%= Empty().Image  (f => f.Avatar, 0    , 140, input: ip => ip.Show(140, 120).Enabled(false), line: ln => ln.ShowLabel(false)).Empty() %>
<%=         TextBox(f => f.UserName     , 85,  input: ip => ip.Options(op => op.Suffix("@" + Company.SubDomain).Enabled(false))) %>
<%=         TextBox(f => f.EnterPassword, 85,  input: ip => ip.Options(op => op.Type(TextBoxType.Password))) %>