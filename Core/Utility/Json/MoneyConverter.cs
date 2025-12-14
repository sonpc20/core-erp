using Core.Extensions;
using Newtonsoft.Json;
using System;

namespace Core.Utility.Json
{
    public class MoneyConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(decimal);
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var value = reader.Value;
            return value == null ? 0 : Convert.ToDecimal(Convert.ToString(value).Replace(",", string.Empty));
        }
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => writer.WriteValue(((decimal)value).FormatNumber2());

        public class Null : JsonConverter
        {
            public override bool CanConvert(Type objectType) => objectType == typeof(decimal?);

            public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
            {
                var value = reader.Value;
                return value == null ? (decimal?)null : Convert.ToDecimal(Convert.ToString(value).Replace(",", string.Empty));
            }
            public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => writer.WriteValue(((decimal?)value).FormatNumber2());
        }
    }
}
