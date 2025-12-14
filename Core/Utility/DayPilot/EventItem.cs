using Newtonsoft.Json;
using System;
namespace Core.Utility.DayPilot
{
    public abstract class EventItem
    {
        public virtual DateTime FromDate { set; get; }
        public virtual DateTime ToDate { set; get; }

        [JsonProperty("id")] public string EIId => GetId();
        protected abstract string GetId();

        [JsonProperty("resource")] public string EIResource => GetResourceId();
        protected abstract string GetResourceId();

        [JsonProperty("text")] public string EIText => GetText();
        protected abstract string GetText();

        [JsonProperty("complete")]
        public float Complete { set; get; } = 50;

        public string FromDateString => FromDate.ToString("yyyy-MM-ddTHH:mm:ss");
        public string ToDateString => ToDate.ToString("yyyy-MM-ddTHH:mm:ss");
        public string ToDateString1 => ToDate.ToString("yyyy/MM/dd");
    }
}