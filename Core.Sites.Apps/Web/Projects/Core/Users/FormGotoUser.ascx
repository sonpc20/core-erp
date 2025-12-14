<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FormGotoUser.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Users.FormGotoUser" %>
<%= With<CompanyInput>(f => f.CompanyId, 100, ip => ip.UseDefault(false).BestUser1(true).Value(CurrentCompanyId)) %>
<%= With<UserInput>(f => f.UserId, 100, ip => ip.CompanyId(CurrentCompanyId).Value(PortalContext.Session.IAccountInfo.User_2())) %>