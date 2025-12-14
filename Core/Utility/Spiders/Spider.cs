using Core.Extensions;
using Fizzler.Systems.HtmlAgilityPack;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using ShHtmlDocument = HtmlAgilityPack.HtmlDocument;

namespace Core.Utility.Spiders
{
    public class Spider
    {
        public ShHtmlDocument Document { get; private set; }
        private WebRequest _web = null;
        public int TotalTry { set; get; }
        public string Url
        {
            set 
            {
                if (_web == null) _web = new WebRequest();
                var i = 0;
                while (true)
                {
                    try
                    {
                        _web.Get(value);
                        break;
                    }
                    catch(Exception ex)
                    {
                        i++;
                        if (i >= TotalTry) throw ex;
                    }
                }
                Html = _web.Content;
            }
        }
        public HtmlNode DocumentNode => Document.IsNull() ? null : Document.DocumentNode;
        public string Html
        {
            set
            {
                if (Document == null) Document = new ShHtmlDocument();
                Document.LoadHtml(value);
            }
            get => Document == null ? string.Empty : Document.DocumentNode.OuterHtml;
        }

        public IEnumerable<HtmlNode> Select(string selectorChain) => Document.DocumentNode == null ? Enumerable.Empty<HtmlNode>() : Document.DocumentNode.QuerySelectorAll(selectorChain);
        public List<HtmlNode> Find(string selectorChain) => Select(selectorChain).ToList();

        public IEnumerable<HtmlNode> Select(HtmlNode node, string selectorChain) => node.QuerySelectorAll(selectorChain);
        public List<HtmlNode> Find(HtmlNode node, string selectorChain) => Select(node, selectorChain).ToList();
    }
}