using Core.Utility;
using System;
using System.Collections.Generic;
using System.Reflection;
namespace Core.Reflectors
{
    public class ReflectListAttribute<TKey, TAttribute> : DictionaryCacheBase<TKey, List<TAttribute>, ReflectListAttribute<TKey, TAttribute>>
        where TKey : MemberInfo
        where TAttribute : Attribute
    {
        protected override List<TAttribute> GetValueForDic(TKey key) => MemberInfoHelper.Inst.GetAttributes<TAttribute>(key, true);
    }
}
