using Core.Extensions;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;

namespace Core.Sites.Libraries.SControls
{
    public class SModule : Html<SModule>
    {
        [JsonProperty("module")] protected string _module { set; get; }
        [JsonProperty("name")]   protected string _name   { set; get; }
                                 protected bool   _deny   { set; get; }

        [JsonProperty("data")]   protected object DataOfModule => data;

        public SModule Module(string module) => Chain(t => t._module = module);
        public SModule Name  (string name  ) => Chain(t => t._name   = name);
        public SModule Data  (object data  ) => Chain(t => t.data    = data.ToDictionary());

        public override string ToString()
        {
            if (_name.IsNull()) _name = _module;
            return $"<div hidden data-element='module'{(_deny ? " data-deny" : "")}>" +
                $"<div data-form='content'></div>" +
                $"<div hidden>{this.ToJson2()}</div>" +
                $"</div>";
        }
    }
}