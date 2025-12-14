using System;
using System.Collections.Generic;
namespace Core.Caching
{
    public interface ICacheProvider
    {
        void Set<T>(string key, T value, TimeSpan time) where T : class;
        T Get<T>(string key) where T : class;
        void Clear(List<string> patternKey);
        void Clear(string key);
    }
}
