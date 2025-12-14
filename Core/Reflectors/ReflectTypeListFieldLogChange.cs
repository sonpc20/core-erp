using Core.Attributes;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
namespace Core.Reflectors
{
    public class ReflectTypeListFieldLogChange : DictionaryCacheBase<Type, List<Pair<PropertyInfo, IFieldLogChange>>, ReflectTypeListFieldLogChange>
    {
        protected override List<Pair<PropertyInfo, IFieldLogChange>> GetValueForDic(Type key) => ReflectTypeListPropertyWithAttribute<PropertyInfoAttribute>.Inst[key]
        .Where(p => p.T2.Is<IFieldLogChange>())
        .Select(p => new Pair<PropertyInfo, IFieldLogChange>
        {
            T1 = p.T1,
            T2 = p.T2.As<IFieldLogChange>()
        }).ToList();
    }
}