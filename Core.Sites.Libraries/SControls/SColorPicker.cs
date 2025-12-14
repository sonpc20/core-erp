using Core.Extensions;
using Newtonsoft.Json;
using System;

namespace Core.Sites.Libraries.SControls
{
    public class SColorPicker<T> : SInputBase<T, SColorPicker<T>>
    {
        private readonly SColorPickerOption _options = new SColorPickerOption { };

        public SColorPicker<T> Options(Action<SColorPickerOption> action) => Chain(t => action(t._options));

        protected override string Build()
        {
            _options.Name(NameInput);

            return $"<div data-element='colorpicker' hidden {(WidthInput == 0 ? string.Empty : $"style='min-width:{WidthInput}px'")}>" +
                   $"<input autocomplete='off' type='color' {GetDataAttribute()} />" +
                   $"<div hidden>{_options.ToJson2()}</div>" +
                   $"</div>";
        }
    }

    public class SColorPickerOption : SOption<SColorPickerOption>
    {
        [JsonIgnore]                    protected ColorPicker _Mode          { set; get; }
                                                                         
        [JsonProperty("disabled")]      protected bool?       _Disabled      { set; get; }
        [JsonProperty("enableOpacity")] protected bool?       _EnableOpacity { set; get; }
        [JsonProperty("showButtons")]   protected bool?       _ShowButtons   { set; get; }
        [JsonProperty("inline")]        protected bool?       _Inline        { set; get; }
        [JsonProperty("modeSwitcher")]  protected bool?       _ModeSwitcher  { set; get; }

        [JsonProperty("mode")]          protected string      _ModeName => _Mode.ToString();

        public SColorPickerOption Mode         (ColorPicker mode)   => Chain(t => t._Mode          = mode);
        public SColorPickerOption Disabled     (bool disabled)      => Chain(t => t._Disabled      = disabled);
        public SColorPickerOption EnableOpacity(bool enableOpacity) => Chain(t => t._EnableOpacity = enableOpacity);
        public SColorPickerOption ShowButtons  (bool showButtons)   => Chain(t => t._ShowButtons   = showButtons);
        public SColorPickerOption Inline       (bool inline)        => Chain(t => t._Inline        = inline);
        public SColorPickerOption ModeSwitcher (bool modeSwitcher)  => Chain(t => t._ModeSwitcher  = modeSwitcher);
    }

    public enum ColorPicker : byte
    {
        Picker  = 0,
        Palette = 1
    }
}
