<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageDepartments.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Departments.ManageDepartments" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
        <%= JSearch.With<CompanyBranchInput>(ip => ip.Name("CompanyBranchId").Width(150)) %>
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(HasPers(Pers.Add)).CanExport(HasPers(Pers.Export)).FieldTitle(f => f.Name).Options(op => 
        {
            op.Frozen(2).Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRow();
            op.Col(c => c.For(f => f.DepartmentCode, 150).ClickEdit());
            op.Col(c => c.For(f => f.DepartmentName).ClickEdit());            

            op.Col(c => c.For(f => f.BranchName, 250));

            op.ColAuthor();
            op.ColDelete();
        }) %>
    </Content>
</web:FormSearch>