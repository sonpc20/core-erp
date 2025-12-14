<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="RowCols.ascx.cs" Inherits="Core.Sites.Apps.Web.Controls.RowCols" %>
<div class="row <%= RowCss %>">
    <web:ShRepeater runat="server" ID="rpCols" OnItemDataBound="RpCols_ItemDataBound">
        <ItemTemplate>            
            <div class="col-<%# Eval("Col") %><%# Container.ItemIndex < Cols.Count - 1 ? " pe-0":"" %> <%# (int)Eval("Width") == 0 ? "col-md flex-grow-1" : "col-md-auto" %>" <%# (int)Eval("Width") == 0 ? string.Empty : ("style='min-width: " + Eval("Width") + "px'") %>>
                <asp:PlaceHolder runat="server" ID="plc"></asp:PlaceHolder>
            </div>
        </ItemTemplate>
    </web:ShRepeater>
</div>