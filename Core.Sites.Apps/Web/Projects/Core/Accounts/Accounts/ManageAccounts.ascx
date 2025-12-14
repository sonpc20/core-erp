<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageAccounts.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Accounts.Accounts.ManageAccounts" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword()  %>
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(HasPers(Pers.Add)).CanExport(HasPers(Pers.Export)).FieldTitle(f => f.Name).Options(op => 
        {
            op.Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRow();
            op.Col(c => c.For(f => f.Code, 110).ClickEdit());
            op.Col(c => c.For(f => f.Name, 250).ClickEdit());
            op.Col(c => c.For(f => f.Description).AllowSorting(false));

            op.Col(c => c.For(f => f.Inverse, 90).ForCheckbox());

            op.ColAuthor();            
            op.ColDelete();
        }) %>
    </Content>    
</web:FormSearch>