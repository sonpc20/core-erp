using Core.Sites.Libraries.SControls;
using Core.Web.WebBase.HtmlBuilders;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Apps.Web.Projects.Core.Inputs
{
    public class YearInput : SSelectItem<YearInput.Year, YearInput>
    {
        protected override List<Year> GetData() => Enumerable.Range(2023, DateTime.Today.Year - 2014).Select(i => new Year { Value = i, Text = "" + i }).ToList();
        public class Year
        {
            [DataValueField0]      public int    Value { set; get; }
            [DataTextField("Năm")] public string Text  { set; get; }
        }
    }
}