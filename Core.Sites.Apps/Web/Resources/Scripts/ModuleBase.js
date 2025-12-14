function ModuleInitButton        () { this.init = function (module, area, json) {        Core.buildButtons       (module, area, json); }; };
function ModuleInitButtonGroups  () { this.init = function (module, area, json) {        Core.buildButtonGroups  (module, area, json); }; };
function ModuleInitTextbox       () { this.init = function (module, area, json) { return Core.buildTextBox       (module, area, json); }; };
function ModuleInitMaskedTextBox () { this.init = function (module, area, json) { return Core.buildMaskedTextBox (module, area, json); }; };
function ModuleInitNumericTextBox() { this.init = function (module, area, json) { return Core.buildNumericTextBox(module, area, json); }; };
function ModuleInitTextArea      () { this.init = function (module, area, json) { return Core.buildTextArea      (module, area, json); }; };
function ModuleInitCheckbox      () { this.init = function (module, area, json) { return Core.buildCheckbox      (module, area, json); }; };
function ModuleInitRadio         () { this.init = function (module, area, json) { return Core.buildRadio         (module, area, json); }; };
function ModuleInitColorPicker   () { this.init = function (module, area, json) { return Core.buildColorPicker   (module, area, json); }; };
function ModuleInitSelect        () { this.init = function (module, area, json) { return Core.buildSelect        (module, area, json); }; };
function ModuleInitDatePicker    () { this.init = function (module, area, json) { return Core.buildDatePicker    (module, area, json); }; };
function ModuleInitCodeInput     () { this.init = function (module, area, json) { return Core.buildCodeInput     (module, area, json); }; };
function ModuleInitImageInput    () { this.init = function (module, area, json) { return Core.buildImageInput    (module, area, json); }; };
function ModuleInitFileInput     () { this.init = function (module, area, json) { return Core.buildFileInput     (module, area, json); }; };
function ModuleInitRichTextEditor() { this.init = function (module, area, json) { return Core.buildRichTextEditor(module, area, json); }; };
function ModuleInitTab           () { this.init = function (module, area, json) {        Core.buildTab           (module, area, json); }; };
function ModuleInitAccordion     () { this.init = function (module, area, json) {        Core.buildAccordion     (module, area, json); }; };
function ModuleInitModule        () { this.init = function (module, area, json) {        Core.buildModule        (module, area, json); }; };

function ModuleInitGrid()
{
    this.init = function (module, area, json)
    {
        if (!(json.buttons == null || json.buttons.length == 0))
            Core.buildButtons(module, area.parents("[data-key]").find("[data-element-bar=button]"), json.buttons);

        var grid = Core.buildGrid(module, area.find("[data-form-area=grid]"), json.options);
        if (module.grids == null) module.grids = {};
        module.grids[json.name] = grid;
    }
}
function ModuleInitHot()
{
    this.init = function (module, area, json)
    {
        var hot = Core.buildHot(module, area, json);
        if (module.hots == null) module.hots = {};
        module.hots[json.name] = hot;
    }
}

var ModuleInits = {};
ModuleInits["button"        ] = new ModuleInitButton        ();
ModuleInits["button-group"  ] = new ModuleInitButtonGroups  ();
ModuleInits["textbox"       ] = new ModuleInitTextbox       ();
ModuleInits["maskedtextbox" ] = new ModuleInitMaskedTextBox ();
ModuleInits["numerictextbox"] = new ModuleInitNumericTextBox();
ModuleInits["textarea"      ] = new ModuleInitTextArea      ();
ModuleInits["checkbox"      ] = new ModuleInitCheckbox      ();
ModuleInits["radiobutton"   ] = new ModuleInitRadio         ();
ModuleInits["colorpicker"   ] = new ModuleInitColorPicker   ();
ModuleInits["select"        ] = new ModuleInitSelect        ();
ModuleInits["datepicker"    ] = new ModuleInitDatePicker    ();
ModuleInits["grid"          ] = new ModuleInitGrid          ();
ModuleInits["codeinput"     ] = new ModuleInitCodeInput     ();
ModuleInits["imageinput"    ] = new ModuleInitImageInput    ();
ModuleInits["file-input"    ] = new ModuleInitFileInput     ();
ModuleInits["richtexteditor"] = new ModuleInitRichTextEditor();
ModuleInits["tab"           ] = new ModuleInitTab           ();
ModuleInits["accordion"     ] = new ModuleInitAccordion     ();

