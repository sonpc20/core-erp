using Core.Attributes;
using Core.Attributes.Validators;
using Core.Caching;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Reflectors;
using Core.Types;
using Core.Utility;
using Core.Utility.Language;
using Core.Web;
using Core.Web.WebBase;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;

namespace Core.DataBase.ADOProvider
{
    public partial class ModelBase : IModelBase
    {
        #region IDataBaseService
        private IDataBaseService dataBaseService = null;
        public void SetDataBaseService(IDataBaseService dataBaseService) => this.dataBaseService = dataBaseService;
        protected virtual IDataBaseService CreateDataBaseService() => null;
        public IDataBaseService GetDataBaseService() => DataBaseService;
        protected IDataBaseService DataBaseService
        {
            get
            {
                if (dataBaseService.IsNull()) dataBaseService = CreateDataBaseService();
                return dataBaseService;
            }
        }
        #endregion
        #region protected
        protected DataTable ExeStore(string store, params object[] values) => DoExeWith(inputs => DataBaseService.ExeStore(store, inputs.T1), store, values);
        public int ExeStoreNoneQuery(string store, params object[] values) => DoExeWith(inputs => DataBaseService.ExeStoreNoneQuery(store, inputs.T1), store, values);
        public int ExeSqlNoneQuery(string sql, Param param = null) => DataBaseService.ExeSqlNoneQuery(sql, param);
        protected DataTable ExeSql(string sql, Param param = null) => DataBaseService.ExeSql(sql, param);

        protected Pair<DataTable, Param> ExeStoreWithOutput(string store, params object[] values) => DoExeWith(inputs => DataBaseService.ExeStoreToTable(store, inputs.T1, inputs.T2), store, values);
        protected Pair<int, Param> ExeStoreNoneQueryWithOutput(string store, params object[] values) => DoExeWith(inputs => DataBaseService.ExeStoreNoneQuery(store, inputs.T1, inputs.T2), store, values);
        public void ParseFrom(DataRow dr) => this.Parse(dr, false);
        #endregion
        #region private static
        private T DoExeWith<T>(Func<Pair<Param, Param>, T> func, string store, params object[] values)
        {
            // Nếu không có service thì trả ra mặc định
            if (DataBaseService.IsNull()) return default;

            // Nếu mảng rỗng thì khởi tạo một phần tử rỗng
            if (values.IsNull()) values = new object[] { null };

            // Lấy ra Param
            var param = GetParamsFromStore(store, values);

            // Thực thi
            return func(param);
        }
        private Pair<Param, Param> GetParamsFromStore(string store, params object[] values)
        {
            // Nếu không truyền tập giá trị của param thì lấy tất cả giá trị thuộc tính của đối tượng
            if (values.Length == 0) return DoGetParamsFromStore(store, (s, i) => this.Eval(s));

            // Ngược lại tạo Param theo thứ tự như trong gọi thủ tục
            return DoGetParamsFromStore(store, (s, i) => values[i]);
        }
        private Pair<Param, Param> DoGetParamsFromStore(string store, Func<string, int, object> func)
        {
            // Lấy ra các Params từ Cache
            var autoParams = GetParamInfo(store);

            // Tạo ParamInputs tương ứng
            var paramInputs = new Param();

            // Tạo ParamOutputs tương ứng
            var paramOutputs = new Param();

            // Thiết lập Param
            for (int i = 0; i < autoParams.Count; i++)
                switch (autoParams[i].PARAMETER_MODE)
                {
                    // Tạo Param Output
                    case "INOUT": DoCreateParamItem(paramOutputs, autoParams[i], i, (s, index) => func(s, index)); break;

                    // Tạo Param Input
                    default: DoCreateParamItem(paramInputs, autoParams[i], i, (s, index) => func(s, index)); break;
                }

            // return
            return new Pair<Param, Param> { T1 = paramInputs, T2 = paramOutputs };
        }
        private void DoCreateParamItem(Param p, INFORMATION_SCHEMA_PARAMETER row, int index, Func<string, int, object> func)
        {
            // name
            string s = row.PARAMETER_NAME;

            // Biến lưu tên param
            string paramName;

            // Tạo Param
            p[paramName = s.TrimStart('@'), row.DATA_TYPE, row.CHARACTER_MAXIMUM_LENGTH] = func(paramName, index);
        }
        private List<INFORMATION_SCHEMA_PARAMETER> GetParamInfo(string store) => new CacheStore { Store = store, DataBaseService = DataBaseService }.Get();

