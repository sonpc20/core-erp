using Core.Extensions;
using Core.Sites.Libraries.Utilities.Sites;
using Newtonsoft.Json;
using System;

namespace Core.Sites.Libraries.SControls
{
    public class SRichTextEditor<T> : SRichTextEditor<T, SRichTextEditor<T>> { }

    public class SRichTextEditor<T, TChain> : SInputBase<T, TChain> where TChain : SRichTextEditor<T, TChain>
    {
        private readonly SRichTextEditorOption _options = new SRichTextEditorOption { };

        public TChain Options(Action<SRichTextEditorOption> action) => Chain(t => action(t._options));

        protected override string Build()
        {
            if (_options.GetPlaceholder().IsNull()) _options.Placeholder(PlaceholderInput);
            _options.Name(NameInput);

            return $"<div data-element='richtexteditor' hidden {(WidthInput == 0 ? string.Empty : $"style='min-width:{WidthInput}px'")}>" +
                $"<div data-editor='content' {GetDataAttribute()}></div>" +
                $"<div hidden>{_options.ToJson2()}</div>" +
                $"</div>";
        }
    }

    public class SRichTextEditorOption : SOption<SRichTextEditorOption>
    {
        [JsonProperty("height")]   protected string _height   { set; get; }
        [JsonProperty("readonly")] protected bool?  _readonly { set; get; }

        public SRichTextEditorOption Height  (string height)      => Chain(t => t._height   = height);
        public SRichTextEditorOption ReadOnly(bool   readOnly)    => Chain(t => t._readonly = readOnly);
    }

    public class SRichTextEditor : SRichTextEditor<Empty> { }
}