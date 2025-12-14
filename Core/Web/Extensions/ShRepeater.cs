using System.Web.UI.WebControls;
namespace Core.Web.Extensions
{
    public class ShRepeater : Repeater
    {
        public object State { get; set; }
        public string Tag { get; set; }

        sealed protected override void OnItemDataBound(RepeaterItemEventArgs e)
        {
            base.OnItemDataBound(e);
            if (!e.IsItem()) return;
            ItemDataBound?.Invoke(this, e);            
        }
        new public event RepeaterItemEventHandler ItemDataBound;
    }
}