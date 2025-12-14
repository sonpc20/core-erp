<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FormInitDataFirst.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Configs.FormInitDataFirst" %>
<%@ Import Namespace="Core.Sites.Apps.Web.Projects.Core.Configs" %>
<web:RowCols runat="server">
    <web:FCol Col="6" OnBound="BoundCol1">
        <Content>
            <web:ShRepeater runat="server" ID="rpModules1">
                <ItemTemplate>
                    <div class="d-flex justify-content-between flex-sm-row flex-column <%# Container.ItemIndex == 0 ? "mt-0":"mt-2" %>">
                        <div class="d-flex align-items-center">
                            <h6 class="mb-0 me-2"><i class="<%# Eval("Value.Icon") %>"></i> <%# Eval("Value.Title").ToString().Translate() %></h6>                            
                        </div>

                        <div class="d-flex flex-column text-start text-lg-end">
                            <div class="d-flex order-sm-0 order-1">
                                <%# Button(btn => btn.Form("clone").IconCss("bi bi-toggles")
                                                     .Data("module", Eval("Key"))
                                                     .Data("textFalse", Label("Đã có dữ liệu"))
                                                     .Width("150px").Click("doCopy").Me(false)
                                                     .CssClass(!((IFormInitDataFirst)Eval("Value")).NotYet ? "e-warning":"e-success")
                                                     .Disabled(!((IFormInitDataFirst)Eval("Value")).NotYet)
                                                     .Content(((IFormInitDataFirst)Eval("Value")).NotYet ? Label("Khởi tạo") : Label("Đã có dữ liệu"))) %>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </web:ShRepeater>
        </Content>
    </web:FCol>
    <web:FCol Col="6" OnBound="BoundCol2">
        <Content>
            <web:ShRepeater runat="server" ID="rpModules2">
                <ItemTemplate>
                    <div class="d-flex justify-content-between flex-sm-row flex-column <%# Container.ItemIndex == 0 ? "mt-0":"mt-2" %>">
                        <div class="d-flex align-items-center">
                            <h6 class="mb-0 me-2"><i class="<%# Eval("Value.Icon") %>"></i> <%# Eval("Value.Title").ToString().Translate() %></h6>                            
                        </div>

                        <div class="d-flex flex-column text-start text-lg-end">
                            <div class="d-flex order-sm-0 order-1">
                                <%# Button(btn => btn.Form("clone").IconCss("bi bi-toggles")
                                                     .Data("module", Eval("Key"))
                                                     .Data("textFalse", Label("Đã có dữ liệu"))
                                                     .Width("150px").Click("doCopy").Me(false)
                                                     .CssClass(!((IFormInitDataFirst)Eval("Value")).NotYet ? "e-warning":"e-success")
                                                     .Disabled(!((IFormInitDataFirst)Eval("Value")).NotYet)
                                                     .Content(((IFormInitDataFirst)Eval("Value")).NotYet ? Label("Khởi tạo") : Label("Đã có dữ liệu"))) %>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </web:ShRepeater>
        </Content>
    </web:FCol>
</web:RowCols>
<div class="row">
    <div class="col-sm-12">
        <div class="clearfix" style="margin-top: 10px">
            <span class="pull-left" style="font-size: 11px" data-form="p-title" data-none="<%= Label("Chưa có danh mục nào có dữ liệu") %>" data-text="<%= Label("Đã có {0}/{1} danh mục cơ bản có dữ liệu") %>"></span>
            <small class="pull-right" data-form="p-percent"></small>
        </div>
        <div class="progress xs" style="margin-bottom: 10px">
            <div data-form="p-bar" class="progress-bar progress-bar-green" style="width: 0%;"></div>
        </div>
    </div>
</div>