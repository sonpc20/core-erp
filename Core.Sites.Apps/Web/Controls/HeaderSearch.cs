using Core.Extensions;
using Core.Web.WebBase;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Apps.Web.Controls
{
    public class HeaderSearch : IAjax
    {
        public void DoSearch() => Search(this.Query("term"));

        public static List<IHeaderSearchItem> Empty = new List<IHeaderSearchItem> { };

        public static void Search(string keySearch)
        {
            var searchs = keySearch.Split(' ');
            if (searchs.Length <= 1) return;

            var start = searchs[0];
            keySearch = searchs.Skip(1).JoinString(" ");

            var sourceInfo = Sources.TryGet(start);
            if (sourceInfo == null || !sourceInfo.Source._CanSearch) return;

            var data = sourceInfo.Source.Search(keySearch);
            data.Set("Items");            
            sourceInfo.Type.Set("SourceType");
        }

        public static readonly List<HeaderSearchGroup> HeaderSearchGroups = new List<HeaderSearchGroup>
        {
            new HeaderSearchGroup 
            {
                Group     = "Chức năng",
                GroupIcon = "bi bi-grid",
                Sources = new List<HeaderSearchSource> 
                {
                    new HeaderSearch_Menu { },
                    new HeaderSearch_User { },
                }
            }
        };

        public static readonly Dictionary<string, HeaderSearchSourceInfo> Sources = HeaderSearchGroups
            .SelectMany(g => g.Sources)
            .ToDictionary(s => $"@{s._StartKeySearch}", s => new HeaderSearchSourceInfo { Source = s, Type = s.GetType().Name });
    }

    public interface IHeaderSearchItem
    {
        string Title     { get; }
        string Icon      { get; }
        string Group     { get; }
        string GroupIcon { get; }
    }

    public class HeaderSearchItem : IHeaderSearchItem
    {
        public string Group     { set; get; }
        public string GroupIcon { set; get; }

        public string Title     { set; get; }
        public string Icon      { set; get; }
    }

    public class HeaderSearchGroup
    {
        public string                   Group     { set; get; }
        public string                   GroupIcon { set; get; }

        public List<HeaderSearchSource> Sources    { set; get; }
    }

    public class HeaderSearchSource
    {
        [JsonProperty("Icon")]           public string _Icon           => Icon;
        [JsonProperty("StartKeySearch")] public string _StartKeySearch => StartKeySearch;
        [JsonProperty("Label")]          public string _Label          => Label;
        [JsonProperty("CanSearch")]      public bool   _CanSearch      => CanSearch;

        protected virtual string Icon           { get; }
        protected virtual string StartKeySearch { get; }
        protected virtual string Label          { get; }
        protected virtual bool   CanSearch      { get; }

        public virtual IEnumerable<IHeaderSearchItem> Search(string keySearch) => Enumerable.Empty<IHeaderSearchItem>();
    }

    public class HeaderSearchSource<TItem> : HeaderSearchSource where TItem : IHeaderSearchItem
    {
        protected virtual int MaxLength => 2;

        sealed public override IEnumerable<IHeaderSearchItem> Search(string keySearch)
        {
            if (keySearch.Length < MaxLength) return Enumerable.Empty<IHeaderSearchItem>();
            return DoSearchs(keySearch).Cast<IHeaderSearchItem>().ToList();
        }
        protected virtual IEnumerable<TItem> DoSearchs(string keySearch) => Enumerable.Empty<TItem>();
    }

    public class HeaderSearchSourceInfo
    {
        public HeaderSearchSource Source { set; get; }
        public string             Type   { set; get; }
    }
}