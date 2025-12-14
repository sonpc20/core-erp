function FormViewLogActionDetail()
{
    $.extend(this, new ModuleBase());

    this.whenPopupOptions(function (op)
    {
        op.header  = this.res.Data.Title;
        op.iconCss = "bi bi-clock-history";
        op.width   = "1200px";
    });

    this.whenInit(function ()
    {
        // Phải có hành động replace type alias -> về type chính
        var types = JSON.parse(this.res.Data.Entity.Types);
        this.find("[data-type]").each((index, ele) =>
        {
            ele = $(ele);
            ele.attr("data-type", types[ele.attr("data-type")]);
        });
        FormViewLogActionDetail.build(this.area);
    });
}

FormViewLogActionDetail.build = function (main)
{
    var ajax = new CoreAjax("Web.Projects.Core.LogActions.FormViewLogActionDetail");
    ajax.userOverlay = ajax.alertWhenFail = false;
    Enumerable.From(main.find("[data-type]")).Select(ele => $(ele).attr("data-type")).Distinct().ForEach(type =>
    {
        var areaType = main.find("[data-type='" + type + "']");
        var values = Enumerable.From(areaType.find("[data-o]")).ToString(",", ele => $(ele).attr("data-o"));

        ajax.post("GetLogField",
        {
            data: { type: type, values: values }, done: res =>
            {
                if (res.Data.Results == null) return;

                areaType.find("[data-o]").each((index, ele) =>
                {
                    ele = $(ele);
                    var ids = ele.attr("data-o").split(',');
                    var valueText = Enumerable.From(res.Data.Results).Join(ids,
                        kv => kv.Key + "",
                        id => id,
                        kv => kv).ToString(",", kv => kv.Value);
                    ele.html(valueText);
                });
            }
        });
    });
}