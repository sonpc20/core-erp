function Css() { };
Css.success = "e-success";
Css.info    = "e-info";
Css.danger  = "e-danger";
Css.primary = "e-primary";
Css.warning = "e-warning";
//#region thư viện Array
Array.prototype.removeItem = function (item)
{
    var indexOfItem = this.indexOf(item);
    this.splice(indexOfItem, 1);
}
Array.prototype.removeAll = function () { this.splice(0, this.length); };
Array.prototype.replace = function (newData) 
{
    this.splice(0);
    this.push(...newData);
}
String.prototype.format = function ()
{
    var content = this;
    for (var i = 0; i < arguments.length; i++)
    {
        var reg = new RegExp("\\{" + i + "\\}", "gm");
        content = content.replace(reg, arguments[i]);
    }
    return content;
};
//#endregion

/* JQUERY PLUGIN */
/**
 * 
 * @param {any} defaultImage
 */
$.fn.errorImage = function (defaultImage)
{
    this.bind("error", function ()
    {
        var target = $(this);
        var t = target.attr("t");
        if (t == null || t == "") target.attr("t", "1");
        else target.attr("t", eval(t) + 1);
        if (eval(target.attr("t")) >= 2) return;
        target.attr("src", defaultImage);
    });
    this.each(function ()
    {
        var $this = $(this);
        $this.attr("src", $this.attr("data-src"));
    });
};

function Core() { };
Core.receiverMessage = function (res) { eval(res.JavaScript); };
Core.isNull          = function (obj) { return obj === undefined || obj === null || obj === ""; };
Core.isNotNull       = function (obj) { return !Core.isNull(obj);                               };
Core.isNullOrZero    = function (obj) { return Core.isNull(obj) || obj == "0" || obj == 0; };
Core.addExtendData = function (data, dataGrid, name, onRow)
{
    var result = {};

    for (var i = 0; i < dataGrid.length; i++)
    {
        var row = dataGrid[i];

        if (onRow) onRow(row);

        for (var key in row)
        {
            var value = row[key];
            if (value === null || value === undefined) continue;
            result[name + "-" + i + "[" + key + "]"] = value;
        }
    }

    $.extend(data, result);
};
//#region các hàm chức năng người dùng có thể thao tác
Core.logout = function (deviceId)
{
    var ajax = new CoreAjax();
    ajax.typeAction = "Main";
    ajax.post("Logout", { data: { deviceId: deviceId } });
};
Core.changeConfig = function (action)
{
    var ajax = new CoreAjax();
    ajax.typeAction = "Main";
    ajax.userOverlay = ajax.alertWhenFail = false;
    action(ajax);
}
Core.changeLanguage = function (languageId)
{
    Core.changeConfig(ajax => ajax.post("ChangeLanguage", { data: { LanguageId: languageId }, done: () => { window.location.reload(); } }));    
};
Core.changeTheme = function (theme)
{
    Core.changeConfig(ajax => ajax.post("ChangeTheme", { data: { Theme: theme } }));
}
//#endregion
Core.isNumber = value => { return typeof value === "number" && !isNaN(value); };

//#region Kích thước màn hình
Core.getSizeName = function ()
{
    var screen_size = '', screen_w = jQuery(window).width();
         if (screen_w > 1170)                     screen_size = "desktop_wide";
    else if (screen_w > 991  && screen_w <= 1169) screen_size = "desktop";
    else if (screen_w >= 768 && screen_w <= 991)  screen_size = "tablet";
    else if (screen_w > 300  && screen_w <= 767)  screen_size = "mobile";
    else if (screen_w <= 300)                     screen_size = "mobile_portrait";
    return screen_size;
};
Core.isMobile  = function () { var screen_size = Core.getSizeName(); return screen_size == "mobile" || screen_size == "mobile_portrait"; };
Core.isTablet  = function () { return Core.getSizeName() == "tablet"; };
Core.isDesktop = function () { return Core.getSizeName() == "desktop" || Core.getSizeName() == "desktop_wide"; };
//#endregion
Core.go = function (href) { $.pathchange.changeTo(href); };
Core.buildLinkUrl = function (area)
{
    if (area == null) area = $("body");
    area.find("[data-url-state]").removeAttr("data-url-state").click(e =>
    {
        e.preventDefault();
        Core.go($(e.currentTarget).attr("href"));
    });
}

Core.newLabels = {};
Core.getLabel = function (lexicon)
{
    var value = langs[lexicon];
    if (value == null)
    {
        value = langs[lexicon] = lexicon;
        Core.newLabels[lexicon] = { lexicon: lexicon, send: false };
    }
    return value;
};

//#region Hàm show thông báo
Core.divToast = null;
/**
 * 
 * @param {any} options
 * options.position.X: Left, Right, Center
 * options.position.Y: Top, Bottom, Center
 * options.target: element
 * options.close: event
 * options.beforeOpen: event 
 * options.buttons: [{ model: { content: "Tên Button" }, click: func }]
 * options.timeOut
 * options.animation: { show: { effect: "FadeIn" }, hide: { effect: "FadeOut" } }: FadeIn,FadeZoomIn,FadeZoomOut,FlipLeftDownIn,FlipLeftDownOut,FlipLeftUpIn,FlipLeftUpOut,FlipRightDownIn,FlipRightDownOut,FlipRightUpIn,FlipRightUpOut,SlideBottomIn,SlideBottomOut,SlideLeftIn,SlideLeftOut,SlideRightIn,SlideRightOut,SlideTopIn,SlideTopOut,ZoomIn,ZoomOut
 * 
 * message: {title, content, cssClass, icon}
 */
Core.notify = function (message, options)
{
    if (options                 == null) options                 = {};
    if (options.position        == null) options.position        = {};
    if (options.position.X      == null) options.position.X      = "Right";
    if (options.target          == null) options.target          = document.body;
    if (options.showCloseButton == null) options.showCloseButton = true;
    if (options.showProgressBar == null) options.showProgressBar = true;
    if (options.timeOut         == null) options.timeOut         = 1800;

    if (Core.divToast == null)
    {
        Core.divToast = document.createElement("div");
        document.body.appendChild(Core.divToast);
    }
        
    var toast = new ej.notifications.Toast(options);
    toast.appendTo(Core.divToast);
    toast.show(message);
}

Core.notifyType = 
[
    { cssClass: 'e-toast-warning', icon: 'icon-base ri ri-alarm-warning-line' },
    { cssClass: 'e-toast-success', icon: 'icon-base ri ri-check-double-line'  },
    { cssClass: 'e-toast-danger' , icon: 'icon-base ri ri-error-warning-line' },
    { cssClass: 'e-toast-info'   , icon: 'icon-base ri ri-file-info-line'     }
];
Core.notifyWarningByIndex = function (index, message, options)
{
    if (typeof message === 'string')
    {
        message = { title: Core.getLabel("Thông báo"), content: message };
    }

    message.cssClass = Core.notifyType[index].cssClass;
    message.icon     = Core.notifyType[index].icon;
    Core.notify(message, options);
}
Core.notifyWarning = function (message, options) { Core.notifyWarningByIndex(0, message, options); };
Core.notifySuccess = function (message, options) { Core.notifyWarningByIndex(1, message, options); };
Core.notifyError   = function (message, options) { Core.notifyWarningByIndex(2, message, options); };
Core.notifyInfo    = function (message, options) { Core.notifyWarningByIndex(3, message, options); };
//#endregion

Core.CtrlC = function (text)
{
    var $temp = $("<input>").css("position", "fixed").css("top", "-10000px").css("left", "-100000px");
    $("body").append($temp);
    $temp.val(text).select();
    document.execCommand("copy");
    $temp.remove();
    Core.notifySuccess("Nội dung đã được sao chép");
}

