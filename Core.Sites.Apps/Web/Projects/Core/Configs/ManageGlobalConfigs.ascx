<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageGlobalConfigs.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Configs.ManageGlobalConfigs" %>
<%@ Register Src="~/Web/Projects/Core/Configs/ManageConfigsControl.ascx" TagPrefix="web" TagName="ManageConfigsControl" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
    </Inputs>
    <Content>
        <web:ManageConfigsControl ShowTabName="false" ShowUnit="false" runat="server" />
    </Content>
</web:FormSearch>