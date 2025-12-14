<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageCompanyPackageServices.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.CompanyPackageServices.ManageCompanyPackageServices" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
    </Inputs>
    <Content>
        <%= SGrid.CanExport(HasPers(Pers.Export)).FieldTitle(f => f.CompanyName).Options(op =>
        {
            op.Sort(sort => sort.Desc(f => f.StartTime));
            op.ColRow();
            op.Col(c => c.For(f => f.CompanyName, 200).ClickEdit());
            op.Col(c => c.For(f => f.PackageServiceName).AllowSorting(false).ClickEdit());
            op.Col(c => c.For(f => f.StartTime, 110));
            op.ColDelete();
        }) %>
    </Content>
</web:FormSearch>