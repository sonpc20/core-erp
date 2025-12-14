using Core.Extensions;
using Newtonsoft.Json;
using System;

namespace Core.Utility.Json
{
    public class IntConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(int);
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var value = Convert.ToString(reader.Value);
            if (value.IsNull()) return 0;
            return Convert.ToInt32(value);
        }
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => writer.WriteValue(value);
    }

    public class BoolConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(bool);
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var value = Convert.ToString(reader.Value);
            if (value.IsNull()) return false;
            return Convert.ToBoolean(value);
        }
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => writer.WriteValue(value);
    }
}