function ManageCompanyConfig2_AccountConfig()
{
    $.extend(this, new FormConfigBase());

    this.whenPopupOptions(function (op)
    {
        op.width = "600px";
    });
}