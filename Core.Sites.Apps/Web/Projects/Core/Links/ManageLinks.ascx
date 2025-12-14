<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageLinks.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Links.ManageLinks" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
        <%= JSearch.With<CompanyInput>(ip => ip.Name("CompanyId").Width(200).ControlEnable(true)) %>
    </Inputs>
    <Content>

        <%= SGrid.CanAdd(HasPers(Pers.Add)).CanExport(HasPers(Pers.Export)).FieldTitle(f => f.Name).Options(op =>
        {
            op.Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRowColor();            

            op.Col(c => c.For(f => f.Name).ClickEdit());
            op.Col(c => c.For(f => f.FinalPath, 200, false).ClickEdit());            

            op.ColAuthor();            
            op.ColDelete();

            op.ColCmd("Tải", 100, "bi bi-download").Click("download").CreatedCell("cellDownload");
        }) %>

    </Content>
</web:FormSearch>