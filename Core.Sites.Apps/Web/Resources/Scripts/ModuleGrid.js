/*
    createdCell: func(args);
    extendDataAdd
*/
function ModuleGrid()
{
    $.extend(this, new ModuleBase());

    this.moduleType = "grid";

    var formSearchExtend = null;    

    this.whenBeforeBuildInput(function ()
    {
        formSearchExtend = this.find("[data-form=search-extend]");
        formSearchExtend.find("[data-form=content-input-more]").append(this.find("[data-form-input=toolbar-search]").find("[data-search-more=true]"));
    });

    this.whenInit(function ()
    {
        this.onInputs("toolbar-search", inputInfo =>
        {
            switch (inputInfo.type)
            {
                case "textbox":
                case "maskedtextbox":
                case "numerictextbox": inputInfo.input.whenEnter(() => this.search()); break;

                case "checkbox":
                case "radiobutton":
                case "datepicker": inputInfo.input.whenChanged(() => this.search()); break;
                case "select":                    
                    inputInfo.input.whenChanged(() =>
                    {
                        // Cần phải kiểm tra input select này có input phụ thuộc hay không
                        // nếu không có thì mới thực hiện search
                        if (inputInfo.input.getOptions().getSelectsDependOn().length == 0) this.search();
                    });
                    break;
            }
        });
    });

    //#region Setting của lưới
    this.setting = null;
    this.gridOptions = function (setting, area)
    {
        this.setting = setting;

             if (setting.target == "OfModule") setting.target = this;
        else if (this[setting.target] != null) setting.target = this[jOptions.target]();
        setting.options.rowHeight   = 28;
        setting.options.height      = setting.target.heightOfGrid();
        
        setting.options.primaryKey  = this.res.Data.FieldKey;
        //setting.options.allowTextWrap = true;
        //setting.options.textWrapSettings = { wrapMode: 'Content' };

        if (setting.target.getDataSource != null) setting.options.dataSource = setting.target.getDataSource(setting);
        if (setting.target.getQuery      != null) setting.options.query      = setting.target.getQuery(setting);

        setting.options.columns.filter(c => c.commands != null).forEach(c => c.commands.forEach(cmd =>
        {
            cmd.buttonOption.created = function()
            {   
                this.element.setAttribute("title", cmd.buttonOption.text == null ? "" : cmd.buttonOption.text);
            };
        }));
        setting.options.columns.push({ field: this.res.Data.FieldKey, isPrimaryKey: true, visible: false });

        var column0 = setting.options.columns.filter(c => c.visible !== false && (c.width == null || c.width == 0));
        if (column0.length > 0)
        {
            var totalWidth = Enumerable.From(setting.options.columns).Where(c => c.width > 0).Sum(c => c.width);
            var widthAuto = (area[0].clientWidth - totalWidth - 100) / column0.length;
            column0.forEach(c => c.width = widthAuto);
        }
        setting.options.queryCellInfo = args =>
        {
            if (args.column.sclick != null)
            {
                var click = Core.buildEvent(this, args.column.sclick);
                args.cell.classList.add("link-button");
                args.cell.addEventListener('click', () => { click(args.data); });
            }
            if (args.column.createdCell != null)
            {
                var createdCell = Core.buildEvent(this, args.column.createdCell);
                createdCell(args);
            }

            if (args.column.commands)
            {
                let buttons = args.cell.querySelectorAll("button");
                args.column.commands.forEach((cmd, cmdIdx) =>
                {
                    if (!(cmd.iconTrue && cmd.iconFalse && cmd.textTrue && cmd.textFalse && cmd.fieldData)) return;
                    let button   = buttons[cmdIdx];
                    let iconSpan = button.querySelector("span.e-btn-icon");
                    if (args.data[cmd.fieldData] === false) iconSpan.setAttribute("class", "e-btn-icon " + cmd.iconFalse);
                    button.setAttribute("title", args.data[cmd.fieldData] === false ? cmd.textFalse : cmd.textTrue);
                });
            }
        };
        setting.options.commandClick = args =>
        {
            let cmd = args.commandColumn;
            if (cmd.click == null) return;
            var click = Core.buildEvent(this, cmd.click);
            if (cmd.confirm === true)
            {
                var msg = cmd.confirmMsg
                if (msg == null)
                {
                    if (!(cmd.iconTrue && cmd.iconFalse && cmd.textTrue && cmd.textFalse && cmd.fieldData))
                    {
                        msg = Core.getLabel("Bạn chắc chắn muốn <b>{0}</b> {1} <b>{2}</b>?").format(cmd.buttonOption.text, this.res.Data.TableInfo.Name, args.rowData[setting.fieldTitle]);
                    }
                    else 
                    {
                        msg = Core.getLabel("Bạn chắc chắn muốn <b>{0}</b> {1} <b>{2}</b>?").format(args.rowData[cmd.fieldData] === false ? cmd.textFalse : cmd.textTrue, this.res.Data.TableInfo.Name, args.rowData[setting.fieldTitle]);
                    }
                }
                Core.confirm({ content: msg, ok: () => { click(args.rowData, cmd); } });
            }
            else click(args.rowData, cmd);
        };
        setting.options.beforeExcelExport = args =>
        {
            var grid        = this.grids[setting.name];
            args.dataSource = grid.dataSource;
            args.query      = (grid.query || new ej.data.Query()).clone().take(grid.pageSettings.totalRecordsCount);
        };
        setting.options.beforePdfExport = args =>
        {
            var grid        = this.grids[setting.name];
            args.dataSource = setting.target.getDataSource(setting);
            args.query      = setting.target.getQuery(setting).take(grid.pageSettings.totalRecordsCount);
        };
        setting.options.dataBound = () =>
        {
            this.buildEjInput(area);
            this.callEventDataBound();
        };
        setting.options.headerCellInfo = args => args.node.classList.add("bg-gray");

        this.callEventOptionsOfGrid(setting);
    }

    this.heightOfGridBase = function () { return $(window).height() - (this.setting.options.allowPaging ? 172 : 130); };
    this.heightOfGrid = function () { return this.heightOfGridBase(); };
    this.getDataSource = function (setting) { return new ej.data.DataManager({ url: "/Services/Ajax.aspx?_n=" + this.assembly + "&_o=" + this.typeAction + "&_m=LoadData", adaptor: new ModuleGridAdaptor(), crossDomain: false }); };
    //#endregion
    //#region event
    var eventExtendDataSearch      = [];
    this.whenExtendDataSearch      = function (func) { eventExtendDataSearch.push(func); }
    this.callEventExtendDataSearch = function (data) { eventExtendDataSearch.forEach(e => e.call(this, data)); };

    var eventOptionsOfGrid      = [];
    this.whenOptions            = function (func)    { eventOptionsOfGrid.push(func); };
    this.callEventOptionsOfGrid = function (options) { eventOptionsOfGrid.forEach(e => e.call(this, options)); }

    var eventExtendDataAdd      = []
    this.whenExtendDataAdd      = function (func) { eventExtendDataAdd.push(func); };
    this.callEventExtendDataAdd = function (data) { eventExtendDataAdd.forEach(e => e.call(this, data)); };

    var eventDataBound      = [];
    this.whenDataBound      = function (func) { eventDataBound.push(func); };
    this.callEventDataBound = function () { eventDataBound.forEach(e => e.call(this)); }
    //#endregion

    this.getQuery = function (setting)
    {
        var data = {}; 
        this.onInputs("toolbar-search", (inputInfo, key) => data[key] = inputInfo.input.getValue());
        this.callEventExtendDataSearch(data);

        const query = new ej.data.Query();
        for (const key in data) query.addParams(key, data[key]);
        return query;
    }
    this.search = function (remainCurrentPage = false)
    {
        var grid                      = this.grids[this.setting.name];
        var currentPage               = remainCurrentPage ? grid.pageSettings.currentPage : 1;
        grid.query                    = this.getQuery(this.setting);
        grid.pageSettings.currentPage = currentPage;
    }

    //#region Các phương thức thao tác với bản ghi
    this.addNew = function () { this.edit({}); };
    this.edit = function (data)
    {
        Core.callEditOfModule({
            module   : this.module, 
            key      : data[this.res.Data.FieldKey],
            afterInit: jsModule => jsModule.whenAfterSave(resSave =>
            {                
                if (data[this.res.Data.FieldKey] > 0) 
                {
                    resSave.Data.Entity.Row               = data.Row;
                    resSave.Data.Entity.CreatedByUserName = data.CreatedByUserName;
                    this.updateRow(resSave.Data.Entity);
                }
                else this.search();
            }),
            extendDataAdd: data => this.callEventExtendDataAdd(data)
        });
    };
    this.updateRow = function (row)
    {
        var grid = this.grids[this.setting.name];
        grid.setRowData(row[this.res.Data.FieldKey], row);
    }
    this.delete = function (data)
    {
        this.post2("Delete", { data: { key: data[this.res.Data.FieldKey] }, done: () => this.search(true) });
    };
    this.exportExcel = function ()
    {
        var grid = this.grids[this.setting.name];
        grid.excelExport();
    };
    this.exportPdf = function ()
    {
        Core.notifyInfo("Chức năng đang được hoàn thiện");
        return;
        var grid = this.grids[this.setting.name]; grid.pdfExport({ exportType: 'AllPages' });
    };
    this.updateBit = function (data, cmd)
    {   
        this.post2("UpdateBit",
        {
            data: { key: data[this.res.Data.FieldKey], field: cmd.fieldData, value: !data[cmd.fieldData] },
            done: () =>
            {
                data[cmd.fieldData] = !data[cmd.fieldData];
                this.updateRow(data);
                var msg = Core.getLabel("<b>{0}</b> {1} <b>{2}</b> thành công").format(data[cmd.fieldData] ? cmd.textFalse : cmd.textTrue, this.res.Data.TableInfo.Name, data[this.setting.fieldTitle]);
                Core.notifySuccess(msg);
            }
        });
    }
    //#endregion

    this.showSearchMore = function ()
    {
        var hiddening = formSearchExtend.is("[hidden]");
        if (hiddening) 
        {
            formSearchExtend.removeAttr("hidden");
            formSearchExtend.isOpen = true;

            setTimeout(() =>
            {
                $(document).on('click.formSearchOutside', e =>
                {
                    if (!formSearchExtend.is(e.target) && formSearchExtend.has(e.target).length === 0)
                    {
                        formSearchExtend.attr('hidden', '');
                        formSearchExtend.isOpen = false;
                        $(document).off('click.formSearchOutside');
                    }
                });
            }, 0);
        }
        else
        {
            formSearchExtend.attr("hidden", "");
            if (formSearchExtend.isOpen) $(document).off('click.formSearchOutside');
        }
    }

    //#region cột cellRow có màu trạng thái
    var eventCellRow     = [];
    this.whenCellRow     = function (func) { eventCellRow.push(func); };
    this.callEventCellRow = function (args, colors) { eventCellRow.forEach(e => e.call(this, args, colors)); };
    this.cellRow = function (args)
    {
        var colors = [];
        this.callEventCellRow(args, colors);
        if (colors.length > 0) this.buildTdColor(args, colors);
    }

    this.buildTdColor = function (args, colors)
    {
        const element = args.cell;
        element.classList.add("row-status");

        const divStatus     = document.createElement("div");
        divStatus.className = "progress progress-xs";
        element.innerHTML   = "";
        element.appendChild(divStatus);

        for (let i = 0; i < colors.length; i++)
        {
            const color = colors[i];
            if (!color.bg) continue;

            if (color.title != null)
            {
                if (color.translate == null) color.translate = false;
                if (color.translate) color.title = Core.getLabel(color.title);
            }

            const divBar = document.createElement("div");
            divBar.classList.add("progress-bar");
            divBar.setAttribute("title", color.title);
            divBar.style.width = (100 / colors.length) + "%";

            if (color.bg.indexOf("#") >= 0 || color.bg.indexOf("rgb") >= 0) divBar.style.backgroundColor = color.bg;            
            else                                                            divBar.classList.add(color.bg);            

            divStatus.appendChild(divBar);
        }

        const value = args.data[args.column.field];
        if (value != null && value !== "")
        {
            const labelValue = document.createElement("div");
            labelValue.style.position  = "absolute";
            labelValue.style.top       = "49%";
            labelValue.style.left      = "0px";
            labelValue.style.right     = "0px";
            labelValue.style.textAlign = "center";
            labelValue.innerHTML       = value;

            divStatus.appendChild(labelValue);
            if (colors.length > 0)  labelValue.style.color = "white";
        }

        let tooltip;
        const handler = () =>
        {
            if (!tooltip)
            {
                const divTooltip = document.createElement("div");

                for (let i = 0; i < colors.length; i++)
                {
                    const color = colors[i];
                    if (!color.bg) continue;

                    const div = document.createElement("div");
                    div.style.overflow  = "hidden";
                    div.style.textAlign = "center";
                    div.innerText       = color.title;

                    if (color.bg.indexOf("#") >= 0 || color.bg.indexOf("rgb") >= 0) div.style.color = color.bg;
                    else                                                            div.classList.add(color.bg.replace("bg-", "text-"));

                    divTooltip.appendChild(div);
                }

                tooltip = new ej.popups.Tooltip({content: divTooltip, opensOn: 'Hover', position: 'TopCenter', windowCollision: true, beforeOpen: (args) => args.element.style.zIndex = 99999 });
                tooltip.appendTo(element);
            }
            element.removeEventListener("mouseenter", handler);
        };

        element.addEventListener("mouseenter", handler);
    };
    //#endregion
}
function ModuleGridAdaptor()
{
    $.extend(this, new ej.data.UrlAdaptor());

    this.processResponse = function (res, ds, query, xhr, request, changes)
    {
        return { result: res.Data.List, count: res.Data.Summary.Total };
    };
}