using Core.Business.Entities;
using Core.Sites.Libraries.Business;
using Core.Web;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Web.UI;

namespace Core.Sites.Libraries.Utilities.Sites.Menus
{
    [ParseChildren(typeof(GroupMenu), DefaultProperty = "Groups")]
    [PersistChildren(true)]
    public class MenuTop
    {
        [PersistenceMode(PersistenceMode.InnerDefaultProperty)]
        public List<GroupMenu> Groups      { set; get; }        

        public SessionType     SessionType { set; get; }

        public string          MenuUrl     { set; get; }
        public string          Module      { set; get; }
        public string          Icon        { set; get; }

        private string title = string.Empty;
        public string Title
        {
            set { title = value; /*urlVirtual = title.UnicodeFormat();*/ }
            get => title;
        }

        //private string urlVirtual = string.Empty;

        //[Browsable(false)]
        //[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        //public string  UrlVirtual => MenuUrl.IsNull() ? urlVirtual : MenuUrl;

        [JsonIgnore] public List<int> ListPers => Per.Full;
        [JsonIgnore] public PathItem  ModulePath { set; get; }
    }
}