//#region Các hàm tải tài nguyên
Core.loadResources = function (resources, func, onfinish)
{
    if (resources == null) { onfinish(); return; };

    var length = resources.length;
    if (length == 0) { onfinish(); return; };

    var fload = function (i)
    {
        window[func](resources[i],
        {
            success: function ()
            {
                i++;
                if (i >= length) onfinish();
                else fload(i);
            }
        });
    };
    fload(0);
};
Core.loadScripts = function (scripts, onfinish) { Core.loadResources(scripts, "cachedScript", onfinish); };
Core.cacheScripts = [];
Core.getScriptsNeedLoad = function (scripts, callback)
{
    var paths = Enumerable.From(scripts).GroupJoin(Core.cacheScripts, function (s) { return s.Src; }, function ($) { return $; },
        function (s, cs) { return { s: s, cs: cs }; })
        .Where(function ($) { return $.cs.Count() == 0; }).Select(function ($) { return $.s.Src; }).Distinct().ToArray();

    Core.loadScripts(paths, function ()
    {
        if (window.location.hostname != "localhost")
            Core.cacheScripts = Enumerable.From(Core.cacheScripts).Concat(paths).ToArray();
        callback();
    });
};
Core.loadCss = function (csses, onfinish) { Core.loadResources(csses, "cachedCSS", onfinish); };
//#endregion

