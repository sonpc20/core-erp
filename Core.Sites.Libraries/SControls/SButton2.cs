using Core.Extensions;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Core.Sites.Libraries.SControls
{
    public class SButtonPanel : IHtml
    {
        protected List<SButton2> Buttons { set; get; } = new List<SButton2> { };

        public SButtonPanel Button(Action<SButton2> btn)
        {
            var button = new SButton2();
            btn?.Invoke(button);
            Buttons.Add(button);
            return this;
        }

        public override string ToString() => $"<div data-element='button' hidden>" +
                $"<div hidden>{Buttons.ToJson2()}</div>" +
                $"</div>";
    }

    public class SButton2 : SButton<SButton2>
    {
        [JsonProperty("items")] protected List<SButtonChild2> Buttons { set; get; }
        public SButton2 Child(Action<SButtonChild2> onChild)
        {
            var child = new SButtonChild2();
            if (Buttons.ListEmpty()) Buttons = new List<SButtonChild2>();
            Buttons.Add(child);
            onChild?.Invoke(child);
            return this;
        }

        public SButton2 Success() => CssClass("e-success");
        public SButton2 Info   () => CssClass("e-info");
        public SButton2 Danger () => CssClass("e-danger");
        public SButton2 Primary() => CssClass("e-primary");
        public SButton2 Warning() => CssClass("e-warning");
    }
    public class SButtonChild2 : SButton<SButtonChild2> { }
    public class SButton<TChain> : Html<TChain> where TChain : SButton<TChain>
    {
        [JsonProperty("content")]   protected string                     _content      { set; get; }
        [JsonProperty("cssClass")]  protected string                     _cssClass     { set; get; }
        [JsonProperty("iconCss")]   protected string                     _iconCss      { set; get; }
        [JsonProperty("isPrimary")] protected bool                       _isPrimary    { set; get; }
        [JsonProperty("click")]     protected string                     _click        { set; get; }
        [JsonProperty("me")]        protected bool?                      _me           { set; get; }
        [JsonProperty("form")]      protected string                    _form          { set; get; }
        [JsonProperty("disabled")]  protected bool?                     _disabled      { set; get; }
        [JsonProperty("width")]     protected string                    _width         { set; get; }

        [JsonIgnore]                protected IconPosition               _iconPosition { set; get; }
        [JsonProperty("dataClick")] protected Dictionary<string, object> DataClick => data;

        public TChain Content     (string       content     ) => Chain(t => t._content      = content      );
        public TChain CssClass    (string       cssClass    ) => Chain(t => t._cssClass     = cssClass     );
        public TChain IconCss     (string       iconCss     ) => Chain(t => t._iconCss      = iconCss      );
        public TChain IsPrimary   (bool         isPrimary   ) => Chain(t => t._isPrimary    = isPrimary    );
        public TChain Click       (string       click       ) => Chain(t => t._click        = click        );
        public TChain IconPosition(IconPosition iconPosition) => Chain(t => t._iconPosition = iconPosition );
        public TChain Me          (bool?        me          ) => Chain(t => t._me           = me           );
        public TChain Form        (string       form        ) => Chain(t => t._form         = form         );
        public TChain Disabled    (bool?        disabled    ) => Chain(t => t._disabled     = disabled     );
        public TChain Width       (string       width       ) => Chain(t => t._width        = width        );
    }
}
/*
 Button(btn => btn.Content("Test").Click("Method1").Child(child => child.Content("Test").Click("Method1")))
.Button(btn => btn....)
 */