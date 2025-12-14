using System;

namespace Core.Sites.Libraries.Business.Logs
{
    public abstract partial class FieldConverter
    {
        public Type Type { set; get; }
        public abstract string GetName(object vKey);
    }
}
