using Core.Extensions;
using Core.Web.Extensions;
using Core.Web.WebBase;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace Core.Sites.Apps.Web.Controls
{
    [ParseChildren(true)]
    public partial class Accordions : ControlBase
    {
        [PersistenceMode(PersistenceMode.InnerDefaultProperty), JsonIgnore] public List<Accordion>  Items   { set; get; }
        [PersistenceMode(PersistenceMode.InnerDefaultProperty), JsonIgnore] public AccordionSetting Setting { set; get; }

        public class AccordionSetting
        {
            [Browsable(false)]
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            [JsonProperty("items")] public List<Accordion> Items { private set; get; }

            public void SetItems(List<Accordion> items) => Items = items;
        }

        public override void InitData()
        {
            Items?.Select((item, index) => 
            { 
                item.SetContentId($"Accordion_{RandomId}_{index}");
                item.Format();
                return item; 
            }).Count();

            if (Setting == null) Setting = new AccordionSetting();
            Setting.SetItems(Items);
            rpItems.DoBind(Items);
        }

        protected void RpItems_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            var item    = e.As<Accordion>();
            var content = item.GetControlContent();
            if (content != null)
            {
                var plc = e.Find<PlaceHolder>("plc");
                plc.Controls.Add(content);
                plc.Controls.Cast<Control>().OfType<ControlBase>().ForEach(c => c.InitData());
            }
        }
    }

    public class Accordion
    {
        [JsonProperty("header")]   public string    Header             {         set; get; }
        [JsonProperty("iconCss")]  public string    IconCss            {         set; get; }
        [JsonProperty("expanded")] public bool      Expanded           {         set; get; }

        [JsonProperty("content")]  public string    ContentId          { private set; get; }
        [JsonIgnore]               public string    DivContent         { private set; get; }

        [JsonIgnore]               public Container ContentOfContainer { private set; get; }

        [TemplateContainer(typeof(Container))]
        [TemplateInstance(TemplateInstance.Single)]
        [PersistenceMode(PersistenceMode.InnerProperty)]
        [JsonIgnore]                public ITemplate Content            {         set; get; }
        [JsonIgnore]                public Control   Control            {         get; set; }

        public Control GetControlContent() => ContentOfContainer ?? Control;

        public void SetContentId(string contentId)
        {
            ContentId  = $"#{contentId}";
            DivContent = contentId;
        }

        public class Container : Control, INamingContainer { }

        public void Format()
        {
            if (Content.IsNotNull())
            {
                ContentOfContainer = new Container();
                Content.InstantiateIn(ContentOfContainer);
            }
        }
    }
}