<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FormFieldTemplateCopy.ascx.cs" Inherits="Core.Sites.Apps.Web.Modules.Common.FormFieldTemplateCopy" %>
<%= STable<Item>().Data("Items").GridType("FormFieldTemplateCopy_Grid").Options(op => 
{
    op.ReadOnly(true).MinSpareRows(0).Name("gridProperites");

    op.ColumnText(f => f.FieldName);
    op.ColumnText(f => f.FieldTitle).Width(150);
    op.ColumnText().Data("Copy").Title("Sao chép").Width(80).Align(ColumnAlign.Center);
}) %>