function FormConfigEmail()
{
    $.extend(this, new FormConfigBase());

    this.whenPopupOptions(function (op)
    {
        op.fullscreen = true;
    });

    this.heightOf_Body = () => $(window).height() - 145;
}