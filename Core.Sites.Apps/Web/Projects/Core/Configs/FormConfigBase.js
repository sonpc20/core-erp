function FormConfigBase()
{
    $.extend(this, new ModuleBase());

    this.whenPopupOptions(function (op)
    {
        op.header  = this.res.Data.Title;
        op.iconCss = "bi bi-gear";
    });

    this.whenButtons(function (buttons)
    {
        buttons.push({ content: "Lưu", iconCss: "bi bi-save", cssClass: Css.primary, click: () => this.save() });
    });

    this.save = function ()
    {
        var data = this.getValues("main");
        var value = JSON.stringify(data);

        if (this.res.Data.NeedValidate) this.post2("Validate", { data: { key: this.currentData.Key, value: value, companyId: this.currentData.CompanyId }, done: () => this.ok(value) });
        else this.ok(value);
    };

    this.ok = function (value) { };
}