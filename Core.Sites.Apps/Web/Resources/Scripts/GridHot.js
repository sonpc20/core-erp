function GridHot()
{
    $.extend(this, new GridHot_Inputs());

    //#region Các thuộc tính trực tiếp của grid
    this.data            = null; //data;
    this.container       = null; //container;
                         
    this.name            = Core.getLabel("dòng");
    this.fieldKey        = "";
                         
    var containerStyle   = "";
    var containerCss     = "";
                         
    this.options         = null;
    this.hot             = null;
    //#endregion

    this.classTextCenter = "htCenter htMiddle";
    this.classTextRight  = "text-right";
    this.dicColumns      = {};

    //#region Khai báo các sự kiện
    var eventInit      = [];
    this.whenInit      = function (func) { eventInit.push(func); };
    this.callEventInit = function () { eventInit.forEach(e => e.call(this)); }

    var eventOptions          = [];
    this.whenOptions          = function (func) { eventOptions.push(func); }
    this.callEventWhenOptions = function (options) { eventOptions.forEach(e => e.call(this, options)); }

    var eventBuildColumns      = [];
    this.whenBuildColumns      = function (func) { eventBuildColumns.push(func); }
    this.callEventBuildColumns = function (columns) { eventBuildColumns.forEach(e => e.call(this, columns)); }

    var eventBuildContextMenu      = [];
    this.whenBuildContextMenu      = function (func) { eventBuildContextMenu.push(func); };
    this.callEventBuildContextMenu = function (contextMenu) { eventBuildContextMenu.forEach(e => e.call(this, contextMenu)); };

    var eventAfterRender      = [];
    this.whenAfterRender      = function (func) { eventAfterRender.push(func); };
    this.callEventAfterRender = function () { eventAfterRender.forEach(e => e.call(this)); };

    var eventAfterRenderer      = [];
    this.whenAfterRenderer      = function (func) { eventAfterRenderer.push(func); };
    this.callEventAfterRenderer = function (td, rowData, prop, value, cellProperties, row, col) { eventAfterRenderer.forEach(e => e.call(this, td, rowData, prop, value, cellProperties, row, col)); };

    var eventBeforeRenderer      = [];
    this.whenBeforeRenderer      = function (func) { eventBeforeRenderer.push(func); };
    this.callEventBeforeRenderer = function (td, rowData, prop, value, cellProperties, row, col) { eventBeforeRenderer.forEach(e => e.call(this, td, rowData, prop, value, cellProperties, row, col)); };

    var eventBeforeRemoveRow      = [];
    this.whenBeforeRemoveRow      = function (func) { eventBeforeRemoveRow.push(func); };
    this.callEventBeforeRemoveRow = function (removedRowsData, index, amount, physicalRows) { eventBeforeRemoveRow.forEach(e => e.call(this, removedRowsData, index, amount, physicalRows)); };

    var eventAfterRemoveRow      = [];
    this.whenAfterRemoveRow      = function (func) { eventAfterRemoveRow.push(func); };
    this.callEventAfterRemoveRow = function (removedRowsData, index, amount, physicalRows) { eventAfterRemoveRow.forEach(e => e.call(this, removedRowsData, index, amount, physicalRows)); };

    var eventTabLastCell      = [];
    this.whenTabLastCell      = function (func) { eventTabLastCell.push(func); };
    this.callEventTabLastCell = function (evt)
    {
        if (eventTabLastCell.length == 0) return;
        const selected = this.hot.getSelected();
        if (!selected) return

        const [row, col] = selected[0];

        if (row === this.hot.countRows() - 1 && col === this.hot.countCols() - 1)
        {
            eventTabLastCell.forEach(e => e.call(this, ));
            this.hot.deselectCell();
            evt.preventDefault();
        }
    }

    var eventAfterSelection      = [];
    this.whenAfterSelection      = function (func) { eventAfterSelection.push(func); };
    this.callEventAfterSelection = function (row, col, row2, col2)
    {
        if (eventAfterSelection.length == 0) return;
        var rowData = this.getDataItems()[row];
        eventAfterSelection.forEach(e => e.call(this, rowData, row, col, row2, col2));
    };

    var eventAfterCreateRow      = [];
    this.whenAfterCreateRow      = function (func) { eventAfterCreateRow.push(func); }
    this.callEventAfterCreateRow = function (index, amount, source)
    {
        if (eventAfterCreateRow.length == 0) return;
        for (let i = index; i < index + amount; i++)
        {
            const rowData = this.hot.getSourceDataAtRow(i);
            eventAfterCreateRow.forEach(e => e.call(this, rowData, i, source));
        }
    };

    var eventFormatData      = [];
    this.whenFormatData      = function (func) { eventFormatData.push(func); }
    this.callEventFormatData = function (data) { eventFormatData.forEach(e => e.call(this, data)); }

    var eventChanged = []
    this.whenChanged = function (func) { eventChanged.push(func); }
    this.callEventChanged = function (row, columnChanged)
    {
        var needReload = false;
        eventChanged.forEach(e => needReload = e.call(this, row, columnChanged) || needReload);
        return needReload;
    }

    var eventBeforeChanged      = [];
    this.whenBeforeChanged      = function (func) { eventBeforeChanged.push(func); };
    this.callEventBeforeChanged = function (row) { eventBeforeChanged.forEach(e => e.call(this, row)); };

    var eventCopyRow      = [];
    this.whenCopyRow      = function (func) { eventCopyRow.push(func); };
    this.callEventCopyRow = function (row, rowCopy) { eventCopyRow.forEach(e => e.call(this, row, rowCopy)); }
    //#endregion
    //#region Khởi tạo và load Data
    this.init = function ()
    {
        this.callEventInit();
        // this.options = JSON.parse(this.container.parent().find("div[hidden]").html());

        if (this.options == null) this.options = [];
        if (this.options.deltaWidth == null || this.options.deltaWidth == 0) this.options.deltaWidth = 1;
                
        this.options.width = this.container.width();

        if (this.options.columns == null) this.options.columns = [];

        var columns = [];
        for (let i = 0; i < this.options.columns.length; i++)
        {
            let columnI = this.options.columns[i];
            let jcolumn = columnI.options;

            if (jcolumn.width > 0)
                jcolumn.width = "{0}px".format(jcolumn.width);
                            
            switch (jcolumn.align)
            {
                case 0:
                case 1: jcolumn.className = this.classTextRight;  break;
                case 2: jcolumn.className = this.classTextCenter; break;
            }

            jcolumn.translate        = false;

            if (jcolumn.showFunc  != null && jcolumn.showFunc  != "" && this[jcolumn.showFunc]  != null) jcolumn.show      = ()  => this[jcolumn.showFunc]();
            if (jcolumn.onChanged != null && jcolumn.onChanged != "" && this[jcolumn.onChanged] != null) jcolumn.onChanged = row => this[jcolumn.onChanged](row);

            if (jcolumn.options != null)
            {
                var keys = Object.keys(jcolumn.options);
                keys.forEach(key => jcolumn[key] = jcolumn.options[key]);
            }

            var column = this[columnI.typeCreate](jcolumn);
            columns.push(column);
        }

        this.callEventBuildColumns(this.options.columns);
        this.options.columns = columns;
        this.options.columns.forEach(column => this.dicColumns[column.data] = column);

        var columns0 = this.options.columns.filter(c => c.width == null || c.width == "" || c.width == "0px");
        if (columns0.length > 0)
        {
            var totalWidthNot0 = Enumerable.From(this.options.columns).Where(c => c.width != null && c.width != "" && c.width != "0px").Sum(c =>
            {
                var width = c.width.replace("px", "");
                if (width == "") width = 0; else width = parseInt(width);
                return width;
            });
            var widthAuto = parseInt((this.container[0].clientWidth - totalWidthNot0 - this.options.deltaWidth) / columns0.length);
            columns0.forEach(c =>
            {
                if (c.minWidth != null && c.minWidth > widthAuto) widthAuto = c.minWidth;
                c.width = "{0}px".format(widthAuto);
            });
        }

        if (this.options.colHeaders == null) this.options.colHeaders = Enumerable.From(this.options.columns).Select(function (c)
        {
            if (c.translate == null) c.translate = true;
            if (c.translate) c.title = Core.getLabel(c.title);
            return c.title;
        }).ToArray();

        this.callEventWhenOptions(this.options);

        if (this.options.noContextMenu == null) this.options.noContextMenu = false;
        if (!this.options.noContextMenu)
        {
            this.options.contextMenu = { items: {} };
            this.callEventBuildContextMenu(this.options.contextMenu.items);

            if (this.options.noContextOfModule == null) this.options.noContextOfModule = false;
            if (!this.options.noContextOfModule)
            {
                this.options.columns.filter(column => column.dropdown).forEach(column =>
                {
                    var menuId = "Menu_" + Core.random();

                    var icon = column.icon;
                    if (icon != null) icon = "<span class='{0} me-2 bold'></span>".format(icon);
                    else icon = "";

                    let menuContext =
                    {
                        name: icon + Core.getLabel("Thêm") + " " + Core.getLabel(column.context),
                        callback: () =>
                        {
                            Core.callEditOfModule({
                                module: column.module,
                                extendDataAdd: data => $.extend(data, column.getAjaxOption()),
                                afterInit: jsModule => jsModule.whenAfterSave(() => column.clearCache())
                            });
                        }
                    };

                    this.options.contextMenu.items[menuId] = menuContext;
                    var menuName = "disabledMenuContext_" + column.data;
                    if (this[menuName] != null) menuContext.disabled = () => this[menuName]();
                });
            }

            if (this.options.minSpareRows > 0)
            {
                this.options.contextMenu.items.row_above =
                {
                    name    : "<span class='bi bi-arrow-bar-up me-3 text-blue bold'></span>" + Core.getLabel("Thêm {0} phía trên").format(this.name),
                    disabled: () => this.disabledContextMenu("disabledRowAbove")                    
                };
                this.options.contextMenu.items.row_below = 
                {
                    name: "<span class='bi bi-arrow-bar-down me-3 text-green bold'></span>" + Core.getLabel("Thêm {0} phía dưới").format(this.name),
                    disabled: () => this.disabledContextMenu("disabledRowBelow")                    
                }
                this.options.contextMenu.items.remove_row = 
                {
                    name: "<span class='bi bi-trash me-3 text-red bold'></span>" + Core.getLabel("Xóa {0}").format(this.name),
                    disabled: () => this.disabledContextMenu("disabledRemoveRow")
                }
            }

            if (this.options.canCopyRow == null) this.options.canCopyRow = false;
            if (this.options.canCopyRow)
            {
                this.options.contextMenu.items.copy_above =
                {
                    name: "<span class='bi bi-clipboard mr-3 text-yellow bold'></span>" + Core.getLabel("Sao chép {0} lên trên").format(this.name),
                    disabled: () => this.disabledContextMenu("disabledCopyAbove"),
                    callback: () => this.copyRowAbove(this.getCurrentRow())                    
                };
                this.options.contextMenu.items.copy_below = 
                {
                    name: "<span class='bi bi-clipboard mr-3 text-maroon bold'></span>" + Core.getLabel("Sao chép {0} xuống dưới").format(this.name),
                    disabled: () => this.disabledContextMenu("disabledCopyBelow"),
                    callback: () => this.copyRowBelow(this.getCurrentRow())                    
                }
            }
        }
        if (this.options.minSpareRows == 0) this.options.fillHandle = false;

        containerStyle = this.container.attr("style");
        containerCss   = this.container.attr("class");

        this.callEventFormatData(this.data);
        this.options.data = this.data;

        this.options.afterRender = () => this.callEventAfterRender();
        this.options.afterRenderer = (td, row, col, prop, value, cellProperties) =>
        {
            var rowData = cellProperties.instance.getSourceDataAtRow(row);
            this.callEventAfterRenderer(td, rowData, prop, value, cellProperties, row, col);
        };
        this.options.beforeRenderer = (td, row, col, prop, value, cellProperties) => 
        {
            var rowData = cellProperties.instance.getSourceDataAtRow(row);
            this.callEventBeforeRenderer(td, rowData, prop, value, cellProperties, row, col);
        };

        let removedRowsData = null;
        this.options.beforeRemoveRow = (index, amount, physicalRows) =>
        {
            if (eventBeforeRemoveRow.length > 0 || eventAfterRemoveRow.length > 0)            
                removedRowsData = physicalRows.map(rowIndex => this.hot.getSourceDataAtRow(rowIndex));
            
            this.callEventBeforeRemoveRow(removedRowsData, index, amount, physicalRows);
        };
        this.options.afterRemoveRow = (index, amount, physicalRows) =>
        {
            this.callEventAfterRemoveRow(removedRowsData, index, amount, physicalRows);
            removedRowsData = null;
        };

        this.options.beforeKeyDown = evt => { if (evt.code !== 'Tab') return; this.callEventTabLastCell(evt); };
        this.options.afterSelection = (row, col, row2, col2) =>
        {
            this.callEventAfterSelection(row, col, row2, col2);;
        };
        this.options.afterCreateRow = (index, amount, source) =>
        {
            this.callEventAfterCreateRow(index, amount, source);
        };
        this.options.afterChange = (changes, source) =>
        {
            if (!changes) return;
            if (source !== "edit" && source !== "CopyPaste.paste" && source !== "Autofill.fill") return;
            this.afterChange(changes);
        };
        this.hot = new Handsontable(this.container[0], this.options);
    }

    this.copyRow = function (row, moveTop)
    {
        var rowCopy = $.extend(true, {}, row);
        var position = this.data.indexOf(row);

        rowCopy.RandomId = Core.random();

        if (this.fieldKey != "") rowCopy[this.fieldKey] = null;
        this.callEventCopyRow(row, rowCopy);        

        if (moveTop) this.data.splice(position, 0, rowCopy);
        else         this.data.splice(position + 1, 0, rowCopy);

        this.render();
    }

    this.copyRowAbove = function (row) { this.copyRow(row, true);  };
    this.copyRowBelow = function (row) { this.copyRow(row, false); };

    this.disabledContextMenu = function (contextMenuName)
    {
        var row = this.getCurrentRow();
        if (row == null) return true;
        if (this[contextMenuName] != null) return this[contextMenuName](row);
    }

    this.render = function ()
    {
        if (this.hot == null) { this.init(); return; }
        this.hot.render();
    }
    this.loadNewData = function (data)
    {
        this.data = data; 
        if (this.hot == null) { this.init(); return; }
        this.callEventFormatData(this.data);
        this.hot.loadData(this.data);
    }
    this.reInit = function ()
    {
        if (this.hot != null) { this.hot.destroy(); this.hot = null; };
        this.container.removeAttr("style").empty(); this.container.attr("style", containerStyle);
        this.container.removeAttr("class").empty(); this.container.attr("class", containerCss);
        this.init();
    }
    //#endregion
    //#region sự kiện các cell được changed
    this.afterChange = function (changes)
    {
        changes.forEach(change =>
        {
            const [rowIndex, colProp, oldValue, newValue] = change;

            if (oldValue == undefined && newValue == "") return;
            if (newValue == undefined && oldValue == "") return;

            if (oldValue !== newValue)
            {
                let row = this.hot.getSourceDataAtRow(rowIndex);
                if (row.RandomId == null || row.RandomId == 0) row.RandomId = Core.random();
                row.Editted = true;
                this.onAfterChange(row, rowIndex, colProp, oldValue, newValue);
            }
        });
    }

    this.onAfterChange = function (row, rowIndex, colProp, oldValue, newValue)
    {
        var columnChanged = this.dicColumns[colProp];
        if (columnChanged == null) return;
        this.callEventBeforeChanged(row);

        var needReload = false;

        // Nếu là cột dropdown thay đổi
        if (columnChanged.dropdown) this.columnChangedDropdown(columnChanged, row, rowIndex, colProp, oldValue, newValue, obj =>
        {
            if (columnChanged.realFieldId != columnChanged.fieldId)
            {
                if (obj == null) row[columnChanged.realFieldId] = this.getDefaultValue(columnChanged.defaultFieldId);
                else             row[columnChanged.realFieldId] = obj[columnChanged.fieldId];
            }

            if (columnChanged.privateOnSelected         != null) needReload = columnChanged.privateOnSelected(row, obj, rowIndex)                                || needReload;
            if (columnChanged.onChanged                 != null) needReload = columnChanged.onChanged(row, obj, rowIndex, columnChanged) == true                 || needReload;
            if (this["onChanged_" + columnChanged.data] != null) needReload = this["onChanged_" + columnChanged.data](row, obj, rowIndex, columnChanged) == true || needReload;
        },
        () => this.onEndChange(row, rowIndex, columnChanged, needReload));
        else needReload = this.columnChangedOther (columnChanged, row, rowIndex, colProp, oldValue, newValue) || needReload;

        this.onEndChange(row, rowIndex, columnChanged, needReload);
    }

    this.onEndChange = function (row, rowIndex, columnChanged, needReload)
    {
        needReload = this.callEventChanged(row, columnChanged);
        if (needReload) this.render();
    }

    this.columnChangedDropdown = function (columnChanged, row, rowIndex, colProp, oldValue, newValue, itemAction, whenRemoteFind)
    {        
        var rowFieldValue = row[columnChanged.data];
        var item          = this.findOptionDataItem(columnChanged, rowFieldValue);
        if (item == null)
        {
            if (rowFieldValue != null && rowFieldValue != "")
            {
                if (!columnChanged.duplicate)
                {
                    if (Enumerable.From(this.data).Count(dataItem => dataItem[field] == rowFieldValue) >= 2)
                    {
                        cellDropdownChange.call(this, null, columnChanged, rowIndex, row, itemAction);
                        return;
                    }
                }

                if (columnChanged.byFunction)
                {
                    cellDropdownChange.call(this, null, columnChanged, rowIndex, row, itemAction);
                    return;
                }

                this.findOptionDataRemoteByName(columnChanged, rowFieldValue, item =>
                {
                    cellDropdownChange.call(this, item, columnChanged, rowIndex, row, itemAction);
                    if (whenRemoteFind != null)
                    {
                        var reRender = whenRemoteFind();
                        if (reRender) return;
                    }
                    this.render();
                });
                return;
            }
        }
        cellDropdownChange.call(this, item, columnChanged, rowIndex, row, itemAction);
    }
    var cellDropdownChange = function (item, columnChanged, rowIndex, row, itemAction)
    {
        var useFieldId = columnChanged.realFieldId == columnChanged.fieldId;
        if (useFieldId == null) useFieldId = true;
        var clearWhenNotExit = typeof (columnChanged.clearWhenNotExit) == "function" ? columnChanged.clearWhenNotExit(row) : columnChanged.clearWhenNotExit;
        if (item == null)
        {            
            if (clearWhenNotExit)
            {
                row[columnChanged.data] = "";
                if (columnChanged.fieldsRelated != null) Enumerable.From(columnChanged.fieldsRelated.split(",")).ForEach(f => row[f.split("=")[0]] = "");
            }
            if (useFieldId && columnChanged.fieldId != null) row[columnChanged.fieldId] = 0;
        }
        else
        {
            if (useFieldId && columnChanged.fieldId != null) row[columnChanged.fieldId] = item[columnChanged.fieldId];
            if (columnChanged.fieldsRelated != null)
            {
                Enumerable.From(columnChanged.fieldsRelated.split(",")).ForEach(f =>
                {
                    var ff = f.split("=");
                    row[ff[0]] = item[ff[1]];
                });
            }
        }
        if (itemAction != null) itemAction(item, clearWhenNotExit);
        if (columnChanged.fieldIdFollow != null) Enumerable.From(columnChanged.fieldIdFollow.split(",")).ForEach(f => row[f] = ""); //row[fieldIdFollow] = 0;
        if (columnChanged.fieldFollow   != null) Enumerable.From(columnChanged.fieldFollow.split(",")).ForEach(f => row[f] = "");
    }

    this.columnChangedOther = function (columnChanged, row, rowIndex, colProp, oldValue, newValue)
    {
        var needReload = false;

        if (columnChanged.onChanged                 != null) needReload = columnChanged.onChanged(row, rowIndex, colProp, oldValue, newValue);
        if (this["onChanged_" + columnChanged.data] != null) needReload = this["onChanged_" + columnChanged.data](row, rowIndex, colProp, oldValue, newValue) || needReload;

        return needReload;
    }
    //#endregion

    this.NULL = 0;
    this.ZERO = 1;

    this.getDefaultValue = function (value)
    {
        switch (value)
        {
            case this.NULL: return null;
            case this.ZERO: return 0;
        }
        return 0;
    };

    //#region Các phương thức liên quan tới hot
    this.getCurrentRow = function ()
    {
        var row = this.hot.getSelected();
        if (row == undefined || row == null) return null;
        return this.hot.getSourceDataAtRow(row[0]);
    };
    this.getDataItems = function () { return this.hot.getSourceData(); };
    //#endregion

    //#region Định nghĩa column
    this.cacheData = {};
    this.findOptionDataItem = function (column, value)
    {        
        var items = column.byFunction ? column.funcData(null) : column.items;
        if (items == null) items = [];
        return Enumerable.From(items).Where(item => item != null).FirstOrDefault(null, item => { return item[column.fieldDropdown] == value; });
    };
    this.findOptionDataRemoteByName = function (column, value, func)
    {
        var dataPost = {}; dataPost["query"] = value;
        if (column.forQuery != null) column.forQuery(dataPost);

        var ajax = new CoreAjax(column.input);
        ajax.assembly = column.assembly;
        ajax.post("Searching", {
            data: dataPost, userOverlay: false, done: res =>
            {
                debugger;
                var item = Enumerable.From(res.Data.Items).FirstOrDefault(null, t => t[column.fieldName] == value);
                func(item);
                if (column.items == null)
                {
                    column.items = [];
                    if (item != null) column.items.push(item);
                }
            }
        });
    };
    this.columnAutocomplete = function (options) // data, fieldId, fieldName, typeAction, forQuery, action, duplicate, clearWhenNotExit, cache, fieldDropdown, fieldCheckExist
    {
                                                                              options.dropdown        = true;
        if (options.cache           == null                                 ) options.cache           = true;
        if (options.fieldDropdown   == null || options.fieldDropdown   == "") options.fieldDropdown   = options.fieldName;
        if (options.fieldCheckExist == null || options.fieldCheckExist == "") options.fieldCheckExist = options.fieldName;        

        if (options.type             == null) options.type             = "autocomplete";
        if (options.trimDropdown     == null) options.trimDropdown     = true;
        if (options.strict           == null) options.strict           = false;
        if (options.allowInvalid     == null) options.allowInvalid     = true;
        if (options.clearWrap        == null) options.clearWrap        = true;
        
        if (options.duplicate        == null) options.duplicate        = true;
        if (options.clearWhenNotExit == null) options.clearWhenNotExit = true;

        options.byFunction = typeof (options.input) == "function";

        var $typeOf = { type: "", assembly: "" };
        if (options.byFunction == false) $typeOf = CoreAjax.buildType(options.input);

        options.assembly = $typeOf.assembly;
        options.funcData = options.input;
        options.input    = $typeOf.type;

        if (options.realFieldId    == null) options.realFieldId    = options.fieldId;
        if (options.defaultFieldId == null) options.defaultFieldId = this.ZERO;

        options.getAjaxOption = () =>
        {
            var ajaxOption = {};            
            if (options.forQuery == null) options.forQuery = dataPost =>
            {
                let f1 = options.dataPost;
                let f2 = this["dataPost_" + options.data];

                if (f1 != null || f2 != null)
                {
                    var currentRow = this.getCurrentRow();
                    if (f1 != null) f1(dataPost, currentRow);
                    if (f2 != null) f2(dataPost, currentRow);
                }
            };
            
            options.forQuery(ajaxOption);
            return ajaxOption;
        }
        options.getKeyCache = ajaxOption =>
        {
            if (ajaxOption == null) ajaxOption = options.getAjaxOption();
            return Enumerable.From($typeOf).ToString("_", "$.Value") + "_" + Enumerable.From(ajaxOption).ToString("_", (kv) => { return kv.Key + "." + kv.Value; });
        }
        options.clearCache = () => { this.cacheData[options.getKeyCache()] = null; };
        
        var toRequest = null;
        var request = null;
        var doRequest = (query, process) =>
        {
            if (options.byFunction) doResult(process, options.funcData(query));
            else
            {
                if (request != null) { request.abort(); request = null; }
                var ajaxOption = options.getAjaxOption();

                var keyCache = null;
                if (options.cache === true)
                {
                    keyCache = options.getKeyCache(ajaxOption);
                    // Kiểm tra xem có dữ liệu trong cache không. Nếu có thì thực hiện xử lý luôn
                    if (!Core.isNull(this.cacheData[keyCache]))
                    {
                        doResult(process, this.cacheData[keyCache]);
                        return;
                    }
                }
                else ajaxOption.query = query;

                ajaxOption.sessionId = App.sessionId;
                ajaxOption.UsingAjax = options.cache != true;

                request = $.ajax({
                    url: "/Services/Ajax.aspx?_n=" + $typeOf.assembly + "&_o=" + $typeOf.type + "&_m=Searching", type: 'POST', dataType: 'json', data: ajaxOption,
                    success: (res) =>
                    {
                        if (res.Data.Items == null) return;
                        // Nếu có lưu cache thì vừa lưu cache đồng thời xử lý dữ liệu
                        if (options.cache === true) doResult(process, this.cacheData[keyCache] = res.Data.Items);
                        else doResult(process, res.Data.Items);
                    }
                });
            }
        };
        var doResult = (process, items) =>
        {
            options.items = items;

            if (options.duplicate) process(Enumerable.From(items).Select(item => item[options.fieldDropdown]).ToArray());

            else
            {
                var currentItems = Enumerable.From(Enumerable.From(this.data).Select((row) => row[options.data]).ToArray());

                // fieldDropdown
                process(Enumerable.From(items).
                    //Select(function (item) { return item[fieldDropdown]; }).
                    Where(item => { return !currentItems.Contains(item[options.fieldCheckExist]); })
                    .Select(item => { return item[options.fieldDropdown]; })
                    .ToArray());
            }
        };
        options.source = (query, process) =>
        {
            if (toRequest != null) clearTimeout(toRequest);
            toRequest = setTimeout(() => { doRequest(query, process); toRequest = null; request = null; }, 200);
        };
        return options;
    };
    this.createColumnNumeric = function (options)
    {
        var op = { type: 'numeric' }; // validator:  value => value >= 0
        if (options != null) $.extend(op, options); return op;
    };
    this.createColumnPercent = function (options)
    {
        var column = this.createColumnNumeric(options);
        if (options.convertPercent == null) options.convertPercent = false;        
        column.className = this.classTextCenter;
        column.renderer = (instance, td, row, col, prop, value, cellProperties) =>
        {
            Handsontable.renderers.TextRenderer.apply(this.hot, arguments);
            if (td.innerHTML != "")                             
                td.innerHTML = (options.convertPercent ? Core.roundNumber(value * 100, 2) : Core.roundNumber(value, 2)) + '%';
        };
        return column;
    }
    this.createColumnDate = function (options)
    {
        var op = { width: "100px", type: "date", format: 'DD/MM/YYYY', correctFormat: true, className: this.classTextCenter };
        op.datePickerConfig =
        {
            i18n:
            {
                previousMonth: Core.getLabel("Tháng trước"),
                nextMonth    : Core.getLabel("Tháng tiếp"),
                months       : [Core.getLabel("Tháng 1"), Core.getLabel("Tháng 2"), Core.getLabel("Tháng 3"), Core.getLabel("Tháng 4"), Core.getLabel("Tháng 5"), Core.getLabel("Tháng 6"), Core.getLabel("Tháng 7"), Core.getLabel("Tháng 8"), Core.getLabel("Tháng 9"), Core.getLabel("Tháng 10"), Core.getLabel("Tháng 11"), Core.getLabel("Tháng 12")],
                weekdays     : [Core.getLabel('Sunday'), Core.getLabel('Monday'), Core.getLabel('Tuesday'), Core.getLabel('Wednesday'), Core.getLabel('Thursday'), Core.getLabel('Friday'), Core.getLabel('Saturday')],
                weekdaysShort: [Core.getLabel("CN"),     Core.getLabel("T2"),     Core.getLabel("T3"),      Core.getLabel("T4"),        Core.getLabel("T5"),       Core.getLabel("T6"),     Core.getLabel("T7")]
            }
        };
        if (options != null) $.extend(op, options);
        return op;
    };
    this.createColumnCheckbox = function (options) { var op = { type: 'checkbox', className: this.classTextCenter }; if (options != null) $.extend(op, options); return op; };
    this.createColumnText = function (options) { var op = { type: 'text' }; if (options != null) $.extend(op, options); return op; };
    //#endregion
    // #region Các column dropdown
    this.createNewOption = function (option, fieldId, fieldName, data, width, title, context, input, module, center)
    {
        if (option                  == null) option = {};

        if (option.fieldId          == null) option.fieldId          = fieldId;
        if (option.fieldName        == null) option.fieldName        = fieldName;
        if (option.data             == null) option.data             = data;
        if (option.width            == null) option.width            = width;
        if (option.title            == null) option.title            = title;
        if (option.context          == null) option.context          = context;
        if (option.duplicate        == null) option.duplicate        = true;
        if (option.clearWhenNotExit == null) option.clearWhenNotExit = true;

        if (option.input            == null) option.input            = input;
                                             option.module           = module;
        if (option.center           == null) option.center           = center;
        return option;
    }
    //#endregion
    //#region Hàm thư viện Utilities
    this.isRowEmpty = function (row) { return this.options.columns.every(c => row[c.data] == null || row[c.data] == ""); };
    this.buildLinkTd = function (td)
    {
        var $td = $(td);
        return $td.html("<a>" + $(td).html() + "</a>").find("a").addClass("my-highlight-td").css("cursor", "pointer").off("click");
    };
    //#endregion    
}
GridHot.buildData = function (name, data, onRow)
{
    var result = {};
    data.forEach((row, index) => { result[name + "-" + index] = row; if (onRow != null) onRow(row); });    
    return result;
};
GridHot.FooterBase = function (data, container)
{
    $.extend(this, new GridHot(data, container));

    var fixedRows    = [];
    var dicFixedRows = {};

    var bgFooter     = "htDimmed text-black";
    this.hasRowEmpty = true;

    this.buildRowFooter = function ()
    {
        var rowFooters = []; var changeLengthFooter = false;
        fixedRows.forEach(fixedRow =>
        {
            var newRowFooters = fixedRow.calculateRowFooter();
            if (newRowFooters == null) newRowFooters = [];

            var pushRowFooter = row => { row.rowType = fixedRow.rowType; rowFooters.push(row); };

            if (!Array.isArray(newRowFooters)) pushRowFooter(newRowFooters);            
            else newRowFooters.forEach(row => pushRowFooter(row));
            var currentRowFootersByRowType = this.data.filter(row => row.rowType == fixedRow.rowType);

            // Nghĩa là chỉ có 1 bản ghi duy nhất
            if (fixedRow.keyOfRow == null)
            {
                // Lúc đầu chưa có bản ghi nào
                var currentRow = currentRowFootersByRowType == null || currentRowFootersByRowType.length == 0 ? null : currentRowFootersByRowType[0];
                if (fixedRow.oldNew != null && currentRow != null) fixedRow.oldNew(currentRow, newRowFooters);
            }
            else
            {
                if (fixedRow.oldNew == null) return;

                var totalUpdated = Enumerable.From(currentRowFootersByRowType).Join(newRowFooters,
                    current           => fixedRow.keyOfRow(current),
                    newRow            => fixedRow.keyOfRow(newRow),
                    (current, newRow) => fixedRow.oldNew(current, newRow)).Count();

                if (totalUpdated != currentRowFootersByRowType.length || totalUpdated != newRowFooters.length) changeLengthFooter = true;
            }
        });

        var currentRowFooters = this.data.filter(row => row.rowType >= 1);

        // Nếu số lượng Row footer thay đổi thì tốt nhất là làm mới lại toàn bộ
        if (currentRowFooters == null || rowFooters.length != currentRowFooters.length || changeLengthFooter)
        {
            this.data.replace(this.data.filter(row => row.rowType == null));
            this.setChangeData();
            rowFooters.forEach(row => this.data.push(row));
        }

        // Kiểm tra xem có
        if (this.hasRowEmpty)
        {
            var lastIndexNotSumFooter = this.data.findLastIndex(row => row.rowType == null);
            if (lastIndexNotSumFooter < 0) this.data.splice(0, 0, {});
            else
            {
                var row = this.data[lastIndexNotSumFooter];
                if (this.isLastRowNotSum(row)) this.data.splice(lastIndexNotSumFooter + 1, 0, {});
            }
        }
    }

    this.disabledRowAbove = this.disabledRowBelow = this.disabledCopyAbove = this.disabledCopyBelow = function (currentRow) 
    {
        if (currentRow.rowType >= 1) return true;
    }
    this.disabledRemoveRow = function (currentRow)
    {
        if (currentRow.rowType >= 1) return true;

        var lastIndexNotSumFooter = this.data.findLastIndex(row => row.rowType == null);
        var currentRowIndex       = this.data.indexOf(currentRow);

        return lastIndexNotSumFooter == currentRowIndex;
    }

    //#region event
    var eventCreateFooterRows      = [];
    this.whenCreateFooterRows      = function (func)      { eventCreateFooterRows.push(func); };
    this.callEventCreateFooterRows = function (fixedRows) { eventCreateFooterRows.forEach(e => e.call(this, fixedRows)); }

    var eventSummaryData      = [];
    this.whenSummaryData      = function (func) { eventSummaryData.push(func); };
    this.callEventSummaryData = function ()     { eventSummaryData.forEach(e => e.call(this)); }

    var eventAfterRenderFooter      = [];
    this.whenAfterRenderFooter      = function (func) { eventAfterRenderFooter.push(func); };
    this.callEventAfterRenderFooter = function ()     { eventAfterRenderFooter.forEach(e => e.call(this)); };
    //#endregion

    this.whenInit(function ()
    {
        fixedRows.removeAll();
        this.callEventCreateFooterRows(fixedRows);
        fixedRows.forEach((fixedRow, index) => { fixedRow.rowType = index + 1; dicFixedRows[fixedRow.rowType] = fixedRow; });

        this.callEventSummaryData();
        this.buildRowFooter();
    });

    var baseRender = this.render;
    this.render = function ()
    {
        this.callEventSummaryData();
        this.buildRowFooter();
        baseRender.bind(this)();
        this.callEventAfterRenderFooter();
    }

    this.whenBeforeRenderer(function (td, row, prop, cellProperties)
    {
        if (row.rowType >= 1)
        {
            var fixedRow = dicFixedRows[row.rowType];
            if (fixedRow.readOnlyCell != null)
            {
                if (cellProperties.readOnly = fixedRow.readOnlyCell(row, prop, td, cellProperties))
                {
                    $(td).addClass(bgFooter);
                    if (fixedRow.textAlign != null) $(td).addClass(fixedRow.textAlign);
                }
            }
            else
            {
                cellProperties.readOnly = true;
                $(td).addClass(bgFooter);
                if (fixedRow.textAlign != null) $(td).addClass(fixedRow.textAlign);
            }
        }
        else
        {
            var column = this.dicColumns[prop];
            cellProperties.readOnly = column.readOnly;
            $(td).removeClass(bgFooter);
        }
    });

    this.whenOptions(function (options)
    {
        options.minSpareRows = 0;
        // fix column below
    });

    this.whenCopyRow(function (row)
    {
        this.render();
    });

    this.createDefine_ByField = function (fieldInform, fieldColumn, bgClass, hiddenWhenNull)
    {
        if (hiddenWhenNull == null) hiddenWhenNull = false;
        var rowDefine =
        {
            calculateRowFooter: () =>
            {
                var value = Core.whenZezo(this.formEdit.getInput(fieldInform).getValue());
                if (value == null && hiddenWhenNull) return null;
                var row = {}; 
                row[fieldColumn] = value;
                return row;
            },
            oldNew: (oldRow, newRow) => oldRow[fieldColumn] = newRow[fieldColumn]
        };

        if (bgClass != null && bgClass != "") rowDefine.readOnlyCell = (row, field, td) =>
        {
            if (field == fieldColumn) $(td).addClass(bgClass);
            else $(td).removeClass(bgClass);
            return true;
        }
        return rowDefine;
    }
    this.createDefine_RowSum = function (options)
    {
        if (options == null) options = {};

        return {
            calculateRowFooter: () =>
            {
                var rowFooter = {};
                if (options.fieldLabel != null && options.label != null) rowFooter[options.fieldLabel] = options.label;
                this.options.columns.forEach(column =>
                {
                    if (column.fillFromField != null)
                    {
                        if (typeof (column.fillFromField) == "function") rowFooter[column.data] = column.fillFromField();
                        else rowFooter[column.data] = Core.whenZezo(this.formEdit.getInput(column.fillFromField).getValue());
                    }
                });
                return rowFooter;
            },
            oldNew: (oldRow, newRow) =>
            {
                this.options.columns.forEach((column) => oldRow[column.data] = newRow[column.data]);
            }
        };
    };
}