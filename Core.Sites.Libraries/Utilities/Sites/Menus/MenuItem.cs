using Core.Extensions;
using Core.Sites.Libraries.Business;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;

namespace Core.Sites.Libraries.Utilities.Sites.Menus
{
    public class MenuItem : MenuItemBase<MenuItem>, IUrlVirtual
    {
        private string urlVirtual = string.Empty;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [JsonIgnore] public string UrlVirtual => Url.IsNull() ? urlVirtual : Url;

        [JsonIgnore] public string Url { set; get; }

        private string title = string.Empty;
        public string Title
        {
            set { title = value; urlVirtual = title.UnicodeFormat(); }
            get => title;
        }

        public string Icon { set; get; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [JsonIgnore] public List<int> ListPers { set; get; } = Core.Business.Entities.Per.Full;
        [JsonIgnore] public string Per
        {
            set => ListPers = value.SplitTo<int>();
            get => ListPers.JoinString(p => p);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [JsonIgnore] public List<int> ListPersExcludeAssign { set; get; } = new List<int> { };
        [JsonIgnore] public string PersIgnore
        {
            set => ListPersExcludeAssign = value.SplitTo<int>();
            get => ListPersExcludeAssign.JoinString(p => p);
        }

        [JsonIgnore] public string Pers       { set; get; }
                     public string Module     { set; get; }
        [JsonIgnore] public bool   HideAssign { set; get; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [JsonIgnore] public PathItem ModulePath { set; get; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MenuUrl => UrlHelper.GetUrl(UrlVirtual);

        private IEnumerable<MenuItemLabel> labelTexts = null;
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [JsonIgnore] public IEnumerable<MenuItemLabel> LabelTexts
        {
            get
            {
                if (labelTexts == null)
                {
                    if (LabelProvider.IsNotNull())
                    {
                        var provider = PortalContext.IMenuListLabels.TryGet(LabelProvider);
                        if (provider != null) labelTexts = provider.GetLabels(this);
                    }
                }
                return labelTexts;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public GroupMenu GroupMenu { set; get; }
    }
    public class MenuItemLabel
    {
        public string BgColorCss { set; get; }
        public string Text       { set; get; }
    }
    public interface IMenuListLabel
    {
        IEnumerable<MenuItemLabel> GetLabels(MenuItem t);
    }

    public interface IUrlVirtual
    {
        string    UrlVirtual { get; }
        List<int> ListPers   { get; }
        PathItem  ModulePath { get; }
    }
}