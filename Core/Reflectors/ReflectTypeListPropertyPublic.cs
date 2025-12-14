using Core.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
namespace Core.Reflectors
{
    public class ReflectTypeListPropertyPublic : DictionaryCacheBase<Type, List<PropertyInfo>, ReflectTypeListPropertyPublic>
    {
        protected override List<PropertyInfo> GetValueForDic(Type key) => key.GetProperties(BindingFlags.Public | BindingFlags.Instance).ToList();
    }
}