        /// <summary>
        /// Hàm rỗng
        /// Mục đích thông báo những Parameter cần khởi tạo cho câu lệnh truy xuất đến CSDL
        /// </summary>
        /// <param name="values"></param>
        protected void With(params object[] values) { }
        #endregion
        public virtual void SaveForeign() => Upsert();
        public TValue SelectFirstValue<TValue>(string store, params object[] values)
        {
            var data = ExeStore(store, values);
            if (data.Rows.Count == 0) return default;

            return data.Rows[0][0].To<TValue>();
        }
        protected List<TableWithColumn> GetTableWithColumns(List<string> notInTables, List<string> inColumns) => ExeStore("sp_Sys_Tables_GetTableWithColumn", notInTables.JoinString(t => t), inColumns.JoinString(c => c)).ToList<TableWithColumn>();
        protected bool IsExistsWithColumnValue(string tableName, List<string> columnNames, string value) => SelectFirstValue<int>("sp_Sys_Tables_IsExists_WithColumnValue", tableName, columnNames.JoinString(c => c), value) == 1;
        public void ValidateExistsHelper(string msg1, string msg2, string msg3, string msg4, bool validateParent)
        {
            if (Builder.TableInfo == null || !Builder.TableInfo.NeedValidateDelete) return;
            if (Builder.FieldPKs.Count == 0) return;

            var tableName = Builder.TableInfo.TableName.TrimStart('[').TrimEnd(']');
            var columnKeyName = Builder.FieldPKs[0].FieldName;

            var valueKey = Convert.ToString(this.Eval(columnKeyName));
            var tableSlaves = Builder.TableSlaves;

            var notInTables = new List<string> { tableName };
            tableSlaves.ForEach(t => notInTables.Add(t.TableName.TrimStart('[').TrimEnd(']')));

            var columnForeignKeys = Builder.ColumnForeignKeys;

            var inColumns = new List<string> { columnKeyName };
            columnForeignKeys.ForEach(c => inColumns.Add(c.ColumnName));

            var tableWithColumns = GetTableWithColumns(notInTables, inColumns);
            tableWithColumns.GroupBy(tc => tc.TableName).ForEach(g =>
            {
                if (IsExistsWithColumnValue(g.Key, g.Select(gi => gi.ColumnName).ToList(), valueKey))
                {
                    if (this.Is<IEntityForLogShowName>())
                        throw new Error(msg1, LanguageHelper.GetLabel(Builder.TableInfo.Name), this.As<IEntityForLogShowName>().Name, LanguageHelper.GetLabel(g.Key));
                    else
                        throw new Error(msg2, LanguageHelper.GetLabel(Builder.TableInfo.Name), LanguageHelper.GetLabel(g.Key));
                }
            });

            if (!validateParent) return;

            // Tìm field parent
            var fieldParents = Builder.AllFields.Where(f => f.T2.Is<FieldParentAttribute>()).Select(f => f.T1.Name).ToList();
            if (fieldParents.Count > 0)
            {
                if (IsExistsWithColumnValue(tableName, fieldParents, valueKey))
                {
                    if (this.Is<IEntityForLogShowName>()) throw new ErrorMessageException(msg3, LanguageHelper.GetLabel(Builder.TableInfo.Name), this.As<IEntityForLogShowName>().Name);
                    else throw new ErrorMessageException(msg4, LanguageHelper.GetLabel(Builder.TableInfo.Name));
                }
            }
        }
        private const string M21 = "CORE_18_{0}_{1}_{2}";
        private const string M22 = "CORE_19_{0}_{1}";
        private const string M23 = "CORE_25_{0}_{1}";
        private const string M24 = "CORE_26_{0}";
        public void ThrownIfUsedWhenUpdate(bool validateParent = false) => ValidateExistsHelper(M21, M22, M23, M24, validateParent);
        private const string M11 = "CORE_20_{0}_{1}_{2}";
        private const string M12 = "CORE_21_{0}_{1}";
        private const string M13 = "CORE_22_{0}_{1}";
        private const string M14 = "CORE_23_{0}";
        public void ThrownIfUsedWhenDelete() => ValidateExistsHelper(M11, M12, M13, M14, true);
        public void Validate(ValidateModelWhen mode)
        {   
            switch (mode)
            {
                case ValidateModelWhen.Save:   ThrownIfUsedWhenUpdate(); break;
                case ValidateModelWhen.Delete: ThrownIfUsedWhenDelete(); break;
            }
        }

