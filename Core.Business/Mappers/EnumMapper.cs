using Core.Attributes;
using Core.Extensions;
using Core.Reflectors;
using System;
using System.Linq;
using SEnum = System.Enum;
namespace Core.Business.Mappers
{
    public class EnumMapper<T> : PropertyMapper
    {
        public override string DoMap(object value)
        {
            if (value == null) return string.Empty;

            var type = typeof(T);
            var e = SEnum.ToObject(type, value.To(SEnum.GetUnderlyingType(type)));
            var fi = ReflectFieldInfo<FieldInfoAttribute>.Inst[type].FirstOrDefault(f => f.FieldValue.Equals(e));
            if (fi == null) return string.Empty;

            return fi.Name;
        }
    }

    public class EnumMapperAttribute : PropertyMapperAttribute
    {
        public EnumMapperAttribute(Type type) : base(type) { }
    }
}