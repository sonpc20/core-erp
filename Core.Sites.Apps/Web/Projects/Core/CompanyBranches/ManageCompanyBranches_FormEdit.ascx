<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageCompanyBranches_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.CompanyBranches.ManageCompanyBranches_FormEdit" %>
<%= TextBox(f => f.BranchName, 115) %>
<%= TextArea(f => f.BranchAddress, 115).AlignCenter(false) %>