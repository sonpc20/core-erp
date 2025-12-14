function FormFieldTemplateCopy()
{
    $.extend(this, new ModuleBase());

    this.tagBegin = "#";
    this.tagEnd   = "#";
    this.field    = "FieldName";

    this.getHeight = function () { return $(window).height() - 105; }
}

function FormFieldTemplateCopy_Grid()
{
    $.extend(this, new GridHot());

    this.whenAfterRenderer(function (td, row, prop)
    {
        if (prop != "Copy") return;
        this.buildLinkTd(td).append('<i class="bi bi-files"></i>').click(() =>
        {
            Core.CtrlC("{1}{0}{2}".format(row[this.module.field], this.module.tagBegin, this.module.tagEnd));
        });
    });

    this.whenOptions(options =>
    {
        options.height = this.module.getHeight();
    });
}