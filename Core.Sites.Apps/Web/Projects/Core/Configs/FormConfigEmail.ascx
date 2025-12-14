<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FormConfigEmail.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Configs.FormConfigEmail" %>
<%@ Import Namespace="Core.Sites.Apps.Web.Modules.Common" %>
<web:RowCols runat="server">
    <web:FCol Width="390">
        <Content>
            <%= Module<FormFieldTemplateCopy>().Data("TypeObject", TypeObject) %>
        </Content>
    </web:FCol>

    <web:FCol>
        <Content>
            <%= TextBox(f => f.Subject, 55) %>
            <%= RichTextEditor(f => f.Body, line: ln => ln.ShowLabel(false)) %>
        </Content>
    </web:FCol>
</web:RowCols>