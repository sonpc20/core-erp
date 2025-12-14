using Core.Extensions;
using Core.Web.Extensions;
using Core.Web.WebBase;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Core.Sites.Apps.Web.Controls
{
    [ParseChildren(true)]
    public partial class Tabs : ControlBase
    {
        [PersistenceMode(PersistenceMode.InnerDefaultProperty), JsonIgnore] public List<Tab>  Items   { set; get; }
        [PersistenceMode(PersistenceMode.InnerProperty),        JsonIgnore] public TabSetting Setting { get; set; }
                                                                            public int        Mt      { set; get; } = 1;

        public class TabSetting
        {
            [JsonProperty("height")]           public string    Height           { set; get; }
            [JsonProperty("width")]            public string    Width            { set; get; }
            [JsonProperty("selectedItem")]     public int       SelectedItem     { set; get; }
            [JsonProperty("cssClass")]         public string    CssClass         { set; get; }
            [JsonProperty("showCloseButton")]  public bool      ShowCloseButton  { set; get; }
            [JsonIgnore]                       public Overflow  OverflowMode     { set; get; } = Overflow.Scrollable;
            [JsonProperty("overflowMode")]     public string   _OverflowMode    => OverflowMode.ToString();
            [JsonIgnore]                       public Placement HeaderPlacement  { set; get; } = Placement.Top;
            [JsonProperty("headerPlacement")]  public string   _HeaderPlacement => HeaderPlacement.ToString();
            [JsonProperty("allowDragAndDrop")] public bool      AllowDragAndDrop { set; get; }
            [JsonProperty("headerToPopup")]    public bool      HeaderToPopup    { set; get; }
        }

        public override void InitData()
        {
            if (Items.IsNull()) return;

            var itemsCanShow = Items.Select((item, i) => { item.Format() ; return item; }).Where(item => item.Show).ToList();
            rpLi.DoBind(itemsCanShow);
            rpContent.DoBind(itemsCanShow);

            //if (TabExtend.IsNotNull())
            //{
            //    var container = new Container();
            //    TabExtend.InstantiateIn(container);
            //    plcTabExtend.Controls.Add(container);
            //}
        }

        protected void RpContent_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            var tab = e.As<Tab>();
            var content = tab.ContentOfContainer;
            if (content != null)
            {                
                e.Find<PlaceHolder>("plc").Controls.Add(content);
                tab.OnBeforeInitModule();
                content.Controls.Cast<Control>().OfType<ControlBase>().ForEach(c => c.InitData());
            }
        }

        //[TemplateContainer(typeof(Container))]
        //[TemplateInstance(TemplateInstance.Single)]
        //[PersistenceMode(PersistenceMode.InnerProperty)]
        //public ITemplate TabExtend { set; get; }

        //public class Container : Control, INamingContainer { }

        public enum Overflow  : byte { Scrollable, Popup, MultiRow }
        public enum Placement : byte { Top, Bottom, Left, Right }
    }

    [ParseChildren(true)]
    [PersistChildren(false)]
    public partial class Tab
    {
        [JsonProperty("name")]          public string    Name               {         set; get; }
        [JsonProperty("module")]        public string    Module             {         set; get; }
        [JsonProperty("beforeInit")]    public string    BeforeInit         {         set; get; }
        [JsonProperty("afterInit")]     public string    AfterInit          {         set; get; }
        [JsonProperty("eventShow")]     public string    EventShow          {         set; get; }
        [JsonProperty("customerData")]  public string    CustomerData       {         set; get; }
        [JsonProperty("canLoadModule")] public string    CanLoadModule      {         set; get; }
        [JsonProperty("calHeight")]     public string    CalHeight          {         set; get; }
        [JsonProperty("deactived")]     public string    Deactived          {         set; get; }
        [JsonIgnore]                    public string    Text               {         set; get; }
        [JsonIgnore]                    public string    Icon               {         set; get; }                     
        [JsonIgnore]                    public bool      Translate          {         set; get; } = true;
        [JsonIgnore]                    public bool      Show               { private set; get; } = true;
        [JsonIgnore]                    public Container ContentOfContainer { private set; get; }

        [TemplateContainer(typeof(Container))]
        [TemplateInstance(TemplateInstance.Single)]
        [PersistenceMode(PersistenceMode.InnerProperty)]
        [JsonIgnore]                    public ITemplate Content            {         set; get; }

        public event Func<bool>           CanShow;
        public event Func<string, string> FormatText;
        public event Func<string>         GetModule;

        public event Action<Container> BeforeInitModule;
        public void OnBeforeInitModule() => BeforeInitModule?.Invoke(ContentOfContainer);

        public class Container : Control, INamingContainer { }

        public void Format()
        {
            if (Text.IsNotNull() && Translate) Text   = Text.Translate();
            if (FormatText.IsNotNull())        Text   = FormatText.Invoke(Text);
            if (GetModule.IsNotNull())         Module = GetModule.Invoke();

            if (Module.IsNotNull())
            {
                if (BeforeInit   .IsNull()) BeforeInit    = $"beforeInit_{Module}";
                if (AfterInit    .IsNull()) AfterInit     = $"afterInit_{Module}";
                if (CustomerData .IsNull()) CustomerData  = $"customerData_{Module}";
                if (EventShow    .IsNull()) EventShow     = $"eventShow_{Module}";
                if (CanLoadModule.IsNull()) CanLoadModule = $"canLoadModule_{Module}";
                if (CalHeight    .IsNull()) CalHeight     = $"calHeight_{Module}";
                if (Deactived    .IsNull()) Deactived     = $"deactived_{Module}";
            }

            if (CanShow.IsNotNull()) Show = CanShow.Invoke();
            if (Content.IsNull()) return;
            if (Show)
            {
                ContentOfContainer = new Container();
                Content.InstantiateIn(ContentOfContainer);
            }
        }
    }
}