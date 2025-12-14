function FormGotoUser()
{
    $.extend(this, new ModuleBase());

    this.whenPopupOptions(function (op)
    {
        op.header = this.res.Data.Title;
        op.iconCss = "bi bi-box-arrow-in-right";
    });

    this.whenButtons(function (buttons)
    {
        buttons.push({ content: this.res.Data.LoginTitle, iconCss: "bi bi-box-arrow-in-right", cssClass: Css.success, click: () => this.post("Goto", { data: this.getValues(), done: res => this.reload(res) }) });

        if (!this.res.Data.InOtherUser) return;
        buttons.push({ content: this.res.Data.LogoutTitle, iconCss: "bi bi-box-arrow-left", cssClass: Css.info, click: () => this.post("UnGoto", { done: res => this.reload(res) }) });
    });

    this.reload = function (res) { setTimeout(function () { window.location.href = res.Data.UrlHome; }, 100); };
}