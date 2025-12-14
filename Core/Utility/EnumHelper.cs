using Core.Attributes;
using Core.Extensions;
using Core.Reflectors;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Core.Utility
{
    public class EnumHelper<T> : Singleton<EnumHelper<T>>
    {
        private readonly Type type = null;
        public EnumHelper() => type = typeof(T);

        public List<TAttribute> GetAttributes<TAttribute>()  where TAttribute : FieldInfoAttribute => ReflectFieldInfo<TAttribute>.Inst[type];
        public List<TAttribute> GetAttributes2<TAttribute>() where TAttribute : FieldInfoAttribute => ReflectListFieldInfo<TAttribute>.Inst[type];
        public Dictionary<object, TAttribute> GetDictionary<TAttribute>()                                 where TAttribute : FieldInfoAttribute => GetAttributes<TAttribute>().ToDictionary(d => d.RawValue, d => d);
        public Dictionary<object, TAttribute> GetDictionary<TAttribute>(Func<TAttribute, bool> condition) where TAttribute : FieldInfoAttribute => GetAttributes<TAttribute>().Where(condition).ToDictionary(d => d.RawValue, d => d);

        public Dictionary<T, TAttribute> GetDictionary2<TAttribute>()                                 where TAttribute : FieldInfoAttribute => GetAttributes<TAttribute>().ToDictionary(d => (T)d.RawValue, d => d);
        public Dictionary<T, TAttribute> GetDictionary2<TAttribute>(Func<TAttribute, bool> condition) where TAttribute : FieldInfoAttribute => GetAttributes<TAttribute>().Where(condition).ToDictionary(d => (T)d.RawValue, d => d);

        public T ParseFromString(string value, bool ignoreCase = true) => (T)Enum.Parse(typeof(T), value, ignoreCase);
    }

    public class EnumHelper<T, TAttribute> : Singleton<EnumHelper<T, TAttribute>> where TAttribute : FieldInfoAttribute
    {
        private Dictionary<object, TAttribute> dic = null;
        private Dictionary<object, TAttribute> Dic
        {
            get 
            { 
                if (dic == null)
                    dic = EnumHelper<T>.Inst.GetAttributes<TAttribute>().ToDictionary(f => f.FieldValue, f => f);
                return dic; 
            }
        }

        public TAttribute GetAttribute(T t)
        {
            Dic.TryGetValue(t, out TAttribute ta);
            return ta;
        }

        private Dictionary<object, List<TAttribute>> dic2 = null;
        private Dictionary<object, List<TAttribute>> Dic2
        {
            get
            {
                if (dic2 == null)
                    dic2 = EnumHelper<T>.Inst.GetAttributes2<TAttribute>().GroupBy(f => f.FieldValue).ToDictionary(g => g.Key, g => g.ToList());
                return dic2;
            }
        }

        public List<TAttribute> GetAttributes(T t)
        {
            Dic2.TryGetValue(t, out List<TAttribute> ta);
            return ta;
        }
    }
}