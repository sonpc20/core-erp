<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageLogActions.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.LogActions.ManageLogActions" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
        <%= InputFromDate("StartTime") %>
        <%= InputToDate("EndTime") %>
    </Inputs>
    <Content>
        <%= SGrid.Options(op => 
        {
            op.Sort(sort => sort.Desc(f => f.DateInsert));

            op.ColRow();            

            op.Col(c => c.ForDateTime(f => f.DateInsert, 130));
            op.Col(c => c.For(f => f.FullName, 150));
            op.Col(c => c.For(f => f.Ip, 130));
            op.Col(c => c.For(f => f.Description).CreatedCell("cellDescription"));

            op.ColCmd("Xem", 60, "bi bi-eye", cmd => cmd.Click("showDetail"));
        }) %>
    </Content>
</web:FormSearch>