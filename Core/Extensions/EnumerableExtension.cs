using Core.DataBase.ADOProvider;
using Core.Web.WebBase;
using RazorEngine.Compilation.ImpromptuInterface.Dynamic;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace Core.Extensions
{
    public static class EnumerableExtension
    {
        /// <summary>
        /// Tìm kiếm những bản tin mới từ danh sách mói so với danh sách cũ
        /// Tìm xem ở list1 có gì mà ở list2 không có
        /// </summary>
        public static IEnumerable<T1> FindNewItems<T1, T2, T>(this IEnumerable<T1> list1, IEnumerable<T2> list2, Func<T1, T> ex1, Func<T2, T> ex2)
        {
            if (list2 == null) return list1;

            return (from item1 in list1
                    join item2 in list2 on ex1(item1) equals ex2(item2) into left
                    from itemLeft in left.DefaultIfEmpty()
                    select new { item1, itemLeft }).Where(o => Equals(o.itemLeft, default(T2))).Select(o => o.item1);
        }
        public static void ForEach<T>(this IEnumerable<T> data, Action<T> action)
        {
            foreach (var t in data) action(t);
        }
        public static string JoinString<T, T1>(this IEnumerable<T> list, Func<T, T1> action, string sep = ",")
        {
            if (list == null) return string.Empty;
            return string.Join(sep, list.Select(action));
        }
        public static string JoinString<T>(this IEnumerable<T> list, string sep = ",") => list.JoinString(t => t, sep);
        public static string JoinString<T, T1>(this IEnumerable<T> list, Func<T, int, T1> action, string sep = ",")
        {
            if (list == null) return string.Empty;
            return string.Join(sep, list.Select(action));
        }
        public static void SJoin<T1, T2, TValue>(this IEnumerable<T1> d1, IEnumerable<T2> d2, Func<T1,TValue> t1, Func<T2,TValue> t2, Action<T1,T2> action)
        {
            if (d1 == null || d2 == null) return;
            d1.Join(d2, d11 => t1(d11), d21 => t2(d21), (d11, d21) => { action(d11, d21); return false; }).Count();
        }
        public static int SGroupJoin<T1, T2, TValue>(this IEnumerable<T1> t1, IEnumerable<T2> t2, Func<T1, TValue> f1, Func<T2, TValue> f2, Action<T1, IEnumerable<T2>> action) => t1.GroupJoin(t2, f1, f2, (t1i, t2is) => { action(t1i, t2is); return false; }).Count();
        public static void SLeftJoin<T1, T2, T>(this IEnumerable<T1> listNews, IEnumerable<T2> listOlds, Func<T1, T> ex1, Func<T2, T> ex2, Action<T1, T2> map, Action<T1> notmap)
        {
            (from vi_new in listNews
             join vi_old in listOlds on ex1(vi_new) equals ex2(vi_old) into vi_old_
             from vi_old_item in vi_old_.DefaultIfEmpty()
             select new { vi_new, vi_old_item })
             .Where(o =>
             {
                 if (Equals(o.vi_old_item, default(T2))) return true;
                 else { map(o.vi_new, o.vi_old_item); return false; }
             })
             .ToList()
             .Select(o => { notmap(o.vi_new); return false; }).Count();
        }
        public static List<T> TryTake<T>(this BlockingCollection<T> data, int totalTryTake)
        {
            var list = new List<T>();
            var i = 0;
            while (i < totalTryTake && data.Count > 0)
            {
                if (data.TryTake(out T t))
                {
                    list.Add(t);
                    i++;
                }
            }
            return list;
        }
        public static void ProcessInPage<T>(this List<T> list, int pageSize, Action<List<T>, int> action)
        {
            var totalPage = (int)Math.Ceiling((decimal)list.Count / pageSize);

            for (int i = 1; i <= totalPage; i++)
                action(list.Skip((i - 1) * pageSize).Take(pageSize).ToList(), i);
        }
        public static List<T> AddMax<T>(this List<T> data, int max) where T : new()
        {
            if (data.Count < max) Enumerable.Range(1, max - data.Count).ForEach(i => data.Add(new T { }));
            return data;
        }
        public static List<T> AddEmpty<T>(this List<T> data) where T : new()
        {
            data.Add(new T { });
            return data;
        }
        public static ModelListSave<T> SplitItems<T, TKey>(this List<T> newItems, Func<List<T>> oldItems, Func<bool> needDelete, Func<T, TKey> key)
        {
            var results = new ModelListSave<T> { Upserts = newItems };
            if (needDelete())
            {
                results.Olds = oldItems();
                results.Deletes = results.Olds.FindNewItems(newItems, key, key).ToList();
            }
            return results;
        }
        // public static ModelListSave<T> SplitItems<T, TKey>(this List<T> newItems, Func<List<T>> oldItems, Func<bool> needDelete) where T : IModel<TKey> => newItems.SplitItems(oldItems, needDelete, t => t.Key);
        public static bool ListEmpty<T>(this List<T> data) => data == null || data.Count == 0;
        public static bool Contains(this IEnumerable<int> source, IEnumerable<int> data) => source.Join(data, s => s, d => d, (s, d) => true).Any();

        public static IEnumerable<T1> FindNewItems<T1, T2, T>(this IEnumerable<T1> list1, IEnumerable<T2> list2) where T1 : IModel<T> where T2 : IModel<T> => list1.FindNewItems(list2, l1 => l1.Key, l2 => l2.Key);
        public static IEnumerable<T1> FindNewItems<T1, T>(this IEnumerable<T1> list1, IEnumerable<T> list2) where T1 : IModel<T> => list1.FindNewItems(list2, l1 => l1.Key, t => t);
        public static IEnumerable<T1> FindNewItems<T1, T2, T>(this IEnumerable<T1> list1, IEnumerable<T2> list2, Func<T2, T> ex2) where T1 : IModel<T> => list1.FindNewItems(list2, l1 => l1.Key, ex2);

        public static IEnumerable<TResult> Join<T1, T2, T, TResult>(this IEnumerable<T1> list1, IEnumerable<T2> list2, Func<T1, T2, TResult> result) where T1 : IModel<T> where T2 : IModel<T> => list1.Join(list2, l1 => l1.Key, l2 => l2.Key, result);
        public static IEnumerable<TResult> Join<T1, T, TResult>(this IEnumerable<T1> list1, IEnumerable<T> list2, Func<T1, T, TResult> result) where T1 : IModel<T> => list1.Join(list2, l1 => l1.Key, l2 => l2, result);
        public static IEnumerable<T1> Join<T1, T>(this IEnumerable<T1> list1, IEnumerable<T> list2) where T1 : IModel<T> => list1.Join(list2, l1 => l1.Key, l2 => l2, (l1, l2) => l1);

        public static void ThrowIfRowDupplicate<TItem>(this List<TItem> items, string name, Func<TItem, int> findIndex = null, Action<TItem, TItem> throwEx = null) where TItem : IItemValidateDupplicate
        {
            if (items.ListEmpty() || items.Count == 1) return;
            for (int i = 0; i < items.Count - 1; i++)
            {
                var item1 = items[i];

                for (int j = i + 1; j < items.Count; j++)
                {
                    var item2 = items[j];

                    if (item1.Key == item2.Key)
                    {
                        throwEx?.Invoke(item1, item2);
                        throw new Error("CORE_25_{0}_{1}_{2}", name, (findIndex == null ? i : findIndex(item1)) + 1, (findIndex == null ? j : findIndex(item2)) + 1);
                    }    
                }
            }    
        }
    }

    public interface IItemValidateDupplicate
    {
        string Key { get; }
    }
}