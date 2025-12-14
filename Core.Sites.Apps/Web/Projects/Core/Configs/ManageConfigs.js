function ManageConfigs()
{
    $.extend(this, new ModuleGrid());

    this.cellInput = function (args)
    {
        if (args.data.UseOnlyPopup)
        {
            args.cell.innerHTML = `<a class='link-button'>${Core.getLabel("Click để chỉnh sửa")}</a>`;
            args.cell.querySelector("a").addEventListener("click", () => this.editConfig(args.data));
            return;
        }

        args.cell.classList.add("td-input");
        args.cell.innerHTML = args.data.InputRender;

        var td = $(args.cell).attr("data-form-input", "config");
        this.buildEjInput(td);

        var input = this.inputs.config[args.data.Key].input;
        input.setInputValue(args.data.Value)
        input.whenChanged(() =>
        {
            var dataPost = {};
            dataPost.Value = input.getValue();
            this.save(dataPost, args.data);
        });
    }

    this.editConfig = function (data)
    {
        if (data.Module != null && data.Module != "")
        {
            var dataPost = { Title: Core.getLabel("Cập nhật cấu hình {0}").format(" <b class='text-red ms-1'>{0}</b>".format(data.Description)), Value: data.Value }
            if (data.DataOfModule != null) $.extend(dataPost, data.DataOfModule);

            Core.showPopupModule(data.Module,
            {
                withPopup: popup =>
                {
                    popup.module.currentData = data;
                    popup.module.ok = value =>
                    {
                        var dataPost = {};
                        dataPost.Value = value;
                        this.save(dataPost, data, () =>
                        {
                            var input = this.inputs.config[data.Key]?.input;
                            if (input != null) input.setInputValue(dataPost.Value);
                            popup.hide();
                        });
                    };
                },
                data: dataPost
            });
            return;
        }

        var popup = new Popup();
        popup.whenOptions(options =>
        {
            options.header  = Core.getLabel("Cập nhật cấu hình {0}").format(" <b class='text-red ms-1'>{0}</b>".format(data.Description));
            options.iconCss = "bi bi-gear";
            var div         = document.createElement("div");
            div.innerHTML   = data.InputRender;
            options.content = div;
            options.buttons.push({
                click: () =>
                {
                    var dataPost = {};
                    dataPost.Value = this.inputs.configPopup[data.Key].input.getValue();
                    // if (data.DataOfModule != null) $.extend(dataPost, data.DataOfModule);

                    this.save(dataPost, data, () =>
                    {
                        this.inputs.config[data.Key].input.setInputValue(dataPost.Value);
                        popup.hide();
                    });
                },
                buttonModel: { content: Core.getLabel("Lưu"), iconCss: "bi bi-save", isPrimary: true }
            });

            div = $(div);
            div.attr("data-form-input", "configPopup");
            this.buildEjInput(div);
            this.inputs.configPopup[data.Key].input.setInputValue(data.Value);
        });

        this.onCreatePopupEditConfig(popup, data);
        popup.show();
    }

    this.onCreatePopupEditConfig = function (popup, data) { };
    this.save = function (dataPost, data, callback)
    {
        dataPost.Key = data.Alias == null || data.Alias == "" ? data.Key : data.Alias;
        dataPost.CompanyId = data.CompanyId;

        this.post2("SaveConfig", { data: { companyId: dataPost.CompanyId, key: dataPost.Key, value: dataPost.Value }, done: res =>
        {
            data.Value = res.Data.NewValue;
            if (callback != null) callback(res);
        }});
    }
}