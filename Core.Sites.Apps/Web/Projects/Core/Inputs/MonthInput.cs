using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.SControls;
using Core.Web.WebBase.HtmlBuilders;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Apps.Web.Projects.Core.Inputs
{
    public class MonthInput : SSelectItem<MonthInput.Month, MonthInput>
    {
        protected override List<Month> GetData() => Enumerable.Range(1, 12).Select(i => new Month { Value = i, Text = PortalContext.GetLabel("Tháng " + i) }).ToList();

        public class Month 
        {
            [DataValueField0]        public int    Value { set; get; }
            [DataTextField("Tháng")] public string Text  { set; get; }
        }
    }
}