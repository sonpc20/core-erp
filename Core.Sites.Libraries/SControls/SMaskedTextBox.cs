using Core.Extensions;
using Newtonsoft.Json;
using System;

namespace Core.Sites.Libraries.SControls
{
    public class SMaskedTextBox<T> : SInputBase<T, SMaskedTextBox<T>>
    {
        private readonly SMaskedTextBoxOption _options = new SMaskedTextBoxOption { };

        public SMaskedTextBox<T> Options(Action<SMaskedTextBoxOption> action) => Chain(t => action(t._options));

        protected override string Build()
        {
            if (_options.GetPlaceholder().IsNull()) _options.Placeholder(PlaceholderInput);
                                                    _options.Name(NameInput);

            return $"<div data-element='maskedtextbox' hidden {(WidthInput == 0 ? string.Empty : $"style='min-width:{WidthInput}px'")}>" +
                   $"<input type='text' {GetDataAttribute()} />" +
                   $"<div hidden>{_options.ToJson2()}</div>" +
                   $"</div>";
        }
    }

    public class SMaskedTextBoxOption : SOption<SMaskedTextBoxOption>
    {
        [JsonProperty("suffix")]     protected string _suffix     { set; get; }
        [JsonProperty("mask")]       protected string _mask       { set; get; } // https://ej2.syncfusion.com/javascript/documentation/maskedtextbox/mask-configuration
        [JsonProperty("promptChar")] protected string _PromptChar { set; get; }

        public SMaskedTextBoxOption Mask      (string mask)       => Chain(t => t._mask       = mask);
        public SMaskedTextBoxOption PromptChar(string promptChar) => Chain(t => t._PromptChar = promptChar);
    }
}