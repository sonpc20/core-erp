<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageLoginLogs.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.LoginLogs.ManageLoginLogs" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
        <%= InputFromDate("StartTime") %>
        <%= InputToDate("EndTime") %>
    </Inputs>
    <Content>
        <%= SGrid.Options(op => 
        {
            op.Sort(sort => sort.Desc(f => f.DateLogin));

            op.ColRow();            

            op.Col(c => c.ForDateTime(f => f.DateLogin, 160));
            op.Col(c => c.For(f => f.UserName));
            op.Col(c => c.For(f => f.Ip, 120));
            op.Col(c => c.For(f => f.Password, 190));

            op.Col(c => c.For(f => f.Success, 100).CmdSuccess(false));
        }) %>
    </Content>
</web:FormSearch>