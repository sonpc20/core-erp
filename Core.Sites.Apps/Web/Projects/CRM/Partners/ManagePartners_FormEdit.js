function ManagePartners_FormEdit()
{
    $.extend(this, new ModuleGrid_FormEdit());

    this.postReloadWhenSave = true;

    this.height_gridPartnerUser = function ()
    {
        return $(window).height() - this.find(".form-top").height() - 250;
    }

    this.whenPopupOptions(function (op)
    {
        op.width = 1000;
    });
}