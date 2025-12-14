using Core.Attributes;
using Core.Extensions;
using Core.Utility;
using Core.Web.Extensions;
using System;
using System.Web;

namespace Core.Business
{
    public class UserCookie
    {
        [PropertyIndex(Index = 0)] public string UserIds { set; get; }
        [PropertyIndex(Index = 1)] public string Ip { set; get; }
        [PropertyIndex(Index = 2)] public string Browser { set; get; }
        [PropertyIndex(Index = 3)] public string Version { set; get; }
        [PropertyIndex(Index = 4)] public DateTime CreatedDate { set; get; }
        private static readonly string Password = "1122211HaHiHiHa123@!@!!!@@!#$1111111";
        public static string Encryt(string userIds)
        {
            var uc = new UserCookie
            {
                UserIds = userIds,
                Ip = HttpContext.Current.Request.GetVisitorIPAddress(),
                Browser = HttpContext.Current.Request.Browser.Browser,
                Version = HttpContext.Current.Request.Browser.Version,
                CreatedDate = Stw.DateNow
            };
            var encrypt1 = uc.SerializeToString().Encryt();
            return Cryptography.EncryptDataByTripleDES(encrypt1, Password);
        }
        public static string Decrypt(string token, bool checkRequest = true)
        {
            try
            {
                var decrypt1 = Cryptography.DecryptDataByTripleDES(token, Password);
                var uc = decrypt1.Decrypt().Deserialize<UserCookie>();
                if (checkRequest)
                    return uc.Ip == HttpContext.Current.Request.GetVisitorIPAddress() &&
                           uc.Browser == HttpContext.Current.Request.Browser.Browser &&
                           uc.Version == HttpContext.Current.Request.Browser.Version &&
                           (Stw.DateNow - uc.CreatedDate).TotalHours <= 12
                        ? uc.UserIds : string.Empty;

                return uc.UserIds;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}