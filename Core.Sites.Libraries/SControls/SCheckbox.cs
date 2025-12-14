using Core.Extensions;
using Newtonsoft.Json;
using System;

namespace Core.Sites.Libraries.SControls
{
    public class SCheckbox<T> : SInputBase<T, SCheckbox<T>>
    {
        private readonly SCheckboxOption _options = new SCheckboxOption { };

        public SCheckbox<T> Options(Action<SCheckboxOption> action) => Chain(t => action(t._options));

        protected override string Build()
        {
            if (_options.GetLabel().IsNull()) _options.Label(PlaceholderInput);
                                              _options.Name(NameInput);

            return $"<div data-element='checkbox' hidden {(WidthInput == 0 ? string.Empty : $"style='min-width:{WidthInput}px'")}>" +
                   $"<input type='checkbox' {GetDataAttribute()} />" +
                   $"<div hidden>{_options.ToJson2()}</div>" +
                   $"</div>";
        }
    }

    public class SCheckboxOption : SOption<SCheckboxOption>
    {
        [JsonProperty("label")]         protected string        _Label         { set; get; }
        [JsonProperty("checked")]       protected bool?         _Checked       { set; get; }
        [JsonProperty("indeterminate")] protected bool?         _Indeterminate { set; get; }
        [JsonProperty("disabled")]      protected bool?         _Disabled      { set; get; }
        [JsonIgnore]                    protected LabelPosition _LabelPosition { set; get; }
        [JsonProperty("labelPosition")] protected string        _LabelPositionName => _LabelPosition.ToString();

        public SCheckboxOption Label        (string label)                => Chain(t => t._Label         = label); public string GetLabel() => _Label;
        public SCheckboxOption Checked      (bool @checked)               => Chain(t => t._Checked       = @checked);
        public SCheckboxOption Indeterminate(bool indeterminate)          => Chain(t => t._Indeterminate = indeterminate);
        public SCheckboxOption Disabled     (bool disabled)               => Chain(t => t._Disabled      = disabled);
        public SCheckboxOption LabelPosition(LabelPosition labelPosition) => Chain(t => t._LabelPosition = labelPosition);
    }

    public enum LabelPosition : byte
    {
        After  = 0,
        Before = 1
    }
}