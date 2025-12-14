using Newtonsoft.Json;
using System;
using System.Reflection;
namespace Core.Attributes
{
    /// <summary>
    /// MethodInfoAttribute
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class MethodInfoAttribute : Attribute
    {
        /// <summary>
        /// Thông tin phương thức mà đặt Attribute MethodInfo
        /// </summary>
        [JsonIgnore] public MethodInfo MethodInfo { set; get; }
        [JsonIgnore] public override object TypeId => base.TypeId;
    }
}
