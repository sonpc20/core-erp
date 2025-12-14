<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DemoModule1.ascx.cs" Inherits="Core.Sites.Apps.Web.Modules.Demos.DemoModule1" %>

<web:Tabs runat="server">
    <Setting Height="400" />
    <Items>
        <web:Tab Icon="bi bi-person-lines-fill" Text="Tab 1" EventShow="tab1_Shown">
            <Content>ABC</Content>
        </web:Tab>
        <web:Tab Icon="bi bi-person-lines-fill" Text="Tab 2" Module="DemoModule1"></web:Tab>
    </Items>
</web:Tabs>

<div style="clear:both"></div>
<div data-form="button"></div>

<style>
  @font-face {
    font-family: 'e-bg-icons';
    src: url(data:application/x-font-ttf;charset=utf-8;base64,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) format('truetype');
    font-weight: normal;
    font-style: normal;
  }
  
  .bg-icons {
    font-family: 'e-bg-icons' !important;
    speak: none;
    font-size: 14px;
    font-style: normal;
    font-weight: normal;
    font-variant: normal;
    text-transform: none;
    line-height: 1;
    -webkit-font-smoothing: antialiased;
    -moz-osx-font-smoothing: grayscale;
  }
  
  .e-btngrp-watch::before {
    content: '\e71b';
  }
  
  .e-btngrp-star::before {
    content: '\e710';
  }
  
  .e-btngrp-download::before {
    content: '\e712';
  }
  
  .e-btngrp-bold::before {
    content: '\e71a'
  }
  
  .e-btngrp-italic::before {
    content: '\e708';
  }
  
  .e-btngrp-underline::before {
    content: '\e703';
  }
  
  .button-group-section {
    width: 320px;
    margin: 0 auto;
    margin-top: 1.7%;
    margin-bottom: 1.7%;
  }
  
  .e-bigger .button-group-section {
    width: 350px;
  }
  
  .button-group-section .row {
    margin: 0 0 30px 0;
  }
  
  .button-group-section .row:last-child {
    margin-bottom: 0;
  }
  
  .button-group-section .row .p:first-child {
    margin-top: 0;
  }
</style>

<div class="d-flex flex-wrap align-items-start gap-2 mb-3">

  <!-- BÊN TRÁI: Buttons (width auto) -->
  <div class="d-flex gap-2 flex-shrink-0">
    <button class="btn btn-danger">
      <i class="bi bi-download"></i> Xuất Excel (F3)
    </button>
    <button class="btn btn-primary">
      <i class="bi bi-gear"></i> Cấu Hình (F4)
    </button>
  </div>

  <!-- BÊN PHẢI: Inputs (chiếm phần còn lại) -->
  <div class="flex-grow-1">
    <div class="row g-2 justify-content-end">
      <!-- Từ khóa - 100% trên mobile, auto trên desktop -->
      <div class="col-12 col-md-auto">
        <input type="text" class="form-control" placeholder="Từ khóa..." style="min-width: 180px;" />
      </div>

      <!-- Ngày bắt đầu - 50% mobile -->
      <div class="col-6 col-md-auto">
        <input type="date" class="form-control" />
      </div>

      <!-- Ngày kết thúc - 50% mobile -->
      <div class="col-6 col-md-auto">
        <input type="date" class="form-control" value="2025-06-10" />
      </div>

      <!-- Loại đơn hàng - 100% mobile -->
      <div class="col-12 col-md-auto">
        <select class="form-select" style="min-width: 160px;">
          <option>-- Loại đơn hàng --</option>
          <option>Visa</option>
          <option>Tour</option>
        </select>
      </div>

      <!-- Button tìm kiếm - 100% mobile -->
      <div class="col-12 col-md-auto">
        <button class="btn btn-warning w-100 w-md-auto" style="white-space: nowrap;">
          🔍 Tìm kiếm (Ctrl+F)
        </button>
      </div>
    </div>
  </div>
</div>

<div class="row align-items-center g-2 mb-4">
  <!-- Label chiếm cố định ở desktop, full ở mobile -->
  
  <div class="col-12 col-md-auto" style="min-width: 150px;">
    <label class="form-label mb-0">Company</label>
  </div>

  <!-- Input chiếm phần còn lại, full mobile -->
  
  <div class="col-12 col-md flex-grow-1">
    <input type="text" class="form-control" placeholder="ACME Inc.">
  </div>

  <div class="col-12 col-md-auto" style="min-width: 150px;">
    <label class="form-label mb-0">Company</label>
  </div>

  <div class="col-12 col-md flex-grow-1">
    <input type="text" class="form-control" placeholder="ACME Inc.">
  </div>
</div>
<div class="row align-items-center g-2 mb-4">
  <!-- Label chiếm cố định ở desktop, full ở mobile -->
  
  <div class="col-12 col-md-auto" style="min-width: 150px;">
    <label class="form-label mb-0">Company</label>
  </div>

  <!-- Input chiếm phần còn lại, full mobile -->
  
  <div class="col-12 col-md flex-grow-1">
    <input type="text" class="form-control" placeholder="ACME Inc.">
  </div>

  <div class="col-12 col-md-auto" style="min-width: 150px;">
    <label class="form-label mb-0">Company</label>
  </div>

  <div class="col-12 col-md flex-grow-1">
    <input type="text" class="form-control" placeholder="ACME Inc.">
  </div>
</div>
<div class="row align-items-center g-2 mb-4">
  <!-- Label chiếm cố định ở desktop, full ở mobile -->
  
  <div class="col-12 col-md-auto" style="min-width: 150px;">
    <label class="form-label mb-0">Company</label>
  </div>

  <!-- Input chiếm phần còn lại, full mobile -->
  
  <div class="col-12 col-md flex-grow-1">
    <input type="text" class="form-control" placeholder="ACME Inc.">
  </div>

  <div class="col-12 col-md-auto" style="min-width: 150px;">
    <label class="form-label mb-0">Company</label>
  </div>

  <div class="col-12 col-md flex-grow-1">
    <input type="text" class="form-control" placeholder="ACME Inc.">
  </div>
</div>