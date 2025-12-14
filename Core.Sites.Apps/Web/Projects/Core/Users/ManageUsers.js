function ManageUsers()
{
    $.extend(this, new ModuleGrid());

    this.whenCellRow(function (args, colors)
    {
        if (args.data.IsAdmin) colors.push({ bg: "bg-blue"  , title: this.res.Data.TitleAdmin });
        if (args.data.IsUser ) colors.push({ bg: "bg-olive" , title: this.res.Data.TitleIsUser });
        if (args.data.IsBoss ) colors.push({ bg: "bg-yellow", title: this.res.Data.TitleIsBoss });
        if (args.data.IsLock ) colors.push({ bg: "bg-red"   , title: this.res.Data.TitleIsLock });
    });

    this.resetLogin = function (data)
    {
        this.post2("ResetLogin", { data: { userId: data.UserId } });
    }
}