        // Mở rộng phương thức tiện ích
        public string GetNameOf<TEnum, TFieldInfo>(TEnum value) where TEnum : struct where TFieldInfo : FieldInfoAttribute => value.GetNameOf<TEnum, TFieldInfo>();
        public string GetNameOf<TEnum>(TEnum value) where TEnum : struct => value.GetNameOf();

        public TFieldInfo GetFieldInfo<TEnum, TFieldInfo>(TEnum value) where TEnum : struct where TFieldInfo : FieldInfoAttribute => value.GetFieldInfo<TEnum, TFieldInfo>();
        public FieldInfoAttribute GetFieldInfo<TEnum>(TEnum value) where TEnum : struct => value.GetFieldInfo();
    }
    public enum ValidateModelWhen : byte
    {
        Save   = 0,
        Delete = 1
    }
    public class CacheStore : CacheByWebCacheFactory<List<INFORMATION_SCHEMA_PARAMETER>>
    {
        [PropertyCacheOptional("Store")] public string           Store           { set; get; }
                                         public IDataBaseService DataBaseService { set; get; }

        protected override List<INFORMATION_SCHEMA_PARAMETER> LoadForCache()
        {
            var p = new Param { };
            p["Store"] = Store;
            return DataBaseService.ExeSql("SELECT PARAMETER_NAME, PARAMETER_MODE, CHARACTER_MAXIMUM_LENGTH, DATA_TYPE FROM INFORMATION_SCHEMA.PARAMETERS WHERE SPECIFIC_NAME = @Store", p).ToList<INFORMATION_SCHEMA_PARAMETER>();
        }
    }
    public class INFORMATION_SCHEMA_PARAMETER
    {
        public string SPECIFIC_NAME            { set; get; }
        public string PARAMETER_NAME           { set; get; }
        public string PARAMETER_MODE           { set; get; }
        public int?   CHARACTER_MAXIMUM_LENGTH { set; get; }
        public string DATA_TYPE                { set; get; }
    }
    public class TableWithColumn
    {
        public string TableName  { set; get; }
        public string ColumnName { set; get; }
    }
    public class ModelBase<T> : ModelBase where T : ModelBase, new()
    {
        public static T Inst => Singleton<T>.Inst;
        public static T New  => Singleton<T>.New;

        public T InService(IDataBaseService service)
        {
            SetDataBaseService(service);
            return this as T;
        }
        public DataTable Select(Expression<Func<T, bool>> predicate, int top = 0)
        {
            // Biến lưu thứ tự của Param
            int i = 0;

            // Phân tích chuỗi mệnh đề where
            var pre = AnalyticQuery(predicate.Body.As<BinaryExpression>(), ref i);

            // command
            var command = "{0} {1}".Frmat(Builder.BuildSelectAllField(top), pre.T1.IsNotNull() ? "WHERE {0}".Frmat(pre.T1) : string.Empty);
            return DataBaseService.ExeSql(command, pre.T2);
        }
        public List<T> SelectToList(Expression<Func<T, bool>> predicate, int top = 0) => Select(predicate, top).ToList<T>(false);
        public List<TEntity> SelectToList<TEntity>(Expression<Func<T, bool>> predicate, int top = 0) where TEntity : new() => Select(predicate, top).ToList<TEntity>(false);

        public IEnumerable<T> SelectCastToList(Expression<Func<T, bool>> predicate, int top = 0) => Select(predicate, top).Cast<T>(false);
        public IEnumerable<TEntity> SelectCastToList<TEntity>(Expression<Func<T, bool>> predicate, int top = 0) where TEntity : new() => Select(predicate, top).Cast<TEntity>(false);

        public bool Exists(Expression<Func<T, bool>> predicate) => SelectToList(predicate, 1).Count != 0;
        public T SelectFirst(Expression<Func<T, bool>> predicate) => SelectToList(predicate, 1).FirstOrDefault();
        public TItem SelectFirst<TItem>(Expression<Func<T, bool>> predicate) where TItem : new() => SelectToList<TItem>(predicate, 1).FirstOrDefault();

