using Core.Attributes;
using System;
namespace Core.Utility.MsgSerialize
{
    public class TypeSingleSerializeProvider : TypeNormalSerializeProvider
    {
        public const short Length = 4;
        public static Type TypeObject = typeof(float);
        protected override short LengthInDeserialize => Length;
        public override byte[] Serialize(object value, Type typeDetermine, PropertyIndexAttribute pia) => BitConverter.GetBytes((float)value);
        protected override object DoConvert(byte[] bytes) => BitConverter.ToSingle(bytes, 0);
        public override Type Type => TypeObject;
    }
}