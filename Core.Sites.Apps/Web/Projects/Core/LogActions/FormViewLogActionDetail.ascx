<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FormViewLogActionDetail.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.LogActions.FormViewLogActionDetail" %>
    <asp:Repeater runat="server" ID="rpLog" OnItemDataBound="rpLog_ItemDataBound">
        <ItemTemplate>
            <div style="padding-bottom: 5px" class="log-view-title"<%# Convert.ToString(Eval("TypeConrete")).IsNull() ? string.Empty: " data-type='" + Eval("TypeConrete") + "'" %>>
                <%# Eval("Title") + " <span class='name text-red'>" + Label(Eval("Name").ToString()).FirstCharToLower() + "</span>" %>
                <%# Eval("KeyConcrete").To<int>() == 0 ? 
                    (Convert.ToString(Eval("NameConcrete")).Equals(string.Empty) ? string.Empty : "<span class=\"cname text-green\">" + Eval("NameConcrete") + "</span>") : 
                    "<span class=\"ckey text-green\" data-o=\"" + Eval("KeyConcrete") + "\" ></span>" %>
                <span hidden><%# Eval("ExtendData") %></span>
            </div>
            <asp:Repeater runat="server" ID="rpDetail">
                <HeaderTemplate>
                    <table style="width: 100%; margin-bottom: 5px !important" class="handsontable table-core-sh dataTable no-footer">
                        <tr data-column-real="true" role="row">
                            <th style="width: 350px;" class="text-center sorting_disabled"><%= Label("Trường dữ liệu") %></th>
                            <th class="text-center sorting_disabled"><%= Label("Giá trị cũ") %></th>
                            <th class="text-center sorting_disabled"><%= Label("Giá trị mới") %></th>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr role="row" class="odd"<%# Convert.ToString(Eval("TypeRef")).IsNull() ? string.Empty: " data-type='" + Eval("TypeRef") + "'" %>>
                        <%--<td><%# Eval("Field") %></td>--%>
                        <td><%# Label(Eval("Name").ToString()) %></td>
                        <td data-o="<%# Eval("OldValue") %>" data-v="old"><%# Eval("OldValue") %></td>
                        <td data-o="<%# Eval("NewValue") %>" data-v="new"><%# Eval("NewValue") %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </ItemTemplate>
    </asp:Repeater>