        public bool IsExists<TKey>(Expression<Func<T, TKey>> id, params Expression<Func<T, object>>[] checks)
        {
            var property = ModelType.GetProperty(checks[0].GetName());
            var objValue = property.GetValue(this);
            if (property.PropertyType == typeof(string) && Convert.ToString(objValue).IsNull()) return false;
            if (property.PropertyType == typeof(int) && Convert.ToInt32(objValue) == 0) return false;

            var pre = new Pair<string, Param> { T2 = new Param() };

            var fieldCheckExists = checks.Select(check => check.GetName()).ToArray();
            pre.T1 = fieldCheckExists.JoinString(field => { pre.T2[field] = this.Eval(field); return $"{field} = @{field}"; }, " AND ");

            var idName = id.GetName();

            var command = "{0} {1}".Frmat(Builder.BuildSelectAllField(1), pre.T1.IsNotNull() ? "WHERE {0}".Frmat(pre.T1) : string.Empty);
            var first = DataBaseService.ExeSql(command, pre.T2).ToList<T>().FirstOrDefault();

            return first != null && !Equals(first.Eval(idName), this.Eval(idName));
        }
        public void ThrowIfExists<TKey>(Expression<Func<T, TKey>> id, string msg, object[] dataFormats, params Expression<Func<T, object>>[] checks)
        {
            if (!IsExists(id, checks)) return;
            var property = ModelType.GetProperty(checks[0].GetName());
            var propertyInfo = property.GetAttribute<PropertyInfoAttribute>();
            throw new ValidatorException(property.Name,
                msg.IsNotNull() ? msg : "{0} đã tồn tại",
                dataFormats.IsNotNull() ? dataFormats : new object[] { propertyInfo == null || propertyInfo.Name.IsNull() ? property.Name : propertyInfo.Name });
        }
        public void ThrowIfExists<TKey>(Expression<Func<T, TKey>> id, Func<StringFormat> funcMsg, params Expression<Func<T, object>>[] checks)
        {
            if (!IsExists(id, checks)) return;
            var property = ModelType.GetProperty(checks[0].GetName());

            var sf = funcMsg();
            throw new ValidatorException(property.Name, sf.String, sf.DataFormats);
        }
        public void ThrowIfExists<TKey>(Expression<Func<T, TKey>> id, params Expression<Func<T, object>>[] checks) => ThrowIfExists(id, string.Empty, null, checks);
        protected Pair<List<T>, Param> ExeStoreToListWithOutput(string store, params object[] values)
        {
            var result = ExeStoreWithOutput(store, values);
            return new Pair<List<T>, Param> { T1 = result.T1.ToList<T>(), T2 = result.T2 };
        }
        protected Pair<List<TResult>, Param> ExeStoreToListWithOutput<TResult>(string store, params object[] values) where TResult : new()
        {
            var result = ExeStoreWithOutput(store, values);
            return new Pair<List<TResult>, Param> { T1 = result.T1.ToList<TResult>(), T2 = result.T2 };
        }

        protected Pair<IEnumerable<T>, Param> ExeStoreCastToListWithOutput(string store, params object[] values)
        {
            var result = ExeStoreWithOutput(store, values);
            return new Pair<IEnumerable<T>, Param> { T1 = result.T1.Cast<T>(false), T2 = result.T2 };
        }

        public List<T> ExeStoreToList(string store, params object[] values) => ExeStoreToList<T>(store, values);
        public IEnumerable<T> ExeStoreCastToList(string store, params object[] values) => ExeStoreCastToList<T>(store, values);

        public List<TItem> ExeStoreToList<TItem>(string store, params object[] values) where TItem : new() => ExeStore(store, values).ToList<TItem>(false);
        public IEnumerable<TItem> ExeStoreCastToList<TItem>(string store, params object[] values) where TItem : new() => ExeStore(store, values).Cast<TItem>(false);

        public T ExeStoreToFirst(string store, params object[] values) => ExeStoreCastToList(store, values).FirstOrDefault();
        public TItem ExeStoreToFirst<TItem>(string store, params object[] values) where TItem : new() => ExeStoreCastToList<TItem>(store, values).FirstOrDefault();

        public IEnumerable<TItem> ExeSqlCastToList<TItem>(string sql, Param param = null) where TItem : new() => ExeSql(sql, param).Cast<TItem>(false);
        public TValue SelectSqlFirstValue<TValue>(string sql, Param param = null)
        {
            var data = ExeSql(sql, param);
            if (data.Rows.Count == 0) return default;
            return data.Rows[0][0].To<TValue>();
        }

        public List<T> GetAllToList() => GetAll().ToList<T>(false);
        public IEnumerable<T> GetAllCastToList() => GetAll().Cast<T>(false);

