<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageCurrencies_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Accounts.Currencies.ManageCurrencies_FormEdit" %>
<%= TextBox(f => f.Name, 80).TextBox(f => f.Text, 80) %>
<%= TextBox(f => f.Symbol, 80).TextBox(f => f.Code, 80) %>