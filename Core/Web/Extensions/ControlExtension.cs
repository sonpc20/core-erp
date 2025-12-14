using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
namespace Core.Web.Extensions
{
    public static class ControlExtension
    {
        public static string GetHtml(this Control ctrl)
        {
            var sb = new StringBuilder();
            using (var tw = new StringWriter(sb))
            {
                using (var hw = new HtmlTextWriter(tw)) ctrl.RenderControl(hw);
                return sb.ToString();
            }
        }

        public static IEnumerable<T> FindAllChildrenByType<T>(this Control control)
        {
            var controls = control.Controls.Cast<Control>();
            // var enumerable = controls as Control[] ?? controls.ToArray();
            return controls.OfType<T>().Concat(controls.SelectMany(ctrl => ctrl.FindAllChildrenByType<T>()));
        }
        public static TControl Find<TControl>(this Control control, string id) where TControl : Control => control.FindControl(id) as TControl;
    }
}