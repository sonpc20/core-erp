function ManageLogActions()
{
    $.extend(this, new ModuleGrid());

    this.cellDescription = function (args)
    {
        var content = JSON.parse(args.data.Description);
        var types = JSON.parse(args.data.Types);
        if (content.tc != null) content.tc = types[content.tc];
        var html = "<div class='log-view-title' " + (content.tc == null || content.tc == "" ? "" : "data-type='" + content.tc + "'") + ">";
        html += content.Title + " <span class='name text-red'>" + content.na + "</span>";
        if (content.kc == null || content.kc == 0)
        {
            if (content.nc != null && content.nc != "")
                html += " <span class='cname text-green'>" + content.nc + "</span>";
        }
        else
            html += " <span class=\"ckey text-green\" data-o=\"" + content.kc + "\" ></span>";
        html += "<span hidden>" + content.ed + "</span>";
        html += "</div>";
        args.cell.innerHTML = html;
    }

    this.whenDataBound(function ()
    {
        FormViewLogActionDetail.build(this.area);
    });

    this.showDetail = function (data)
    {
        Core.showPopupModule("FormViewLogActionDetail", { data: { LogID: data.LogID } });
    }
}