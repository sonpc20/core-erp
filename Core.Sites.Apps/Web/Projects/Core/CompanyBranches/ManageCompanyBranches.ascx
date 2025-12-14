<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageCompanyBranches.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.CompanyBranches.ManageCompanyBranches" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>        
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(HasPers(Pers.Add)).CanExport(HasPers(Pers.Export)).FieldTitle(f => f.Name).Options(op => 
        {
            op.Frozen(2).Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRow();

            op.Col(c => c.For(f => f.BranchName, 200).ClickEdit());
            op.Col(c => c.For(f => f.BranchAddress).ClickEdit());            

            op.ColAuthor();
            op.ColDelete();
        }) %>
    </Content>
</web:FormSearch>