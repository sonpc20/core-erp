<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Menus.ascx.cs" Inherits="Core.Sites.Apps.Web.Controls.Menus.Menus" %>
<web:MenuDefines runat="server" ID="menuDefines">
    <Menus>
        <web:MenuTop Title="Hệ thống" SessionType="Account" Icon="bi bi-gear">
            <web:GroupMenu Title="Quản lý hệ thống" Icon="bi bi-tools">
                <web:MenuItem Title="Danh sách công ty"        Module="ManageCompanies"              Icon="bi bi-briefcase"         Per="20"  Pers="21,22,23"          />
                <web:MenuItem Title="Quản lý tài khoản"        Module="ManageUsers"                  Icon="bi bi-person-lines-fill" Per="10"  Pers="11,12,13,14,15,16" />
                <web:MenuItem Title="Quản lý thông báo"        Module="ManageNotifications"          Icon="bi bi-bell"              Per="40"  Pers="41,42,43"          />
                <web:MenuItem Title="Thông báo của tôi"        Module="ManageNotifycationByUser"     Icon="bi bi-chat-dots"         Per="0"                            />
                <web:MenuItem Title="Các Gói dịch vụ"          Module="ManagePackageServices"        Icon="bi bi-box"               Per="50"  Pers="51,52,53,54"       />
                <web:MenuItem Title="Công ty dùng gói dịch vụ" Module="ManageCompanyPackageServices" Icon="bi bi-box-seam"          Per="130" Pers="131,132,133"       />
                <web:MenuItem Title="Thư viện hữu ích"         Module="ManageLinks"                  Icon="bi bi-files"             Per="120" Pers="121,122,123"       />
            </web:GroupMenu>                                                                                                        
            <web:GroupMenu Title="Cấu hình" Icon="bi bi-gear">
                <web:MenuItem Title="Cấu hình hệ thống" Module="ManageCompanyConfig2"     Icon="bi bi-building-gear"      Per="30"                           />
                <web:MenuItem Title="Cấu hình chung"    Module="ManageGlobalConfigs"      Icon="bi bi-sliders"            Per="102"                          />
                <web:MenuItem Title="Mật khẩu yếu"      Module="ManageWeakPasswords"      Icon="bi bi-exclamation-circle" Per="110" Pers="111,112,113"       />
            </web:GroupMenu>
        </web:MenuTop>
        <web:MenuTop Title="HRM" SessionType="Account" Icon="bi bi-person">
            <web:GroupMenu Title="Tổ chức công ty" Icon="bi bi-kanban">
                <web:MenuItem Title="Chi nhánh"           Module="ManageCompanyBranches" Icon="bi bi-building"     Per="70" Pers="71,72,73,74" />
                <web:MenuItem Title="Tổ chức phòng ban"   Module="ManageDepartments"     Icon="bi bi-grid"         Per="60" Pers="61,62,63"    />
                <web:MenuItem Title="Chức danh"           Module="ManageJobTitles"       Icon="bi bi-award"        Per="80" Pers="81,82,83,84" />
                <web:MenuItem Title="Quyết định bổ nhiệm" Module="ManageJobTitleUsers"   Icon="bi bi-person-check" Per="90" Pers="91,92,93"    />
            </web:GroupMenu>
        </web:MenuTop>
        <web:MenuTop Title="Báo cáo hệ thống" SessionType="Account" Icon="bi bi-clipboard-data">
            <web:GroupMenu Title="Báo cáo người dùng" Icon="bi bi-graph-up">
                <web:MenuItem Title="Lịch sử hoạt động" Module="ManageLogActions" Icon="bi bi-clock-history" Per="100" />
                <web:MenuItem Title="Lịch sử đăng nhập" Module="ManageLoginLogs"  Icon="bi bi-journal-text"  Per="101" />
            </web:GroupMenu>
        </web:MenuTop>
        <web:MenuTop Title="Tài chính kế toán" SessionType="Account" Icon="bi bi-cash">
            <web:GroupMenu Title="Cấu hình danh mục" Icon="bi bi-folder">
                <web:MenuItem Title="Tài khoản quỹ"     Module="ManageAccountBanks"  Icon="bi bi-bank"              Per="210" Pers="211,212,213" />
                <web:MenuItem Title="Tài khoản kế toán" Module="ManageAccounts"      Icon="bi bi-file-earmark-text" Per="160" Pers="161,162,163" />
                <web:MenuItem Title="Tiền tệ"           Module="ManageCurrencies"    Icon="bi bi-currency-exchange" Per="140" Pers="141,142,143" />
                <web:MenuItem Title="Tỷ giá ngoại tệ"   Module="ManageExchangeRates" Icon="bi bi-calculator"        Per="150" Pers="151,152,153" />
            </web:GroupMenu>
        </web:MenuTop>
        <web:MenuTop Title="CRM - Đối tác" SessionType="Account" Icon="bi bi-person-circle">
            <web:GroupMenu Title="Danh mục đối tác" Icon="bi bi-person-circle">
                <web:MenuItem Title="Danh sách đối tác" Module="ManagePartners"       Icon="bi-person-check"    Per="200" Pers="201,202,203" />
                <web:MenuItem Title="Nhóm đối tác"      Module="ManagePartnerGroups"  Icon="bi bi-people"       Per="170" Pers="171,172,173" />
                <web:MenuItem Title="Nguồn đối tác"     Module="ManagePartnerSources" Icon="bi bi-person-badge" Per="180" Pers="181,182,183" />
                <web:MenuItem Title="Loại đối tác"      Module="ManagePartnerTypes"   Icon="bi-diagram-3"       Per="190" Pers="191,192,193" />
            </web:GroupMenu>
        </web:MenuTop>
    </Menus>
</web:MenuDefines>