using Core.Extensions;
using Newtonsoft.Json;
using System;

namespace Core.Attributes
{
    public class PropertyInfoAttribute : Attribute
    {
                     public Type            TypeRef     { set; get; }
                     public string          Name        { set; get; }

                     public string          Description { set; get; }
                     public Position?       Position    { set; get; }

        [JsonIgnore] public override object TypeId => base.TypeId;

        public PropertyInfoAttribute() { }
        public PropertyInfoAttribute(string name) {  Name = name; }
    }

    public enum Position : byte
    {
        Auto   = 0,
        Bottom = 1,
        Right  = 2,
        Top    = 3,
        Left   = 4
    }
    public class PropertyMapperAttribute : PropertyInfoAttribute
    {
        public PropertyMapperAttribute() { }
        public PropertyMapperAttribute(Type typeMapper) => TypeMapper = typeMapper;

        private Type TypeMapper { set; get; }
        public string DoMap(object value)
        {
            if (TypeMapper == null) return Convert.ToString(value);
            return TypeMapper.CreateInstance<PropertyMapper>().DoMap(value);
        }
    }

    public abstract class PropertyMapper
    {
        public abstract string DoMap(object value);
    }
    public abstract class PropertyMapper<T> : PropertyMapper
    {
        sealed public override string DoMap(object value) => Map(value.To<T>());
        protected abstract string Map(T value);
    }
}