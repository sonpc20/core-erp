<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageUsers.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Users.ManageUsers" %>
<web:FormSearch runat="server">
<%--    <Buttons>
        <web:SButton Content="Bổ nhiệm" IconCss="ri ri-shopping-bag-2-line" IsPrimary="true" Click="test" />
    </Buttons>--%>
    <Inputs>
        <%= InputKeyword() %>
        <%--<%= JSearch.Checkbox(cb => cb.Name("Test").Options(op => { op.Label("Kích hoạt").CssClass("mt-md-2"); })) %>--%>
        <%= JSearch.With<CompanyInput.AlwaysShow>(ip => ip.Name("CompanyId").Width(300).ControlEnable(true)) %>
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(HasPers(Pers.Add)).CanExport(HasPers(Pers.Export)).FieldTitle(f => f.FullName).Options(op =>
        {
            op.Frozen(2).Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRowColor();

            op.Col(c => c.For(f => f.EmployeeCode, 110).ClickEdit().CreatedCell("cellEmployeeCode"));
            op.Col(c => c.For(f => f.CompanyName, 140).ClickEdit());
            op.Col(c => c.For(f => f.UserName2, 130, false));
            op.Col(c => c.For(f => f.FullName, 150));
            op.Col(c => c.For(f => f.Birthday, 90));
            op.Col(c => c.For(f => f.Email, 160));
            op.Col(c => c.For(f => f.Mobile, 160));

            op.Col(c => c.For(f => f.Ccccd, 150));
            op.Col(c => c.For(f => f.Address, 250));
            op.Col(c => c.For(f => f.GenderName, 120));

            op.Col(c => c.ForDateTime(f => f.CreatedDate, 130));
            op.Col(c => c.For(f => f.CreatedByName, 130));

            op.Col(c => c.Cmd("bi bi-arrow-repeat", "resetLogin").Freeze(Freeze.Right).Width(90).HeaderText("Reset Login"));
            op.Col(c => c.For(f => f.IsLock, 70).ForIsLock(cmd => cmd.Confirm(true)).Freeze(Freeze.Right));
            op.ColDelete();
        }) %>
    </Content>
</web:FormSearch>