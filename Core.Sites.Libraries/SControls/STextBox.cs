using Core.Attributes;
using Core.Extensions;
using Newtonsoft.Json;
using System;

namespace Core.Sites.Libraries.SControls
{
    public class STextBox<T> : STextBox<T, STextBox<T>> { }

    public class STextBox<T, TChain> : SInputBase<T, TChain> where TChain : STextBox<T, TChain>
    {
        private readonly STextBoxOption _options = new STextBoxOption { };

        public TChain Options(Action<STextBoxOption> action) => Chain(t => action(t._options));

        protected override string Build()
        {
            if (_options.GetPlaceholder().IsNull()) _options.Placeholder(PlaceholderInput);
                                                    _options.Name(NameInput);

            return $"<div data-element='textbox' hidden {(WidthInput == 0 ? string.Empty : $"style='min-width:{WidthInput}px'")}>" +
                $"<input autocomplete='new-password' {GetDataAttribute()} />" +
                $"<div hidden>{_options.ToJson2()}</div>" +
                $"</div>";
        }
    }
    public class STextBoxOption : SOption<STextBoxOption>
    {
        [JsonProperty("suffix")] protected string _suffix { set; get; }

        public STextBoxOption Type        (TextBoxType type)  => Chain(t => t.Set("type",         type.GetFieldInfo<TextBoxType, TextBoxTypeAttribute>().Type));
        // public STextBoxOption Autocomplete(bool autocomplete) => Chain(t => t.Set("autocomplete", autocomplete ? "on" : "off"));
        public STextBoxOption MaxLength   (int maxLength)     => Chain(t => t.Set("maxlength",    maxLength));
        public STextBoxOption Suffix      (string suffix)     => Chain(t => t._suffix = suffix);
    }

    public enum TextBoxType : byte
    {
        [TextBoxType(Type = "text")]     Text     = 0,
        [TextBoxType(Type = "password")] Password = 1,
        [TextBoxType(Type = "email")]    Email    = 2,
        [TextBoxType(Type = "tel")]      Tel      = 3,
        [TextBoxType(Type = "number")]   Number   = 4,
        [TextBoxType(Type = "hidden")]   Hidden   = 5,        
    }
    public class TextBoxTypeAttribute : FieldInfoAttribute
    {
        public string Type { set; get; }
    }
}