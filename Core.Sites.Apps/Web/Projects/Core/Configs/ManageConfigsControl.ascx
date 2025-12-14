<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageConfigsControl.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Configs.ManageConfigsControl" %>
<% var grid = SGrid.Options(op => 
{
    op.AllowPaging(false);

    op.ColRow();
    op.Col(c => c.For(f => f.Description).Click("editConfig"));

    if (ShowTabName)
        op.Col(c => c.For(f => f.TabName, 200));

    op.Col(c => c.For(f => f.Value, 400).CreatedCell("cellInput"));

    if (ShowUnit)
        op.Col(c => c.For(f => f.Unit, 100));

}); %>
<% OnGrid(grid); %>
<% = grid %>