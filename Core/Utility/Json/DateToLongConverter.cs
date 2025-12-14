using Core.Extensions;
using Newtonsoft.Json;
using System;

namespace Core.Utility.Json
{
    public class DateToSecondConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(DateTime);
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var value = reader.Value;
            return value == null ? DateTime.MinValue : Convert.ToInt64(value).GetDateTimeFromSecond();
        }
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => writer.WriteValue(((DateTime)value).GetSecondFromDateTime());

        public class Null : JsonConverter
        {
            public override bool CanConvert(Type objectType) => objectType == typeof(DateTime?);
            public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
            {
                var value = reader.Value;
                return value == null ? (DateTime?)null : Convert.ToInt64(value).GetDateTimeFromSecond();
            }
            public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => writer.WriteValue(((DateTime?)value)?.GetSecondFromDateTime());
        }
    }
    public class DateToMillisecondsConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(DateTime);
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var value = reader.Value;
            return value == null ? DateTime.MinValue : Convert.ToInt64(value).GetDateTimeFromMilliseconds();
        }
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => writer.WriteValue(((DateTime)value).GetMillisecondsFromDateTime());

        public class Null : JsonConverter
        {
            public override bool CanConvert(Type objectType) => objectType == typeof(DateTime?);
            public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
            {
                var value = reader.Value;
                return value == null ? (DateTime?)null : Convert.ToInt64(value).GetDateTimeFromMilliseconds();
            }
            public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => writer.WriteValue(((DateTime?)value)?.GetMillisecondsFromDateTime());
        }
    }
}