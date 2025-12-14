<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageNotifications_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Notifications.ManageNotifications_FormEdit" %>
<%= TextBox(f => f.Name, 80)
     .With<NotifyTypeInput>(f => f.TypeNotify, 100, 150) %>

<%= RichTextEditor(f => f.Content, 80) %>

<%= With<NotifyDialogSizeInput>(f => f.DialogSize, 80, 120)
    .Checkbox(f => f.IsActive, 90)    
    .Checkbox(f => f.MustView, 100) %>