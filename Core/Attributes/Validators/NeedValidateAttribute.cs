using Newtonsoft.Json;
using System;

namespace Core.Attributes.Validators
{
    [AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false)]
    public class NeedValidateAttribute : Attribute
    {
        [JsonIgnore] public override object TypeId => base.TypeId;
        [JsonIgnore] public bool FullProperties { set; get; } = true;
    }

    public interface INeedBuildValue
    {
        object BuildValue(object value);
    }
}