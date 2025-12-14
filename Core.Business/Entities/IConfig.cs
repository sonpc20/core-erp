using Core.Attributes;
using Core.Extensions;
using Core.Web.WebBase.HtmlBuilders;
using System;

namespace Core.Business.Entities
{
    public interface IConfig { }
    public interface IConfigItem
    {
        object Value { get; }
    }

    public class ConfigAttribute : PropertyInfoAttribute
    {
        public int[]  PermissionIds { set; get; } = new int[] { 0 };
        public object Tab           { set; get; }
        public bool   UseOnlyPopup  { set; get; }
        public string Unit          { set; get; }
        public string Alias         { set; get; }
        public string Module        { set; get; }
        public object DataOfModule  { set; get; }

        public virtual IHtml GetInput(IConfigItem ci) => null;

        public ConfigAttribute(string name, params int[] permissionIds)
        {
            Name = name;
            if (permissionIds.Length != 0) PermissionIds = permissionIds;
        }
    }
    public class ConfigByAttribute : ConfigAttribute
    {
        public Type Type { set; get; }
        public ConfigByAttribute(string name, params int[] permissionIds) : base(name, permissionIds) { }
        public override IHtml GetInput(IConfigItem ci) => Type.CreateInstance<IHtml>();
    }
    public abstract class ConfigByTypeAttribute : ConfigAttribute
    {
        public ConfigByTypeAttribute(string name, params int[] permissionIds) : base(name, permissionIds) { }
        protected abstract string InputType { get; }
        sealed public override IHtml GetInput(IConfigItem ci)
        {
            var input = InputType.CreateInstance<IHtml>();
            OnInput(input);
            return input;
        }
        protected virtual void OnInput(IHtml input) { }
    }
    public class ConfigEditorAttribute : ConfigByTypeAttribute
    {
        public ConfigEditorAttribute(string name, params int[] permissionIds) : base(name, permissionIds) { UseOnlyPopup = true; }
        protected override string InputType => "Core.Sites.Libraries.SControls.SRichTextEditor,Core.Sites.Libraries";
    }
    public class ConfigFileAttribute : ConfigByTypeAttribute
    {
        public ConfigFileAttribute(string name, params int[] permissionIds) : base(name, permissionIds) { }
        protected override string InputType => "Core.Sites.Libraries.SControls.SFile,Core.Sites.Libraries";
    }
    public class ConfigNumbericAttribute : ConfigByTypeAttribute
    {
        public ConfigNumbericAttribute(string name, params int[] permissionIds) : base(name, permissionIds) { }
        protected override string InputType => "Core.Sites.Libraries.SControls.SNumericTextBox,Core.Sites.Libraries";
    }
    #region Config theo Module
    public class ConfigByModuleAttribute : ConfigAttribute
    {
        public ConfigByModuleAttribute(string name, string module, params int[] permissionIds) : base(name, permissionIds)
        {
            Module       = module;
            UseOnlyPopup = true;
        }
    }
    public class ConfigEmailAttribute : ConfigByModuleAttribute
    {
        public ConfigEmailAttribute(string name, Type typeTemplate, params int[] permissionIds) : base(name, "FormConfigEmail", permissionIds)
        {            
            DataOfModule = new { TypeObject = typeTemplate.GetTypeNameWithAssembly() };
        }
    }
    public class ConfigPageLoginAttribute : ConfigByModuleAttribute
    {
        public ConfigPageLoginAttribute(string name, params int[] permissionIds) : base(name, "ManageGlobalConfigs_PageLoginConfig", permissionIds) { }
    }
    public class ConfigAccountAttribute : ConfigByModuleAttribute
    {
        public ConfigAccountAttribute(string name, params int[] permissionIds) : base(name, "ManageCompanyConfig2_AccountConfig", permissionIds) { }
    }
    #endregion

    #region Config Input Select
    public class ConfigYesNoAttribute : ConfigByTypeAttribute
    {
        public ConfigYesNoAttribute(string name, params int[] permissionIds) : base(name, permissionIds) { }
        protected override string InputType => "Core.Sites.Apps.Web.Projects.Core.Inputs.YesNoInput,Core.Sites.Apps";
    }
    public class ConfigPackageServiceAttribute : ConfigByTypeAttribute
    {
        public ConfigPackageServiceAttribute(string name, params int[] permissionIds) : base(name, permissionIds) { }
        protected override string InputType => "Core.Sites.Apps.Web.Projects.Core.Inputs.PackageServiceInput,Core.Sites.Apps";
    }
    #endregion
}