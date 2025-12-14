using Core.DataBase.ADOProvider;
using Core.Extensions;
using System.Collections.Generic;
using System.Linq;
namespace Core.Utility.Trees
{
    public class Tree<TEntity> where TEntity : ModelBase<TEntity>, ITreeItem, new()
    {
        public const string Prefix = "→";
        protected virtual List<TEntity> GetData() => Singleton<TEntity>.Inst.GetAllToList();

        private List<TEntity> _data = null;
        public List<TEntity> Data
        {
            get
            {
                if (_data == null) _data = GetData();
                return _data;
            }
        }
        public void BuildData() => _data = GetData();
        public void SetData(List<TEntity> data) => _data = data;

        public List<TEntity> Lasts { private set; get; } = new List<TEntity> { };

        public List<TEntity> GetInTreeView(int? parent, bool withParentIsTreeId, string prefix = Prefix)
        {
            Lasts.Clear();

            var dataReturn = new List<TEntity>();
            var data = Data;
            
            if (withParentIsTreeId && parent > 0)
            {
                var item = data.FirstOrDefault(s => s.TreeItemId == parent);
                NewItem(dataReturn, 0, string.Empty, item);

                if (GetTree(parent, string.Empty, dataReturn, 1, prefix, false, data))
                    Lasts.Add(item);
            }
            else GetTree(parent, string.Empty, dataReturn, 0, prefix, true, data);
            return dataReturn;
        }
        public List<TEntity> GetInTreeView(int? parent = null, string prefix = Prefix) => GetInTreeView(parent, false, prefix);

        public List<TEntity> FindParents(int id) => FindParents(id, Data);
        public List<TEntity> FindChilds(int parent) => DoFindChilds(parent, Data).ToList();

        private bool GetTree(int? parent, string ch, List<TEntity> dataReturn, int level, string prefix, bool isFirst, List<TEntity> source)
        {
            if (!isFirst) { ch += prefix; level++; }
            var dataFind = parent == null ? source.FindNewItems(source, s1 => s1.TreeItemParent, s2 => s2.TreeItemId) : 
                                            source.Where(s => s.TreeItemParent == parent.Value);

            var last = true;
            foreach(var item in dataFind)
            {
                last = false;
                NewItem(dataReturn, level, ch, item);
                if (GetTree(item.TreeItemId, ch, dataReturn, level, prefix, false, source))
                    Lasts.Add(item);
            }
            return last;
        }
        private void NewItem(List<TEntity> dataReturn, int level, string ch, TEntity item)
        {
            item.TreeLevel = level;
            if (ch.IsNull()) item.TreeItemName = item.TreeItemName;
            else item.TreeItemName = $"{ch} {item.TreeItemName}";
            dataReturn.Add(item);
        }
        private IEnumerable<TEntity> DoFindChilds(object parent, List<TEntity> source)
        {
            var childs = source.Where(s => s.TreeItemParent.Equals(parent));
            return childs.Concat(childs.SelectMany(c => DoFindChilds(c.TreeItemId, source)));
        }
        
        private static IEnumerable<TEntity> DoFindParents(TEntity item, List<TEntity> source)
        {
            var parent = source.FirstOrDefault(s => s.TreeItemId.Equals(item.TreeItemParent));
            if (parent != null)
            {
                yield return parent;
                var parents = DoFindParents(parent, source);
                foreach (var p in parents) yield return p;
            }
        }
        public static List<TEntity> FindParents(int id, List<TEntity> source)
        {            
            var item = source.FirstOrDefault(s => s.TreeItemId.Equals(id));
            if (item == null) return new List<TEntity>();
            return DoFindParents(item, source).Reverse().ToList();
        }

        public void ThrownIfParentNotValid(TEntity t)
        {
            if (t.TreeItemId != 0 && (t.TreeItemId == t.TreeItemParent || FindChilds(t.TreeItemId).Any(item => item.TreeItemId == t.TreeItemParent)))
                t.ThrowExceptionOfPropertyParent("Mục cha không hợp lệ. Vui lòng chọn lại {0}");
        }

        public class With : Tree<TEntity>
        {
            new public List<TEntity> Data { set; get; }
            protected override List<TEntity> GetData() => Data;
        }
    }
}