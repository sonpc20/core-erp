using Newtonsoft.Json;

namespace Core.Sites.Libraries.SControls
{
    public class SDropdown
    {
        [JsonProperty("text")]    public string Text    { set; get; }
        [JsonProperty("iconCss")] public string IconCss { set; get; }
        [JsonProperty("click")]   public string Click   { set; get; }
    }
}