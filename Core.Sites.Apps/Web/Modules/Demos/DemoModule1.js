function DemoModule1()
{
    $.extend(this, new ModuleBase());

    this.whenInit(function ()
    {
        Core.buildButtons(this, this.find("[data-form=button]"),
        [
            { content: "Demo Button", dataClick: { p1: "", p2: "" }, iconCss: "ri ri-shopping-bag-2-line", isPrimary: true, click: () => this.showTestPopup() },
            { content: "Hello", iconCss: "ri ri-shopping-bag-2-line", isPrimary: true, click: () => this.hello() },
            {
                content: "Button Group Test bật một Popup Module", iconCss: "ri ri-shopping-bag-2-line", cssClass: Css.success, click: () => this.showTestModulePopup(), items:
                [
                    { content: "Button 1", iconCss: "ri ri-shopping-bag-2-line", cssClass: Css.info, click: () => Core.notifyError({ content: "A Sơn thông báo" }) },
                    { content: "Button 2", iconCss: "ri ri-shopping-bag-2-line", cssClass: Css.warning, click: () => Core.notifyError({ content: "A Sơn thông báo" }) }
                ]
            }
        ]);

        Core.buildButtonGroups(this, this.area, [{ iconCss: 'bg-icons e-btngrp-watch', content: "Tìm kiếm", click: () => Core.notifyError({ content: "A Sơn thông báo" }) }, { iconCss: 'bg-icons e-btngrp-star' }]);
    });

    this.hello = function ()
    {
        this.post("HelloWord", {
            data: { FullName: "Sơn" }, done: res =>
            {
                // Thực hiện callback
            }
        });
    }

    this.tab1_Shown = function (tab)
    {

    }

    this.showTestPopup = function ()
    {
        var popup = new Popup();
        popup.whenOptions(options =>
        {
            options.header = 'Xin chào';
            options.iconCss = "ri ri-shopping-bag-2-line";
            options.content = $("<div>Tới với thế giới của a Sơn</div>")[0];            
            options.buttons =
            [
                { buttonModel: { content: Core.getLabel('Đồng ý'), isPrimary: true, iconCss: "bi bi-check-circle" } }
            ];
        });
        popup.show();
    }

    this.showTestModulePopup = function ()
    {
        Core.showPopupModule("DemoModule1", {
            data: {}, withPopup: popup =>
            {
                // popup.module: Module đang gọi. trong trường hợp này là DemoModule1
            }
        });
    }

    this.whenPopupOptions(function (op)
    {
        op.header = "Thế giới của a Sơn";
        op.iconCss = "ri ri-shopping-bag-2-line";
        op.width = 1000;
    });
}