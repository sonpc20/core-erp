<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageCompanies.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Companies.ManageCompanies" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
        <%= JSearch.With<CompanyInput>(ip => ip.UseDefault(true).Name("ParentId").Width(300).ControlEnable(true)) %>
        <%= JSearch.Checkbox(cb => cb.Name("AllChild").Options(op => op.Label("Tất cả nhánh con").CssClass("mt-md-2"))) %>
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(HasPers(Pers.Add)).CanExport(HasPers(Pers.Export)).FieldTitle(f => f.Name).Options(op => 
        {
            op.Frozen(2).Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRow();
            op.Col(c => c.For(f => f.Name, 200).ClickEdit());
            op.Col(c => c.For(f => f.ParentName, 200).ClickEdit());
            op.Col(c => c.For(f => f.Address, 200));
            op.Col(c => c.For(f => f.Phone, 120));
            op.Col(c => c.For(f => f.SubDomain, 120));
            op.Col(c => c.For(f => f.Email, 160));
            op.Col(c => c.For(f => f.MaxUser, 120));

            op.ColAuthor();

            op.Col(c => c.For(f => f.IsLock, 70).ForIsLock(cmd => cmd.Confirm(true)).Freeze(Freeze.Right));
            op.ColDelete();
        }) %>
    </Content>
</web:FormSearch>