        public List<TItem> GetAllToList<TItem>() where TItem : new() => GetAll().ToList<TItem>(false);
        public IEnumerable<TItem> GetAllCastToList<TItem>(Action<TItem> action = null) where TItem : new() => GetAll().Cast(false, action);

        public T GetFirst() => GetAllCastToList().FirstOrDefault();

        public int Delete(Expression<Func<T, bool>> predicate)
        {
            // Biến lưu thứ tự các param
            int i = 0;

            // Phân tích chuỗi mệnh đề where
            var pre = AnalyticQuery(predicate.Body.As<BinaryExpression>(), ref i);

            // Command
            var command = "DELETE t FROM {0} t {1}".Frmat(Builder.TableInfo.TableName, pre.T1.IsNotNull() ? "WHERE {0}".Frmat(pre.T1) : string.Empty);

            // Thực thi lệnh xóa
            return DataBaseService.ExeSqlNoneQuery(command, pre.T2);
        }
        public int Update(Expression<Func<T, bool>> predicateSet, Expression<Func<T, bool>> predicate)
        {
            // Biến lưu thứ tự các Param
            int i = 0;

            // Phân tích mệnh đề Set
            var set = AnalyticSet(predicateSet.Body.As<BinaryExpression>(), ref i);

            // Phân tích mệnh đề
            var where = AnalyticQuery(predicate.Body.As<BinaryExpression>(), ref i, set.T2);

            // Command Sql
            var command = "UPDATE t SET {0} FROM {1} t {2}".Frmat(set.T1, Builder.TableInfo.TableName, where.T1.IsNotNull() ? "WHERE {0}".Frmat(where.T1) : string.Empty);

            // return số bản ghi được cập nhật
            return DataBaseService.ExeSqlNoneQuery(command, set.T2);
        }
        public T GetOneByKey() => GetByKey() ? this as T : null;
        // public T GetOneByKeyThrowIfNotExist() => GetOneByKey() ?? throw new Error("MC8");
        public T GetOneByKeyThrowIfNotExist() => GetOneByKey() ?? throw new Error("MC8_{0}", Builder.TableInfo.Name.Translate());

