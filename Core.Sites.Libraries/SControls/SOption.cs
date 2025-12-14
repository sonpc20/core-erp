using Core.Extensions;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Core.Sites.Libraries.SControls
{
    public class SOption<TChain> : SChain<TChain> where TChain : SOption<TChain>
    {
        private Dictionary<string, object> GetHtmlAttributes()
        {
            if (_htmlAttributes == null) _htmlAttributes = new Dictionary<string, object>();
            return _htmlAttributes;
        }
        protected void Set(string key, object value) => GetHtmlAttributes()[key] = value;

        [JsonProperty("placeholder")]    protected string                     _placeholder     { set; get; }
        [JsonProperty("value")]          protected string                     _value           { set; get; }
        [JsonProperty("cssClass")]       protected string                     _cssClass        { set; get; }
        [JsonProperty("enabled")]        protected bool?                      _enabled         { set; get; } = true;
        [JsonProperty("readonly")]       protected bool?                      _readOnly        { set; get; }
        [JsonIgnore]                     protected FloatLabelType             _floatLabelType  { set; get; }
        [JsonProperty("enableRtl")]      protected bool                       _enableRtl       { set; get; }
        [JsonProperty("htmlAttributes")] protected Dictionary<string, object> _htmlAttributes  { set; get; }
        [JsonProperty("name")]           protected string                     _name               => GetName();
        [JsonProperty("floatLabelType")] protected string                     _floatLabelTypeName => _floatLabelType.ToString();

        public TChain Title         (string title)                  => Chain(t => t.Set("title", title.Translate()));
        public TChain Name          (string name)                   => Chain(t => t.Set("data-name", name)); public string GetName() => _htmlAttributes?.TryGet("data-name")?.ToString();
        public TChain Placeholder   (string placeholder)            => Chain(t => t._placeholder    = placeholder.Translate()); public string GetPlaceholder() => _placeholder;
        public TChain Value         (string value)                  => Chain(t => t._value          = value);
        public TChain CssClass      (string cssClass)               => Chain(t => t._cssClass       = cssClass);
        public TChain Enabled       (bool? enabled)                 => Chain(t => t._enabled        = enabled);
        public TChain ReadOnly      (bool? readOnly)                => Chain(t => t._readOnly       = readOnly);
        public TChain FloatLabelType(FloatLabelType floatLabelType) => Chain(t => t._floatLabelType = floatLabelType);
        public TChain EnableRtl     (bool enableRtl)                => Chain(t => t._enableRtl      = enableRtl);
    }
}