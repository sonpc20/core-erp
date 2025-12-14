<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManagePartnerSources_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.CRM.PartnerSources.ManagePartnerSources_FormEdit" %>
<%= TextBox    (f => f.PartnerSourceName, 100)
   .ColorPicker(f => f.BgColor         , 0, 72, line: ln => ln.ShowLabel(false)) %>
<%= TextArea   (f => f.Description     , 100, input:ip => ip.Options(op => op.Rows(4))).AlignCenter(false) %>