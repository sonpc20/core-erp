using Core.Utility;
using Core.Utility.Language;
using Newtonsoft.Json;
using System;
using System.Reflection;
namespace Core.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class FieldInfoAttribute : Attribute
    {
        [JsonIgnore] public FieldInfo FieldInfo { set; get; }
        [JsonIgnore] public bool      Default   { set; get; }
                     public object    RawValue  { set; get; }
                     public object    FieldValue { set; get; }
        private string name = string.Empty;
        public string Name
        {
            get => Default ? $"-- {LanguageHelper.GetLabel(name)} --" : LanguageHelper.GetLabel(name);
            set => name = value;
        }

        public string GetRootName() => name;
        [JsonIgnore] public override object TypeId => base.TypeId;

        public FieldInfoAttribute() { }
        public FieldInfoAttribute(string name) => Name = name;
    }

    public static class FieldInfoAttributeExtension
    {
        public static string GetNameOf<TEnum, TFieldInfo>(this TEnum value) where TEnum : struct where TFieldInfo : FieldInfoAttribute => Equals(value, default(TEnum)) ? string.Empty : GetFieldInfo<TEnum, TFieldInfo>(value).Name;
        public static string GetNameOf<TEnum>(this TEnum value) where TEnum : struct => GetNameOf<TEnum, FieldInfoAttribute>(value);

        public static TFieldInfo GetFieldInfo<TEnum, TFieldInfo>(this TEnum value) where TEnum : struct where TFieldInfo : FieldInfoAttribute => EnumHelper<TEnum, TFieldInfo>.Inst.GetAttribute(value);
        public static FieldInfoAttribute GetFieldInfo<TEnum>(this TEnum value) where TEnum : struct => GetFieldInfo<TEnum, FieldInfoAttribute>(value);
    }
}