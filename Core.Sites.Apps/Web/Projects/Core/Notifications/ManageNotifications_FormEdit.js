function ManageNotifications_FormEdit()
{
    $.extend(this, new ModuleGrid_FormEdit());

    this.whenPopupOptions(function (op)
    {
        op.width = "1200px";
    });

    this.heightOf_Content = () => $(window).height() - 285;
}