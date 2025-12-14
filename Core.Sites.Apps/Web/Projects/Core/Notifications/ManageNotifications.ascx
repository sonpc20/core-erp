<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageNotifications.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Notifications.ManageNotifications" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
        <%= InputFromDate("FromDate") %>
        <%= InputToDate("ToDate") %>
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(HasPers(Pers.Add)).FieldTitle(f => f.Name).Options(op => 
        {
            op.Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRow();
            op.Col(c => c.For(f => f.Name).ClickEdit());

            op.ColAuthor();            
            op.ColDelete();
        }) %>
    </Content>
</web:FormSearch>