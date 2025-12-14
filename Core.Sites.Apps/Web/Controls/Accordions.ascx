<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Accordions.ascx.cs" Inherits="Core.Sites.Apps.Web.Controls.Accordions" %>
<div data-element="accordion" hidden class="control-section">
    <div hidden><%= Setting.ToJson2() %></div>
    <div class="control_wrapper accordion-control-section">
        <div data-form="accordion-content"></div>
    </div>

    <web:ShRepeater runat="server" ID="rpItems" OnItemDataBound="RpItems_ItemDataBound">
        <ItemTemplate>
            <div id="<%# Eval("DivContent") %>" style="display:none"><asp:PlaceHolder runat="server" ID="plc"></asp:PlaceHolder></div>
        </ItemTemplate>
    </web:ShRepeater>
</div>