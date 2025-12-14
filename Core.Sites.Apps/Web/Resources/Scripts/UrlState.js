function App() { }
App.defaultImageAvatar = "/Web/Resources/Images/1.png";
App.restart = function () { };

App.login = function () { };
App.maintenance = function (res)
{
    //var popupMaintenance = new Popup();
    //popupMaintenance.icon    = "bi bi-hourglass-split bg-red";
    //popupMaintenance.title   = Core.getLabel("Phần mềm đang được bảo trì. Vui lòng chờ giây lát...");
    //popupMaintenance.content = "<img src='/Web/Resources/Images/construction.gif' />";
    //popupMaintenance.onHide  = function ()
    //{
    //    popupMaintenance = null;
    //    window.location.href = res.Data.SiteMaintenance;
    //};
    //popupMaintenance.onAlwaysShow = function () { popupMaintenance.footer.hide(); };
    //popupMaintenance.show();
};
App.MaintainLogin = function ()
{
    var request = null;
    var ajax    = new CoreAjax("Web.Controls.FormLogin");    

    this.login = function ()
    {
        if (request != null) return;        

        request = ajax.post("Get",
        {
            done: res => { openFormLogin(res); request = null; },
            error: () => { request = null; }
        });
    };

    var openFormLogin = function (res)
    {
        var div      = $("<div>");
        var options  = {};
        options.area = div;
        options.area.html(res.Data.ModuleContent);

        options.beforeInit = jsModule =>
        {
            jsModule.popup = new Popup();
            jsModule.popup.module = jsModule;
            if (options.withPopup != null) options.withPopup(jsModule.popup);
            
            jsModule.popup.whenOptions(pOptions =>
            {
                pOptions.content = div[0];
                pOptions.onClose = () => jsModule.end();
            });
            jsModule.popupLoadModule();
            jsModule.popup.show();
        };
        Core.runModule(res.Data.NameOfModule, res, options);
    };
    this.lock = function ()
    {
        ajax.post("Logout", { done: res => openFormLogin(res) });
    };
}

function WorkerCreateNewLabel()
{
    this.sending = false;
    this.start = function ()
    {
        var $this = this;

        var start = null;
        var request = null;

        var endSendNewLabel = function (items, newLabels)
        {
            if (newLabels != null) Enumerable.From(newLabels).ForEach(function (label)
            {
                langs[label.Lexicon] = label.Value;
                delete Core.newLabels[label.Lexicon];
            });
            else Enumerable.From(items).ForEach(function (lexicon) { Core.newLabels[lexicon].send = false; });
            $this.sending = false;
            request = null;
        };

        var ajax = new CoreAjax("Helpers.LabelHelper");
        ajax.assembly      = "Core.Sites.Libraries";
        ajax.userOverlay   = false;
        ajax.alertWhenFail = false;

        var timer = new Core.Timer({
            time: 30000,
            onTimer: function ()
            {
                if ($this.sending)
                {
                    var subDate = Core.subDate(new Date(), start);
                    if (subDate.totalMins <= 1) return;
                    if (request != null) request.abort();
                }
                $this.sending = true;
                start = new Date();

                var items = Enumerable.From(Core.newLabels)
                    .Where(function (nl) { return nl.Value.send == false; })
                    .Select(function (nl)
                    {
                        nl.Value.send = true;
                        return nl.Value.lexicon;
                    }).ToArray();

                if (items.length > 0)
                {                    
                    request = ajax.post2("SendNewLabel", { data: { items: items }, done: res => endSendNewLabel(items, res.Data.Labels), error: () => endSendNewLabel(items, null) });
                }
            }
        });
        timer.start();
    };
}
WorkerCreateNewLabel.inst = new WorkerCreateNewLabel();

