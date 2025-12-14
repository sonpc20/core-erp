using Core.Attributes;
using Core.Extensions;
using System;
using System.Collections.Generic;
namespace Core.Utility.MsgSerialize
{
    public class TypeByteSerializeProvider : TypeNormalSerializeProvider
    {
        public const short Length = 1;
        public static Type TypeObject = typeof(byte);
        protected override short LengthInDeserialize => Length;
        public override byte[] Serialize(object value, Type typeDetermine, PropertyIndexAttribute pia) => new byte[] { (byte)value };
        protected override object DoConvert(byte[] bytes) => bytes[0];
        public override Type Type => TypeObject;
        public override string SerializeToString(object value, Type typeDetermine, PropertyIndexAttribute pia)
        {
            if (value is byte) return value.ToString();
            if (!(value is List<byte> data)) return string.Empty;
            return data.JoinString(b => b);
        }
    }
}