<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Tabs.ascx.cs" Inherits="Core.Sites.Apps.Web.Controls.Tabs" %>
<div data-element="tab" hidden>
    <div hidden><%= Setting.ToJson2() %></div>
    <div class="e-tab-header">
        <web:ShRepeater runat="server" ID="rpLi">
            <ItemTemplate>
                <div>
                    <span class="<%# Eval("Icon") %> me-1"></span> <%# Eval("Text") %>
                    <span hidden><%# Container.DataItem.ToJson2() %></span>
                </div>
            </ItemTemplate>
        </web:ShRepeater>
    </div>
    <div class="e-content mt-<%= Mt %>">
        <web:ShRepeater runat="server" ID="rpContent" OnItemDataBound="RpContent_ItemDataBound">
            <ItemTemplate>
                <div><asp:PlaceHolder runat="server" ID="plc"></asp:PlaceHolder></div>
            </ItemTemplate>
        </web:ShRepeater>
    </div>
</div>