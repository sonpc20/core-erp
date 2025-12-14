function ManageNotifycationByUser()
{
    $.extend(this, new ModuleGrid());

    this.viewNotification = function (data) { NotificationCenter.inst.show(data); };

    this.knownCell = function (args)
    {
        args.cell.innerHTML = args.data.Viewed == true ? this.res.Data.KnownText : this.res.Data.UnknownText;
        if (args.data.Known != true) args.cell.classList.add("bg-red");
    }

    this.viewedCell = function (args)
    {        
        args.cell.innerHTML = args.data.Known == true ? this.res.Data.ReadText : this.res.Data.UnreadText;        
        if (args.data.Viewed != true) args.cell.classList.add("bg-red");
    }
}