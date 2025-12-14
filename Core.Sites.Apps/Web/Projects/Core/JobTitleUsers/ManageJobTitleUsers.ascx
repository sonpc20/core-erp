<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageJobTitleUsers.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.JobTitleUsers.ManageJobTitleUsers" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
        <web:OrgFilters runat="server" />
        <%= JSearch.Checkbox(cb => cb.Name("History").Options(op => { op.Label("Lịch sử bổ nhiệm").CssClass("mt-md-2"); })) %>
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(HasPers(Pers.Add)).CanExport(HasPers(Pers.Export)).FieldTitle(f => f.EmployeeCode).Options(op => 
        {
            op.Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRow();

            op.Col(c => c.For(f => f.EmployeeCode, 100).ClickEdit());
            op.Col(c => c.For(f => f.FullName).ClickEdit());

            op.Col(c => c.For(f => f.JobTitleName, 150));
            op.Col(c => c.For(f => f.DepartmentName, 150));            
            op.Col(c => c.For(f => f.BranchName, 250));
                      
            op.ColAuthor();
            op.ColDelete();
        }) %>
    </Content>
</web:FormSearch>