Core.start = function (center)
{
    window.Popup = function()
    {
        this.options = { animationSettings: { duration: 100 }};

        if (this.options.buttons       == null) this.options.buttons       = [];
        if (this.options.showCloseIcon == null) this.options.showCloseIcon = true;
        if (this.options.width         == null) this.options.width         = "500px";
        if (this.options.allowDragging == null) this.options.allowDragging = true;
        if (this.options.position      == null) this.options.position      = { X: "center", Y: "top" };
        if (this.options.zIndex        == null) this.options.zIndex        = 1089;

        var eventOnOptions = [];
        this.whenOptions = function (func) { eventOnOptions.push(func); };
        this.callOptions = function () { eventOnOptions.forEach(e => e.bind(this)(this.options)); };

        var dlgObj = null;
        var divDialog = null;

        this.show = function ()
        {
            this.callOptions();

            if (this.options.fullscreen == null) this.options.fullscreen = false;
            if (this.options.target == null) this.options.target = this.options.fullscreen ? document.body : center.elementContent[0];
            this.options.target.style.position = 'relative';

            divDialog = $("<div><div></div></div>"); $(this.options.target).append(divDialog);

            this.options.isModal = true;

            var close = this.options.onClose;
            this.options.close = () =>
            {
                if (close != null) close();
                divDialog.remove();
                dlgObj.destroy();
            };

            var open = this.options.onOpen;
            this.options.open = () =>
            {
                if (open != null) open();
            };
                        
            var beforeOpen = this.options.onBeforeOpen;
            this.options.beforeOpen = () =>
            {                
                if (this.options.fullscreen) dlgObj.element.style.top = '0px';
                else if (this.options.position.Y == "top") dlgObj.element.style.top = '20px';                
                if (beforeOpen != null) beforeOpen();
            };

            if (this.options.cssClass != null) this.options.cssClass = this.options.cssClass.trim();
            if (this.options.iconCss  != null) this.options.header   = "<i class='" + this.options.iconCss + " me-1' style='font-size: 13px'></i>" + this.options.header;            

            if (this.options.cancelButton == null && this.options.okButton == null)
                this.options.buttons.push({ click: () => { this.hide(); }, buttonModel: { content: Core.getLabel("Thoát"), iconCss: "bi bi-box-arrow-right" } });

            if (this.options.fullscreen) this.options.visible = false;
            
            dlgObj = new ej.popups.Dialog(this.options);
            dlgObj.appendTo(divDialog.find("div")[0]);

            if (this.options.fullscreen) dlgObj.show(true);

            center.addPopup(this);
        }
        this.hide = function ()
        {
            if (dlgObj != null)             
                dlgObj.close();            
        }
        this.getHeader = function ()
        {
            if (dlgObj == null) return;
            return $(dlgObj.element.querySelector(".e-dlg-header"));
        }
    }

    Core.confirm = function (ops)
    {
        if (ops == null) ops = {};
        if (ops.header  == null) ops.header = Core.getLabel("Thông báo");
        if (ops.iconCss == null) ops.iconCss = "bi bi-info-circle";
        var popup = new Popup();
        popup.whenOptions(options =>
        {
            options.header  = ops.header;
            options.iconCss = ops.iconCss;
            options.content = ops.content;            
            options.buttons =
            [
                { click: () => { if (ops.ok != null) ops.ok(); popup.hide(); }, buttonModel: { content: Core.getLabel('Đồng ý'), isPrimary: true, iconCss: "bi bi-check-circle" } }
            ];
        });
        popup.show();
    }

    /**
     * 
     * @param {any} module
     * @param {any} options: Là toàn bộ options của CoreAjax
     * options.beforeInit(jsModule): Sự kiện xảy ra trước khi module js gọi hàm init
     * options.afterInit(jsModule): Sự kiện xảy ra sau khi module js gọi hàm init
     */
    Core.loadModule = function (module, options, from)
    {
        var ajax = new CoreAjax("Web.Controls.Content");
        if (options == null) options = {};

        if (options.data == null) options.data = {};
        if (typeof options.data === "function") options.data = options.data();

        options.data.control = module;
        options.data.OpenFrom = from;
        if (options.data.OpenFrom == null) options.data.OpenFrom = 0;

        if (options.area == null) options.data.NeedRenderHtml = false;

        options.done = res =>
        {
            var ok = true;
            if (options.checkOk != null) ok = options.checkOk(res);
            if (ok != true) return;

            if (options.area != null)
            {
                if (typeof (options.area) === "function") options.area = options.area();
                options.area.html(res.Data.ModuleContent);
                Core.buildLinkUrl(options.area);
            }

            Core.runModule(module, res, options);
        };
        ajax.post("LoadModuleByControl", options);
    }
    Core.runModule = function (module, res, options)
    {
        // Tải scripts, Csses
        Core.getScriptsNeedLoad(res.Data.Scripts, () =>
        {
            Core.loadCss(res.Data.Csses, () =>
            {
                var jsModule = options.jsModule;

                if (jsModule == null)
                {
                    if (window[module] != null) jsModule = new window[module]();
                    if (jsModule       == null) jsModule = new window[res.Data.ModuleBase];
                }

                if (jsModule != null)
                {
                    //jsModule.options = options;
                    jsModule.params  = options.data;
                    jsModule.module  = module;
                    jsModule.res     = res;
                    jsModule.area    = options.area;
                    if (options.beforeInit != null) options.beforeInit(jsModule);
                    jsModule.init(res);
                    if (options.afterInit != null) options.afterInit(jsModule);
                }
            });
        });
    }

    Core.showPopupModule = function (module, options)
    {
        var div = $("<div>");
        if (options == null) options = {};
        options.area = div;        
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

        Core.loadModule(module, options, 2);
    }
    Core.showPopupFiles = function (options)
    {
        let popup = new Popup();
        let div = $("<div>");
        if (options == null) options = {};        

        popup.whenOptions(pOptions =>
        {
            pOptions.width   = "1200px";
            pOptions.content = div[0];
            pOptions.header  = Core.getLabel("Trình quản lý tài nguyên tệp và thư mục");
            pOptions.iconCss = "bi bi-folder";

            let fileObj = null;

            pOptions.onOpen = () =>
            {
                var fileType = options.type;
                if (fileType == null) fileType = "images";
                var host = "/";
                fileObj = new ej.filemanager.FileManager(
                {
                    ajaxSettings:
                    {
                        url        : host + 'FileManager/FileManagerHandler.ashx?type=' + fileType,
                        getImageUrl: host + 'FileManager/GetImageHandler.ashx?type='    + fileType,
                        uploadUrl  : host + 'FileManager/UploadHandler.ashx?type='      + fileType,
                        downloadUrl: host + 'FileManager/DownloadHandler.ashx?type='    + fileType
                    },
                    toolbarSettings: { items: ['NewFolder', 'Upload', 'Delete', 'Rename', 'Refresh'] }, // 'Download'
                    view: 'Details',
                    height: $(window).height() - 250,
                    locale: "vi",
                    path: localStorage.getItem('lastOpenedFolder_' + fileType) || '/',
                    fileOpen: args => 
                    {
                        var item = args.fileDetails;
                        if (!item.isFile) 
                        {
                            localStorage.setItem('lastOpenedFolder_' + fileType, item.filterPath);
                            return;
                        }
                        args.cancel = true;
                        if (options.fileSelected != null) options.fileSelected(args.fileDetails);
                        popup.hide();
                    }
                });
                fileObj.appendTo(div[0]);
            };
            pOptions.onClose = () => fileObj.destroy();
        });
        popup.show();
    }
    Core.buildEvent = function (module, event)
    {
        var typeOfEvent = typeof (event);
        switch (typeOfEvent)
        {
            case "function": return event;
            case "string": if (module[event] != null && typeof (module[event]) == "function") return module[event].bind(module); return () => { }; break;
            default: return () => { };
        }
    }

    /**
     * @param {any} area:    Vùng cần tạo button
     * @param {any} buttons: Cấu trúc buttons như sau
     * [
     *  { content: "Tên button", position: "append", cssClass: "", iconCss: "", isPrimary: true, click: ()=> { }, items: [...] }, // Nếu có buttons -> tạo SplitButton. Nếu không có thì sẽ là 1 Button bình thường
     *  { content: "Tên button", position: "append", cssClass: "", iconCss: "", isPrimary: true, click: ()=> { }, items: [...] }
     * ]
     */
    Core.buildButtons = function (module, area, buttons, onButton)
    {
        if (buttons == null || buttons.length == 0) return;
        area.addClass("button-group-fix").removeAttr("hidden");

        if (module.buttons == null) module.buttons = {};

        buttons.forEach((btn, index) =>
        {            
            if (btn.position == null || btn.position == "") btn.position = "append";
            let buttonArea = $("<button>"); area[btn.position](buttonArea);    

            if (btn.cssClass == null) btn.cssClass = "";
            if (btn.me       == null) btn.me       = true;

            if (onButton != null) onButton(btn);

            if (btn.items == null || btn.items.length == 0)
            {
                if (btn.me) btn.cssClass = btn.cssClass + " me-1";

                let button = new ej.buttons.Button(btn, buttonArea[0]);
                if (btn.click != null)
                {
                    btn.click = Core.buildEvent(module, btn.click);
                    button.element.onclick = () => btn.click({ data: btn, btn: button });
                }

                btn.button = button;
            }
            else
            {
                let splitButton  = null;
                btn.iconPosition = 'Left';
                btn.items.forEach(item => item.text = item.content);
                btn.select = args => 
                {
                    if (args.item.click != null) args.item.click = Core.buildEvent(module, args.item.click);                    
                    args.item.click({ data: btn, btn: splitButton });
                }
                btn.beforeItemRender = args =>
                {
                    if (args.item.cssClass != null) args.element.classList.add(args.item.cssClass);
                };

                if (btn.click != null) btn.click = Core.buildEvent(module, btn.click);

                splitButton = new ej.splitbuttons.SplitButton(btn, buttonArea[0]);
                module.addCsf(splitButton);

                if (btn.me) splitButton.wrapper.classList.add("me-1");

                btn.button = splitButton;
            }

            if (btn.form == null) btn.form = "buttons";

            if (module.buttons[btn.form] == null) module.buttons[btn.form] = [];
            module.buttons[btn.form].push(btn);
        });
    }
    Core.buildButtonGroups = function (module, area, buttons)
    {
        var divGroup = $("<div class='e-btn-group'>");
        area.append(divGroup);

        buttons.forEach(btn =>
        {
            let buttonArea = $("<button>"); divGroup.append(buttonArea); 
            var button = new ej.buttons.Button(btn, buttonArea[0]);
            if (btn.click != null)
            {
                btn.click = Core.buildEvent(module, btn.click);
                button.element.onclick = () => btn.click();
            }
        });
    }
    Core.buildButtonDropdown = function (module, area, buttons, icon)
    {
        let buttonArea = $("<button>"); area.append(buttonArea);
        var buttonDropdown = new ej.splitbuttons.DropDownButton({ items: buttons, iconCss: icon, select: args =>
        {
            if (args.item.click != null) args.item.click = Core.buildEvent(module, args.item.click);   
        }});
        buttonDropdown.appendTo(buttonArea[0]);
        module.addCsf(buttonDropdown);
    }

    //#region Core khởi tạo các input
    Core.buildInputHelper = function (module, area, options, tag, type)
    {
        var input = null;
        options.created = () =>
        {
            if (options.suffix)
            {
                let group = input.element.closest('.e-input-group'); // wrapper của input
                let suffix                = document.createElement('span');
                suffix.textContent        = options.suffix;
                suffix.style.paddingLeft  = '4px';
                suffix.style.paddingRight = '6px';
                suffix.style.fontWeight   = 'bold';
                suffix.style.alignSelf    = 'center';
                group.appendChild(suffix);
            }
        };

        options.eventChangeds = [];
        var doChanged = args => options.eventChangeds.forEach(event => event.call(input, args));
        options.change = args => 
        {
            if (args.isInteracted) doChanged(args);
        }

        input = new ej.inputs[type](options);

        input.appendTo(area.find(tag)[0]); area.removeAttr("hidden");
        input.getValue = () => input.value;
        input.setInputValue = value =>
        {
            if (value == null) value = "";
            input.value = value;
        };

        options.eventEnters = [];
        input.whenEnter = func =>
        {
            if (options.eventEnters.length == 0) input.element.addEventListener("keydown", e =>
            {
                if (e.key === 'Enter')
                    options.eventEnters.forEach(event => event.bind(input)());
            });
            options.eventEnters.push(func);
        };

        options.eventKeyPresses = [];        
        input.whenKeypress = func =>
        {
            if (options.eventKeyPresses.length == 0)
            {
                let t = null;
                let run = () =>
                {
                    if (t != null) clearTimeout(t);
                    t = setTimeout(() =>
                    {
                        let value = input.getValue();
                        if (input.currentValue != value)
                        {
                            options.eventKeyPresses.forEach(event => event.bind(input)());
                            input.currentValue = value;                        
                        }
                        t = null;
                    }, options.time);
                };
                if (options.time == null) options.time = 200;
                input.element.addEventListener('focus',   () => { input.currentValue = input.getValue();        });
                input.element.addEventListener('keypress', e => { if (e.keyCode == "13") return; run();         });
                input.element.addEventListener('keyup',    e => { if (e.keyCode == 8 || e.keyCode == 46) run(); });
            }
            options.eventKeyPresses.push(func);
        };
        input.whenChanged = func => options.eventChangeds.push(func);

        input.setInputValueAndChanged = value =>
        {
            input.setInputValue(value);
            doChanged();
        };

        return input;
    }

    Core.buildTextBox        = function (module, area, options) { return Core.buildInputHelper(module, area, options, "input"   , "TextBox"       ); }
    Core.buildTextArea       = function (module, area, options) { return Core.buildInputHelper(module, area, options, "textarea", "TextArea"      ); }
    Core.buildMaskedTextBox  = function (module, area, options) { return Core.buildInputHelper(module, area, options, "input"   , "MaskedTextBox" ); }
    Core.buildNumericTextBox = function (module, area, options) { return Core.buildInputHelper(module, area, options, "input"   , "NumericTextBox"); }
    Core.buildSelect         = function (module, area, options)
    {
        var input = null;

        options.options.fields    = { text: options.dataTextField, value: options.dataValueField, disabled: options.disabledField };
        options.options.animation = { enabled: false }

        // Các hàm phụ trợ
        options.buildUseDefault = items =>
        {
            if (options.remote || !options.useDefault || options.multiple) return;
            let itemDefault = {};
            itemDefault[options.dataValueField] = options.valueDefault;
            itemDefault[options.dataTextField] = options.textDefault;
            items.unshift(itemDefault);
        };
        options.buildValueDefault = () =>
        {
            if (!options.multiple)
            {
                if (options.options.value == null)
                {
                    if (options.items.length > 0)
                        options.options.value = options.items[0][options.dataValueField];
                }
                else 
                {
                    if (Array.isArray(options.options.value) && options.options.value.length > 0)
                    {
                        options.options.value = options.options.value[0];
                    }
                }
            }
        }

        options.buildUseDefault(options.items);
        options.buildValueDefault();        

        options.getCoreAjax = () =>
        {
            if (options.coreAjax != null) return options.coreAjax;

            options.coreAjax          = new CoreAjax(options.typeAction);
            options.coreAjax.assembly = options.assembly;
            options.coreAjax.userOverlay = false;
            return options.coreAjax;
        };
        options.getDataPost = () =>
        {
            let data = $.extend(true, {}, options.data);
            data.alias = options.dataAlias;
            return data;
        };        
        options.fetch = (query, skip, take, callback, fail) =>
        {
            let data   = options.getDataPost();
            data.query = query;
            data.skip  = skip;
            data.take  = take;
            options.getCoreAjax().post("Searching", { data: data, done: res => { if (callback != null) callback(res); }, fail: () => { if (fail != null) fail(); } });
        };

        options.when = {};
        if (options.multiple)
        {
            options.when.setInputValue = value =>
            {
                if (value == null || Array.isArray(value))         { input.value = value;   return; }
                if (options.valueIsNumber && Core.isNumber(value)) { input.value = [value]; return; }
                if (typeof value === "string") input.value = value.split(',').map(Number);
                input.updateDelimView()
            };
            options.when.getValue = () =>
            {                
                let value = input.value;
                if (value == null)        return "";                
                if (Array.isArray(value)) return value.join(",");
                return value;
            };
        }
        else
        {
            options.when.setInputValue = value =>
            {
                input.value = value;
                input.dataBind();
            };
            options.when.getValue = () => input.value;
        }

        if (options.remote)
        {
            options.firstLoad = true;
            let customerAdaptor = new ej.data.DataAdaptor({ processQuery: (ds, query) =>
            {
                return new Promise((resolve, reject) =>
                {
                    if (options.firstLoad)
                    {
                        options.firstLoad = false;
                        resolve({ result: options.items });
                    }
                    else
                    {
                        var keyword = query.queries[0]?.e?.value || "";
                        options.fetch(keyword, query.skip, query.take, resData =>
                        {
                            resolve({ result: resData.Data.Items });
                        },
                        () => reject(Core.getLabel("Không thể lấy được dữ liệu")));
                    }
                });
            }});
            let dataManager = new ej.data.DataManager({ adaptor: customerAdaptor });
            options.options.allowFiltering = true;
            options.options.dataSource     = dataManager;
        }
        else options.options.dataSource = options.items;

        let selects = null;

        options.getSelectsDependOn = function ()
        {
            if (selects != null) return selects;
            selects = [];
            let inputs = module.inputs[input.formName]; if (inputs == null) return selects;

            Object.keys(inputs).forEach(inputName =>
            {
                let inputInfo = inputs[inputName];
                if (inputInfo.type != "select") return;

                var optionsOfInput = inputInfo.input.getOptions();
                if (optionsOfInput.dataAjax == null || optionsOfInput.dataAjax.length == 0) return;
                if (!optionsOfInput.dataAjax.includes(options.fireField))                   return;

                selects.push(inputInfo);
            });

            return selects;
        }
        options.doChangedForFireField = () =>
        {
            if (!options.useFireChange)                                     return;
            if (options.fireField == null || options.fireField == "")       return;
            let inputs = module.inputs[input.formName]; if (inputs == null) return;
            if (input.stopFire)                                             return;
                        
            let value = input.getValue();
            options.getSelectsDependOn();
            selects.forEach(s => s.input.setDataAjax(options.fireField, value));

            let dicSelects = Enumerable.From(selects).Select((selectInfo, index) =>
            {
                let dicItem = {};
                dicItem.selectInfo = selectInfo;
                dicItem.index      = index;
                dicItem.exclude    = false;
                dicItem.fireField  = selectInfo.input.getOptions().fireField; // Xem select mà cần load lại này có fire field để reload select tiếp theo nữa không
                return dicItem;
            }).ToArray();

            Enumerable.From(dicSelects).Where(dic => dic.fireField != null && dic.fireField != "").ForEach(dic =>
            {
                Enumerable.From(dicSelects).ForEach(dic2 =>
                {
                    if (dic.index == dic2.index) return;
                    if (dic2.selectInfo.input.getOptions().dataAjax.includes(dic.fireField)) dic2.exclude = true;
                });
            });
            Enumerable.From(dicSelects).Where(dic => dic.exclude == false).ForEach(dic =>
            {
                dic.selectInfo.input.reload(() =>
                {
                    dic.selectInfo.input.fireEventChange();
                });
            });
        };
        options.doChangedForOptionKey = () =>
        {
            if (options.optionKey == null || options.optionKey == "") return;
            module.find(`.${options.optionKey}`).attr("hidden", true);
            let values = input.getValue();

            if (typeof values === "string" && values.indexOf(",")) values.split(',').forEach(value => module.find(`.${options.optionKey}-${value}`).removeAttr("hidden"));            
            else module.find(`.${options.optionKey}-${values}`).removeAttr("hidden");            
        };

        options.eventChangeds = [];
        
        options.fireEventChange = (args) =>
        {
            options.doChangedForFireField();
            options.doChangedForOptionKey();
            options.eventChangeds.forEach(event => event.call(input, args));
        };        
        options.options.change = args =>
        {
            input.hidePopup();
            setTimeout(() =>
            {
                if (args.isInteracted) options.fireEventChange(args);
                else options.doChangedForOptionKey();
            }, 0);
        };
        options.options.created = () =>
        {
            if (options.buttons == null || options.buttons.length == 0) return;

            const inputEl = input.element;

            const controlEl = inputEl.closest('.e-control-wrapper');
            // $(controlEl).addClass("select-input-has-button");

            // Tạo div bọc chung
            const flexWrap            = document.createElement('div');
            flexWrap.style.display    = 'flex';
            flexWrap.style.alignItems = 'stretch'; // mặc định là stretch rồi
            flexWrap.style.width      = '100%';
            flexWrap.classList.add("select-input-has-button");

            // Chèn wrapper vào đúng vị trí cũ
            const parent = controlEl.parentElement;
            parent.insertBefore(flexWrap, controlEl);
            flexWrap.appendChild(controlEl);

            // Format các hàm của button => chờ làm

            Core.buildButtonDropdown(module, $(flexWrap), options.buttons);
        };

        input = options.multiple ? new ej.dropdowns.MultiSelect(options.options) : new ej.dropdowns.DropDownList(options.options);

        input.appendTo(area.find("input")[0]); area.removeAttr("hidden");
        input.getValue = () => options.when.getValue();
        input.setInputValue = value =>
        {            
            options.when.setInputValue(value);            
        };
        input.reload = (callback) =>
        {
            if (options.remote)
            {
                // Xử lý nếu là data remote
                input.clear();
                if (callback != null) callback();
            }
            else
            {
                options.fetch("", 0, 0, res =>
                {
                    options.items = res.Data.Items;
                    options.buildUseDefault(options.items);
                    input.dataSource = options.items;
                    input.setInputValue(0);
                    // input.dataBind();
                    if (callback != null) callback();
                },
                () => { });
            }
        };
        input.getOptions = () => options;
        input.setDataAjax = (name, value) => options.data[name] = value;
        input.fireEventChange = () => options.fireEventChange();
        input.whenStopFire = func => { input.stopFire = true; func(); input.stopFire = false; };
        input.whenChanged  = func => options.eventChangeds.push(func);
        input.fillDataText = data =>
        {
            if (options.textField == null) return;  

            if (options.multiple)
            {
                data[options.textField] = input.text;
            }

            else options.textField.split(',').forEach(f =>
            {
                var ff = f.split('=');
                if (ff.length == 1) data[f]     = input.itemData[f];
                else                data[ff[0]] = input.itemData[ff[1]];
            });
        };
        input.setInputValueAndChanged = value =>
        {
            input.setInputValue(value);
            input.fireEventChange();
        };

        // if (options.optionKey != null && options.optionKey != "") options.doChangedForOptionKey();        
        return input;
    }
    Core.buildDatePicker     = function (module, area, options)
    {
        var input = null;

        options.eventChangeds = [];
        var doChanged = args => options.eventChangeds.forEach(event => event.call(input, args));
        options.change = args => { if (args.isInteracted) doChanged(args); };

        input = options.enableTimePicker ? new ej.calendars.DateTimePicker(options) : new ej.calendars.DatePicker(options);
        input.appendTo(area.find("input")[0]); area.removeAttr("hidden");
        input.getValue = () =>
        {
            var value = input.value;
            if (value == null) return "";
            if (options.getEndDate) value.setHours(23, 59, 59, 999);            
            return input.globalize.formatDate(value, { type: 'date', format: input.format || 'short' });
        };
        input.setInputValue = value => { input.value = value; input.dataBind(); };
        input.whenChanged = func => options.eventChangeds.push(func);
        input.setInputValueAndChanged = value => { input.setInputValue(value); doChanged(); };
        return input;
    }

    Core.buildCheckboxHelper = function (module, area, options, type)
    {
        var input = null;

        options.eventChangeds = [];
        var doChanged = args => options.eventChangeds.forEach(event => event.call(input, args));
        options.change = args =>
        {
            //debugger;
            //if (args.isInteracted)
                doChanged(args);
        };

        input = new ej.buttons[type](options);
        input.appendTo(area.find("input")[0]); area.removeAttr("hidden");
        input.getValue = () => input.checked;
        input.setInputValue = checked => input.checked = checked;
        input.whenChanged = func => options.eventChangeds.push(func);
        input.setInputValueAndChanged = value => { input.setInputValue(value); doChanged(); };
        return input;
    }
    Core.buildCheckbox       = function (module, area, options) { return Core.buildCheckboxHelper(module, area, options, "CheckBox");    }
    Core.buildRadio          = function (module, area, options) { return Core.buildCheckboxHelper(module, area, options, "RadioButton"); }

    Core.buildColorPicker    = function (module, area, options)
    {
        var input = null;

        options.eventChangeds = [];
        var doChanged = args => options.eventChangeds.forEach(event => event.bind(input)(args));
        options.change = args => { if (args.isInteracted) doChanged(args); };

        input = new ej.inputs.ColorPicker(options, area.find("input")[0]); area.removeAttr("hidden");
        input.getValue = () => input.value;
        input.setInputValue = value => input.value = value;
        input.whenChanged = func => options.eventChangeds.push(func);
        input.setInputValueAndChanged = value => { input.setInputValue(value); doChanged(); };
        return input;
    }
    Core.buildCodeInput      = function (module, area, options)
    {
        let input = null;
        options.created = () =>
        {
            if (options.id != 0) return;

            let group = input.element.closest('.e-input-group');
            let div = document.createElement('div');
            div.style.paddingLeft = '4px';
            div.style.fontWeight = 'bold';
            div.style.alignSelf = 'center';
            div.classList.add("area-button-code-input");
            group.appendChild(div);

            let button = document.createElement('button'); div.appendChild(button);
            button = new ej.buttons.Button({ content: "", iconCss: "bi bi-arrow-repeat" }, button);
            button.element.onclick = () => input.getNewCode();
        };

        input = new ej.inputs.TextBox(options);
        input.appendTo(area.find("input")[0]); area.removeAttr("hidden");
        input.getValue = () => input.value;
        input.setInputValue = value => input.value = value;
        input.getNewCode = () =>
        {
            if (input.coreAjax == null)
            {
                input.coreAjax          = new CoreAjax("SControls.CodeInputHelper");
                input.coreAjax.assembly = "Core.Sites.Libraries";
            }
            input.coreAjax.post2("GetCode", { data: { companyId: options.companyId, type: options.objectType }, done: res => input.setInputValue(res.Data.Code) });
        };

        module.whenEndInit(() =>
        {
            var value = input.getValue();
            if (value == null || value == "") input.getNewCode();
        });

        return input;
    }
    Core.buildImageInput     = function (module, area, options)
    {
        let input = {}; area.removeAttr("hidden");
        let divImages = null;
        let ul        = null;

        options.firstLoadDone = false;

        options.buildListImage = () =>
        {
            if (!options.firstLoadDone) return;

            area.find(".form-images").remove();

            if (ul)        ul.empty();
            if (divImages) divImages.empty();
            divImages = $("<div class='form-images'></div>");
            ul        = $("<ul class='fancybox-images'></ul>");

            let paths = input.getValue(); if (paths == null) paths = ""; paths = paths.split(',');
            paths.forEach(function (file)
            {                
                let needButtonDelete = true;
                if (file == '') { file = "/Web/Resources/Images/noimage.png"; needButtonDelete = false; }
                if (needButtonDelete && options.templateBtnDelete == null) options.templateBtnDelete = `<i class='bi bi-x-circle del-icon' style='color:white' title='${Core.getLabel("Xóa")}'></i>`;
                let liEl = `<li data-src='${file}' data-${needButtonDelete ? 'fancybox': 'cmd-browse' }='gallery-${options.name}'  style='width:${options.width}px; height:${options.height}px; background-image:url("${file}"); border:solid 1px #cecece'>${!needButtonDelete ? "" : options.templateBtnDelete}</li>`;
                ul.append(liEl);
            });
            divImages.append(ul);
            area.append(divImages);

            if (options.enabled == false) return;

            area.find(".del-icon").on("click", e =>
            {
                let delEl   = $(e.currentTarget).parent("li[data-src]");
                let delPath = delEl.attr("data-src");
                    
                let pathItems = input.getValue().split(',');
                let delIndex  = pathItems.indexOf(delPath);
                if (delIndex > -1) { pathItems.splice(delIndex, 1); input.value = pathItems.join(); }
                delEl.remove();
                options.buildListImage();
            });
            area.find("[data-cmd-browse]").click(() =>
            {
                Core.showPopupFiles({
                    fileSelected: data =>
                    {
                        let filePath = data.virtualPath + data.filterPath.replaceAll("\\", "/") + data.name;
                        input.setInputValue(filePath);
                    }
                });
            });
        };

        input.getValue = () => input.value;
        input.setInputValue = value => { input.value = value; options.buildListImage(); };
        module.whenEndInit(() => { options.firstLoadDone = true; options.buildListImage(); });

        return input;
    }
    Core.buildFileInput      = function (module, area, options)
    {
        var input = null;
        options.created = () =>
        {
            const inputEl = input.element;

            const controlEl = inputEl.closest('.e-control-wrapper');
            // $(controlEl).addClass("select-input-has-button");

            // Tạo div bọc chung
            const flexWrap            = document.createElement('div');
            flexWrap.style.display    = 'flex';
            flexWrap.style.alignItems = 'stretch'; // mặc định là stretch rồi
            flexWrap.style.width      = '100%';
            flexWrap.classList.add("select-input-has-button");

            // Chèn wrapper vào đúng vị trí cũ
            const parent = controlEl.parentElement;
            parent.insertBefore(flexWrap, controlEl);
            flexWrap.appendChild(controlEl);

            // Format các hàm của button => chờ làm

            var openFileManager = () =>
            {
                Core.showPopupFiles({
                    type: "files",
                    fileSelected: data =>
                    {
                        let filePath = data.virtualPath + data.filterPath.replaceAll("\\", "/") + data.name;
                        input.setInputValueAndChanged(filePath);
                    }
                });
            };
            var downloadFile = () => { };
            var clearFile = () => input.setInputValueAndChanged("");

            Core.buildButtons(module, $(flexWrap),
            [
                {
                    content: "", iconCss: "bi bi-file-earmark", me: false, cssClass: Css.success, click: () => openFileManager(), items:
                    [
                        { content: "Tải tệp", iconCss: "bi bi-download", cssClass: Css.info, click: () => downloadFile() },
                        { content: "Xóa nội dung", iconCss: "bi bi-x", cssClass: Css.warning, click: () => clearFile() }
                    ]
                }
            ]);
        };

        options.eventChangeds = [];
        var doChanged = args => options.eventChangeds.forEach(event => event.call(input, args));
        options.change = args => { if (args.isInteracted) doChanged(args); };

        input = new ej.inputs["TextBox"](options);
        input.appendTo(area.find("input")[0]); area.removeAttr("hidden");
        input.getValue = () => input.value;
        input.setInputValue = value => { if (value == null) value = ""; input.value = value; };
        input.whenChanged = func => options.eventChangeds.push(func);
        input.setInputValueAndChanged = value => { input.setInputValue(value); doChanged(); };
        return input;
    }

    Core.buildRichTextEditor = function (module, area, options)
    {
        var height = options.height;
        if (height == null || height == "")
        {
            height = module["heightOf_{0}".format(options.name)];
            if (height != null)
            {
                if (typeof (height) == "function") height = height.call(module);
                options.height = height;
            }
        }

        var input = new ej.richtexteditor.RichTextEditor(options);

        input.appendTo(area.find("[data-editor=content]")[0]); area.removeAttr("hidden");
        input.getValue = () => input.value;
        input.setInputValue = value =>
        {
            if (value == null) value = "";
            input.value = value;
            input.dataBind();
        };
        return input;
    }
    //#endregion

    Core.buildTab = function (module, area, options)
    {
        if (options == null) options = { selectedItem : 0};

        let headerInPopup = options.headerToPopup && module.popup != null;
        let tabMain = null; let tabHeader = null;
        if (headerInPopup)
        {
            let tabHtmlClone = area.clone();
            tabHtmlClone.find(".e-content").attr("hidden", true);
            tabHtmlClone.find(".e-content > div").empty();

            area.find(".e-tab-header").attr("hidden", true);

            tabHeader = new ej.navigations.Tab({ selected: args => tabMain.select(args.selectedIndex) });
            tabHeader.animation.previous.effect = "None";
            tabHeader.animation.next.effect     = "None";

            let divTabHeader = $("<div style='display:flex;flex:1'>"); module.popup.getHeader().append(divTabHeader);
            tabHeader.appendTo(divTabHeader[0]);
            tabHtmlClone.removeAttr("hidden");
        }

        let onSelectedTab = args =>
        {
            if (args.previousItem != null)
            {
                var previousTab      = $(args.previousItem);
                var previousJsonData = previousTab.data("jsonData");
                if (previousJsonData.deactived != null)
                {
                    previousJsonData.deactived = Core.buildEvent(module, previousJsonData.deactived);
                    previousJsonData.deactived();
                }
            }

            var tab      = $(args.selectedItem);
            var jsonData = tab.data("jsonData");
            if (jsonData == null) 
            {
                jsonData = JSON.parse(tab.find("span[hidden]").html());
                tab.data("jsonData", jsonData);
            }

            if (jsonData.eventShow != null)
            {
                jsonData.eventShow = Core.buildEvent(module, jsonData.eventShow);
                jsonData.eventShow(tab);
            }
            else if (jsonData.module != null)
            {
                var optionsModule = { area: $(args.selectedContent), data: {} };
                if (module.res.Data.FieldKey != null)
                {
                    var entity = module.res.Data.Entity;
                    if (entity == null && module.getEntity != null) entity = module.getEntity();
                    if (entity != null) optionsModule.data[module.res.Data.FieldKey] = entity[module.res.Data.FieldKey];
                }

                if (jsonData.customerData != null) { jsonData.customerData = Core.buildEvent(module, jsonData.customerData); jsonData.customerData(optionsModule.data); }

                optionsModule.beforeInit = jsModule =>
                {
                    if (jsonData.beforeInit != null)
                    {
                        jsonData.beforeInit = Core.buildEvent(module, jsonData.beforeInit);
                        jsonData.beforeInit(jsModule);;
                    }

                    switch (jsModule.moduleType)
                    {
                        case "grid":
                            jsModule.whenExtendDataSearch(data => $.extend(data, optionsModule.data));
                            jsModule.whenExtendDataAdd   (data => $.extend(data, optionsModule.data));

                            var                                          height = jsonData.calHeight;
                            if (Core.isNumber(height))                   height = parseInt(height);
                            else if (module[jsonData.calHeight] != null) height = module[jsonData.calHeight]();                            
                            if (height > 0) jsModule.heightOfGrid = () => $(window).height() - height;
                            break;
                    }
                };
            
                if (jsonData.afterInit     != null) { jsonData.afterInit     = Core.buildEvent(module, jsonData.afterInit);     optionsModule.afterInit  = jsModule => jsonData.afterInit(jsModule);  }
                if (jsonData.canLoadModule != null) { jsonData.canLoadModule = Core.buildEvent(module, jsonData.canLoadModule); if (jsonData.canLoadModule(optionsModule.data) === false) return;     }

                Core.loadModule(jsonData.module, optionsModule, 1);
            }
            else
            {
                setTimeout(() =>
                {
                    var area = $(args.selectedContent);
                    area.find("[data-deny]").removeAttr("data-deny");
                    module.buildEjInput(area);        
                }, 10);
            }
        };

        options.selected = args => onSelectedTab(args);
        options.created = () =>
        {
            var args =
            {
                selectedIndex  : tabMain.selectedItem,
                selectedItem   : tabMain.element.querySelectorAll('.e-toolbar-item')[tabMain.selectedItem],
                selectedContent: tabMain.element.querySelectorAll('.e-content > div')[tabMain.selectedItem]
            };
            onSelectedTab(args);
        };

        options.animation = { previous: { effect: "None" }, next: { effect: "None"} };

        area.removeAttr("hidden");
        tabMain = new ej.navigations.Tab(options);
        //tabMain.animation.previous.effect = "None";
        //tabMain.animation.next.effect     = "None";
        tabMain.appendTo(area[0]);
        if (options.selectedItem >= 0)
        {
            setTimeout(() =>
            {
                tabMain.select(options.selectedItem);
                if (tabHeader != null) tabHeader.select(options.selectedItem);
            }, 0);
        }
    }
    Core.buildGrid = function (module, divGrid, options)
    {
        options.container = divGrid;
        var grid = new ej.grids.Grid(options);
        grid.module = module;
        grid.appendTo(divGrid[0]);
        return grid;
    }
    Core.buildAccordion = function (module, area, options)
    {
        var accordion = new ej.navigations.Accordion({ items: options.items });
        accordion.appendTo(area.find("[data-form=accordion-content]")[0]); area.removeAttr("hidden");
    }

    Core.callEditOfModule = function (options)
    {
        if (options        == null) return;
        if (options.module == null) return;
        options.data = {};
        options.data.Key = options.key;
        if ((options.data.Key == null || options.data.Key == 0) && options.extendDataAdd != null) options.extendDataAdd(options.data);
        Core.showPopupModule("{0}_FormEdit".format(options.module),
        {
            data: options.data, afterInit: jsModule =>
            {
                if (options.afterInit     != null) options.afterInit(jsModule);
                if (options.extendDataAdd != null) jsModule.whenExtendDataAdd(data => options.extendDataAdd(data))
            }
        });
    }

    //#region build hot 
    Core.buildHot = function (module, area, options)
    {
        if (options.name == null) return;

        var container       = area.find("[data-form=content-hot]");
        var dataOfContainer = container.data();

        var gridType = dataOfContainer.gridType;
        if (gridType == null) gridType = "GridHot";

        var grid       = new window[gridType]();
        grid.module    = module;
        grid.container = container;
        grid.options   = options;

        var dataList = dataOfContainer.dataList;
        if (dataList == null) dataList = "hotData_{0}".format(options.name);
        var data = module[dataList];
        if (data != null && typeof (data) == "function") data = data.call(module);

        if (grid.options.height == null)
        {
            grid.options.height = module["height_{0}".format(options.name)];
            if (grid.options.height != null && typeof (grid.options.height) == "function") grid.options.height = grid.options.height.call(module);
        }

        if (data == null) data = module.res.Data[dataList];
        grid.data = data;

        var eventInitOfModule = module["hotInit_{0}".format(options.name)];
        if (eventInitOfModule != null) eventInitOfModule.call(module, grid);

        area.removeAttr("hidden");
        grid.init();
        return grid;
    }
    //#endregion

    Core.buildModule = function (module, area, options)
    {
        area.removeAttr("hidden");
        var container = area.find("[data-form=content]");

        var optionLoadModule = {};

        var data = module["dataOf_{0}".format(options.name)];
        if (data != null && typeof (data) == "function") data.call(module, options.data);

        optionLoadModule.data = options.data;
        optionLoadModule.area = container;

        var beforeInit = module["beforeInit_{0}".format(options.name)];
        if (beforeInit != null && typeof (beforeInit) == "function")
            optionLoadModule.beforeInit = jsModule => beforeInit.call(module, jsModule);

        var afterInit = module["afterInit_{0}".format(options.name)];
        if (afterInit != null && typeof (afterInit) == "function")
            optionLoadModule.afterInit = jsModule => afterInit.call(module, jsModule);

        Core.loadModule(options.module, optionLoadModule);
    }
}

