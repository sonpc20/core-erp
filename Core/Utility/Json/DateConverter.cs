using Core.Extensions;
using Newtonsoft.Json;
using System;

namespace Core.Utility.Json
{
    public class DateConverter : DateTimeConverter
    {
        private const string ddMMyyyy = "dd/MM/yyyy";        
        protected override string Format => ddMMyyyy;
    }
    public class DateTimeConverter : JsonConverter
    {
        private const string ddMMyyyy = "dd/MM/yyyy HH:mm";
        sealed public override bool CanConvert(Type objectType) => objectType == typeof(DateTime);
        sealed public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) => reader.Value.To<DateTime>();
        sealed public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => writer.WriteValue(((DateTime)value).ToString(Format));
        protected virtual string Format => ddMMyyyy;
    }

    public class DateNullConverter : DateTimeNullConverter
    {
        private const string ddMMyyyy = "dd/MM/yyyy";
        protected override string Format => ddMMyyyy;
    }
    public class DateTimeNullConverter : JsonConverter
    {
        private const string ddMMyyyy = "dd/MM/yyyy HH:mm";
        sealed public override bool CanConvert(Type objectType) => objectType == typeof(DateTime?);
        sealed public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) => reader.Value.To<DateTime?>();
        sealed public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => writer.WriteValue(((DateTime?)value)?.ToString(Format));
        protected virtual string Format => ddMMyyyy;

        public class OnlyTime : DateTimeNullConverter
        {
            protected override string Format => "HH:mm";
        }
    }
}