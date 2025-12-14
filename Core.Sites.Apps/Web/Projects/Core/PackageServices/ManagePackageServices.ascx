<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManagePackageServices.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.PackageServices.ManagePackageServices" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(HasPers(Pers.Add)).FieldTitle(f => f.Name).Options(op =>
        {
            op.Sort(sort => sort.Desc(f => f.Name));

            op.ColRow();
            op.Col(c => c.For(f => f.Name).ClickEdit());

            if (HasPers(Per.P_54))
                op.ColCmd("Phân quyền", 100, "bi bi-key", cmd => cmd.Click("assignPermission"));

            op.ColDelete();
        }) %>
    </Content>
</web:FormSearch>