        private Pair<string, Param> AnalyticQuery(BinaryExpression be, ref int i, Param param = null, string prefix = "t")
        {
            // Biến lưu kết quả gồm Key = Where, Value = Param
            var result = new Pair<string, Param>
            {
                T1 = string.Empty,             // Khởi tạo biến lưu các Param nếu là lần đầu tiên phân tích BinaryExpression
                T2 = param.IsNull() ? new Param() : param
            };

            // Nếu biểu thức bên trái là MemberExpression
            if (be.Left.Is<MemberExpression>())
            {
                // Tên field
                string name = be.Left.As<MemberExpression>().Member.Name;

                // Nếu như bên phải là một biểu thức
                if (be.Right.Is<BinaryExpression>()) result.T1 = "{0}.{1} {3} {2}".Frmat(prefix, name, Analytic(be.Right.As<BinaryExpression>(), ref i, result.T2, prefix).T1, be.NodeType.GetExpression());

                else
                {
                    // Giá trị
                    object value = be.Right.GetValue();

                    // Khởi tạo Param
                    result.T2["{0}_{1}".Frmat(name, i)] = value;

                    // Tạo biểu thức cho mệnh đề where
                    result.T1 = "{3}.{0} {2} @{0}_{1}".Frmat(name, i, be.NodeType.GetExpression(), prefix);

                    // Tăng biến i
                    i++;
                }
            }
            else
            {
                // Biểu thức bên trái
                var rl = AnalyticQuery(be.Left.As<BinaryExpression>(), ref i, result.T2, prefix);

                // be.Left.As<UnaryExpression>().Operand is MemberExpression

                // Biểu thức bên phải
                var rr = AnalyticQuery(be.Right.As<BinaryExpression>(), ref i, result.T2, prefix);

                // Nối hai biểu thức với nhau
                result.T1 = "({0}) {2} ({1})".Frmat(rl.T1, rr.T1, be.NodeType.GetExpression());
            }

            // return kết quả
            return result;
        }
        private Pair<string, Param> AnalyticSet(BinaryExpression be, ref int i, Param param = null, string prefix = "t")
        {
            // Biến lưu kết quả gồm Key = Mệnh đề Set, Value = Param
            var result = new Pair<string, Param>
            {
                T1 = string.Empty,             // Khởi tạo biến lưu các Param nếu là lần đầu tiên phân tích BinaryExpression
                T2 = param.IsNull() ? new Param() : param
            };

            // Nếu biểu thức bên trái là MemberExpression
            if (be.Left.Is<MemberExpression>())
            {
                // Tên field
                string name = be.Left.As<MemberExpression>().Member.Name;

                // Nếu right là một biểu thức thì phân tích
                if (be.Right.Is<BinaryExpression>()) result.T1 = "{0}.{1} = {2}".Frmat(prefix, name, Analytic(be.Right.As<BinaryExpression>(), ref i, result.T2, prefix).T1);

                // Nếu là Constant
                else
                {
                    // Giá trị
                    object value = be.Right.GetValue();

                    // Khởi tạo Param
                    result.T2["{0}_{1}".Frmat(name, i)] = value;

                    // Thiết lập biểu thức
                    result.T1 = "{2}.{0} = @{0}_{1}".Frmat(name, i, prefix);

                    // Tăng i
                    i++;
                }
            }
            else
            {
                // Biểu thức bên trái
                var rl = AnalyticSet(be.Left.As<BinaryExpression>(), ref i, result.T2, prefix);

                // Biểu thức bên phải
                var rr = AnalyticSet(be.Right.As<BinaryExpression>(), ref i, result.T2, prefix);

                // Ghép các mệnh đề
                result.T1 += "{0},{1},".Frmat(rl.T1, rr.T1);
            }

            // Trim dấu , cuối cùng
            result.T1 = result.T1.TrimEnd(',');

            // return kết quả
            return result;
        }
        private Pair<string, Param> Analytic(BinaryExpression be, ref int i, Param param = null, string prefix = "t")
        {
            // Biến lưu kết quả gồm Key = Mệnh đề Set, Value = Param
            var result = new Pair<string, Param>
            {
                T1 = string.Empty,             // Khởi tạo biến lưu các Param nếu là lần đầu tiên phân tích BinaryExpression
                T2 = param.IsNull() ? new Param() : param
            };

            // Biểu thức trái
            var rl = AnalyticExpression(be.Left, ref i, result.T2, prefix);

            // Biểu thức phải
            var rr = AnalyticExpression(be.Right, ref i, result.T2, prefix);

            // Ghép biểu thức trái và phải với nhau
            result.T1 = "({0} {2} {1})".Frmat(rl.T1, rr.T1, be.NodeType.GetExpression());

            // return kết quả
            return result;
        }
        private Pair<string, Param> AnalyticExpression(Expression ex, ref int i, Param param = null, string prefix = "t")
        {
            // Biến lưu kết quả gồm Key = Mệnh đề Set, Value = Param
            var result = new Pair<string, Param>
            {
                T1 = string.Empty,             // Khởi tạo biến lưu các Param nếu là lần đầu tiên phân tích BinaryExpression
                T2 = param.IsNull() ? new Param() : param
            };

            // Nếu là MemberExpression
            if (ex.Is<MemberExpression>())
            {
                // Gán thành MemberExpression
                var me = ex.As<MemberExpression>();

                // Nếu Base của me là một Constants thì tạo param
                if (me.Expression.Is<ConstantExpression>()) CreateParamFromExpression(me, result, ref i);

                // Ngược lại Format như một field của bảng
                else result.T1 = "{0}.{1}".Frmat(prefix, me.Member.Name);
            }
            // Nếu không thì lại phân tích cả biểu thức
            else if (ex.Is<BinaryExpression>()) result.T1 = Analytic(ex.As<BinaryExpression>(), ref i, result.T2, prefix).T1;

            // Ngược lại thì coi như một biểu thức trả ra hằng số
            else CreateParamFromExpression(ex, result, ref i);

            // return kết quả
            return result;
        }
        private void CreateParamFromExpression(Expression ex, Pair<string, Param> result, ref int i)
        {
            result.T2["ShP{0}".Frmat(i)] = ex.GetValue();
            result.T1 = "@ShP{0}".Frmat(i);
            i++;
        }
    }
    public interface IModelBase : ISetDataBaseService
    {
        IDataBaseService GetDataBaseService();
        int              Delete();
        void             Upsert();
        bool             GetByKey();
        string           GetTableName();
        string           GetEntityName();
        void             ThrownIfUsedWhenUpdate(bool validateParent = false);
        void             ThrownIfUsedWhenDelete();
        int              GetTableId();
        void             Update(params string[] fields);
    }
    public interface ISetDataBaseService
    {
        void SetDataBaseService(IDataBaseService service);
    }
    public interface IModel<TKey>
    { 
        TKey Key { set; get; } 
    }

