using System.Xml.Serialization;
namespace Core.Web.Resources
{
    public class LinkTag : ILinkResource
    {   
        [XmlAttribute("href")] public string Href { set; get; }
        [XmlAttribute("site")]public string Site { set; get; }
        [XmlAttribute("for")] public SourceFor SourceFor { set; get; }
        [XmlText] public string Content { set; get; }

        public string Path => Href;
    }
}
