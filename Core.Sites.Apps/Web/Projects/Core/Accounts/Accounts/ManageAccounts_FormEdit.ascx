<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageAccounts_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Accounts.Accounts.ManageAccounts_FormEdit" %>
<%= TextBox(f => f.Name, 110) %>
<%= TextBox(f => f.Code, 110).TextBox(f => f.Alias, 100) %>
<%= With<AccountInput>(f => f.ParentAccountId, 110, input: ip => ip.SetSearchAll(true)) %>
<%= TextArea(f => f.Description, 110).AlignCenter(false) %>
<%= Empty(110).Checkbox(f => f.Inverse) %>