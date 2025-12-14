using System;
namespace Core.DataBase.ADOProvider.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class LanguageAttribute : FieldAttribute 
    {
        public LanguageAttribute() : base() { }
        public LanguageAttribute(string name) : base(name) { }
    }
}