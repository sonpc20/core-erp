<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageGlobalConfigs_PageLoginConfig.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Configs.ManageGlobalConfigs_PageLoginConfig" %>
<%= With<LoginFormInput>(f => f.LoginUI         , 120) %>
<%= NumericTextBox      (f => f.LogoHeight      , 120, 135, input:ip => ip.Options(op => op.Suffix("px"))) %>
<%= ColorPicker         (f => f.ColorBrand      , 120, 75).ColorPicker(f => f.ColorButton, 90) %>
<%= Image               (f => f.Logo            , 120     , input:ip => ip.Show(width: 100, height: 80)).AlignCenter(false) %>
<%= Image               (f => f.BgImagePageLogin, 120     , input:ip => ip.Show(width: 100, height: 80)).AlignCenter(false) %>