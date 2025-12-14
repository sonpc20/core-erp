<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageCompanies_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Companies.ManageCompanies_FormEdit" %>

<%= With<CompanyInput.AlwaysShow>(f => f.ParentCompanyId, 133, ip => ip.TextDefault("Công ty cha").UseDefault(PortalContext.CurrentUser.IsCompanyAdmin)
                                                                       .Options(op => op.Enabled(Entity.CompanyId == 0))) %>
<%= TextBox(f => f.Name, 133) %>
<%= TextBox(f => f.Address, 133) %>

<%= TextBox(f => f.Email, 133, 250) 
   .TextBox(f => f.Phone, 90) %>

<%= TextArea(f => f.Description, 133) %>

<%= TextBox(f => f.SubDomain, 133, ip => ip.Options(op => op.Enabled(Entity.ParentCompanyId == 0))) %>
<%= TextBox(f => f.DomainUsed, 133, ip => ip.Options(op => op.Enabled(Entity.ParentCompanyId == 0))) %>

<%= NumericTextBox(f => f.MaxUser, 133, 110)
   .Checkbox(f => f.IsLock, 70) %>