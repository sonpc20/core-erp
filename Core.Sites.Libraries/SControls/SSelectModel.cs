using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Utility;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Libraries.SControls
{
    public abstract class SSelectModel<T, TChain> : SSelectItem<T, TChain>
        where TChain : SSelectModel<T, TChain> 
        where T      : ModelBase, new()
    {
        protected override List<T> GetData() => DbTable<T>.GetAllToList();

                                 protected object _keyValue  { set; get; }
        [JsonProperty("module")] protected string _module    { set; get; }
                                 protected bool   _can       { set; get; }

        public TChain Value    (object value    ) => Chain(t => { t._keyValue = value; t.Options(op => op.Value(value)); });
        public TChain KeyValue (object keyValue ) => Chain(t => t._keyValue = keyValue);
        public TChain Can      (bool can = true ) => Chain(t => t._can = can);

        sealed protected override T GetOneWhenSelectAjax()
        {
            if (_keyValue == null || Equals(_keyValue, 0)) return null;
            var t = new T { };
            t.As<IModel<int>>().Key = _keyValue.To<int>();
            return GetOneByKey(t);
        }
        protected virtual T GetOneByKey(T t) => t.GetByKey() ? t : null;
        protected virtual string Module { get; }

        sealed protected override void FormatWhenGetData(List<T> data)
        {
            if (_keyValue == null || Equals(_keyValue, 0)) return;
            var key = _keyValue.To<int>();
            if (data.Any(item => item.As<IModel<int>>().Key == key)) return;
            var t = new T { };
            t.As<IModel<int>>().Key = key;
            if (t.GetByKey()) data.Add(t);
        }
        protected override void FormatWhenOneEntity(List<T> data) => Options(op => op.Value(_oneEntity.As<IModel<int>>().Key));

        protected override string Key => base.Key + DataAjax.JoinString(d => d.Value);

        sealed protected override void BeforeRender()
        {
            if(_can)
            {
                _module = Module;
                if (_module.IsNull()) return;

                var pathItem = PortalContext.PathItems.TryGet(_module);
                var pers     = ManageModulePersAttribute.Get(pathItem.Type);

                AddButton("Thêm mới".Translate(),  "bi bi-plus-circle", $"{_module}.addNew");
                AddButton("Chỉnh sửa".Translate(), "bi bi-pencil", $"{_module}.edit");
                AddButton("Làm mới".Translate(),   "bi bi-arrow-repeat", "Refresh");
            }

            OnBeforeRender();
        }

        protected virtual void OnBeforeRender() { }

        public class Source<TQuery, TChainBySource> : SSelectModel<T, TChainBySource>
            where TChainBySource : SSelectModel<T, TChainBySource>
            where TQuery         : Query<T>, new()
        {
            protected TQuery Query { set; get; } = new TQuery();
            protected override List<T> GetData()
            {
                Query.FieldOrder = Singleton<T>.Inst.GetFieldKeyName();
                Query.KeySearch  = Keysearch;
                OnCreateQuery(Query);
                return Query.GetList();
            }
            protected virtual void OnCreateQuery(TQuery source) { }
        }
        public class Source<TQuery> : Source<TQuery, TChain> where TQuery : Query<T>, new() { }
    }

    public interface ISSelectCompany
    {
        void CompanyId(int companyId);
    }
}