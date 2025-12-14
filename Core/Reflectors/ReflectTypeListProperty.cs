using Core.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
namespace Core.Reflectors
{
    public class ReflectTypeListProperty : DictionaryCacheBase<Type, List<PropertyInfo>, ReflectTypeListProperty>
    {
        protected override List<PropertyInfo> GetValueForDic(Type key) => key.GetProperties().ToList();
    }
}