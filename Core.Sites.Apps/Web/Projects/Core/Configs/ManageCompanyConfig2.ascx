<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageCompanyConfig2.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Configs.ManageCompanyConfig2" %>
<%@ Register Src="~/Web/Projects/Core/Configs/ManageConfigsControl.ascx" TagPrefix="web" TagName="ManageConfigsControl" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
        <%= JSearch.With<TabInput>(ip => ip.Name("Tab").Width(150).Options(op => op.Value(Tab))) %>     
        <%= JSearch.With<CompanyInput>(ip => ip.Name("CompanyId").Width(150).UseDefault(false)) %>
    </Inputs>
    <Content>
        <web:ManageConfigsControl OnWithGrid="WithGrid" runat="server" />
    </Content>
</web:FormSearch>