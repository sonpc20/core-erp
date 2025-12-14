using Core.Attributes;
using System;
namespace Core.Utility.MsgSerialize
{
    public class TypeBooleanSerializeProvider : TypeNormalSerializeProvider
    {
        public const short Length = 1;
        public static Type TypeObject = typeof(bool);
        protected override short LengthInDeserialize => Length;
        protected override object DoConvert(byte[] bytes) => bytes[0] == 1;
        public override Type Type => TypeObject;
        public override byte[] Serialize(object value, Type typeDetermine, PropertyIndexAttribute pia) => new byte[] { (byte)(((bool)value) ? 1 : 0) };
    }
}