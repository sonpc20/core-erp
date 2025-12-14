using System;
using System.Collections.Generic;
using System.Linq;
namespace Core.Utility.MsgSerialize
{
    public static class SerializeLibrary
    {
        private static readonly Dictionary<Type, TypeSerializeProvider> dic = Create();

        private static Dictionary<Type, TypeSerializeProvider> Create()
        {
            return new List<TypeSerializeProvider>
            {
                new TypeByteSerializeProvider(),
                new TypeInt16SerializeProvider(),
                new TypeInt32SerializeProvider(),
                new TypeInt32SerializeProvider.NullProvider(),
                new TypeSingleSerializeProvider(),
                new TypeInt64SerializeProvider(),
                new TypeStringSerializeProvider(),
                new TypeListSerializeProvider(),
                new TypeBooleanSerializeProvider(),
                new TypeGuidSerializeProvider(),
                new TypeObjectSerializeProvider(),
                new TypeEnumSerializeProvider(),
                new TypeDateTimeSerializeProvider(),
                new TypeDateTimeSerializeProvider.NullProvider(),
                new TypeDoubleSerializeProvider(),
                new TypeDoubleSerializeProvider.NullProvider(),
                new TypeDecimalSerializeProvider(),
                new TypeDecimalSerializeProvider.NullProvider(),
                new TypeWordSerializeProvider()
            }.ToDictionary(t => t.Type, t => t);
        }
        
        public static TypeSerializeProvider GetByTypeCode(Type type)
        {
            if (dic.TryGetValue(type, out TypeSerializeProvider provider))
                return provider;
            else
            {
                if (type.Name == TypeListSerializeProvider.TypeObject.Name) return dic[TypeListSerializeProvider.TypeObject];
                else if (type.IsEnum) return dic[TypeEnumSerializeProvider.TypeObject];
                else return dic[TypeObjectSerializeProvider.TypeObject];
            }
        }
    }
}
