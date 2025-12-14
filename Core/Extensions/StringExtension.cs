using Core.Utility;
using Core.Utility.Language;
using Core.Web.WebBase;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;

namespace Core.Extensions
{
    public static class StringExtension
    {
        private const string HARMLESS_TAGS = "</?(?i:script|embed|object|frameset|frame|iframe|meta|link|style)(.|\\n)*?>";
        private const string VIETNAM_CHARS = "àáảãạâầấẩẫậăằắẳẵặèéẻẽẹêềếểễệđìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵÀÁẢÃẠÂẦẤẨẪẬĂẰẮẲẴẶÈÉẺẼẸÊỀẾỂỄỆĐÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴÂĂĐÔƠƯ";
        private const string ENGLISH_CHARS = "aaaaaaaaaaaaaaaaaeeeeeeeeeeediiiiiooooooooooooooooouuuuuuuuuuuyyyyyAAAAAAAAAAAAAAAAAEEEEEEEEEEEDIIIOOOOOOOOOOOOOOOOOOOUUUUUUUUUUUYYYYYAADOOU";
        private static readonly Regex REGEX_BETWEEN_TAGS = new Regex(@">(?! )\s+", RegexOptions.Compiled);
        private static readonly Regex REGEX_LINE_BREAKS = new Regex(@"([\n\s])+?(?<= {2,})<", RegexOptions.Compiled);
        private const string REX_NUMERIC = @"^[+-]?(\d+(\.\d*)?|\.\d+)$";// @"^[0-9]\d*\.?[0]*$";
        private const string REX_VALID_EMAIL = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";
        private const string REX_VALID_VIETNAM_PHONE_NUMBER = @"([0|+84][1|2|3|4|5|6|7|8|9])+([0-9]{8,9})\b";
        private const string REGEX_STRONG_PASSWORD_CERTIFICATE = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*])[A-Za-z\d!@#$%^&*]{8,}";

        public static string DoTrim(this string str) => (str ?? string.Empty).Trim();
        public static List<T> SplitTo<T>(this string str)
        {
            if (str.IsNull()) return new List<T> { };
            return str.Split(',').Select(t => t.To<T>()).ToList();
        }
        public static object CreateInstance(this string str) => Activator.CreateInstance(Type.GetType(str));
        public static T CreateInstance<T>(this string str, bool hasBuild = false) where T : class => str.CreateInstance(hasBuild).As<T>();
        public static object CreateInstance(this string str, bool hasBuild)
        {
            if (hasBuild)
            {
                var strs = str.Split(',');
                str = "{0}.{1},{0}".Frmat(strs[0], strs[1]);
            }
            return str.CreateInstance();
        }
        public static string Frmat(this string str, params object[] @params) => string.Format(str, @params);
        public static bool IsNull(this string str) => string.IsNullOrEmpty(str);
        public static bool IsNotNull(this string str) => !string.IsNullOrEmpty(str);
        public static string WhenEmpty(this string str, Func<string> action) => str.IsNull() ? action() : str;
        public static string WhenEmpty(this string str, string whenEmpty) => str.WhenEmpty(() => whenEmpty);
        public static string Encryt(this string str)
        {
            var encrypt = AAAABBBCCCC.Inst.AbcXyz(str);
            return Convert.ToBase64String(Encoding.UTF8.GetBytes($"{encrypt.T1}@{encrypt.T2}"));
        }
        public static string Decrypt(this string str)
        {
            if (str == null) return string.Empty;
            str = Encoding.UTF8.GetString(Convert.FromBase64String(str));
            var data = str.Split('@');
            return data.Length == 2 ? AAAABBBCCCC.Inst.Zyxcba(data[0], data[1]) : string.Empty;
        }
        public static string EncryptPassword(this string str) => FormsAuthentication.HashPasswordForStoringInConfigFile(str, "MD5");
        public static string TrimXss(this string html)
        {
            var value = Regex.Replace(html, @"<(.|\n)*?>", string.Empty);
            value = Regex.Replace(value, @"<[^>]+>|&nbsp;", string.Empty);
            value = Regex.Replace(value, @"\s{2,}", " ");
            return value.DoTrim().TrimMultipleWhiteSpace();
        }
        public static string SubWord(this string words, int totalWord) => string.Join(" ", words.Split(' ').Take(totalWord).ToArray());
        public static string UnicodeFormatSMS(this string s)
        {
            string retVal = string.Empty;
            int pos;
            for (int i = 0; i < s.Length; i++)
            {
                pos = VIETNAM_CHARS.IndexOf(s[i].ToString());
                if (pos >= 0) retVal += ENGLISH_CHARS[pos];
                else retVal += s[i];
            }
            return retVal;
        }
        public static string UnicodeFormat(this string s)
        {
            if (s.IsNull()) return string.Empty;
            string retVal = string.Empty;
            int pos;
            for (int i = 0; i < s.Length; i++)
            {
                pos = VIETNAM_CHARS.IndexOf(s[i].ToString());
                if (pos >= 0) retVal += ENGLISH_CHARS[pos];
                else retVal += s[i];
            }
            string temp = retVal;
            for (int i = 0; i < retVal.Length; i++)
            {
                pos = Convert.ToInt32(retVal[i]);
                if (!((pos >= 97 && pos <= 122) || (pos >= 65 && pos <= 90) || (pos >= 48 && pos <= 57) || pos == 32))
                    temp = temp.Replace(retVal[i].ToString(), string.Empty);
            }
            temp = temp.Replace(" ", "-");
            while (temp.EndsWith("-")) temp = temp.Substring(0, temp.Length - 1);
            while (temp.IndexOf("--") >= 0) temp = temp.Replace("--", "-");
            retVal = temp;
            retVal = retVal.Replace("\"", string.Empty);
            retVal = retVal.Replace("'", string.Empty);
            return retVal.ToLower();
        }
        public static int LastIndexOf(this byte[] bytes, int end, string pattern)
        {
            int total;
            int current = total = pattern.Length - 1;
            for (var i = end - 1; i >= 0; i--)
            {
                if (bytes[i] == pattern[current])
                {
                    current--;
                    if (current == -1) return i;
                }
                else current = total;
            }
            return -1;
        }
        public static Guid ToGuid(this string str)
        {
            try { return new Guid(str); }
            catch { return Guid.Empty; }
        }
        public static List<string> SubToWords(this string str, int length)
        {
            var list = new List<string>();
            while (str.Length >= length)
            {
                list.Add(str.Substring(0, length));
                str = str.Substring(length, str.Length - length);
            }

            if (str.Length != 0)
            {
                if (list.Count == 0) list.Add(str);
                else list[list.Count - 1] += str;
            }
            return list;
        }
        public static string GetOnlyDigital(this string str) => Regex.Replace(str, @"[^\d]", string.Empty);
        public static string FormatNumberFirstZezo(this int number, string fix)
        {
            if (number == 0) return string.Empty;
            return (number >= 10 ? number.ToString() : $"0{number}") + fix;
        }
        public static string AddZero(this int number) => number >= 10 ? number.ToString() : $"0{number}";
        public static string AddZero(this byte number) => number >= 10 ? number.ToString() : $"0{number}";
        public static string AddZero(this int number, int length)
        {
            var result = number.ToString();
            if (result.Length >= length) return result;
            return $"{Enumerable.Repeat("0", length - result.Length).JoinString(o => o, string.Empty)}{result}";
        }
        public static string BuildString(this string seperator, params string[] values) => values.Where(v => v.IsNotNull()).JoinString(s => s, seperator);
        public static string ReadTo(this string content, string sFrom, string sTo = "")
        {
            var indexFrom = content.IndexOf(sFrom);
            if (sTo.IsNotNull())
            {
                var indexTo = content.IndexOf(sTo);
                if (indexTo < 0) return string.Empty;
                return content.Substring(indexFrom + sFrom.Length, indexTo - indexFrom - sFrom.Length);
            }
            return content.Substring(indexFrom + sFrom.Length, content.Length - indexFrom - sFrom.Length);
        }
        public static string MapServer(this string url) => HttpContext.Current.Server.MapPath(url);
        public static string FirstCharToUpper(this string input)
        {
            switch (input)
            {
                case null: return null;
                case "": return input;
                default: return input.First().ToString().ToUpper() + input.Substring(1);
            }
        }
        public static string FirstCharToLower(this string input)
        {
            switch (input)
            {
                case null: return null;
                case "": return input;
                default: return $"{input.First().ToString().ToLower()}{input.Substring(1)}";
            }
        }
        public static string Translate(this string lexicon) => LanguageHelper.GetLabel(lexicon);
        public static string Translate(this string lexicon, params object[] param) => LanguageHelper.GetLabel(lexicon).Frmat(param);
        public static LabelItemForCache GetLabelItem(this string lexicon) => LanguageHelper.GetLabelItem(lexicon);

        public static string GetSetting(this string key) => ConfigurationManager.AppSettings[key];
        public static string SafeSubstring(this string value, int startIndex, int length) => new string((value ?? string.Empty).Skip(startIndex).Take(length).ToArray());
        public static string TrimXss(this string html, bool allowHarmlessTags = true)
        {
            if (string.IsNullOrEmpty(html)) return string.Empty;
            if (allowHarmlessTags) return Regex.Replace(html, HARMLESS_TAGS, string.Empty);
            return Regex.Replace(html, "<[^>]*>", string.Empty);
        }
        public static bool IsNumber(this string val) => val.IsNotNull() && Regex.IsMatch(val.Trim(), REX_NUMERIC);
        public static string RemoveWhiteSpace(this string html)
        {
            html = REGEX_BETWEEN_TAGS.Replace(html, ">");
            html = REGEX_LINE_BREAKS.Replace(html, "<");
            return html.Trim();
        }
        public static bool IsValidEmail(this string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email; // Đảm bảo không có ký tự lạ
            }
            catch
            {
                return false;
            }
        }
        public static bool IsValidVietNamPhoneNumber(this string phone)
        {
            if (phone.IsNull()) return false;
            var cleaned = phone.RemoveNonNumeric();
            var isValidLength = cleaned.Length == 10 || cleaned.Length == 11;
            return Regex.IsMatch(phone, REX_VALID_VIETNAM_PHONE_NUMBER) && isValidLength;
        }
        public static bool IsStrongPassword(this string pwd)
        {
            if (pwd.IsNull()) return false;
            return Regex.IsMatch(pwd, REGEX_STRONG_PASSWORD_CERTIFICATE);
        }
        public static string RemoveNonNumeric(this string phone) => Regex.Replace(phone, @"[^0-9]+", string.Empty);
        public static string ToCamelCase(this string str) => $"{str.Substring(0, 1).ToLowerInvariant()}{(str.Length > 1 ? str.Substring(1, str.Length - 1) : string.Empty)}";
        public static string DoToUpper(this string str) => str.IsNull() ? str : str.ToUpper();
        public static void ParseFromQueryString(this object obj, string query, bool ignoreCase = false)
        {
            if (query.IsNull()) return;
            var param = HttpUtility.ParseQueryString(query);
            obj.Parse(param, ignoreCase);
        }

        // Create a string of characters, numbers, special characters that allowed in the password  
        public static readonly string VALID_CHARS = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*?_-";
        public static string CreateRandomPasswordWithRandomLength(int min, int max)
        {
            // Minimum size 8. Max size is number of all allowed chars.  
            int size = Singleton<Random>.Inst.Next(min, max);

            // Select one random character at a time from the string  
            // and create an array of chars  
            char[] chars = new char[size];
            for (int i = 0; i < size; i++)
            {
                chars[i] = VALID_CHARS[Singleton<Random>.Inst.Next(0, VALID_CHARS.Length)];
            }
            return new string(chars);
        }
        public static string GetStringRandom(this object obj) => Guid.NewGuid().ToString("N");
        //public static void ConvertHtmlToImage(this string content, string fileName, string path)
        //{
        //    var image = HtmlRender.RenderToImage(content);
        //    image.Save(string.Format(@"{0}\{1}", path, fileName), ImageFormat.Jpeg);
        //}
        //public static void ConvertHtmlToImage(this string content, string fileName, string path,int width, int height)
        //{
        //    var image = HtmlRender.RenderToImage(content,new Size(width, height));
        //    image.Save(string.Format(@"{0}\{1}", path, fileName), ImageFormat.Png);
        //}
        //public static void ConvertHtmlToImage2(this string content, string fileName, string path, int width, int height)
        //{
        //    var m_Bitmap = new Bitmap(width, height);
        //    var point = new PointF(0, 0);
        //    var maxSize = new SizeF(width, height);
        //    HtmlRender.Render(Graphics.FromImage(m_Bitmap), content, point, maxSize);
        //    m_Bitmap.Save(string.Format(@"{0}\{1}", path, fileName), ImageFormat.Jpeg);
        //}
        public static string FormatMoney(object value)
        {
            try { return string.Format("{0:#,0.##}", value); }
            catch { return string.Empty; }
        }
        public static string TrimMultipleWhiteSpace(this string inString)
        {
            if (string.IsNullOrWhiteSpace(inString)) return string.Empty;
            var sb = new StringBuilder();
            bool inBlanks = false;
            foreach (char c in inString)
            {
                switch (c)
                {
                    case '\r':
                    case '\n':
                    case '\t':
                    case ' ':
                        if (!inBlanks)
                        {
                            inBlanks = true;
                            sb.Append(' ');
                        }
                        continue;
                    default:
                        inBlanks = false;
                        sb.Append(c);
                        break;
                }
            }
            return sb.ToString().Trim();
        }
        public static string RemoveDigit(this string input) => new string(input.Where(c => !char.IsDigit(c)).ToArray());
        public static string GetMessage(this Exception ex, int totalLength, bool saveStackTrace = true)
        {
            var msg = saveStackTrace ? $"{ex.Message}{Environment.NewLine}{ex.StackTrace}" : ex.Message;
            return msg.Length >= totalLength ? msg.Substring(0, totalLength) : msg;
        }
        public static string JoinNotNull(this string str, string separator, params string[] param)
        {
            var strings = new StringBuilder();
            if(str.IsNotNull()) strings.Append(str);
            for (int i = 0; i < param.Length; i++) 
            {
                if (param[i].IsNotNull()) strings.Append(separator).Append(param[i]);
            }
            return strings.ToString().TrimStart(',');
        }
        public static string JoinNotNull(this string str, string separator, IEnumerable<string> param)
        {
            var strings = new StringBuilder();
            if (str.IsNotNull()) strings.Append(str);

            param.Where(p => p.IsNotNull()).ForEach(p => strings.Append(separator).Append(p));
            return strings.ToString().TrimStart(',');
        }
        public static string JoinNotNull(this IEnumerable<string> strs, string separator) => string.Join(separator, strs.Where(s => s.IsNotNull()));
        public static string Join(string separator = ",", params string[] values) => values.JoinNotNull(separator);
    }
}