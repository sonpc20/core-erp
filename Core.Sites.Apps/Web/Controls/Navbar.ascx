<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Navbar.ascx.cs" Inherits="Core.Sites.Apps.Web.Controls.Navbar" %>
<nav class="layout-navbar navbar-detached navbar navbar-expand-xl align-items-center bg-navbar-theme container-fluid ms-0"
    id="layout-navbar">
    <div class="layout-menu-toggle navbar-nav align-items-xl-center me-4 me-xl-0 d-xl-none">
        <a class="nav-item nav-link px-0 me-xl-6" href="javascript:void(0)">            
            <i class="icon-base ri ri-menu-line icon-22px"></i>
        </a>
    </div>

    <div class="navbar-nav-right d-flex align-items-center justify-content-end" id="navbar-collapse">
        <!-- Search -->
        <div class="navbar-nav align-items-center">
            <div class="nav-item navbar-search-wrapper mb-0">
                <a class="nav-item nav-link search-toggler px-0" href="javascript:void(0);">
                    <span class="d-inline-block text-body-secondary fw-normal" id="autocomplete"></span>
                </a>
            </div>
            <div hidden data-form="search-header"><%= HeaderSearch.HeaderSearchGroups.ToJson2() %></div>
        </div>

        <!-- /Search -->
        <div  class="flex-grow-1">
            <div data-form="content-breadcrum">
                <div class="row" style="display: flex; align-items: center; height: 100%;">
                    <div class="col-lg-6">
                        <nav aria-label="breadcrumb">
                            <ol class="breadcrumb" style="margin-bottom: 0px">
                                <li class="breadcrumb-item ms-3" data-form="breadcrumb-left"><a class="flex-center fs-5"><i></i> <span></span></a></li>
                            </ol>
                        </nav>
                    </div>
                    <div class="col-lg-6 d-none d-sm-block">
                        <nav aria-label="breadcrumb">
                            <ol class="breadcrumb breadcrumb-custom-icon justify-content-end" style="margin-bottom: 0px">
                                <li class="breadcrumb-item flex-center" data-form="breadcrumb-right-1">
                                    <a href="javascript:void(0);" class="flex-center"><i></i> <span></span></a>
                                    <i class="breadcrumb-icon icon-base ri ri-arrow-right-s-line align-middle"></i>
                                </li>
                                <li class="breadcrumb-item flex-center ps-0" data-form="breadcrumb-right-2">
                                    <a href="javascript:void(0);" class="flex-center"><i></i> <span></span></a>
                                    <i class="breadcrumb-icon icon-base ri ri-arrow-right-s-line align-middle"></i>
                                </li>
                                <li class="breadcrumb-item active ps-0" data-form="breadcrumb-right-3">
                                    <a href="javascript:void(0);" class="flex-center"><i></i> <span></span></a>
                                </li>
                            </ol>
                        </nav>
                    </div>
                </div>
            </div>
        </div>

        <ul class="navbar-nav flex-row align-items-center ms-md-auto">
            <li class="nav-item dropdown-language dropdown me-sm-2 me-xl-0">
                <a class="nav-link dropdown-toggle hide-arrow btn btn-icon btn-text-secondary rounded-pill" href="javascript:void(0);" data-bs-toggle="dropdown">
                    <i class="icon-base ri ri-translate-2 icon-22px"></i>
                </a>
                <ul class="dropdown-menu dropdown-menu-end">
                    <web:ShRepeater runat="server" ID="rpLanguages">
                        <ItemTemplate>
                            <li <%# Eval("LanguageId").ToString() == CurrentLanguage.LanguageId.ToString() ? "class='bg-light'": "" %>><a data-language-id="<%# Eval("LanguageId") %>" class="dropdown-item" href="javascript:void(0);" alt="<%# Eval("Name") %>"><img src="<%# Eval("Icon") %>" alt="<%# Eval("Name") %>" /><span class="offset-1"><%# Eval("Name") %></span></a></li>
                        </ItemTemplate>
                    </web:ShRepeater>
                </ul>
            </li>
            <!--/ Language -->

            <!-- Style Switcher -->
            <li class="nav-item dropdown me-sm-2 me-xl-0">
                <a class="nav-link dropdown-toggle hide-arrow btn btn-icon btn-text-secondary rounded-pill" id="nav-theme" href="javascript:void(0);" data-bs-toggle="dropdown">
                    <i class="icon-base ri ri-sun-line icon-22px theme-icon-active"></i>
                    <span class="d-none ms-2" id="nav-theme-text"><%= PortalContext.GetLabel("Thay đổi giao diện") %></span>
                </a>
                <ul class="dropdown-menu dropdown-menu-end" aria-labelledby="nav-theme-text">
                    <li>
                        <button type="button" class="dropdown-item align-items-center active" data-bs-theme-value="light" aria-pressed="false">
                            <span><i class="icon-base ri ri-sun-line icon-22px me-3" data-icon="sun-line"></i><%= PortalContext.GetLabel("Màn sáng") %></span>
                        </button>
                    </li>
                    <li>
                        <button type="button" class="dropdown-item align-items-center" data-bs-theme-value="dark" aria-pressed="true">
                            <span><i class="icon-base ri ri-moon-clear-line icon-22px me-3" data-icon="moon-clear-line"></i><%= PortalContext.GetLabel("Màn tối") %></span>
                        </button>
                    </li>
                    <li>
                        <button type="button" class="dropdown-item align-items-center" data-bs-theme-value="system" aria-pressed="false">
                            <span><i class="icon-base ri ri-computer-line icon-22px me-3" data-icon="computer-line"></i><%=PortalContext.GetLabel("Tự động") %></span>
                        </button>
                    </li>
                </ul>
            </li>
            <!-- / Style Switcher-->

            <!-- Quick links -->
            <li class="nav-item dropdown-shortcuts navbar-dropdown dropdown me-sm-2 me-xl-0">
                <a class="nav-link dropdown-toggle hide-arrow btn btn-icon btn-text-secondary rounded-pill" href="javascript:void(0);" data-bs-toggle="dropdown" data-bs-auto-close="outside" aria-expanded="false"><i class="icon-base ri ri-star-smile-line icon-22px"></i></a>
                <div class="dropdown-menu dropdown-menu-end p-0">
                    <div class="dropdown-menu-header border-bottom">
                        <div class="dropdown-header d-flex align-items-center py-3">
                            <h6 class="mb-0 me-auto"><%= PortalContext.GetLabel("Truy cập nhanh") %></h6>
                            <a href="javascript:void(0)" class="btn btn-text-secondary rounded-pill btn-icon dropdown-shortcuts-add text-heading" data-bs-toggle="tooltip" data-bs-placement="top" title="<%= PortalContext.GetLabel("Thêm truy cập nhanh") %>"><i class="icon-base ri ri-add-line text-heading"></i></a>
                        </div>
                    </div>
                    <div class="dropdown-shortcuts-list scrollable-container">
