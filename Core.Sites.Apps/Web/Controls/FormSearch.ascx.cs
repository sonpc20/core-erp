using Core.Extensions;
using Core.Sites.Libraries.SControls;
using Core.Web.WebBase;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;

namespace Core.Sites.Apps.Web.Controls
{
    [ParseChildren(true)]
    [PersistChildren(false)]
    public partial class FormSearch : ControlBase
    {
        [PersistenceMode(PersistenceMode.InnerDefaultProperty)]  public List<SButton> Buttons { get; set; }

        [TemplateContainer(typeof(Container)), TemplateInstance(TemplateInstance.Single)]        
        [PersistenceMode(PersistenceMode.InnerProperty)]         public ITemplate     Inputs  { set; get; }

        [TemplateContainer(typeof(Container)), TemplateInstance(TemplateInstance.Single)]
        [PersistenceMode(PersistenceMode.InnerProperty)]         public ITemplate     Content { set; get; }

        protected List<SButton> ButtonSearchs { set; get; }

        public class Container : Control, INamingContainer { }

        public override void InitData()
        {
            Buttons?.ForEach(bt => { if (bt.Content.IsNotNull()) bt.Content = bt.Content.Translate(); });

            ButtonSearchs = new List<SButton> 
            {
                new SButton { Content = "Tìm kiếm".Translate(), IconCss = "bi bi-search"    , CssClass = "e-warning", Click = "search"         },
                new SButton {                                   IconCss = "bi bi-caret-down", CssClass = "e-warning", Click = "showSearchMore" }
            };

            if (Inputs.IsNotNull())
            {
                var container = new Container();
                Inputs.InstantiateIn(container);
                plcInputs.Controls.Add(container);
                container.Controls.OfType<ControlBase>().ForEach(c => c.InitData());
            }

            if (Content.IsNotNull())
            {
                var container = new Container();
                Content.InstantiateIn(container);
                plcContent.Controls.Add(container);
                container.Controls.OfType<ControlBase>().ForEach(c => c.InitData());
            }
        }
    }
}