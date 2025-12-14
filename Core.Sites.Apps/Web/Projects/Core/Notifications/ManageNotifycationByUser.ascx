<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageNotifycationByUser.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Notifications.ManageNotifycationByUser" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
    </Inputs>
    <Content>
        <%= SGrid.Options(op => 
        {
            op.Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRow();
            op.Col(c => c.For(f => f.Name).Click("viewNotification"));
            op.Col(c => c.For(f => f.Known, 100).CreatedCell("knownCell").TextAlign(Align.Center));
            op.Col(c => c.For(f => f.Viewed, 100).CreatedCell("viewedCell").TextAlign(Align.Center));
            op.Col(c => c.ForDateTime(f => f.CreatedDate, 130));
            op.Col(c => c.ForDateTime(f => f.UpdatedDate, 130));
        }) %>
    </Content>
</web:FormSearch>