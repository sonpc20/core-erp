<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageLinks_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Links.ManageLinks_FormEdit" %>
<%= With<CompanyInput> (f => f.CompanyId   , 120, ip => ip.Options(op => op.Enabled(false))) %>
<%= TextBox            (f => f.Name        , 120) %>
<%= With<LinkTypeInput>(f => f.LinkType    , 120, ip => ip.OptionKey("op")) %>
<%= File               (f => f.PathLink    , 120).Css("op op-2") %>
<%= TextBox            (f => f.ExternalLink, 120).Css("op op-1") %>

<% if (Entity.CompanyId == BackendSetting.CompanyFullPermission || Entity.IsSystem) %>
<% { %>
<%= Empty(120).Checkbox(f => f.IsSystem, ip => ip.Options(op => op.Enabled(Entity.CompanyId == BackendSetting.CompanyFullPermission))) %>
<% } %>