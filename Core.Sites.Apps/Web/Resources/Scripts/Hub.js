/// <reference path="../Plugins/linq/linq.js" />
function Hub(hubUrl, hubName)
{
    this.state = -1;
    this.start = function ()
    {
        this.hub = $.connection[hubName];
        if (this.hub == null || this.hub.client == null) return;

        this.onBeforeStart();

        var $this = this;
        $.cookie.raw = true;
        
        var userToken = $.cookie(Core.userSession.cookieUser());
        if (userToken == null || userToken == "") return;

        $this.hub.connection.url = hubUrl + "/signalr";
        $this.hub.connection.qs = { 'token': userToken, browser: Core.getBrowser(), appSession: Core.getSessionCookie(), sessionType: sessionType };
        $this.doHubStart(false);

        // Nếu bị mất kết nối thì 2s sau sẽ kết nối lại
        $this.hub.connection.disconnected(function () { console.log("disconnected"); $this.state = 1; var t = setInterval(function () { $this.doHubStart(true); clearInterval(t); }, 2000); });
        $this.hub.connection.reconnecting(function () { $this.state = 1; console.log("reconnecting"); });
        $this.hub.connection.reconnected(function () { console.log("reconnected"); var t = setInterval(function () { $this.doHubStart(true); clearInterval(t); }, 2000); });
        $(window).off("unload").on('unload', function () { $this.stop(); });
    };

    this.stop = function () { if (this.hub != null) this.hub.connection.stop(); };

    this.doHubStart = function (isRestart)
    {
        var $this = this;

        console.log("doHubStart. Là khởi động lại: " + isRestart);
        $this.hub.connection.start().done(function ()
        {
            $this.state = 2; // Đã kết nối thành công
            $this.startDone();
            $this.actionStart.do(function (func) { func(isRestart); });

            if (isRestart) { console.log("Đã kết nối lại thành công"); $this.actionRestart.do(function (func) { func(); }); }
            else console.log("Kết nối lại thành công");
        }) .fail(function () { $this.state = 0; }); // Kết nối thất bại
    };

    this.actionStart = new Hub.ActionRegistry();
    this.startDone = function () { };

    this.actionRestart = new Hub.ActionRegistry();
    this.waitStartDone = function (func, funcWait)
    {
        if (this.state == 2) { func(); return; }
        var $this = this;
        var t = setTimeout(function () { $this.waitStartDone(func, funcWait); }, 1000);
        if (funcWait != null) funcWait(t);
    };
    this.withStarted = function (func) { if (this.state == 2) func(); };
    this.onBeforeStart = function () { };
}
Hub.ActionRegistry = function ()
{
    var action = [];
    this.registry = function (func) { var at = { id: Core.random(99999), func: func }; action.push(at); return at.id; };
    this.unRegistry = function (id) { action = Enumerable.From(action).Where(function (a) { return a.id != id; }).ToArray(); };
    this.do = function (func) { Enumerable.From(action).ForEach(function (a) { func(a.func); }); };
    this.getAction = function () { return action; };
};
function AppHub()
{
    $.extend(this, new Hub(hubServer, "appHub"));

    this.actionNotifyUserState = new Hub.ActionRegistry();
    this.actionNotifyPurchaseOrderStyleBoardOnline = new Hub.ActionRegistry();

    this.onBeforeStart = function ()
    {
        var $this = this;

        // Client
        this.hub.client.receiveNotification = function (notification) { NotificationCenter.inst.receiveNotification(notification); };
        this.hub.client.notifyUserStateChange = function (userState, remove) { $this.actionNotifyUserState.do(function (func) { func(userState, remove); }); };
        this.hub.client.logout = function (msg)
        {
            if (msg == undefined || msg == null || msg == "") Core.logout();
            else
            {
                Core.alert(msg);
                Core.logout(); 
            }        
        };
        this.hub.client.receiveMessage = function (msg) { Core.alert2(msg); };
        this.hub.client.receivePurchaseOrderStyleBoardOnline = function (itemOnline)
        {
            console.log(itemOnline.StyleId);
            $this.actionNotifyPurchaseOrderStyleBoardOnline.do(function (func) { func(itemOnline); });
        };

        // Server
        this.startDone = function () { this.sendUserState(); };
        this.sendUserState = function () { this.withStarted(function () { $this.hub.server.sendUserState(App.windowActive, document.title).fail(function () { }); }); };
        this.sendRegistryRoomViewUserState = function (callback) { this.withStarted(function () { $this.hub.server.sendRegistryRoomViewUserState().done(callback).fail(function () { }); }); };
        this.sendUnRegistryRoomViewUserState = function () { this.withStarted(function () { $this.hub.server.sendUnRegistryRoomViewUserState().fail(function () { }); }); };
        this.logoutClient = function (connectionIds, msg) { this.withStarted(function () { $this.hub.server.logoutClient(connectionIds, msg).fail(function () { }); }); };
        this.sendMessage = function (connectionIds, msg) { this.withStarted(function () { $this.hub.server.sendMessage(connectionIds, msg).fail(function () { }); }); };
        this.sendAllUserMessage = function (msg) { this.withStarted(function () { $this.hub.server.sendAllUserMessage(msg).fail(function () { }); }); };
    };
}