using System;
using System.Collections.Generic;
namespace Core.Extensions
{
    public static class DictionaryExtension
    {
        public static bool Get<TKey, TValue>(this IDictionary<TKey, TValue> dic, TKey key, Action<TValue> action)
        {
            // Thực hiện lấy value theo key, nếu tồn tại thì thực hiện action
            if (dic.TryGetValue(key, out TValue value))
            {
                action(value);
                return true;
            }
            return false;
        }
        public static TValue GetOrNew<TKey, TValue>(this IDictionary<TKey, TValue> dic, TKey key, Action<TValue> actionNew = null) where TValue : new()
        {
            var value = default(TValue);
            if (!dic.Get(key, c => value = c))
            {
                dic[key] = value = new TValue();
                actionNew?.Invoke(value);
            }            
            return value;
        }
        public static TValue TryGet<TKey, TValue>(this IDictionary<TKey, TValue> dic, TKey key) => dic.TryGetValue(key, out TValue value) ? value : default;
        public static TValue TryGet<TKey, TValue>(this IDictionary<TKey, TValue> dic, TKey key, TValue @default)
        {
            if (key == null) return @default;
            return dic.TryGetValue(key, out TValue value) ? value : @default;
        }

        public static TResult On<TKey, TValue, TResult>(this IDictionary<TKey, TValue> dic, TKey key, Func<TValue, TResult> func)
        {
            TResult result = default;
            dic.Get(key, value => result = func(value));
            return result;
        }
    }
}