<%--                        <div class="row row-bordered overflow-visible g-0">
                            <div class="dropdown-shortcuts-item col">
                                <span class="dropdown-shortcuts-icon rounded-circle mb-3">
                                    <i class="icon-base ri ri-calendar-line icon-26px text-heading"></i>
                                </span>
                                <a href="app-calendar.html" class="stretched-link">Calendar</a>
                                <small>Appointments</small>
                            </div>
                            <div class="dropdown-shortcuts-item col">
                                <span class="dropdown-shortcuts-icon rounded-circle mb-3">
                                    <i class="icon-base ri ri-file-text-line icon-26px text-heading"></i>
                                </span>
                                <a href="app-invoice-list.html" class="stretched-link">Invoice App</a>
                                <small>Manage Accounts</small>
                            </div>
                        </div>
                        <div class="row row-bordered overflow-visible g-0">
                            <div class="dropdown-shortcuts-item col">
                                <span class="dropdown-shortcuts-icon rounded-circle mb-3">
                                    <i class="icon-base ri ri-user-line icon-26px text-heading"></i>
                                </span>
                                <a href="app-user-list.html" class="stretched-link">User App</a>
                                <small>Manage Users</small>
                            </div>
                            <div class="dropdown-shortcuts-item col">
                                <span class="dropdown-shortcuts-icon rounded-circle mb-3">
                                    <i class="icon-base ri ri-computer-line icon-26px text-heading"></i>
                                </span>
                                <a href="app-access-roles.html" class="stretched-link">Role Management</a>
                                <small>Permission</small>
                            </div>
                        </div>
                        <div class="row row-bordered overflow-visible g-0">
                            <div class="dropdown-shortcuts-item col">
                                <span class="dropdown-shortcuts-icon rounded-circle mb-3">
                                    <i class="icon-base ri ri-pie-chart-2-line icon-26px text-heading"></i>
                                </span>
                                <a href="index.html" class="stretched-link">Dashboard</a>
                                <small>User Dashboard</small>
                            </div>
                            <div class="dropdown-shortcuts-item col">
                                <span class="dropdown-shortcuts-icon rounded-circle mb-3">
                                    <i class="icon-base ri ri-settings-4-line icon-26px text-heading"></i>
                                </span>
                                <a href="pages-account-settings-account.html" class="stretched-link">Setting</a>
                                <small>Account Settings</small>
                            </div>
                        </div>
                        <div class="row row-bordered overflow-visible g-0">
                            <div class="dropdown-shortcuts-item col">
                                <span class="dropdown-shortcuts-icon rounded-circle mb-3">
                                    <i class="icon-base ri ri-question-line icon-26px text-heading"></i>
                                </span>
                                <a href="pages-faq.html" class="stretched-link">FAQs</a>
                                <small>FAQs & Articles</small>
                            </div>
                            <div class="dropdown-shortcuts-item col">
                                <span class="dropdown-shortcuts-icon rounded-circle mb-3">
                                    <i class="icon-base ri ri-tv-2-line icon-26px text-heading"></i>
                                </span>
                                <a href="modal-examples.html" class="stretched-link">Modals</a>
                                <small>Useful Popups</small>
                            </div>
                        </div>--%>
                    </div>
                </div>
            </li>
            <!-- Quick links -->

            <!-- Notification -->
            <li class="nav-item dropdown-notifications navbar-dropdown dropdown me-4 me-xl-1">
                <a class="nav-link dropdown-toggle hide-arrow btn btn-icon btn-text-secondary rounded-pill" data-notification="bell" href="javascript:void(0);" data-bs-toggle="dropdown" data-bs-auto-close="outside" aria-expanded="false">
                    <i class="icon-base ri ri-notification-2-line icon-22px"></i>
                    <span class="position-absolute top-0 start-50 translate-middle-y badge badge-dot bg-danger mt-2 border" data-notification="label"></span>
                </a>
                <ul class="dropdown-menu dropdown-menu-end py-0">
                    <li class="dropdown-menu-header border-bottom py-50">
                        <div class="dropdown-header d-flex align-items-center py-2">
                            <h6 class="mb-0 me-auto"><%= PortalContext.GetLabel("Thông báo") %></h6>
                            <div class="d-flex align-items-center h6 mb-0">
                                <span class="badge rounded-pill bg-label-primary fs-xsmall me-2"><span data-notification="header">0</span> <%= PortalContext.GetLabel("Thông báo mới") %></span>
                                <a href="javascript:void(0)" class="dropdown-notifications-all p-2" data-bs-toggle="tooltip" data-bs-placement="top" title="<%= PortalContext.GetLabel("Đánh dấu tất cả đã đọc") %>"><i class="icon-base ri ri-mail-open-line text-heading"></i></a>
                            </div>
                        </div>
                    </li>
                    <li class="dropdown-notifications-list scrollable-container">
                        <ul class="list-group list-group-flush" data-notification="content">
                            <li data-noti="template" hidden class="list-group-item list-group-item-action dropdown-notifications-item marked-as-read">
                                <div class="d-flex">
                                    <div class="flex-shrink-0 me-3">
                                        <div class="avatar">
                                            <span class="avatar-initial rounded-circle bg-label-warning"><i data-noti="icon" class="icon-base icon-18px"></i></span>
                                        </div>
                                    </div>
                                    <div class="flex-grow-1">
                                        <h6 class="small mb-1" data-noti="title"></h6>
                                        <small class="mb-1 d-block text-body" data-noti="sapo"></small>
                                        <small class="text-body-secondary" data-noti="time"></small>
                                    </div>
                                    <div class="flex-shrink-0 dropdown-notifications-actions">
                                        <a href="javascript:void(0)" class="dropdown-notifications-read"><span class="badge badge-dot"></span></a>
                                        <a href="javascript:void(0)" class="dropdown-notifications-archive"><span class="icon-base ri ri-close-line"></span></a>
                                    </div>
                                </div>
                            </li>
                        </ul>
                    </li>
                    <li class="border-top">
                        <div class="d-grid p-4" data-notification="footer">
                            <a class="btn btn-primary btn-sm d-flex" href="javascript:void(0);">
                                <small class="align-middle"><%=PortalContext.GetLabel("Xem tất cả thông báo") %></small>
                            </a>
                        </div>
                    </li>
                </ul>
            </li>
            <!--/ Notification -->

            <!-- User -->
            <li class="nav-item navbar-dropdown dropdown-user dropdown">
                <a class="nav-link dropdown-toggle hide-arrow" href="javascript:void(0);" data-bs-toggle="dropdown">
                    <div class="avatar avatar-online">
                        <img src="/Web/Resources/Images/avatar160x160.png" data-src="<%= PortalContext.CurrentUser.User.Avatar.WhenEmpty(()=> "/Web/Resources/Images/avatar160x160.png")  %>" alt="avatar" class="rounded-circle user-avatar" />
                    </div>
                </a>
                <ul class="dropdown-menu dropdown-menu-end mt-3 py-2">
                    <li>
                        <a class="dropdown-item" style="padding-block: 0px">
                            <div class="d-flex align-items-center">
                                <div class="flex-shrink-0 me-2" style="margin-top: -12px">
                                    <div class="avatar avatar-online-1">
                                        <img src="/Web/Resources/Images/1.png" data-src="<%= PortalContext.CurrentUser.User.Avatar.WhenEmpty(()=> "/Web/Resources/Images/1.png")  %>" alt="alt" class="w-px-40 h-auto rounded-circle user-avatar" />
                                    </div>
                                </div>
                                <div class="flex-grow-1 ms-4">
                                    <h5 class="mb-0 small"><%= PortalContext.CurrentUser.User.FullName %></h5>
                                    <small class="text-body-secondary"><%= PortalContext.CurrentUser.User.UserName %></small>
                                </div>
                            </div>
                        </a>
                    </li>
                    <li>
                        <div class="dropdown-divider"></div>
                    </li>

                    <% if (PortalContext.CurrentUser.CanSignInOtherAccount || (PortalContext.Session.IAccountInfo != null && PortalContext.Session.IAccountInfo.UserLogin2 != null)) %>
                    <% { %>
                    <li>
                        <a class="dropdown-item goto-user" href="javascript:void(0)">
                            <i class="icon-base bi bi-arrow-repeat icon-22px me-3"></i><span class="align-middle"><%= PortalContext.GetLabel("Đăng nhập thay thế") %></span>
                        </a>
                    </li>
                    <% } %>

                    <li>
                        <a class="dropdown-item change-user-info" href="javascript:void(0)">
                            <i class="icon-base ri ri-user-3-line icon-22px me-3"></i><span class="align-middle"><%= PortalContext.GetLabel("Thông tin cá nhân") %></span>
                        </a>
                    </li>

                    <li>
                        <a class="dropdown-item library-link" href="javascript:void(0)">
                            <i class="icon-base bi bi-files icon-22px me-3"></i><span class="align-middle"><%= PortalContext.GetLabel("Thư viện hữu ích") %></span>
                        </a>
                    </li>

                    <li>
                        <a class="dropdown-item" href="javascript:void(0)">
                            <i class="icon-base ri ri-settings-4-line icon-22px me-3"></i><span class="align-middle"><%= PortalContext.GetLabel("Cấu hình") %></span>
                        </a>
                    </li>
                    <li>
                        <div class="dropdown-divider"></div>
                    </li>
                    <li>
                        <a class="dropdown-item" href="javascript:void(0)">
                            <i class="icon-base ri ri-question-line icon-22px me-3"></i><span class="align-middle"><%= PortalContext.GetLabel("Trợ giúp") %></span>
                        </a>
                    </li>
                    <li>
                        <a class="dropdown-item user-lock-screen" href="javascript:void(0)">
                            <i class="icon-base bi bi-lock-fill icon-22px me-3"></i><span class="align-middle"><%= PortalContext.GetLabel("Khóa màn hình") %></span>
                        </a>
                    </li>
                    <li>
                        <div class="d-grid px-4 pt-2 pb-1">
                            <a class="btn btn-sm btn-danger d-flex user-logout" href="javascript:void(0)">
                                <small class="align-middle"><%= PortalContext.GetLabel("Đăng xuất") %></small>
                                <i class="icon-base ri ri-logout-box-r-line ms-2 icon-16px"></i>
                            </a>
                        </div>
                    </li>
                </ul>
            </li>
            <!--/ User -->
        </ul>
    </div>
</nav>