using System.Collections.Concurrent;
namespace Core.Utility
{    
    public abstract class DictionaryCacheBase<TKey, TValue, TInst> where TInst : new()
    {
        public static TInst Inst => Singleton<TInst>.Inst;
        private readonly ConcurrentDictionary<TKey, TValue> dic = new ConcurrentDictionary<TKey, TValue>();

        /// <summary>
        /// indexer để lấy giá trị theo key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public TValue this[TKey key]
        {
            get
            {
                lock (dic)
                {
                    if (!dic.TryGetValue(key, out TValue value)) dic[key] = value = GetValueForDic(key);
                    return value;
                }
            }
        }

        /// <summary>
        /// Phương thức nội bộ để lấy được giá trị với một Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        protected abstract TValue GetValueForDic(TKey key);

        /// <summary>
        /// Clear toàn bộ cache
        /// </summary>
        public void Clear() => dic.Clear();
    }
}
