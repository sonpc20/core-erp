using Core.Attributes;
using System;
namespace Core.Types
{
    /// <summary>
    /// Mở rộng cho TypeCode của dữ liệu gì
    /// </summary>    
    public class ShTypeCodeOfAttribute : FieldInfoAttribute
    {
        public Type Type { get; } = null;
        public ShTypeCodeOfAttribute(Type type) => Type = type;
    }
}
