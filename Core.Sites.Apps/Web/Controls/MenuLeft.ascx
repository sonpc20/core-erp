<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MenuLeft.ascx.cs" Inherits="Core.Sites.Apps.Web.Controls.MenuLeft" %>
<ul class="menu-inner py-1" data-form="menu-left">
    <web:ShRepeater ID="rpMenuTop" runat="server" OnItemDataBound="RpMenuTop_ItemDataBound">
        <ItemTemplate>
            <li class="menu-header small <%# Container.ItemIndex > 0 ? "pt-3":"pt-0" %>"><span class="menu-header-text"><%# (Eval("Key") as MenuTop).Title %></span></li><%--active open--%>
            <web:ShRepeater ID="rpGroup" runat="server" OnItemDataBound="RpGroup_ItemDataBound">
                <ItemTemplate>
                    <li class="menu-item">
                        <a class="menu-link menu-toggle">
                            <i class="menu-icon icon-base <%# (Eval("Key") as GroupMenu).Icon %>"></i>
                            <div><%# (Eval("Key") as GroupMenu).Title %></div>
                            <%--<div class="badge badge-center text-bg-danger rounded-pill ms-auto">5</div>--%>
                        </a>
                        <ul class="menu-sub">
                            <web:ShRepeater ID="rpMenuItem" runat="server">
                                <ItemTemplate>
                                    <li class="menu-item"><%--active--%>
                                        <a data-url-state="true" href="<%# Eval("MenuUrl") %>"" class="menu-link"><div class="text-wrap"><i class="<%# Eval("Icon") %> me-1"></i> <%# Eval("Title") %></div></a>
                                    </li>
                                </ItemTemplate>
                            </web:ShRepeater>
                        </ul>
                    </li>
                </ItemTemplate>
            </web:ShRepeater>
        </ItemTemplate>
    </web:ShRepeater>    
</ul>