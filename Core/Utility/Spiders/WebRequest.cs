using Core.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using SWebRequest = System.Net.WebRequest;
namespace Core.Utility.Spiders
{
    public class WebRequest
    {
        private readonly CookieContainer _cookies = new CookieContainer();
        public Spider Spider { get; } = new Spider();
        public string Content { get; private set; } = string.Empty;
        private string Crawler(string url, Action<HttpWebRequest> withRequest = null)
        {
            var httpRequest = (HttpWebRequest)SWebRequest.Create(url);
            httpRequest.CookieContainer = _cookies;
            httpRequest.KeepAlive = false;
            httpRequest.PreAuthenticate = true;
            httpRequest.ProtocolVersion = HttpVersion.Version11;
            httpRequest.UserAgent = "Mozilla/5.0 (Windows NT 6.3; rv:36.0) Gecko/20100101 Firefox/36.0";

            withRequest?.Invoke(httpRequest);

            using (var response = (HttpWebResponse)httpRequest.GetResponse())
            {
                using (var sr = new StreamReader(response.GetResponseStream()))
                {
                    return sr.ReadToEnd();
                }
            }
        }
        public WebRequest Get(string url, Action<HttpWebRequest> withRequest = null)
        {
            Content = Crawler(url, withRequest);
            Spider.Html = Content;
            return this;
        }
        public WebRequest NextPost(string url, Action<Dictionary<string, string>> dicData = null, Action<HttpWebRequest> withRequest = null)
        {
            return Get(url, request =>
            {
                var inputs = Spider.Find("input,select");

                var dic = new Dictionary<string, string>();

                inputs.Where(input => input.Attributes["name"] != null && input.Attributes["name"].Value.IsNotNull() &&
                                input.Attributes["value"] != null && input.Attributes["value"].Value.IsNotNull())
                                .ForEach(input => dic[input.Attributes["name"].Value] = input.Attributes["value"].Value);

                dicData?.Invoke(dic);

                var postData = dic.JoinString(kv => kv.Key + "=" + kv.Value, "&");

                var data = Encoding.ASCII.GetBytes(postData);
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = data.Length;

                withRequest?.Invoke(request);

                using (var stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }
            });
        }
        public static WebRequest Start(string url, Action<HttpWebRequest> withRequest = null) => new WebRequest { }.Get(url, withRequest);
    }
}