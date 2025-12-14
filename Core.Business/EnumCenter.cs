using Core.Business.Enums;
using Core.Utility;
using System;
using System.Collections.Generic;

namespace Core.Business
{
    public class EnumCenter : Singleton<EnumCenter>
    {
        public List<Type> Types { private set; get; } = new List<Type> { };
        public void AddEnum<T>() => Types.Add(typeof(T));

        public EnumCenter()
        {
            AddEnum<From>();
        }
    }
}