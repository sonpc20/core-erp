<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageCompanyConfig2_AccountConfig.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Configs.ManageCompanyConfig2_AccountConfig" %>
<%= With<CurrencyInput>(f => f.BaseCurrencyId,      210) %>
<%= With<AccountInput>(f => f.AccountIdForEmployee, 210, input: ip => ip.Options(op => op.AllowFiltering(true))) %>
<%= With<AccountInput>(f => f.AccountIdForBank,     210, input: ip => ip.Multiple().Options(op => op.AllowFiltering(true).Mode(SSelectMode.CheckBox))) %>
<%= With<AccountInput>(f => f.AccountIdForCustomer, 210, input: ip => ip.Options(op => op.AllowFiltering(true))) %>
<%= With<AccountInput>(f => f.AccountIdForSupplier, 210, input: ip => ip.Options(op => op.AllowFiltering(true))) %>