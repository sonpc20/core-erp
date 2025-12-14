using Core.Attributes;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.UI;

namespace Core.Sites.Libraries.SControls
{
    [PersistChildren(false)]
    [ParseChildren(typeof(SButton), DefaultProperty = "Buttons")]
    public class SButton : SButtonChild
    {
        [PersistenceMode(PersistenceMode.InnerDefaultProperty)]
        [JsonProperty("items")]    public List<SButtonChild> Buttons        { set; get; }
        [JsonIgnore]               public InsertPosition     InsertPosition { set; get; }
        [JsonProperty("position")] public string             InsertPositionName => InsertPosition.GetFieldInfo<InsertPosition, InsertPositionAttribute>().Method;
    }

    [PersistChildren(false)]
    public class SButtonChild
    {
        [JsonProperty("content")]   public string       Content      { set; get; }
        [JsonProperty("cssClass")]  public string       CssClass     { set; get; }
        [JsonProperty("iconCss")]   public string       IconCss      { set; get; }
        [JsonProperty("isPrimary")] public bool         IsPrimary    { set; get; }
        [JsonProperty("click")]     public string       Click        { set; get; }

        [JsonIgnore]                public IconPosition IconPosition { set; get; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [JsonProperty("iconPosition")] public string IconPositionName => IconPosition.ToString();
    }

    public enum InsertPosition : byte
    {
        [InsertPosition(Method = "append")]  Append  = 0,
        [InsertPosition(Method = "prepend")] Prepend = 1
    }
    public class InsertPositionAttribute : FieldInfoAttribute
    {
        public string Method { set; get; }
    }

    public enum IconPosition : byte
    {
        Left  = 0,
        Right = 1
    }
}