    public interface IModelSet<TKey>
    {
        TKey Key { set; }
    }

    public interface IModelGet<TKey>
    {
        TKey Key { get; }
    }

    public interface IModelCode<TKey> : IModel<TKey>
    {
        string Code { set; get; }
    }
    public interface IModelForeign<TKeyForeign>
    {
        TKeyForeign KeyForeign { set; get; }
        int         Stt        { set; get; }
        bool        Editted    { set; get; }
        void SaveForeign();
    }
    public interface IModelForeign<TKeyForeign, TEntity> : IModelForeign<TKeyForeign>, ISetDataBaseService { List<TEntity> GetDetails(TKeyForeign key); }
    public interface IModelForeignValidate { void ValidateDetail(); }
    public interface IAuthor
    {
        int?      CreatedByUserId { set; get; }
        DateTime? CreatedDate     { set; get; }
        int?      UpdatedByUserId { set; get; }
        DateTime? UpdatedDate     { set; get; }
    }
    public interface IAuthorName
    {
        string UpdatedByUserName { set; get; }
        string CreatedByUserName { set; get; }
    }
    public interface IAuthor<TKey> : IModel<TKey>, IAuthor { }
    public interface IAuthorBySession
    {
        SessionType? CreatedSession { set; get; }
        SessionType? UpdatedBySession { set; get; }
    }
    public interface IVersion { int Version { set; get; } }
    public interface IAlias
    {
        string Alias { set; get; }
    }
    public interface IAliasForName : IAlias
    {
        string NameForAlias { get; }
    }
    public interface IAliasUrl : IAlias
    {
        string Url { set; get; }
    }

    public interface IContent
    {
        string Content { set; get; }
        int LanguageId { get; }
    }
    public interface IEmpty { bool IsEmpty { get; } }
    public static class IModelExtension
    {
        public static ModelListSave<T> SplitItems<T, TKey>(this IEnumerable<T> newItems, Func<List<T>> oldItems, Func<bool> needDelete) where T : IEmpty, IModel<TKey> => newItems.Where(item => !item.IsEmpty).ToList().SplitItems(oldItems, needDelete, t => t.Key);
        public static void Save<T, TForeign, TKey>(this ModelListSave<T> data, TForeign key, IDataBaseService service, List<LogEntity> logEntities, Action<T> action = null, Action<T> afterSave = null, Func<T, bool> nSave = null, Action<T> afterDelete = null, Action<T, T> oldNew = null) 
            where T : ModelBase, IModelForeign<TForeign>, IModel<TKey>, new()
        {
            if (logEntities != null)
            {
                //// Các bản ghi thêm mới
                // Chỉ ghi log thêm mới lúc cập nhật
                if (data.Olds != null)
                    data.Upserts.FindNewItems(data.Olds, t1 => t1.Key, t3 => t3.Key).ForEach(t1 => logEntities.Add(LogEntity.LogEntityChange(t1, null)));
                //else
                //    data.T1.ForEach(t1 => logEntities.Add(LogEntity.LogEntityChange(t1, null)));

                // Các bản ghi được chỉnh sửa
                if (data.Olds != null) data.Upserts.SJoin(data.Olds, t1 => t1.Key, t3 => t3.Key, (t1, t3) =>
                {
                    oldNew?.Invoke(t3, t1);
                    var log = LogEntity.LogEntityChange(t1, t3);
                    if (log.Details.Count != 0) logEntities.Add(log);
                });

                // Các bản ghi bị xóa đi
                data.Deletes?.ForEach(t2 => logEntities.Add(LogEntity.LogEntityDelete(t2)));
            }
            data.Deletes?.ForEach(t => { t.SetDataBaseService(service); t.Delete(); afterDelete?.Invoke(t); });
            data.Upserts.Select((t, i) =>
            {
                if (Equals(t.Key, default(TKey)) || t.Editted || (nSave != null && nSave(t)))
                {
                    t.KeyForeign = key;
                    t.Stt        = i;
                    action?.Invoke(t);
                    t.SetDataBaseService(service);
                    t.SaveForeign();
                    afterSave?.Invoke(t);
                }
                return t;
            }).Count();
        }
        public static void Save<T, TKey>(this ModelListSave<T> data, TKey key, IDataBaseService service, List<LogEntity> logEntities, Action<T> action = null, Action<T> afterSave = null, Func<T, bool> nSave = null, Action<T> afterDelete = null, Action<T, T> oldNew = null)
            where T : ModelBase, IModelForeign<TKey>, IModel<TKey>, new()
            => data.Save<T, TKey, TKey>(key, service, logEntities, action, afterSave, nSave, afterDelete, oldNew);
        public static IModelUpdate<T> GetUpdater<T>(this T model) where T : ModelBase<T>, new() => new ModelUpdate<T>(model);
        public static IModelUpdate<T> Set<T, T1>(this T model, Expression<Func<T, T1>> ex, T1 value) where T : ModelBase<T>, new() => model.GetUpdater().Set(ex, value);
        public static IModelUpdate<T> Fields<T>(this T model, params Expression<Func<T, object>>[] exs) where T : ModelBase<T>, new() => model.GetUpdater().Fields(exs);
        public static IModelUpdate<T> Fields<T>(this T model, params string[] fields) where T : ModelBase<T>, new() => model.GetUpdater().Fields(fields);
    }
    public interface ILanguage
    {
        int LanguageId { set; get; }
    }
    public interface ILanguage<TLanguage, TKey, TKeyForeign> : ILanguage
    {
        TKeyForeign KeyLanguage { get; set; }
        List<TLanguage> GetEntityLanguages(TKey key);
    }
    public static class ILanguageExtension
    {
        public static void Copy<TLanguage>(this TLanguage to, TLanguage from) where TLanguage : ILanguage
        {
            var properties = ReflectTypeListProperty.Inst[typeof(TLanguage)];
            properties.ForEach(p =>
            {
                if (!p.CanWrite) return;

                var vTo = Convert.ToString(p.GetValue(to));
                if (vTo.IsNotNull()) return;

                p.SetValue(to, p.GetValue(from));
            });
        }
    }
    public interface ICommonSystem
    {
        bool IsSystem { get; }
    }

