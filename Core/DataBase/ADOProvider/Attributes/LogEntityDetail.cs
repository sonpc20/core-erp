using Newtonsoft.Json;

namespace Core.DataBase.ADOProvider.Attributes
{
    public class LogEntityDetail
    {
        [JsonProperty("f")]  public string Field    { set; get; } // Tên trường bị thay đổi trong DataBase
        [JsonProperty("nm")] public string Name     { set; get; }  // Nhãn label
        [JsonProperty("ov")] public object OldValue { set; get; }
        [JsonProperty("nv")] public object NewValue { set; get; }
        [JsonProperty("tr")] public string TypeRef  { set; get; }
    }
}