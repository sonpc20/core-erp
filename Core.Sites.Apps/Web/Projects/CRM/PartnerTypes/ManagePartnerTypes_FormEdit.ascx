<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManagePartnerTypes_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.CRM.PartnerTypes.ManagePartnerTypes_FormEdit" %>
<%= TextBox    (f => f.PartnerTypeName, 80)
   .ColorPicker(f => f.BgColor        , 0, 72, line: ln => ln.ShowLabel(false)) %>
<%= TextArea   (f => f.Description    , 80, input:ip => ip.Options(op => op.Rows(4))).AlignCenter(false) %>