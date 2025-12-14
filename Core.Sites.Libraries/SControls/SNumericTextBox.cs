using Core.Extensions;
using Core.Sites.Libraries.Utilities.Sites;
using Newtonsoft.Json;
using System;

namespace Core.Sites.Libraries.SControls
{
    public class SNumericTextBox<T> : SInputBase<T, SNumericTextBox<T>>
    {
        private readonly SNumericTextBoxOption _options = new SNumericTextBoxOption { };

        public SNumericTextBox<T> Options(Action<SNumericTextBoxOption> action) => Chain(t => action(t._options));

        protected override string Build()
        {
            if (_options.GetPlaceholder().IsNull()) _options.Placeholder(PlaceholderInput);
                                                    _options.Name(NameInput);

            return $"<div data-element='numerictextbox' hidden {(WidthInput == 0 ? string.Empty : $"style='min-width:{WidthInput}px'")}>" +
                   $"<input type='text' {GetDataAttribute()} />" +
                   $"<div hidden>{_options.ToJson2()}</div>" +
                   $"</div>";
        }
    }

    public class SNumericTextBoxOption : SOption<SNumericTextBoxOption>
    {
        [JsonProperty("suffix")]         protected string   _suffix         { set; get; }

        [JsonProperty("value")]      new protected decimal? _value          { set; get; }
        [JsonProperty("min")]            protected decimal? _Min            { set; get; }
        [JsonProperty("max")]            protected decimal? _Max            { set; get; }
        [JsonProperty("step")]           protected decimal? _Step           { set; get; }
        [JsonProperty("decimals")]       protected int?     _Decimals       { set; get; }
        [JsonProperty("format")]         protected string   _Format         { set; get; } = "#,##0.##";
        [JsonProperty("showSpinButton")] protected bool?    _ShowSpinButton { set; get; }

        public SNumericTextBoxOption Value         (decimal? value         ) => Chain(t => t._value          = value         );
        public SNumericTextBoxOption Min           (decimal? min           ) => Chain(t => t._Min            = min           );
        public SNumericTextBoxOption Max           (decimal? max           ) => Chain(t => t._Max            = max           );
        public SNumericTextBoxOption Step          (decimal? step          ) => Chain(t => t._Step           = step          );
        public SNumericTextBoxOption Decimals      (int?     decimals      ) => Chain(t => t._Decimals       = decimals      );
        public SNumericTextBoxOption Format        (string   format        ) => Chain(t => t._Format         = format        );
        public SNumericTextBoxOption ShowSpinButton(bool?    showSpinButton) => Chain(t => t._ShowSpinButton = showSpinButton);
        public SNumericTextBoxOption Suffix        (string   suffix        ) => Chain(t => t._suffix         = suffix        );
    }

    public class SNumericTextBox : SNumericTextBox<Empty> { }
}