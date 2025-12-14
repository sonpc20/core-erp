<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageCompanyPackageServices_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.CompanyPackageServices.ManageCompanyPackageServices_FormEdit" %>
<%= With<CompanyInput>(f => f.CompanyId, 100, input: ip => ip.UseDefault(false).Options(op => op.Enabled(false)).TextField("CompanyName=Name")) %>
<%= With<PackageServiceInput>(f => f.PackageServiceIds, 100, input: ip => ip.Multiple(true)
                                                                            .TextField("PackageServiceName")
                                                                            .Options(op => op.ShowSelectAll(true).AllowFiltering(true).Mode(SSelectMode.CheckBox))) %>
<%= TextArea(f => f.Description, 100).AlignCenter(false) %>
<%= Empty(100).Checkbox(f => f.ApplyConfigToCompany) %>

<%= DatePicker(f => f.StartTime, 100).Show(false) %>
<%= DatePicker(f => f.EndTime, 100).Show(false) %>