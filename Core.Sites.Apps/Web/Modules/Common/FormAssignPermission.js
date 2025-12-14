function FormAssignPermission()
{
    $.extend(this, new ModuleBase());

    this.whenPopupOptions(function (op)
    {
        op.fullscreen = true;
        op.header     = this.res.Data.Title;
        op.iconCss    = "bi bi-shield-lock";
    });

    this.whenButtons(function (buttons)
    {
        buttons.push(this.newButton("Lưu"           , "bi bi-save"        , Css.success, "doSave"    ));
        buttons.push(this.newButton("Chọn tất cả"   , "bi bi-check-square", Css.info   , "checkAll"  ));
        buttons.push(this.newButton("Bỏ chọn tất cả", "bi bi-calendar-x"  , Css.warning, "unCheckAll"));
    });

    this.doSave = function (actionData)
    {
        var pers = this.getValues();
            pers = Object.keys(this.getValues()).filter(k => pers[k]).map(k => k.split('_')[1]).join(',');
        var data = { Pers: pers };
        this.dataSave(data);
        if (actionData != null) actionData(data);
        this.post("Save", { data: data, done: () => { this.popup.hide(); } });
    }

    this.dataSave = function (data) { };

    this.checkAll    = function (       ) { this.checkHelper(true);  };
    this.unCheckAll  = function (       ) { this.checkHelper(false); };
    this.checkHelper = function (checked) { this.onInputs("main", ip => ip.input.setInputValue(checked)); };

    this.toogleChecked = function (element)
    {
        var chkNames = element.closest(".row-menu-item").find("[data-name]").map(function () { return $(this).attr("data-name"); }).get();
        var allChecked = chkNames.every(n => this.inputs.main[n].input.getValue());
        chkNames.forEach(n => this.inputs.main[n].input.setInputValue(!allChecked));
    }
}