using Core.Attributes;
using System;
namespace Core.Utility.MsgSerialize
{
    public class TypeInt64SerializeProvider : TypeNormalSerializeProvider
    {
        public const short Length = 8;
        public static Type TypeObject = typeof(long);
        protected override short LengthInDeserialize => Length;
        public override byte[] Serialize(object value, Type typeDetermine, PropertyIndexAttribute pia) => BitConverter.GetBytes((long)value);
        protected override object DoConvert(byte[] bytes) => BitConverter.ToInt64(bytes, 0);
        public override Type Type => TypeObject;
    }
}
