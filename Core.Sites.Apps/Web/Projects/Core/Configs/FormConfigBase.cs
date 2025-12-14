using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;
using System;

namespace Core.Sites.Apps.Web.Projects.Core.Configs
{
    [Module]
    [Js("/Web/Projects/Core/Configs/FormConfigBase.js")]
    public abstract class FormConfigBase<TConfig> : PortalModule<TConfig> where TConfig : class, new()
    {
        [SetData] public string Title        { set; get; }
                  public string Value        { set; get; }
        protected virtual bool  NeedValidate {      get; }

        sealed protected override void OnInitData()
        {
            Entity = Value.JsonToObject<TConfig>() ?? new TConfig { };
            NeedValidate.Set("NeedValidate");
        }

        public virtual void Validate(string key, string value, int companyId)
        {
            Entity = value.JsonToObject<TConfig>();
            var old = Company.Config.Inst.GetByCompanyId(companyId);
            Validate(Convert.ToString(old.Eval(key))?.JsonToObject<TConfig>(), Entity, old, companyId);
        }

        protected virtual void Validate(TConfig oldConfig, TConfig newConfig, Company.Config.Item config, int companyId) { }
    }
}