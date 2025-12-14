function ManagePartnerSources()
{
    $.extend(this, new ModuleGrid());

    this.whenCellRow(function (args, colors)
    {
        colors.push({ bg: args.data.BgColor, title: args.data.PartnerSourceName });
    });
}