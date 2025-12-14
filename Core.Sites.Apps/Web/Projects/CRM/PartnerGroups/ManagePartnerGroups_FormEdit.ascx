<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManagePartnerGroups_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.CRM.PartnerGroups.ManagePartnerGroups_FormEdit" %>
<%= TextBox    (f => f.PartnerGroupName, 100)
   .ColorPicker(f => f.BgColor         , 0, 72, line: ln => ln.ShowLabel(false)) %>
<%= TextArea   (f => f.Description     , 100, input:ip => ip.Options(op => op.Rows(4))).AlignCenter(false) %>