ModuleInits["hot"           ] = new ModuleInitHot           ();
ModuleInits["module"        ] = new ModuleInitModule        ();

// Các chart

function ModuleBase()
{
    $.extend(this, new CoreAjax());

    this.moduleType = "unknown";
    this.area       = null;
    this.res        = null;

    this.inputs = {};
    /*
    this.inputs["form-search"] = {};
    this.inputs["form-search"]["Keyword"] = { type: "textbox", input: input };
    */

    this.find = function (selector) { return this.area.find(selector); };

    //#region event
    var events = {};
    this.on = function (eventName, func)
    {
        if (events[eventName] == null) events[eventName] = [];
        events[eventName].push(func);
    }
    this.fire = function (eventName, eventData)
    {
        if (events[eventName] == null) return;
        for (var i = 0; i < events[eventName].length; i++)
            events[eventName][i].call(this, eventData);
    }

    var eventOnInit = [];
    this.whenInit      = function (func) { eventOnInit.push(func); };
    this.callEventInit = function () { eventOnInit.forEach(e => e.call(this)); }

    var eventBeforeBuildInput      = [];
    this.whenBeforeBuildInput      = function (func) { eventBeforeBuildInput.push(func); };
    this.callEventBeforeBuildInput = function () { eventBeforeBuildInput.forEach(e => e.call(this)); };

    var eventEndInit      = [];
    this.whenEndInit      = function (func) { eventEndInit.push(func); };
    this.callEventEndInit = function () { eventEndInit.forEach(e => e.call(this)); };

    var eventOnEnd    = [];
    this.whenEnd      = function (func) { eventOnEnd.push(func); };
    this.callEventEnd = function (res) { eventOnEnd.forEach(e => e.call(this, res)); }

    var eventOnWhenPopupLoadModule = [];
    this.whenPopupLoadModule       = function (func) { eventOnWhenPopupLoadModule.push(func); };
    this.popupLoadModule = function ()
    {
        eventOnWhenPopupLoadModule.forEach(e => e.call(this));
        if (eventOnWhenPopupOptions.length > 0) this.popup.whenOptions(op =>
        {
            eventOnWhenPopupOptions.forEach(e => e.call(this, op));
        });
    };

    var eventOnWhenPopupOptions = [];
    this.whenPopupOptions       = function (func) { eventOnWhenPopupOptions.push(func); };
    //#endregion

    //#region cấu trúc module
    this.init = function ()
    {
        this.typeAction = this.res.Data.ModuleTypeAction;
        this.assembly   = this.res.Data.ModuleProject;
        this.callEventBeforeBuildInput();
        // this.find("[data-element]").each((i, e) => this.buildEj($(e)));
        this.buildEjInput(this.area);
        this.buildCmd(this.area);
        this.callEventInit();
        this.callEventEndInit();
        buildTourGuide.call(this);
    };
    
    var componentOfSynfusion = [];
    this.addCsf = function (csf) { componentOfSynfusion.push(csf); };

    this.whenEnd(function () { componentOfSynfusion.forEach(csf => csf.destroy()); });
    this.end = function () { this.callEventEnd(); stopIntro(); };
    //#endregion

    //#region Sự kiện cmd
    this.buildCmd = function (area)
    {
        var cmds = area.find("[data-cmd]"); if (cmds.length == 0) return;
        cmds.css("cursor", "pointer").click(e =>
        {
            var target = $(e.currentTarget);
            var cmd = target.attr("data-cmd");
            cmd = Core.buildEvent(this, cmd);
            cmd(target);
        });
    }
    //#endregion

    //#region input trong module
    this.buildEjInput = function (area)
    {
        var elements = area.find("[data-element]:not([data-deny]");
        while (elements.length > 0)
        {
            elements.each((i, e) => this.buildEj($(e)));            
            elements = area.find("[data-element]:not([data-deny]");
        }
    }
    this.buildEj = function (area)
    {        
        var typeName = area.attr("data-element");       if (typeName == null || typeName == "") return;
        var type     = ModuleInits[typeName];           if (type == null)                       return;
        var json     = area.find("div[hidden]").html(); if (json == null || json == "")         return;
            json     = JSON.parse(json);
                    
        area.removeAttr("data-element");

        var processJsons = area.attr("data-json");
        if (!(processJsons == null || processJsons == "")) 
        {
            processJsons = processJsons.split(',');
            processJsons.forEach(pj => { if (this[pj] != null) this[pj](json, area); });
        }

        var input = type.init(this, area, json);
        if (input     == null) return;
        if (json.name == null) json.name = "input_" + Core.random();

        var formName = getFormInputName(area);
        var form = this.inputs[formName];
        if (form == null) form = this.inputs[formName] = {};
        form[json.name] = { type: typeName, input: input };
        input.formName = formName;
    }
    var getFormInputName = function (area)
    {
        var parent = area.parents("[data-form-input]");
        if (parent.length == 0) return "main";

        var name = parent.attr("data-form-input");
        if (name == null || name == "") return "main";

        return name;
    }

    this.fillForm = function (form, entity)
    {
        if (form == null) form = "main";
        var inputs = this.inputs[form];
        if (inputs == null) return;
        if (entity == null) entity = {};

        Object.keys(inputs).forEach(inputName => { var ip = inputs[inputName]; ip.input.setInputValue(entity[inputName] ?? ""); });
    }
    this.getValues = function (form)
    {
        if (form == null) form = "main";
        var inputs = this.inputs[form];
        var values = {};

        Object.keys(inputs).forEach(inputName =>
        {
            var ip            = inputs[inputName];
            values[inputName] = ip.input.getValue();
            if (ip.input.fillDataText != null) ip.input.fillDataText(values);
        });

        return values;
    }
    this.onInputs = function (form, action)
    {
        if (form == null) form = "main";
        var formInputs = this.inputs[form];
        if (formInputs == null) return;
        for (const key in formInputs) action(formInputs[key], key);
    }
    this.getInput = function (name)
    {
        var forms = Object.keys(this.inputs);
        for (var form in forms)
        {
            var inputs = this.inputs[form];
            var input = inputs[name];
            if (input != null) return input;
        }
    }
    //#endregion

    //#region Popup
    this.divButtons = null;

    this.dataFillForm = function () { return this.res.Data.Entity; };

    this.whenInit(function ()
    {
        var data = this.dataFillForm();
        if (data != null) this.fillForm("main", data);
    });

    this.whenPopupLoadModule(function ()
    {
        this.divButtons = $("<div style='display:block; text-align:right'>");
        this.popup.whenOptions(options =>
        {   
            options.footerTemplate = this.divButtons[0];
            this.buildButtonAgain();
        });
    });

    var eventWhenCreateButtons = [];
    this.whenButtons = function (func) { eventWhenCreateButtons.push(func); };

    this.buildButtonAgain = function ()
    {
        this.divButtons.empty();
        this.popup.options.buttons = [];
        eventWhenCreateButtons.forEach(e => e.call(this, this.popup.options.buttons));

        this.popup.options.buttons.push({ content: Core.getLabel("Thoát"), iconCss: "bi bi-box-arrow-right", click: () => this.popup.hide() });
        Core.buildButtons(this, this.divButtons, this.popup.options.buttons, btn =>
        {
            btn.cssClass = btn.cssClass += btn.items == null || btn.items.length == 0 ? " ms-1" : " ms-0";
        });
    }

    this.newButton = function (text, icon, css, func) { return { content: text, iconCss: icon, cssClass: css, click: func }; };
    //#endregion

    //#region Guide
    var guideSteps    = null;
    var guideElements = null;
    var introJsRun    = null;
    var buildTourGuideHelper = function ()
    {
        if (guideElements.length == 0) return;
        if (guideSteps        != null) return;

        guideSteps = [];
        guideElements.each((index, ele) =>
        {
            ele           = $(ele);
            var data      = JSON.parse(ele.html());
            var step      = {};
            step.element  = ele.parent()[0];
            step.intro    = data.Content;
            step.title    = data.Text;
            step.field    = data.Field;
            step.position = data.Position;
            guideSteps.push(step);
        });
    }

    var gotoStepInfo = function (stepIndex)
    {
        stopIntro();
        introJsRun = introJs.tour(); //.setOptions({ steps: guideSteps });
        introJsRun.setOptions({ steps: guideSteps, showButtons: true, showStepNumbers: true, highlightClass: "stw-tour-guide", nextLabel: Core.getLabel("Tiếp tục"), prevLabel: Core.getLabel("Quay lại"), doneLabel: Core.getLabel("Hoàn tất") });

        if (stepIndex >= 1) introJsRun.start().then(() => introJsRun.goToStep(stepIndex));
        else introJsRun.start();
    }
    var stopIntro = function ()
    {
        if (introJsRun != null) introJsRun.exit();
    }

    //#region Build Tour Guide
    var buildTourGuide = function ()
    {
        guideElements = this.find("[data-guide]");
        if (guideElements.length == 0) return;

        this.find("label[data-for-guide]").css("cursor", "help").click(e =>
        {
            var currentElement = $(e.currentTarget);
            var field = currentElement.attr("data-for-guide");
            buildTourGuideHelper.call(this);

            var stepIndex = guideSteps.findIndex(s => s.field == field);
            gotoStepInfo(stepIndex + 1);
        });

        if (this.popup != null)
        {
            var headerOfPopup = this.popup.getHeader();
            var buttonHelper = $("<button class='e-dlg-closeicon-btn e-control e-btn e-lib e-flat e-icon-btn p-0' style='top: -1px'>");
            buttonHelper.insertBefore(headerOfPopup);
            buttonHelper.append("<i class='bi bi-question-circle'></i>");
            buttonHelper.click(e =>
            {
                buildTourGuideHelper.call(this);
                gotoStepInfo(0);
            });

            buttonHelper = buttonHelper[0];
            let tooltip;
            const handler = () =>
            {
                if (!tooltip)
                {
                    tooltip = new ej.popups.Tooltip({ content: Core.getLabel("Trợ giúp"), opensOn: 'Hover', position: 'TopCenter', windowCollision: true, beforeOpen: (args) => args.element.style.zIndex = 99999 });
                    tooltip.appendTo(buttonHelper);
                }
                buttonHelper.removeEventListener("mouseenter", handler);
            };
            buttonHelper.addEventListener("mouseenter", handler);
        }
    }
    //#endregion
    //#endregion

    //#region Các phương thức trợ giúp
    this.showPopupModule = function (module, options) { Core.showPopupModule(module, options); };
    //#endregion

    this.addData = function (data, nameOfRes, onRow)
    {
        var dataRes = this.res.Data[nameOfRes];
        if (dataRes == null) return;
        Core.addExtendData(data, dataRes, nameOfRes, onRow);
    }

    this.reloadModule = function (data)
    {
        var options = { area: this.area, jsModule: this, data: data };
        options.checkOk = () => { this.end(); };
        Core.loadModule(this.res.Data.NameOfModule, options, this.res.Data.OpenFrom);
    }
}