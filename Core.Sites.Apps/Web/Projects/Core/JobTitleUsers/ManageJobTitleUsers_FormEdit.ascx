<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageJobTitleUsers_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.JobTitleUsers.ManageJobTitleUsers_FormEdit" %>
<%= With<CompanyBranchInput>(f => f.CompanyBranchId, 100) %>
<%= With<DepartmentInput>   (f => f.DepartmentId, 100, ip => ip.CompanyBranchId(Entity.CompanyBranchId).NeedBranch()) %>
<%= With<UserInput>         (f => f.UserId, 100, ip => ip.Alias("DepartmentId", "DepartmentId2")) %>
<%= With<JobTitleInput>     (f => f.JobTitleId, 100, ip => ip.CompanyBranchId(Entity.CompanyBranchId).DepartmentId(Entity.DepartmentId).NeedDepartment()) %>

<%= With<MonthInput>(f => f.Month, 100, 125, line: ln => ln.TextLabel("Từ tháng"))
   .With<YearInput>(f => f.Year, 0, 125, line: ln => ln.ShowLabel(false).Require(false))
   .Checkbox(f => f.HeadOfBranch, 140)
   .Checkbox(f => f.HeadOfDepartment)
%>

<%= TextArea(f => f.Description, 100).AlignCenter(false) %>