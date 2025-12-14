using Core.Reflectors;
using System;
using System.Collections.Generic;
using System.Reflection;
namespace Core.Extensions
{
    public static class MemberInfoExtension
    {
        public static TAttribute GetAttribute<TAttribute>(this MemberInfo mi, bool isCache = true) where TAttribute : Attribute
        {
            if (isCache) return ReflectAttribute<MemberInfo, TAttribute>.Inst[mi];

            else
            {
                var attr = mi.GetCustomAttributes(typeof(TAttribute), true);
                return attr.Length > 0 ? attr[0].As<TAttribute>() : null;
            }
        }

        public static List<TAttribute> GetAttributes<TAttribute>(this MemberInfo mi) where TAttribute : Attribute => ReflectListAttribute<MemberInfo, TAttribute>.Inst[mi];
    }
}