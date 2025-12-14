using Core.Extensions;
using Newtonsoft.Json;

namespace Core.Sites.Libraries.SControls
{
    public class SImage<T> : SInputBase<T, SImage<T>>
    {
        [JsonProperty("enabled")]     protected bool?  _enabled  { set; get; } = true;
        [JsonProperty("width")]       protected int    _width    { get; set; } = 50;
        [JsonProperty("height")]      protected int    _height   { get; set; } = 50;
        [JsonProperty("multiple")]    protected bool   _multiple { set; get; }

        [JsonProperty("name")]        protected string _name        => NameInput;
        [JsonProperty("placeholder")] protected string _placeholder => PlaceholderInput;

        public SImage<T> Enabled (bool? enabled                  ) => Chain(t => t._enabled  = enabled);
        public SImage<T> Show    (int width = 50, int height = 50) => Chain(t => { t._width  = width; t._height = height; });
        public SImage<T> Multiple(bool multiple = true           ) => Chain(t => t._multiple = multiple);

        protected override string Build()
        {
            return $"<div data-element='imageinput' {GetDataAttribute()} hidden {(WidthInput == 0 ? string.Empty : $"style='min-width:{WidthInput}px'")}>" +                
                $"<div hidden>{this.ToJson2()}</div>" +
                $"</div>";
        }
    }
}