Core.subDate = function (date2, date1)
{
    if (date2 == null || date1 == null) return null;

    var diff = date2.getTime() - date1.getTime();

    var days = Math.floor(diff / (1000 * 60 * 60 * 24));
    diff -= days * (1000 * 60 * 60 * 24);

    var hours = Math.floor(diff / (1000 * 60 * 60));
    diff -= hours * (1000 * 60 * 60);

    var mins = Math.floor(diff / (1000 * 60));
    diff -= mins * (1000 * 60);

    var seconds = Math.floor(diff / (1000));
    diff -= seconds * (1000);

    var totalMins = days * 24 * 60 + hours * 60 + mins + seconds / 60;
    return { days: days, hours: hours, mins: mins, seconds: seconds, totalMins: totalMins };
};
Core.Timer = function (option)
{
    if (option == null) option = {};
    if (option.time == null) option.time = 500;

    var to = null;
    this.isRunning = false;

    this.setOption = function (withOption) { if (withOption != null) withOption(option); };
    
    this.start = function ()
    {
        var $this = this;

        if (this.isRunning) return;
        this.isRunning = true;
        this.onStart();
        var func = function ()
        {
            stopHelper();
            to = setTimeout(function ()
            {
                var result = option.conditionStop != null && option.conditionStop();
                if (result) { clearTimeout(to); to = null; return; };

                if (option.onTimer != null) option.onTimer();
                if ($this.isRunning === true) func();
            }, option.time);
        }
        func();
    }
    this.onStart = function () { };
    this.stop = function ()
    {
        if (this.isRunning == false) return;
        this.isRunning = false;
        stopHelper();
    };
    var stopHelper = function () { if (to != null) { clearTimeout(to); to = null; }; };
}
Core.roundNumber = function (num, scale) { return Core.roundNumberHelper(num, scale, "floor"); };
Core.roundNumberCeil = function (num, scale) { return Core.roundNumberHelper(num, scale, "ceil"); };
Core.roundNumberHelper = function (num, scale, method)
{
    if (num == null) return null;
    if (scale == null) scale = 2;

    var powScale = Math.pow(10, scale);
    var powScale_1 = Math.pow(10, (scale + 1));

    var number = Math.round(num * powScale) / powScale;
    if (num - number > 0)
    {
        var number1 = number * powScale;
        var percent = (Math[method](2 * Math.round((num - number) * powScale_1) / 10) / powScale) * powScale;
        return (number1 + percent) / powScale;
    }
    else return number;
};
Core.random = function (number)
{
    if (number == null) number = 999999;
    return parseInt(Math.random() * Math.random() * number * new Date().getMilliseconds());
};
Core.getBrowser = function ()
{
    try
    {
        // Opera 8.0+
        var isOpera = (!!window.opr && !!opr.addons) || !!window.opera || navigator.userAgent.indexOf(' OPR/') >= 0;

        // Firefox 1.0+
        var isFirefox = typeof InstallTrigger !== 'undefined';

        // Safari 3.0+ "[object HTMLElementConstructor]" 
        var isSafari = /constructor/i.test(window.HTMLElement) || (function (p) { return p.toString() === "[object SafariRemoteNotification]"; })(!window['safari'] || safari.pushNotification);

        // Internet Explorer 6-11
        var isIE = /*@cc_on!@*/false || !!document.documentMode;

        // Edge 20+
        var isEdge = !isIE && !!window.StyleMedia;

        // Chrome 1+
        var isChrome = !!window.chrome && !!window.chrome.webstore;

        // Blink engine detection
        var isBlink = (isChrome || isOpera) && !!window.CSS;

        return isOpera ? 'Opera' :
            isFirefox ? 'Firefox' :
            isSafari ? 'Safari' :
            isChrome ? 'Chrome' :
            isIE ? 'IE' :
            isEdge ? 'Edge' :
            isBlink ? 'Blink' :
            "Don't know";
    }
    catch (e)
    {
        return "Don't know";
    }
};
Core.getSessionCookie = function ()
{
    var value = $.cookie("SSDApps");
    if (value == undefined || value == null || value == "")
    {
        value = Core.random();
        $.cookie("SSDApps", value, { expires: 360 });
    }
    return value;
};
Core.getYoutubeId = function (url)
{
    var regExp = /^.*((youtu.be\/)|(v\/)|(\/u\/\w\/)|(embed\/)|(watch\?))\??v?=?([^#\&\?]*).*/;
    var match = url.match(regExp);
    return (match && match[7].length == 11) ? match[7] : false;
};
Core.showPopupPlayYoutube = function (youtubeId, title)
{
    var popup = new Popup();            
    popup.whenOptions(op =>
    {
        op.content = '<div style="overflow:hidden; text-align:center"><iframe width="560" height="315" src="https://www.youtube.com/embed/' + youtubeId + '" frameborder="0" allow="autoplay; encrypted-media" allowfullscreen></iframe></div>';
        op.header = title;
        op.iconCss = "bi bi-youtube";
    });    
    popup.show();
}
Core.downloadFile = function(fileUrl)
{
    fetch(fileUrl)
        .then(response => response.blob())
        .then(blob => {
            const link = document.createElement('a');
            link.href = window.URL.createObjectURL(blob);

            // Extract the file name from the URL
            const fileName = fileUrl.split('/').pop();
            link.download = fileName;

            // Triggers the download
            link.click();

            // Clean up the created object URL
            window.URL.revokeObjectURL(link.href);
        })
        .catch(error => { Core.notifyError('Error downloading file: {0}'.format(errpr)); });
};
ej.base.L10n.load({
    'vi':
    {
        'grid':
        {
            'EmptyRecord': Core.getLabel('Không có dữ liệu'),
            'Item': Core.getLabel('dòng'),
            'Items': Core.getLabel('dòng'),
            'Page': Core.getLabel('Trang'),
            'Of': Core.getLabel('trên'),
            'PageSize': Core.getLabel('Số dòng / trang')
        },
        'pager':
        {
            'currentPageInfo': Core.getLabel('{0}/{1} - Tổng {2} dòng'),
            'totalItemsInfo': Core.getLabel('({0} dòng)'),
            'firstPageTooltip': Core.getLabel('Trang đầu'),
            'lastPageTooltip': Core.getLabel('Trang cuối'),
            'nextPageTooltip': Core.getLabel('Trang sau'),
            'previousPageTooltip': Core.getLabel('Trang trước'),
            'pagerDropDown': Core.getLabel('Số dòng / trang'),
            'pagerAllDropDown': Core.getLabel('Tất cả dòng')
        },
        'datepicker':
        {
            'placeholder': 'dd/MM/yyyy',
            'today': Core.getLabel('Hôm nay')
        },
        'calendar':
        {
            today: 'Hôm nay',
            weekdays: ['CN', 'T2', 'T3', 'T4', 'T5', 'T6', 'T7'],
            months: ['Tháng 1', 'Tháng 2', 'Tháng 3', 'Tháng 4', 'Tháng 5', 'Tháng 6',
                'Tháng 7', 'Tháng 8', 'Tháng 9', 'Tháng 10', 'Tháng 11', 'Tháng 12']
        },
        'filemanager': {
            'NewFolder': 'Thư mục mới',
            'Upload': 'Tải lên',
            'Delete': 'Xóa',
            'Rename': 'Đổi tên',
            'Download': 'Tải xuống',
            'Cut': 'Cắt',
            'Copy': 'Sao chép',
            'Paste': 'Dán',
            'SortBy': 'Sắp xếp theo',
            'Refresh': 'Làm mới',
            'Item-Selection': 'item được chọn',
            'Items-Selection': 'items được chọn',
            'View': 'Xem',
            'Details': 'Chi tiết',
            'SelectAll': 'Chọn tất cả',
            'Open': 'Mở',
            'Tooltip-NewFolder': 'Thư mục mới',
            'Tooltip-Upload': 'Tải lên',
            'Tooltip-Delete': 'Xóa',
            'Tooltip-Rename': 'Đổi tên',
            'Tooltip-Download': 'Tải xuống',
            'Tooltip-Cut': 'Cắt',
            'Tooltip-Copy': 'Sao chép',
            'Tooltip-Paste': 'Dán',
            'Tooltip-SortBy': 'Sắp xếp theo',
            'Tooltip-Refresh': 'Làm mới',
            'Tooltip-Selection': 'Bỏ chọn',
            'Tooltip-View': 'Xem',
            'Tooltip-Details': 'Chi tiết',
            'Tooltip-SelectAll': 'Chọn tất cả',
            'Name': 'Tên thư mục/tệp',
            'Size': 'Kích thước',
            'DateModified': 'Ngày sửa',
            'DateCreated': 'Ngày tạo',
            'Path': 'Đường dẫn',
            'Created': 'Tạo',
            'Modified': 'Sửa',
            'Location': 'Vị trí',
            'Type': 'Loại',
            'Permission': 'Quyền',
            'Ascending': 'Tăng dần',
            'Descending': 'Giảm dần',
            'None': 'Không',
            'View-LargeIcons': 'Biểu tượng lớn',
            'View-Details': 'Chi tiết',
            'Search': 'Tìm kiếm',
            'Button-Ok': 'OK',
            'Button-Cancel': 'Hủy',
            'Button-Yes': 'Có',
            'Button-No': 'Không',
            'Button-Create': 'Tạo',
            'Button-Save': 'Lưu',
            'Header-NewFolder': 'Thư mục',
            'Content-NewFolder': 'Nhập tên thư mục',
            'Header-Rename': 'Đổi tên',
            'Content-Rename': 'Nhập tên mới',
            'Header-Rename-Confirmation': 'Xác nhận đổi tên',
            'Content-Rename-Confirmation': 'Nếu bạn thay đổi phần mở rộng tên tệp, tệp có thể không ổn định. Bạn có chắc muốn đổi không?',
            'Header-Delete': 'Xóa tệp',
            'Content-Delete': 'Bạn có chắc muốn xóa tệp này không?',
            'Header-Multiple-Delete': 'Xóa nhiều tệp',
            'Content-Multiple-Delete': 'Bạn có chắc muốn xóa {0} tệp này không?',
            'Header-Folder-Delete': 'Xóa thư mục',
            'Content-Folder-Delete': 'Bạn có chắc muốn xóa thư mục này không?',
            'Header-Duplicate': 'Tệp tồn tại',
            'Content-Duplicate': 'Đã tồn tại. Bạn có chắc muốn thay thế không?',
            'Header-Upload': 'Tải lên tệp',
            'Error': 'Lỗi',
            'Validation-Empty': 'Tên tệp hoặc thư mục không được để trống.',
            'Validation-Invalid': 'Tên {0} chứa ký tự không hợp lệ. Vui lòng dùng tên khác. Tên không được kết thúc bằng dấu chấm hoặc khoảng trắng, và không chứa bất kỳ ký tự nào sau: \\ / : * ? " < > |',
            'Validation-NewFolder-Exists': 'Một tệp hoặc thư mục có tên {0} đã tồn tại.',
            'Validation-Rename-Exists': 'Không thể đổi tên {0} thành {1}, đã tồn tại.',
            'Folder-Empty': 'Thư mục này trống.',
            'File-Upload': 'Kéo tệp vào đây để tải lên',
            'Search-Empty': 'Không có kết quả'
        }
    }
});
ej.base.setCulture('vi');