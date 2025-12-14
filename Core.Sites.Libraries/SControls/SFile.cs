using Core.Extensions;
using Core.Sites.Libraries.Utilities.Sites;
using System;

namespace Core.Sites.Libraries.SControls
{
    public class SFile<T> : STextBox<T, SFile<T>>
    {
        private readonly SFileOption _options = new SFileOption { };
        public SFile<T> Options(Action<SFileOption> action) => Chain(t => action(t._options));

        protected override string Build()
        {
            if (_options.GetPlaceholder().IsNull()) _options.Placeholder(PlaceholderInput);
            _options.Name(NameInput);

            return $"<div data-element='file-input' hidden {(WidthInput == 0 ? string.Empty : $"style='min-width:{WidthInput}px'")}>" +
                   $"<input type='text' {GetDataAttribute()} />" +
                   $"<div hidden>{_options.ToJson2()}</div>" +
                   $"</div>";
        }
    }

    public class SFileOption : SOption<SFileOption>
    {

    }

    public class SFile : SFile<Empty> { }
}