function CoreSession() { };
CoreSession.UserSession = function ()
{
    this.setCenterNotifycationProvider = function (center) { };
    this.gotoUrlListNotificationOfUser = function () { };
    this.formUpdateUser = "";
    this.cookieUser = function () { return ""; };
    this.showRule   = function () { };
    this.start      = function () { };
    this.init       = function ()
    {
        $(".user-avatar").errorImage(App.defaultImageAvatar);
        this.start();

        var maintainLogin = new App.MaintainLogin();

        $("a[data-language-id]").click(function () { Core.changeLanguage($(this).attr("data-language-id")); });
        $("a.goto-user"        ).click(e => Core.showPopupModule("FormGotoUser"));
        $("a.change-user-info" ).click(e => Core.showPopupModule(this.formUpdateUser, { data: { typeChangePassword: App.typeChangePassword } }));
        $("a.user-logout"      ).click(e => Core.logout());
        $("a.user-lock-screen" ).click(e => maintainLogin.lock());
        $("a.library-link"     ).click(e => Core.showPopupModule("ManageLinks"));

        NotificationCenter.inst = new NotificationCenter();
        NotificationCenter.inst.start();

        WorkerCreateNewLabel.inst.start();
        
        App.login = () => maintainLogin.login();
    }
};
CoreSession.UserSession.Account = function ()
{
    $.extend(this, new CoreSession.UserSession());
    this.setCenterNotifycationProvider = function (center) { $.extend(center, new CoreAjax("Web.Projects.Core.Notifications.ManageNotifications")); };
    this.gotoUrlListNotificationOfUser = function () { Core.go2("thong-bao-cua-toi"); };
    this.formUpdateUser = "FormUpdateUser";
    this.cookieUser = function () { return "Core.Sites.Libraries.Business.AccountSession"; };
    this.start = function ()
    {
        App.restart = function () { };
    }
};

if (typeof (sessionType) != "undefined")
{    
    switch (sessionType)
    {
        case 0: Core.userSession = new CoreSession.UserSession.Account(); break;
    }
}

function UrlState()
{
    $.extend(this, new CoreAjax()); 
    this.typeAction = "Web.Controls.Content";

    this.elementContent = $("[data-form=content-main]");
    var elementMenuLeft = $("[data-form=menu-left]");

    var breadcrumbLeft   = $("[data-form=breadcrumb-left]");
    var breadcrumbRight1 = $("[data-form=breadcrumb-right-1]");
    var breadcrumbRight2 = $("[data-form=breadcrumb-right-2]");
    var breadcrumbRight3 = $("[data-form=breadcrumb-right-3]");

    var request = null;

    var popups = [];
    this.addPopup = function (popup) { popups.push(popup); };

    // Khởi tạo UrlState
    this.init = function ()
    {
        Core.start(this);
        Core.buildLinkUrl();

        $.pathchange.init();
        $(window).bind("pathchange", e =>
        {
            if (request != null) request.abort();
            request = this.post("LoadModule", { done: res => { this.receive(res, false); }, error: () => { } });            
        });
    };
    
    var currentMenuItem = null;
    var currentMenuTop = null;    

    // Nhận dữ liệu mới
    var currentModule = null;
    this.receive = function (res, onload)
    {
        if (currentModule != null)
        {
            currentModule.end();
            currentModule = null;
            popups.forEach(p => p.hide());
            popups.removeAll();
        }

        // Cập nhật nội dung của module mới
        if (!onload)
        {
            if (res.Data.ModuleContent == null) { this.elementContent.html(Core.getLabel("Không tìm thấy nội dung mong muốn")); return; }
            this.elementContent.html(res.Data.ModuleContent);
        }
        
        currentMenuItem = res.Data.CurrentMenuItem;
        currentMenuTop  = res.Data.CurrentMenuTop;

        // breadcrum
        fillBreadcrumb(breadcrumbLeft, currentMenuItem);
        fillBreadcrumb(breadcrumbRight1, currentMenuTop);
        fillBreadcrumb(breadcrumbRight2, currentMenuItem.GroupMenu);
        fillBreadcrumb(breadcrumbRight3, currentMenuItem);

        if (currentMenuItem == null) return;
        document.title = Core.getLabel(currentMenuItem.Title);

        Core.runModule(res.Data.CurrentMenuItem.Module, res, { area: this.elementContent, afterInit: jsModule => currentModule = jsModule });

        // Active menu
        var liItem = elementMenuLeft.find("li.menu-item a[href='" + currentMenuItem.MenuUrl + "']").parent();

        if (!liItem.hasClass("active")) 
        {
            elementMenuLeft.find(".menu-sub li.menu-item").removeClass("active");
            liItem.addClass("active");
        }

        var liParent = liItem.parents("li.menu-item");
        if (!liParent.hasClass("open"))
        {
            liParent.parent().children("li").removeClass("open");
            liParent.addClass("open");
        }
    };

    var fillBreadcrumb = function (bcr, item)
    {
        bcr.find("a").find("i").removeAttr("class").addClass(item.Icon).addClass("me-1");
        bcr.find("a").find("span").html(item.Title);
    }

    // Start => Khởi tạo và nhận dữ liệu lần đầu khi tải module
    this.start = function (res)
    {
        try { if (Notification && Notification.permission !== "granted") Notification.requestPermission(); } catch (e) { };
        setTimeout(function () { App.restart(); Hub.app.start(); }, 1);

        this.init();

        Core.userSession.urlState = this;
        Core.userSession.init();

        this.receive(res, true);
    };
}