using Core.Extensions;
using Core.Utility;
using System.Web;
using System.Web.Security;

namespace Core.Web.WebBase
{
    public abstract class ObjectCookie
    {
        protected virtual string Key => GetType().FullName;
        private readonly ICompressor compressor = null;
        public ObjectCookie()
        {
            compressor = CreateCompressor();
            try { compressor.Decompress(ReadValue).Deserialize(this); }
            catch { }
            OnLoad();
        }
        protected virtual ICompressor CreateCompressor() => Singleton<CompressorBase64>.Inst;
        protected virtual string ReadValue
        {
            get
            {
                var cookie = HttpContext.Current.Request.Cookies[Key];
                string value = string.Empty;
                if (!(cookie.IsNull() || cookie.Value.IsNull())) value = cookie.Value;
                return value;
            }
        }
        protected virtual void OnLoad() { }
        public void WriteCookie()
        {
            try
            {
                var value = compressor.Compress(this.Serialize());
                WriteValue(value);
            }
            catch { WriteValue(string.Empty); }
            AfterWriteCookie();
        }
        protected virtual void WriteValue(string value)
        {
            var cookie = new HttpCookie(Key)
            {
                Value   = value,
                Expires = Stw.DateNow.AddDays(1)
            };
            FormsAuthentication.SetAuthCookie(cookie.Value, true);
            HttpContext.Current.Response.Cookies.Set(cookie);
        }
        protected virtual void AfterWriteCookie() { }
    }
}