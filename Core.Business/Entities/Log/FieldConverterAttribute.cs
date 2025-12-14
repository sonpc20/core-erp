using System;
namespace Core.Business.Entities.Log
{
    public class FieldConverterAttribute : Attribute
    {
        public Type Type { set; get; }
    }
}