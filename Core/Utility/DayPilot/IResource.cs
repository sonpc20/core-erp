using Newtonsoft.Json;
using System.Collections.Generic;
namespace Core.Utility.DayPilot
{
    public class Column
    {
        [JsonProperty("html")] public string Html { set; get; }
        [JsonProperty("backColor")] public string BackColor { set; get; }
        [JsonProperty("cssClass")] public string CssClass { set; get; }
    }

    public abstract class DPResource
    {
        [JsonProperty("id")] public string RId => GetId();
        [JsonProperty("name")] public string RName => GetName();
        [JsonProperty("html")] public string RHtml => GetHtml();
        [JsonProperty("toolTip")] public string RToolTip => GetToolTip();
        [JsonProperty("backColor")] public string RBackColor => GetBackColor();
        [JsonProperty("cssClass")] public string RCssClass => GetCssClass();
        [JsonProperty("dynamicChildren")] public bool RDynamicChildren => GetDynamicChildren();
        [JsonProperty("expanded")] public bool RExpanded => GetExpanded();

        private List<DPResource> children = null;
        [JsonProperty("children")] public List<DPResource> RChildren 
        { 
            get 
            {
                if (children == null) children = GetChildren();
                return children; 
            } 
        }
        [JsonProperty("columns")] public List<Column> RColumns => GetColumns();

        protected abstract string GetId();
        protected abstract string GetName();
        protected virtual string GetHtml() => string.Empty;
        protected virtual string GetToolTip() => string.Empty;
        protected virtual string GetBackColor() => string.Empty;
        protected virtual string GetCssClass() => string.Empty;
        protected virtual bool GetDynamicChildren() => false;
        protected virtual bool GetExpanded() => RChildren != null && RChildren.Count != 0;
        protected virtual List<DPResource> GetChildren() => null;
        protected virtual List<Column> GetColumns() => null;
    }
}