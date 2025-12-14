<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageJobTitles_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.JobTitles.ManageJobTitles_FormEdit" %>
<%= TextBox(f => f.JobTitleName, 100) %>
<%= With<CompanyBranchInput>(f => f.CompanyBranchId, 100, ip => ip.TextField(f => f.BranchName)) %>
<%= With<DepartmentInput>(f => f.DepartmentId, 100, ip => ip.TextField("DepartmentName,DepartmentCode")) %>
<%= TextArea(f => f.Description, 100).AlignCenter(false) %>