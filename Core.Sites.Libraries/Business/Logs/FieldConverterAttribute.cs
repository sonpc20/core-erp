using System;

namespace Core.Sites.Libraries.Business.Logs
{
    public class FieldConverterAttribute : Attribute
    {
        public Type Type { set; get; }
    }
}
