using Core.Extensions;
using Core.Web.Extensions;
using Core.Web.WebBase;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Core.Sites.Apps.Web.Controls
{
    [ParseChildren(true, "Cols")]
    [PersistChildren(false)]
    public partial class RowCols : ControlBase
    {
        [JsonIgnore] public string     RowCss { set; get; }
        [JsonIgnore] public List<FCol> Cols   { set; get; }
        [JsonIgnore] public object     Data   { set; get; }

        public override void InitData() => Cols.BindTo(rpCols);

        protected void RpCols_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            var fCol = e.As<FCol>();
            fCol.Format();
            if (fCol.ContentOfContainer.IsNull()) return;
            e.Find<PlaceHolder>("plc").Controls.Add(fCol.ContentOfContainer);
            fCol.FireEventBound(Data);
        }
    }

    [ParseChildren(true)]
    [PersistChildren(false)]
    public class FCol
    {
        public event Action<FCol, object> Bound;

        public int       Col                {         set; get; }
        public int       Width              {         set; get; }
        public Container ContentOfContainer { private set; get; }

        [TemplateContainer(typeof(Container))]
        [TemplateInstance(TemplateInstance.Single)]
        [PersistenceMode(PersistenceMode.InnerProperty)]
        public ITemplate Content            {         set; get; }

        public class Container : Control, INamingContainer { }

        public void FireEventBound(object data) => Bound?.Invoke(this, data);
        public void Format()
        {
            if (Content.IsNull()) return;
            ContentOfContainer = new Container();
            Content.InstantiateIn(ContentOfContainer);
        }
    }
}