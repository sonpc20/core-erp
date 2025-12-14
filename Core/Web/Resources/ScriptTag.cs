using System.Xml.Serialization;
namespace Core.Web.Resources
{
    public class ScriptTag : ILinkResource
    {
        [XmlAttribute("src")] public string Src { set; get; }
        [XmlAttribute("site")] public string Site { set; get; }
        [XmlAttribute("for")] public SourceFor SourceFor { set; get; }
        [XmlText] public string Content { set; get; }

        public string Path => Src;
    }
}
