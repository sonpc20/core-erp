<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Main.aspx.cs" EnableViewState="false" Async="true" Inherits="Core.Sites.Apps.Main" %>
<%@ Register Src="~/Web/Controls/Content.ascx" TagName="Content" TagPrefix="web" %>
<%@ Register Src="~/Web/Controls/ResourcesFooter.ascx" TagName="ResourcesFooter" TagPrefix="web" %>
<%@ Register Src="~/Web/Controls/ResourcesHeader.ascx" TagName="ResourcesHeader" TagPrefix="web" %>
<%@ Register Src="~/Web/Controls/MenuLeft.ascx"        TagName="MenuLeft"        TagPrefix="web" %>
<%@ Register Src="~/Web/Controls/Navbar.ascx"          TagName="Navbar"          TagPrefix="web" %>
<!DOCTYPE html>
<html class="layout-navbar-fixed layout-menu-fixed layout-compact" data-skin="default" data-bs-theme="<%= PortalContext.CurrentUser.Config.Theme.IsNull() ? "light" : PortalContext.CurrentUser.Config.Theme %>">
    <head>
        <title><%= PortalContext.GlobalConfig.Config.PageLoginConfig.LoginTitle %></title>
        <web:ResourcesHeader runat="server" />
    </head>
    <body>
        <div class="layout-wrapper layout-content-navbar">
            <div class="layout-container">
                <!-- Menu -->

                <aside id="layout-menu" class="layout-menu menu-vertical menu">
                    <div class="app-brand">
                        <a class="app-brand-link">
                            <span class="app-brand-logo">
                                <span class="text-primary">
                                    <img src="Web/Resources/Images/Logo_48x48.png" alt="STWay" />
                                </span>
                            </span>
                            <span class="app-brand-text menu-text fw-semibold ms-1 stw">Smart Tech Way</span>
                        </a>
                        <a href="javascript:void(0);" class="layout-menu-toggle menu-link text-large ms-auto">
                            <svg width="24" height="24" viewBox="0 0 24 24" fill="currentColor" xmlns="http://www.w3.org/2000/svg">
                                <path d="M8.47365 11.7183C8.11707 12.0749 8.11707 12.6531 8.47365 13.0097L12.071 16.607C12.4615 16.9975 12.4615 17.6305 12.071 18.021C11.6805 18.4115 11.0475 18.4115 10.657 18.021L5.83009 13.1941C5.37164 12.7356 5.37164 11.9924 5.83009 11.5339L10.657 6.707C11.0475 6.31653 11.6805 6.31653 12.071 6.707C12.4615 7.09747 12.4615 7.73053 12.071 8.121L8.47365 11.7183Z" fill-opacity="0.9" />
                                <path d="M14.3584 11.8336C14.0654 12.1266 14.0654 12.6014 14.3584 12.8944L18.071 16.607C18.4615 16.9975 18.4615 17.6305 18.071 18.021C17.6805 18.4115 17.0475 18.4115 16.657 18.021L11.6819 13.0459C11.3053 12.6693 11.3053 12.0587 11.6819 11.6821L16.657 6.707C17.0475 6.31653 17.6805 6.31653 18.071 6.707C18.4615 7.09747 18.4615 7.73053 18.071 8.121L14.3584 11.8336Z" fill-opacity="0.4" />
                            </svg>
                        </a>
                    </div>

                    <div class="menu-inner-shadow"></div>
                    <web:MenuLeft runat="server" />
                </aside>

                <div class="menu-mobile-toggler d-xl-none rounded-1">
                    <a href="javascript:void(0);" class="layout-menu-toggle menu-link text-large text-bg-secondary p-2 rounded-1">
                        <i class="ri ri-menu-line icon-base"></i>
                        <i class="ri ri-arrow-right-s-line icon-base"></i>
                    </a>
                </div>
                <div class="layout-page">                    
                    <web:Navbar runat="server" />
                    <div class="content-wrapper">                        
                        <div class="flex-grow-1 container-fluid pt-0 ps-2" data-form="content-main" style="padding-inline: 15px">
                            <web:Content runat="server" />
                        </div>
                        <div class="content-backdrop fade"></div>
                    </div>                    
                </div>
            </div>

            <div class="layout-overlay layout-menu-toggle"></div>
            <div class="drag-target"></div>
        </div>

        <form>
            <input id="username" style="display:none" type="text"     name="fakeusernameremembered" />
            <input id="password" style="display:none" type="password" name="fakepasswordremembered" />
        </form>
        
        <web:ResourcesFooter runat="server" />
    </body>
</html>