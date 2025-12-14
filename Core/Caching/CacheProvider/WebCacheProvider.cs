using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Caching;
namespace Core.Caching.CacheProvider
{
    /// <summary>
    /// WebCacheProvider
    /// </summary>
    public class WebCacheProvider : ICacheProvider
    {
        public virtual void Set<T>(string key, T value, TimeSpan time) where T : class => HttpRuntime.Cache.Add(key, value, null, Stw.DateNow.AddTicks(time.Ticks), Cache.NoSlidingExpiration, CacheItemPriority.High, null);
        public T Get<T>(string key) where T : class => HttpRuntime.Cache[key] as T;

        /// <summary>
        /// Clear cache thỏa mãn cùng lúc một list pattern key
        /// </summary>
        /// <param name="patternKey"></param>
        public void Clear(List<string> patternKey)
        {
            // nếu ko có key nào thì thoát luôn
            if (patternKey.Count == 0) return;

            // Danh sách tất cả các Keys
            var listKeys = HttpRuntime.Cache.Cast<DictionaryEntry>().Select(d => d.Key.ToString()).ToList();

            // Thực hiện Remove Cache có Key được tìm thấy mà chứa tất cả các patternKey
            listKeys.ForEach(key =>
            {
                if (patternKey.Count(pk => key.Contains(pk)) == patternKey.Count)
                    Clear(key);
            });
        }

        public void Clear(string key) => HttpRuntime.Cache.Remove(key);
        public static void ClearAll() => HttpRuntime.Cache.Cast<DictionaryEntry>().Select(d => d.Key.ToString()).ToList().ForEach(key => HttpRuntime.Cache.Remove(key));
    }
}
