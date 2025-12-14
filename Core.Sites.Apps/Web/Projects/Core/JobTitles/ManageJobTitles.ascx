<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageJobTitles.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.JobTitles.ManageJobTitles" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
        <%= JSearch.With<CompanyBranchInput>(ip => ip.Name("CompanyBranchId").Width(150)) %>
        <%= JSearch.With<DepartmentInput>(ip => ip.Name("DepartmentId").Width(150)) %>
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(HasPers(Pers.Add)).CanExport(HasPers(Pers.Export)).FieldTitle(f => f.JobTitleName).Options(op => 
        {
            op.Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRow();

            op.Col(c => c.For(f => f.JobTitleName).ClickEdit());

            op.Col(c => c.For(f => f.DepartmentCode, 150).ClickEdit());
            op.Col(c => c.For(f => f.DepartmentName, 150).ClickEdit());            

            op.Col(c => c.For(f => f.BranchName, 250));

            op.ColAuthor(); 

            if (HasPers(Per.P_84))
                op.ColCmd("Phân quyền", 100, "bi bi-key", cmd => cmd.Click("assignPermission"));
                        
            op.ColDelete();
        }) %>
    </Content>
</web:FormSearch>