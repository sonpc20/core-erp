using Core.Utility;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
namespace Core.Reflectors
{
    public class ReflectAttribute<TKey, TAttribute> : DictionaryCacheBase<TKey, TAttribute, ReflectAttribute<TKey, TAttribute>>
        where TKey : MemberInfo
        where TAttribute : Attribute
    {
        protected override TAttribute GetValueForDic(TKey key) => MemberInfoHelper.Inst.GetAttribute<TAttribute>(key, true);
    }

    public class ReflectAttributes<TAttribute> : DictionaryCacheBase<Type, List<TAttribute>, ReflectAttributes<TAttribute>> where TAttribute : Attribute
    {
        protected override List<TAttribute> GetValueForDic(Type key)
        {
            var types = new List<Type> { key };
            while (key.BaseType != null)
            {
                types.Add(key.BaseType);
                key = key.BaseType;
            }
            return types.SelectMany(type => type.GetCustomAttributes<TAttribute>(true)).ToList();
        }
    }
}
