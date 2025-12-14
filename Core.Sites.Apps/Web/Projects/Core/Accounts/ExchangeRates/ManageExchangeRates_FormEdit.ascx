<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageExchangeRates_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Accounts.ExchangeRates.ManageExchangeRates_FormEdit" %>
<%= With<CurrencyInput>(f => f.CurrencyId, 80)
   .NumericTextBox(f => f.Rate, 70, 100, input: ip => ip.Options(op => op.ShowSpinButton(false))) %>