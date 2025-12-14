using Core.Attributes;
using Core.Business;
using Core.Business.Entities;
using Core.Extensions;
using Core.Reflectors;
using Core.Sites.Libraries.Attributes;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.SControls;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Utility;
using Core.Web.WebBase;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Core.Sites.Apps.Web.Projects.Core.Configs
{
    [Js("/Web/Projects/Core/Configs/ManageConfigs.js")]
    public class ManageConfigs<TEntity, TQuery> : GridModuleBase<ConfigItem, TQuery>
        where TEntity : class, new()
        where TQuery  : ConfigQuery<TEntity>, new()
    {
        public void SaveConfig([NeedValidateCompany] int companyId, string key, string value)
        {
            var configItem = new TQuery { CompanyId = companyId }.GetConfigItems().FirstOrDefault(c => c.Alias == key || c.Key == key);
            if (!PortalContext.HasPers(configItem.PermissionIds)) throw new ErrorMessageException(Const.MS66, configItem.Description.Translate());
            var dic = new Dictionary<string, object> { [key] = value };
            var t   = NewEntity();
            t.Validate(dic, false);

            OnSaveConfig(companyId, key, value, t);

            this.AlertOk(Const.MS65, configItem.Description.Translate());
            this.SetData("NewValue", value);
        }

        public ConfigItem GetConfigItem(string key) => new TQuery { }.GetConfigItems().FirstOrDefault(c => c.Key == key);
        protected virtual void OnSaveConfig(int companyId, string key, string value, TEntity t) { }
        protected virtual TEntity NewEntity() => new TEntity { };
    }

    public class ConfigItem : IConfigItem
    {
        [PropertyInfo("Stt")]           public int    Row           { set; get; }
                                        public string Key           { set; get; }
        [PropertyInfo("Giá trị")]       public object Value         { set; get; }
        [PropertyInfo("Cấu hình")]      public string Description   { set; get; }
        [PropertyInfo("Đơn vị")]        public string Unit          { set; get; }
        [PropertyInfo("Nhóm cấu hình")] public string TabName       { set; get; }
                                        public int    CompanyId     { set; get; }
                                        public string Alias         { set; get; }
                                        public string Module        { set; get; }
                                        public object DataOfModule  { set; get; }        

        [JsonIgnore]                    public IHtml  Input         { set; get; }
        [JsonIgnore]                    public int[]  PermissionIds { set; get; }
                                        public object Tab           { set; get; }
                                        public bool   UseOnlyPopup  { set; get; }

                                        public string InputRender => Input?.ToString() ?? string.Empty;
    }

    public abstract class ConfigQuery<TEntity> : QueryBase<ConfigItem>.Module, ICompanyValidate where TEntity : class
    {
        public int CompanyId { set; get; }
        public int Tab       { set; get; }

        protected abstract TEntity GetEntityConfig();
        private TEntity entity = null;
        protected TEntity Entity => entity ?? (entity = GetEntityConfig());

        public IEnumerable<ConfigItem> GetConfigItems() => ReflectTypeListPropertyWithAttribute<ConfigAttribute>.Inst[TypeConfig].Select(pc =>
        {
            var ci = new ConfigItem
            {
                Key           = pc.T1.Name,
                Value         = pc.T1.GetValue(Entity),
                UseOnlyPopup  = pc.T2.UseOnlyPopup,
                Unit          = pc.T2.Unit,
                Tab           = pc.T2.Tab,
                Description   = pc.T2.Name.Translate(),
                CompanyId     = CompanyId,
                PermissionIds = pc.T2.PermissionIds,
                Alias         = pc.T2.Alias,
                Module        = pc.T2.Module,
                DataOfModule  = pc.T2.DataOfModule
            };
            ci.TabName = GetTab(ci);

                                  ci.Input = pc.T2.GetInput(ci);
            if (ci.Input == null) ci.Input = GetInput(pc.T1, ci);
            if (ci.Input == null) ci.Input = new STextBox<Empty> { };//.PlaceHolder(ci.Description);
            
            FormatInput(ci.Input, ci);

            ci.Input.As<ISSelectCompany>(s => s.CompanyId(CompanyId));

            var input = ci.Input.As<ISInputBase>();
            input.Name(ci.Key);
            input.PlaceHolder(ci.Description);

            return ci;
        });

        protected virtual void FormatInput(IHtml input, ConfigItem ci) { }

        protected virtual Type TypeConfig => typeof(TEntity);
        protected override List<ConfigItem> GetEntities()
        {
            var data = GetConfigItems();
            if (Tab != 0) data = data.Where(c => ((int)c.Tab).ToString() == Tab.ToString());
            data = data.Where(c => c.Key.Contains(KeySearch));
            return data.Select((c, index) => { c.Row = index + 1; return c; }).Where(c => PortalContext.HasPers(c.PermissionIds)).ToList();
        }

        protected virtual IHtml GetInput(PropertyInfo pi, ConfigItem ci) => null;
        protected virtual string GetTab(ConfigItem ci) => string.Empty;
        protected override int GetTotal() => 0;
    }
}