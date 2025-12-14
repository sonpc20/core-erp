function FormUpdateUser()
{
    $.extend(this, new ModuleBase());

    this.dataFillForm = function () { return this.res.Data.User; };

    this.whenPopupOptions(function (op)
    {
        op.header = this.res.Data.Title;
        op.iconCss = "bi bi-person-lock";
    });

    this.whenButtons(function (buttons)
    {
        buttons.push({
            content: this.res.Data.SaveTitle, iconCss: "bi bi-save", cssClass: Css.success, click: () =>
            {
                var data = this.getValues();
                data.UserId = this.res.Data.User.UserId;
                this.post("Save", { data: data, done: () => this.popup.hide() });
            }
        });
    });
}