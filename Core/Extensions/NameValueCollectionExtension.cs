using System.Collections.Generic;
using System.Collections.Specialized;
namespace Core.Extensions
{
    public static class NameValueCollectionExtension
    {        
        public static Dictionary<string, object> ToDic(this NameValueCollection values)
        {
            var dic = new Dictionary<string, object>();            
            for (int i = 0; i < values.AllKeys.Length; i++)
            {
                if (values.AllKeys[i].IsNull()) continue;
                var value = values[values.AllKeys[i]];
                dic[values.AllKeys[i]] = value.IsNull() ? string.Empty : value.Trim();
            }
            return dic;
        }
    }
}