using Core.Extensions;
using Core.Sites.Libraries.Business;
using System;

namespace Core.Sites.Libraries.Utilities.Sites
{
    [Module]
    public abstract class RouterModule : PortalModule
    {
        protected abstract Type Type { get; }

        private Type TypeUsing { set; get; }

        sealed protected override void OnInitData()
        {
            TypeUsing            = Type;
            UseModuleTypeAction  = false;
            PortalModule pModule = null;

            // AppSetting.License.LoadModuleByControl_App_2(TypeUsing.Name, module => OnBeforeInitModule(pModule = module.As<PortalModule>()));
            Controls.Add(pModule);
        }

        protected virtual void OnBeforeInitModule(PortalModule module) { }

        protected override string ModuleBase => TypeUsing.Name;
    }

    public abstract class RouterModule<TModule> : RouterModule where TModule : PortalModule
    {
        sealed protected override Type Type                                    => typeof(TModule);
        sealed protected override void OnBeforeInitModule(PortalModule module) => OnBeforeInitModule(module.As<TModule>());
        protected virtual void OnBeforeInitModule(TModule module) { }
    }    
}