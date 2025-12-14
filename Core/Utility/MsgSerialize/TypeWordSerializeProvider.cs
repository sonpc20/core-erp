using Core.Attributes;
using Core.Utility.Sockets;
using System;
using System.Linq;

namespace Core.Utility.MsgSerialize
{
    public class TypeWordSerializeProvider : TypeObjectSerializeProvider
    {
        public override Type Type => typeof(Word);
        public override object Deserialize(byte[] bytes, Type typeDetermine, PropertyIndexAttribute pia, ref int index)
        {
            var currentIndex = index;
            if (pia is PropertyIndexWithLengthAttribute withLengthAttribute)
            {
                index += withLengthAttribute.Length;
                return new Word(bytes
                    .Skip(currentIndex)
                    .Take(currentIndex + withLengthAttribute.Length > bytes.Length ? bytes.Length - currentIndex : withLengthAttribute.Length)
                    .ToArray());
            }
            return new Word(bytes[++index]);
        }
    }
}