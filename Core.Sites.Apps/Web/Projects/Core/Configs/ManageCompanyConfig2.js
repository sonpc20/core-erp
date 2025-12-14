function ManageCompanyConfig2()
{
    $.extend(this, new ManageConfigs());

    this.showFormCopy = function ()
    {
        this.showPopupModule("FormInitDataFirst", { beforeInit: jsModule => { } });
    }
}