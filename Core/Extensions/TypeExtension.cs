using Core.Attributes;
using Core.Reflectors;
using Core.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
namespace Core.Extensions
{
    public static class TypeExtension
    {
        public static List<PropertyInfo> GetListProperties(this Type type) => ReflectTypeListProperty.Inst[type];
        public static List<PropertyInfo> GetPropertiesPublic(this Type type) => ReflectTypeListPropertyPublic.Inst[type];
        public static TAttribute GetClassInfoAttribute<TAttribute>(this Type type) where TAttribute : ClassInfoAttribute => ReflectClassInfo<TAttribute>.Inst[type];
        public static List<Pair<PropertyInfo, TAttribute>> GetListPairPropertyAttribute<TAttribute>(this Type type) where TAttribute : Attribute => ReflectTypeListPropertyWithAttribute<TAttribute>.Inst[type];
        public static List<Pair<PropertyInfo, List<TAttribute>>> GetListPairPropertyListAttribute<TAttribute>(this Type type) where TAttribute : Attribute => ReflectTypeListPropertyWithListAttribute<TAttribute>.Inst[type];
        public static object CreateInstance(this Type type, params object[] param) => Activator.CreateInstance(type, param);
        public static T CreateInstance<T>(this Type type, params object[] param) => (T)type.CreateInstance(param);
        public static bool CompareType(this Type t1, Type t2)
        {
            while (t1 != null)
            {
                if (t1 == t2) return true;
                t1 = t1.BaseType;
            }
            return false;
        }
        public static bool HasInterface(this Type type, Type typeInterface) => type.GetInterfaces().Contains(typeInterface);
        public static bool IsGenericTypeOf(this Type toCheck, Type generic)
        {
            while (toCheck != null && toCheck != typeof(object))
            {
                var cur = toCheck.IsGenericType ? toCheck.GetGenericTypeDefinition() : toCheck;
                if (generic == cur)
                {
                    return true;
                }
                toCheck = toCheck.BaseType;
            }
            return false;
        }
        public static string GetTypeName(this Type type)
        {
            var assemblyName = type.Assembly.FullName.Split(',')[0]; // AssemblyName
            return type.FullName.Replace("{0}.".Frmat(assemblyName), string.Empty);
        }
        public static string GetTypeNameWithAssembly(this Type type)
        {
            var assemblyName = type.Assembly.FullName.Split(',')[0]; // AssemblyName
            return type.FullName + "," + assemblyName;
        }
        public static object GetDefault(this Type type)
        {
            if (type.IsValueType)
                return Activator.CreateInstance(type);
            return null;
        }
    }
}