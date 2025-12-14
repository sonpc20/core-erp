<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageUsers_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Users.ManageUsers_FormEdit" %>

<%= With<CompanyInput>(f => f.CompanyId, 90, ip => ip.UseDefault(false).ControlEnable(false).TextField("CompanyName").Options(op => op.Enabled(false)))  %>

<%= TextBox(f => f.FullName, 90)
   .Code(f => f.EmployeeCode, 112, ip => ip.Id(Entity.UserId).ObjectType(ObjectType.Employee)) %>

<%= TextBox(f => f.UserName, 90, tb => tb.Options(op => op.Suffix("@" + GetSubDomain())))
   .TextBox(f => f.Password, 112, tb => tb.Options(op => op.Type(TextBoxType.Password))) %>

<%= TextBox(f => f.Mobile, 90)
   .TextBox(f => f.Email, 112) %>

<%= DatePicker(f => f.Birthday, 90)
   .With<GenderInput>(f => f.Gender, 112) %>

<%= TextBox(f => f.Address, 90) %>
<%= TextBox(f => f.Ccccd, 90) %>

<%= Image(f => f.Avatar, 90, ip => ip.Show(80, 70)) %>

<%= Empty(90)
   .Checkbox(f => f.IsUser, 150)
   .Checkbox(f => f.IsAdmin, 80)
   .Checkbox(f => f.IsBoss, 65, cb => cb.Options(op => op.Disabled(PortalContext.CurrentUser.CurrentCompanyId != BackendSetting.CompanyFullPermission)))
   .Checkbox(f => f.IsLock, 80) %>