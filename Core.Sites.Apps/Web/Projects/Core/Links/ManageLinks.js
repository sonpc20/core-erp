function ManageLinks()
{
    $.extend(this, new ModuleGrid());

    this.whenCellRow(function (args, colors)
    {
        if (args.data.IsSystem) colors.push({ bg: "bg-blue", title: this.res.Data.BySystemTitle });
    });

    this.cellDownload = function (args)
    {
        var path = args.data.LinkType == 1 ? args.data.ExternalLink : args.data.PathLink;
        var youtubeId = Core.getYoutubeId(path);
        if (youtubeId != false)
        {
            args.data.youtubeId = youtubeId;
            $(args.cell).find(".e-btn-icon").removeClass("bi-download").addClass("bi-youtube");
        }
        args.data.pathDownload = path;
    }

    this.download = function (data)
    {
        if (data.youtubeId) Core.showPopupPlayYoutube(data.youtubeId, data.Name);
        else                window.open(data.pathDownload, "_blank"); //Core.downloadFile(data.pathDownload);
    }

    this.heightOfGrid = function ()
    {        
        if (this.res.Data.OpenFrom == 2) return $(window).height() - 340;
        return this.heightOfGridBase();
    }

    this.whenPopupOptions(function (op)
    {
        op.header  = this.res.Data.Title;
        op.width   = "1200px";
        op.iconCss = "bi bi-files";
    });
}