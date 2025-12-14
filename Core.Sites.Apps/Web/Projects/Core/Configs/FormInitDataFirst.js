function FormInitDataFirst()
{
    $.extend(this, new ModuleBase());

    this.whenInit(function ()
    {
        this.rebuildProcess();
    });

    this.whenPopupOptions(function (op)
    {
        op.header  = this.res.Data.Title;
        op.iconCss = "bi bi-files";
        op.width   = "900px";
    });

    this.doCopy = function (e)
    {
        this.post2("Copy", { data: { module: e.data.dataClick.module }, done: () =>
        {
            e.btn.disabled = true; e.btn.content  = e.data.dataClick.textFalse; e.btn.cssClass = Css.warning;
            e.btn.dataBind();

            this.rebuildProcess();
        }});
    }

    this.rebuildProcess = function ()
    {        
        var buttons  = this.buttons.clone;
        var dones    = this.buttons.clone.filter(btn => btn.button.element.disabled).length;

        var pTitle   = this.find("[data-form=p-title]");
        var pPercent = this.find("[data-form=p-percent]");
        var pBar     = this.find("[data-form=p-bar]");

        if (dones == 0) pTitle.html(pTitle.attr("data-none"));
        else pTitle.html(pTitle.attr("data-text").format(dones, buttons.length));

        var percent = "{0}%".format(Core.roundNumber((dones / buttons.length) * 100));
        pPercent.html(percent);
        pBar.css("width", percent);
    }
}