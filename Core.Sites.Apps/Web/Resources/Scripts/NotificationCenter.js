function NotificationCenterBase()
{
    this.notifications = []; // Danh sách các thông báo. Không hiển thị quá 10. Quá 10 xin mời click vào xem thêm
    this.userOverlay   = false;
    this.alertWhenFail = false;

    this.notifyFor_MenuLeftReload   = function (notification) { };
    this.checkNotify_MenuLeftReload = function (notification) { };

    this.receiveNotification = function (notification)
    {
        notification.Known = false;
        notification.Viewed = false;

        switch (notification.NotifyFor)
        {
            case 1: this.notifyFor_MenuLeftReload(notification); return;
        }

        this.checkNotify_MenuLeftReload(notification);

        var nn = Enumerable.From(this.notifications).FirstOrDefault(null, n => { return n.NotificationId == notification.NotificationId; });
        if (nn != null)
        {
            nn.Name         = notification.Name;
            nn.Content      = notification.Content;
            nn.UpdatedDate  = notification.UpdatedDate;
            nn.Known        = notification.Known;
            nn.Viewed       = notification.Viewed;
            nn.TypeNotify   = notification.TypeNotify;
            nn.ContentJson  = notification.ContentJson;
        }
        else this.notifications = Enumerable.From([notification]).Concat(this.notifications).ToArray();
        this.showLabel();

        if (nn.MustView) this.show(notification);
        else
        {
            var title = ""; var icon = "";
            switch (notification.TypeNotify)
            {
                case 0: title = Core.getLabel("Thông báo"); icon = "bi bi-bell text-aqua";                   break;
                case 1: title = Core.getLabel("Cảnh báo");  icon = "bi bi-exclamation-triangle text-maroon"; break;
                case 2: title = Core.getLabel("Tin tức");   icon = "bi bi-newspaper text-green";             break;
            }

            Core.notify({ title: title, content: notification.Name, icon: icon }, {
                position: { X: "Left", Y: "Bottom" }, clicked: () =>
                {
                    this.show(notification);
                    notification.Known = true; 
                    this.showLabel()
                }
            });
        }
    };
    this.prepareStart = function () { };
    this.start = function ()
    {
        this.prepareStart();
        Core.userSession.setCenterNotifycationProvider(this);

        // Tải danh sách cảnh báo
        if (this.post != null) this.post("LoadNotifications", { blockOverlay : true,
            done: res =>
            {
                this.notifications = res.Data.Items;
                this.showLabel();

                // Nếu có thông báo nào bắt buộc phải xem thì hiển thị ngay lập tức
                var notification = Enumerable.From(this.notifications).FirstOrDefault(null, n => { return n.MustView && n.Viewed != true; });
                if (notification != null) this.show(notification);
            }
        });
    };
    this.showLabel = function ()
    {
        var total = Enumerable.From(this.notifications).Count(function (n) { return n.Known == false; });

             if (total > 10) label = "10+";
        else if (total > 0)  label = total;
        else                 label = "";

        this.showLabelHelper(label);
    };
    this.showLabelHelper = function (labelTotal) { };
    this.build = function ()
    {
        var total = this.notificationsKnown();
        this.buildHelper(total);
        this.showLabelHelper("");
    };

    this.buildHelper = function (total) { }
    this.getCssAndIcon = function (notification)
    {
        if (notification.Known == false) { notification.New = true; notification.Known = true; };
        var icon = ""; var libg = notification.New == true ? "bg-gray" : "";
        switch (notification.TypeNotify)
        {
            case 0: icon = "bi bi-bell text-aqua";                   break;
            case 1: icon = "bi bi-exclamation-triangle text-maroon"; break;
            case 2: icon = "bi bi-newspaper text-green";             break;
        }
        return { bg: libg, icon };
    }
    this.notificationsKnown = function ()
    {
        var total = Enumerable.From(this.notifications).Count(n => { return n.Known == false; });
        if (total > 0 && this.post != null) this.post("UpdateKnown");
        return total;
    }
    this.show = function (notification)
    {
        if (this.post != null) this.post("UpdateViewed", { data: { id: notification.NotificationId } });
        if (notification.ContentJson != null && notification.ContentJson != "")
        {
            var contentJson = JSON.parse(notification.ContentJson);
            if (contentJson.Module != null && contentJson.Module != "")
            {
                Core.showPopupModule(contentJson.Module, { data: contentJson.Data, withPopup: popup =>
                {
                    popup.whenOptions(options =>
                    {
                        options.header = notification.Name;
                        options.iconCss = "bi bi-chat-dots";
                    });
                }});
                return;
            }
        }

        var popup = new Popup();
        popup.whenOptions(options =>
        {
            options.header = notification.Name;
            options.iconCss = "bi bi-chat-dots";

            switch (notification.DialogSize)
            {            
                case 1: options.width      = "800px";  break;
                case 2: options.width      = "1200px"; break;
                case 3: options.fullscreen = true;     break;
            }

            options.content = notification.Content;
        });
        popup.show();
    };
}
function NotificationCenter()
{
    $.extend(this, new NotificationCenterBase());

    var notificationsMenu = null;
    var label = null, header = null, footer = null, content = null, aBell = null; var template = null;

    this.prepareStart = function ()
    {
        notificationsMenu = $(".dropdown-notifications");
        label             = notificationsMenu.find("[data-notification=label]");
        header            = notificationsMenu.find("[data-notification=header]");
        footer            = notificationsMenu.find("[data-notification=footer]");
        content           = notificationsMenu.find("[data-notification=content]");
        aBell             = notificationsMenu.find("[data-notification=bell]");

        template          = content.find("[data-noti=template]");

        aBell.click(() => { this.build(); });
        footer.find("a").click(() => { Core.userSession.gotoUrlListNotificationOfUser(); });
    }
    this.showLabelHelper = function (labelTotal) { label.html(labelTotal); };

    this.buildHelper = function (total)
    {
        header.html(total);
        content.empty();
        Enumerable.From(this.notifications).ForEach(notification =>
        {
            var cssIcon = this.getCssAndIcon(notification);

            var item = template.clone().removeAttr("hidden");
            item.find("[data-noti=icon]").addClass(cssIcon.icon);
            item.find("[data-noti=title]").html(notification.Name);
            item.find("[data-noti=time]").html(notification.CreatedDate);

            content.append(item);

            item.click(() => { this.show(notification); });
        });
    }
}