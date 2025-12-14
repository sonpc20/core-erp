using Core.Extensions;
using Newtonsoft.Json;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Cryptography;

namespace Core.Types
{
    [ConverterOf(Target = typeof(StwId))]
    public class StwIdConverter : ShTypeConverter
    {
        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value, ShTypeCode typeCode)
        {
            switch(typeCode)
            {
                case ShTypeCode.DBNull: return null;
                case ShTypeCode.Guid  : return new StwId { Value = (Guid)value };
                case ShTypeCode.String: return new StwId { Value = Guid.Parse(Convert.ToString(value)) };
                case ShTypeCode.StwId : return value;
                default               : return null;
            }
        }
        public override ShTypeCode GetTypeCodeCanConvert() => ShTypeCode.String | ShTypeCode.Guid | ShTypeCode.DBNull | ShTypeCode.StwId;
    }

    [JsonConverter(typeof(StwIdJsonConverter))]
    public struct StwId
    {
                     public Guid Value { set; get; }
        [JsonIgnore] public bool IsEmpty => Value == Guid.Empty;

        public override string ToString() => Value.ToString();

        private static Guid NewGuidV7()
        {
            // UUIDv7 = timestamp (48 bit) + random (74 bit)
            byte[] bytes = new byte[16];

            // Lấy timestamp hiện tại (ms từ epoch)
            long unixTimeMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            // Ghi 6 byte timestamp đầu
            bytes[0] = (byte)((unixTimeMs >> 40) & 0xFF);
            bytes[1] = (byte)((unixTimeMs >> 32) & 0xFF);
            bytes[2] = (byte)((unixTimeMs >> 24) & 0xFF);
            bytes[3] = (byte)((unixTimeMs >> 16) & 0xFF);
            bytes[4] = (byte)((unixTimeMs >> 8) & 0xFF);
            bytes[5] = (byte)(unixTimeMs & 0xFF);

            // Sinh random 10 byte còn lại
            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] randomBytes = new byte[10];
                rng.GetBytes(randomBytes);
                Buffer.BlockCopy(randomBytes, 0, bytes, 6, 10);
            }

            // Gắn version = 7 (bit 4-7 của byte 6)
            bytes[6] = (byte)((bytes[6] & 0x0F) | 0x70);

            // Gắn variant = RFC 4122 (bit 6-7 của byte 8)
            bytes[8] = (byte)((bytes[8] & 0x3F) | 0x80);

            return new Guid(bytes);
        }
        public static StwId New() => new StwId { Value = NewGuidV7() };
    }

    public class StwIdJsonConverter : JsonConverter
    {
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value is StwId stwId)
            {
                if (stwId.Value == Guid.Empty) writer.WriteNull();
                else writer.WriteValue(stwId.Value.ToString());
            }
            else writer.WriteNull();
        }
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var str = reader.Value?.ToString();
            return str.IsNull() ? new StwId { } : new StwId { Value = Guid.Parse(str) };
        }
        public override bool CanConvert(Type objectType) => objectType == typeof(StwId);
    }
}