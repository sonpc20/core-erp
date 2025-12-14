function FormLogin()
{
    $.extend(this, new ModuleBase());

    this.whenPopupOptions(function (op)
    {
        op.header  = this.res.Data.Title;
        op.iconCss = "bi bi-lock";
    });

    this.whenButtons(function (buttons)
    {
        buttons.push({ content: this.res.Data.ButtonTitle, iconCss: "bi bi-box-arrow-in-right", cssClass: Css.success, click: () => this.relogin() });
    });

    this.relogin = function ()
    {
        var data       = this.getValues();
        data.SessionId = App.sessionId;
        this.post2("Login",
        {
            data: { option: data }, done: resData =>
            {
                if (resData.Data.sessionId != null && resData.Data.sessionId != "") App.sessionId = resData.Data.sessionId;
                this.popup.hide();
            }
        });
    }
}