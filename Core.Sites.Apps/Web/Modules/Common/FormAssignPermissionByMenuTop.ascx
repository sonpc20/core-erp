<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FormAssignPermissionByMenuTop.ascx.cs" Inherits="Core.Sites.Apps.Web.Modules.Common.FormAssignPermissionByMenuTop" %>
<web:ShRepeater runat="server" ID="rpMenuGroups" OnItemDataBound="RpMenuGroups_ItemDataBound">
    <ItemTemplate>
        <div class="pb-3 border-1 border-bottom border-gray fw-bold"><i class="<%# (Eval("Key") as GroupMenu).Icon %>"></i> <%# (Eval("Key") as GroupMenu).Title %></div>

        <web:ShRepeater runat="server" ID="rpMenuItems" OnItemDataBound="RpMenuItems_ItemDataBound">
            <ItemTemplate>
                <web:RowCols runat="server" RowCss="mt-2 mb-1 border-1 border-bottom border-gray" ID="rowCols">
                    <web:FCol Width="250" OnBound="ColTitle_Bound">
                        <Content><asp:Literal runat="server" ID="ltrTitle"></asp:Literal></Content>
                    </web:FCol>
                    <web:FCol OnBound="ColPers_Bound">
                        <Content><asp:Literal runat="server" ID="ltrPers"></asp:Literal></Content>
                    </web:FCol>
                </web:RowCols>
            </ItemTemplate>
        </web:ShRepeater>
    </ItemTemplate>
</web:ShRepeater>