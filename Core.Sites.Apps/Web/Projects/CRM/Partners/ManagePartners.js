function ManagePartners()
{
    $.extend(this, new ModuleGrid());

    this.whenCellRow(function (args, colors)
    {
        if (args.data.IsCustomer) colors.push({ bg: "bg-blue", title: this.res.Data.TitleIsCustomer });
        if (args.data.IsSupplier) colors.push({ bg: "bg-olive", title: this.res.Data.TitleIsSupplier });
    });
}