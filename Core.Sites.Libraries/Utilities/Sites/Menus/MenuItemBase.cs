using Newtonsoft.Json;

namespace Core.Sites.Libraries.Utilities.Sites.Menus
{
    public class MenuItemBase<T> where T : MenuItemBase<T>
    {
        [JsonIgnore]                                                 public string Label         { set; get; }
        [JsonIgnore]                                                 public string LabelCss      { set; get; }
        [JsonIgnore]                                                 public string LabelProvider { set; get; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] public string IconCssColor  { set; get; }
    }
}