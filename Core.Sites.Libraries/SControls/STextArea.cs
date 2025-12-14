using Core.Extensions;
using Newtonsoft.Json;
using System;

namespace Core.Sites.Libraries.SControls
{
    public class STextArea<T> : SInputBase<T, STextArea<T>>
    {
        private readonly STextAreaOption _options = new STextAreaOption { };
        [JsonProperty("height")] protected int? _height { set; get; }

        public STextArea<T> Options(Action<STextAreaOption> action) => Chain(t => action(t._options));
        public STextArea<T> Height(int height) => Chain(t => t._height = height);
        protected override string Build()
        {
            if (_options.GetPlaceholder().IsNull()) _options.Placeholder(PlaceholderInput);
                                                    _options.Name(NameInput);

            return $"<div data-element='textarea' hidden {(WidthInput == 0 ? string.Empty : $"style='min-width:{WidthInput}px'")}>" +
                $"<textarea {GetDataAttribute()} {(_height > 0 ? $"style='height:{_height}px'" : "")}></textarea>" +
                $"<div hidden>{_options.ToJson2()}</div>" +
                $"</div>";
        }
    }

    public class STextAreaOption : SOption<STextAreaOption>
    {
        [JsonProperty("rows")]       protected int        _Rows       { set; get; }
        [JsonProperty("cols")]       protected int        _Cols       { set; get; }
        
        [JsonIgnore]                 protected ResizeMode _ResizeMode { set; get; }
        [JsonProperty("maxLength")]  protected int?       _MaxLength  { set; get; }
        [JsonProperty("resizeMode")] protected string     _ResizeModeName => _ResizeMode.ToString();

        public STextAreaOption Rows      (int        rows      ) => Chain(t => t._Rows       = rows      );
        public STextAreaOption Cols      (int        cols      ) => Chain(t => t._Cols       = cols      );
        public STextAreaOption ResizeMode(ResizeMode resizeMode) => Chain(t => t._ResizeMode = resizeMode);
        public STextAreaOption MaxLength (int        maxLength ) => Chain(t => t._MaxLength  = maxLength );
        
    }

    public enum ResizeMode : byte
    {
        None       = 0,
        Both       = 1,
        Vertical   = 2,
        Horizontal = 3
    }
}