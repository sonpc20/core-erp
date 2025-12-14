using Core.Extensions;
using Newtonsoft.Json;
using System;

namespace Core.Sites.Libraries.SControls
{
    public class SRadio<T> : SInputBase<T, SRadio<T>>
    {
        private readonly SRadioOption _options = new SRadioOption { };

        public SRadio<T> Options(Action<SRadioOption> action) => Chain(t => action(t._options));

        protected override string Build()
        {
            if (_options.GetLabel().IsNull()) _options.Label(PlaceholderInput);
                                              _options.Name(NameInput);

            return $"<div data-element='radiobutton' hidden {(WidthInput == 0 ? string.Empty : $"style='min-width:{WidthInput}px'")}>" +
                   $"<input type='radio' {GetDataAttribute()} />" +
                   $"<div hidden>{_options.ToJson2()}</div>" +
                   $"</div>";
        }
    }

    public class SRadioOption : SOption<SRadioOption>
    {
        [JsonProperty("label")]         protected string        _Label         { set; get; }
        [JsonProperty("checked")]       protected bool?         _Checked       { set; get; }
        [JsonProperty("indeterminate")] protected bool?         _Indeterminate { set; get; }
        [JsonProperty("disabled")]      protected bool?         _Disabled      { set; get; }
        [JsonIgnore]                    protected LabelPosition _LabelPosition { set; get; }
        [JsonProperty("labelPosition")] protected string        _LabelPositionName => _LabelPosition.ToString();

        public SRadioOption Label        (string label)                => Chain(t => t._Label         = label); public string GetLabel() => _Label;
        public SRadioOption Checked      (bool @checked)               => Chain(t => t._Checked       = @checked);
        public SRadioOption Indeterminate(bool indeterminate)          => Chain(t => t._Indeterminate = indeterminate);
        public SRadioOption Disabled     (bool disabled)               => Chain(t => t._Disabled      = disabled);
        public SRadioOption LabelPosition(LabelPosition labelPosition) => Chain(t => t._LabelPosition = labelPosition);
    }
}