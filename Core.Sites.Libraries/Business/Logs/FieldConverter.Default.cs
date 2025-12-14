using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using System;
using System.Linq;

namespace Core.Sites.Libraries.Business.Logs
{
    public partial class FieldConverter
    {
        public class Default : FieldConverter
        {
            public override string GetName(object vKey)
            {
                var t = Type.CreateInstance<ModelBase>();
                if (!t.Is<IEntityForLogShowName>()) return string.Empty;

                if (t is ILanguage)
                {
                    var itemLanguages = Type.GetMethod("GetEntityLanguages").Invoke(t, new object[] { Convert.ToInt32(vKey) });
                    var itemLanguage = itemLanguages.CastToList().Cast<ILanguage>().FirstOrDefault(l => l.LanguageId == PortalContext.Language);
                    if (itemLanguage != null && itemLanguage.Is<IEntityForLogShowName>()) return itemLanguage.As<IEntityForLogShowName>().Name;

                    return string.Empty;
                }
                else
                {
                    if (t is IModel<int>)
                    {
                        var e = t.As<IModel<int>>();
                        e.Key = vKey.To<int>();
                        if (e.Key == 0) return string.Empty;

                        t.GetByKey();
                    }

                    return t.As<IEntityForLogShowName>().Name;
                }
            }
        }
    }
}
