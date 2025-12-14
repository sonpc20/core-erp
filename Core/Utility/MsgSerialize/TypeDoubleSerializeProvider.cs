using Core.Attributes;
using Core.Extensions;
using System;
namespace Core.Utility.MsgSerialize
{
    public class TypeDoubleSerializeProvider : TypeNormalSerializeProvider
    {
        public const short Length = 8;
        public static Type TypeObject = typeof(double);

        protected override short LengthInDeserialize => Length;
        public override Type Type => TypeObject;
        protected override object DoConvert(byte[] bytes) => BitConverter.ToDouble(bytes, 0);
        public override byte[] Serialize(object value, Type typeDetermine, PropertyIndexAttribute pia) => BitConverter.GetBytes((double)value);

        public class NullProvider : TypeDoubleSerializeProvider
        {
            new public static Type TypeObject = typeof(double?);
            public override Type Type => TypeObject;
            public override byte[] Serialize(object value, Type typeDetermine, PropertyIndexAttribute pia) => base.Serialize(value ?? 0, typeDetermine, pia);
        }
    }

    public class TypeDecimalSerializeProvider : TypeDoubleSerializeProvider
    {
        new public static Type TypeObject = typeof(decimal);
        public override Type Type => TypeObject;

        protected override object DoConvert(byte[] bytes) => base.DoConvert(bytes).To<decimal>();
        public override byte[] Serialize(object value, Type typeDetermine, PropertyIndexAttribute pia) => base.Serialize(value.To<double>(), typeDetermine, pia);

        new public class NullProvider : TypeDecimalSerializeProvider
        {
            new public static Type TypeObject = typeof(decimal?);
            public override Type Type => TypeObject;
            public override byte[] Serialize(object value, Type typeDetermine, PropertyIndexAttribute pia) => base.Serialize(value ?? 0, typeDetermine, pia);
        }
    }
}