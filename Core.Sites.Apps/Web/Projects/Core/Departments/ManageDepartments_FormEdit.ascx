<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageDepartments_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Departments.ManageDepartments_FormEdit" %>

<%= TextBox(f => f.DepartmentCode, 90, 150).TextBox(f => f.DepartmentName, 95) %>
<%= With<CompanyBranchInput>(f => f.CompanyBranchId, 90, ip => ip.TextField(f => f.BranchName)) %>
<%= Empty(90).Checkbox(f => f.IsSale, 200) %>