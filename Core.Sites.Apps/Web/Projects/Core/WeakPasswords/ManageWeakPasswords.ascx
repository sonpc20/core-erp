<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageWeakPasswords.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.WeakPasswords.ManageWeakPasswords" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(HasPers(Pers.Add)).CanExport(HasPers(Pers.Export)).FieldTitle(f => f.Password).Options(op =>
        {
            op.Sort(sort => sort.Desc(f => f.CreatedDate));
            op.ColRow();
            op.Col(c => c.For(f => f.Password).ClickEdit());

            op.ColAuthor();
            op.ColDelete();
        }) %>
    </Content>
</web:FormSearch>