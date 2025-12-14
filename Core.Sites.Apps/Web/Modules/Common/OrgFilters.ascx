<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="OrgFilters.ascx.cs" Inherits="Core.Sites.Apps.Web.Modules.Common.OrgFilters" %>

<% if (CanViewCompanyBranch) %>
<% { %>
<%= JSearch.With<CompanyBranchInput>(ip =>
{
    ip.Name("CompanyBranchId").NotNeedCheckPer();
    ip.Options(op => op.Value(CompanyBranchId));
}) %>
<% } %>

<% if (CanViewCompanyBranch || CanViewDepartment) %>
<% { %>
<%= JSearch.With<DepartmentInput>(ip =>
{
    ip.Name("Department").NotNeedCheckPer().NeedBranch();
    ip.Options(op => op.Value(DepartmentId));
}) %>
<% } %>

<% if (CanViewDepartment || CanViewDepartment) %>
<% { %>
<%= JSearch.With<UserInput>(ip =>
{
    ip.Name("UserId").ByType(UserInput.Type.ByDepartment).FireField(string.Empty);
    ip.Options(op => op.Value(UserId));
}) %>
<% } %>