    public static class IModelForeignExtension
    {
        public static List<T> GetDetails<T>(this int foreignKey                       ) where T : IModelForeign<int, T>, new() => foreignKey == 0 ? new List<T> { } : Singleton<T>.Inst.GetDetails(foreignKey);
        public static List<T> GetDetails<T>(this int foreignKey, Func<List<T>> whenNew) where T : IModelForeign<int, T>, new() => foreignKey == 0 ? whenNew()       : Singleton<T>.Inst.GetDetails(foreignKey);

        public static List<T> GetDetails<T>(this StwId foreignKey                       ) where T : IModelForeign<StwId, T>, new() => foreignKey.Value == Guid.Empty ? new List<T> { } : Singleton<T>.Inst.GetDetails(foreignKey);
        public static List<T> GetDetails<T>(this StwId foreignKey, Func<List<T>> whenNew) where T : IModelForeign<StwId, T>, new() => foreignKey.Value == Guid.Empty ? whenNew()       : Singleton<T>.Inst.GetDetails(foreignKey);
    }
    public interface IReportSummary
    {
        int? Total { set; get; }
    }

    class ModelUpdate<T> : IModelUpdate<T> where T : ModelBase<T>, new()
    {
        public List<string> FieldUpdates { get; set; } = new List<string> { };
        public T Model { private set; get; }

        public ModelUpdate(T t) => Model = t;
        public IModelUpdate<T> Set<T1>(Expression<Func<T, T1>> ex, T1 value)
        {
            var field = ex.GetMemberInfo().Name;
            Model.SetValueToProperty(field, value);
            FieldUpdates.Add(field);
            return this;
        }
        public void Update(IDataBaseService service = null)
        {
            Model.InService(service).Update(FieldUpdates.ToArray());
            FieldUpdates.Clear();
        }

        public IModelUpdate<T> Fields(params Expression<Func<T, object>>[] exs)
        {
            exs.ForEach(ex => FieldUpdates.Add(ex.GetName()));
            return this;
        }

        public IModelUpdate<T> Fields(params string[] fields)
        {
            FieldUpdates.AddRange(fields);
            return this;
        }
    }
    public interface IModelUpdate<T>
    {
        T Model { get; }
        IModelUpdate<T> Set<T1>(Expression<Func<T, T1>> ex, T1 value);
        IModelUpdate<T> Fields(params Expression<Func<T, object>>[] exs);
        IModelUpdate<T> Fields(params string[] fields);
        void Update(IDataBaseService service = null);
    }
}