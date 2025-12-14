<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FormSearch.ascx.cs" Inherits="Core.Sites.Apps.Web.Controls.FormSearch" %>
<div data-key="<%=RandomId %>">
    <div class="d-flex flex-wrap align-items-start gap-2 mb-3" data-form-input="toolbar-search" style="position:relative">
        <!-- BÊN TRÁI: Buttons (width auto) -->
        <div class="d-flex gap-0 flex-shrink-0 pt-1" data-element-bar="button">
            <div hidden><%= Buttons == null ? string.Empty : Buttons.ToJson2() %></div>
        </div>

        <!-- BÊN PHẢI: Inputs (chiếm phần còn lại) -->
        <div class="flex-grow-1">
            <div class="row g-2 justify-content-end pt-1">
                <asp:PlaceHolder runat="server" ID="plcInputs"></asp:PlaceHolder>

                <!-- Button tìm kiếm - 100% mobile -->
                <div class="col-12 col-md-auto" data-element="button-group">
                    <div hidden><%= ButtonSearchs.ToJson2() %></div>
                </div>
            </div>
        </div>

        <div style="position:absolute; top: 34px; right: 0px; z-index: 99999; width: 500px" hidden data-form="search-extend">
            <div class="card">
                <div class="card-header d-flex justify-content-between align-items-center" style="padding: 0.5rem 0.9rem 0.4rem">
                    <h5 class="mb-0"><%= "Tìm kiếm nâng cao".Translate() %></h5>
                    <small class="text-body float-end"></small>
                </div>
                <div class="card-body pb-2" data-form="content-input-more"></div>
            </div>
        </div>
    </div>
    <asp:PlaceHolder runat="server" ID="plcContent"></asp:PlaceHolder>
</div>