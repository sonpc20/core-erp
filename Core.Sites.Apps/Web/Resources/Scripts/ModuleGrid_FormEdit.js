function ModuleGrid_FormEdit()
{
    $.extend(this, new ModuleBase());

    this.hiddenFields   = [];
    this.dataSaveExtend = null;

    this.width = 650;

    // #region event
    var eventExtendDataAdd      = []
    this.whenExtendDataAdd      = function (func) { eventExtendDataAdd.push(func); };
    this.callEventExtendDataAdd = function (data) { eventExtendDataAdd.forEach(e => e.call(this, data)); };

    var eventAfterSave      = [];
    this.whenAfterSave      = function (func) { eventAfterSave.push(func); };
    this.callEventAfterSave = function (resSave) { eventAfterSave.forEach(e => e.call(this, resSave)); }

    var eventExtendDataSave      = [];
    this.whenExtendDataSave      = function (func) { eventExtendDataSave.push(func); };
    this.callEventExtendDataSave = function (data) { eventExtendDataSave.forEach(f => f.call(this, data)); };
    //#endregion

    this.whenPopupOptions(function (op)
    {
                         var title  = this.res.Data.TableInfo.Name.toLowerCase();
                         op.header  = this.params.Key > 0 ? Core.getLabel("Chỉnh sửa {0}").format(title) : Core.getLabel("Thêm mới {0}").format(title);
                         op.iconCss = this.res.Data.TableInfo.IconCss;
        if (!op.iconCss) op.iconCss = "bi bi-windows";
                         op.width   = this.width;
    });
    this.whenInit(function ()
    {
        var hiddens = this.find("[data-form=hidden-field]").html();
        if (hiddens != null) this.hiddenFields = hiddens.split(",");
    });
    this.whenButtons(function (buttons)
    {
        // Button lưu
        buttons.push({content: "Lưu", iconCss: "bi bi-save", cssClass: Css.success, click: () => this.save(), items:
        [
            { content: "Lưu & thêm mới", iconCss: "bi bi-plus-square",     click: () => this.saveAndNew()      },
            { content: "Lưu & tiếp tục", iconCss: "bi bi-box-arrow-right", click: () => this.saveAndContinue() }
        ]});
        buttons.push({ content: "Làm mới", iconCss: "bi bi-arrow-clockwise", cssClass: Css.warning, click: () => this.refresh() });
    });

    //#region Hàm Save
    this.postReloadWhenSave = false;
    this.save = function (bData) { this.saveHelper(data => { if (bData != null) bData(data); }, () => this.popup.hide()); };

    this.saveAndContinueHelper = function (resSave)
    {
        this.buildButtonAgain();
        this.replaceExtend(this.dataSaveExtend);
        this.replaceExtend(this.res.Extends);        
    }
    this.findHotByDataName = function (name)
    {
        if (this.hots == null) return;
        var hotReturn = null;
        Object.keys(this.hots).forEach(hotName =>
        {
            var hot = this.hots[hotName];
            if (hot.options.dataList == name)            
                hotReturn = hot;            
        });
        return hotReturn;
    }
    this.replaceExtend = function (listExtends)
    {
        if (listExtends != null) listExtends.forEach(dse =>
        {
            if (resSave.Data[dse] != null) 
            {
                this.res.Data[dse].replace(resSave.Data[dse]);
                var hot = this.findHotByDataName(dse);
                if (hot != null) hot.render();
            }
        });
    }
    this.saveAndNew = function (bData)
    {
        this.saveHelper(data => { data.SaveMode = 1; if (bData != null) bData(data); }, resSave =>
        {
            if (this.postReloadWhenSave) this.reloadModule({});            
            else
            {
                this.res.Data.Entity = resSave.Data.NewEntity;
                this.fillForm("main", this.res.Data.Entity);
                this.saveAndContinueHelper(resSave);
            }
        });
    }
    this.saveAndContinue = function (bData)
    {
        this.saveHelper(data => { data.SaveMode = 2; if (bData != null) bData(data); }, resSave =>
        {            
            if (this.postReloadWhenSave)
            {
                var data = {};
                data.Key = resSave.Data.Entity[this.res.Data.FieldKey];
                this.reloadModule(data);
            }
            else
            {
                this.res.Data.Entity = resSave.Data.Entity;
                this.saveAndContinueHelper(resSave);
                this.whenSaveAndContinue(resSave);
            }
        });
    }
    this.whenSaveAndContinue = function (resSave) { }

    this.saveHelper = function (buildData, callback)
    {
        var data = this.getValues("main");
        data[this.res.Data.FieldKey] = this.res.Data.Entity[this.res.Data.FieldKey];
        this.hiddenFields.forEach(hf => data[hf] = this.res.Data.Entity[hf]);

        this.callEventExtendDataSave(data);

        if (this.dataSaveExtend != null) this.dataSaveExtend.forEach(dse => this.addData(data, dse));
        if (this.res.Extends    != null) this.res.Extends   .forEach(dse => this.addData(data, dse));

        if (buildData != null) buildData(data);
        this.post("Save",
        {
            data: data, done: resSave =>
            {
                if (callback != null) callback(resSave);
                this.callEventAfterSave(resSave);
            }
        });
    }
    this.refresh = function ()
    {
        var data = {};
        data.Key = this.res.Data.Entity[this.res.Data.FieldKey];
        if (data.Key == null || data.Key == 0) this.callEventExtendDataAdd(data);
        this.post("Refresh", { data: data, done: resF5 =>
        {
            this.res.Data.Entity = resF5.Data.Entity;
            this.fillForm("main", this.res.Data.Entity);
            this.buildButtonAgain();
        }});
    }
    //#endregion
}