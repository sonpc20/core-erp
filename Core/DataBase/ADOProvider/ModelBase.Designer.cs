using Core.DataBase.ADOProvider.Attributes;
using Core.DataBase.ADOProvider.ShSqlCommand;
using Core.Extensions;
using Core.Types;
using Core.Utility.MsgSerialize;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
namespace Core.DataBase.ADOProvider
{
    public partial class ModelBase : IModelInsert
    {
        private Type type = null;
        protected Type ModelType
        {
            get
            {
                if (type.IsNull()) type = GetType();
                return type;
            }
        }

        public virtual void Upsert()
        {
            var fieldKey     = GetFieldKey();
            var keyValue     = this.GetPropertyValue(fieldKey.FieldName);
            var typeKeyValue = keyValue.GetType();
            if (keyValue == null || fieldKey.IsEmpty(keyValue, typeKeyValue))
            {
                fieldKey.SetDefault(this, typeKeyValue);                     
                ExeSaveQuery<ShInsertCommand>();
            }
            else ExeSaveQuery<ShUpdateCommand>();
        }

        private void DoInsert<T>() where T : ShCommand, new()
        {
            var fieldKey     = GetFieldKey();
            var keyValue     = this.GetPropertyValue(fieldKey.FieldName);
            var typeKeyValue = keyValue.GetType();

            // Thiết lập giá trị khi thêm mới
            if (keyValue == null || fieldKey.IsEmpty(keyValue, typeKeyValue))            
                fieldKey.SetDefault(this, typeKeyValue);

            ExeSaveQuery<T>();
        }

        public virtual void Save()                        => ExeSaveQuery<ShSaveCommand>();
        public virtual void Insert()                      => DoInsert<ShInsertCommand>();
        public void         InsertNoCheckFieldCondition() => DoInsert<ShInsertPassConditionFieldDenyCommand>();

        public virtual void Update(params string[] fields)
        {
            var fieldKey     = GetFieldKey();
            var keyValue     = this.GetPropertyValue(fieldKey.FieldName);
            var typeKeyValue = keyValue.GetType();
            if (keyValue == null || fieldKey.IsEmpty(keyValue, typeKeyValue)) return; // Key mà Null, ko có giá trị thì không thực hiện Update

            ExeSaveQuery<ShUpdateCommand>(fields);
        }

        public virtual int Delete()
        {
            var fieldKey     = GetFieldKey();
            var keyValue     = this.GetPropertyValue(fieldKey.FieldName);
            var typeKeyValue = keyValue.GetType();
            if (keyValue == null || fieldKey.IsEmpty(keyValue, typeKeyValue)) return -1; // Key mà Null, ko có giá trị thì không thực hiện Update

            return ExeNoneQuery<ShDeleteCommand>();
        }

        public virtual DataTable GetAll() => ExeQuery<ShGetAllCommand>();
        public virtual bool GetByKey()
        {
            var table = ExeByKey();
            if (table != null && table.Rows.Count != 0) ParseFrom(table.Rows[0]);
            return table != null && table.Rows.Count != 0;
        }
        protected virtual DataTable ExeByKey() => ExeQuery<ShGetByKeyCommand>();

        private TSqlBuilder builder = null;
        /// <summary>
        /// Lấy ra Builder xây dựng câu lệnh Sql cơ bản
        /// </summary>        
        protected TSqlBuilder Builder
        {
            get
            {
                if (builder == null)
                    //builder = new TSqlBuilder(ModelType);
                    builder = TSqlBuilderCache.Inst[ModelType];
                return builder;
            }
        }
        public TSqlBuilder GetBuilder() => Builder;

        private DataTable ExeQuery<TCommand>() where TCommand : ShSelectCommand, new() => RunCommandToDataTable(Builder.BuildCommand<TCommand>(this));
        private int ExeNoneQuery<TCommand>() where TCommand : ShCommand, new() => RunCommand(Builder.BuildCommand<TCommand>(this));
        private void ExeSaveQuery<TCommand>(params string[] fields) where TCommand : ShCommand, new()
        {
            var cmd = Builder.BuildCommand<TCommand>(this, fields);
            var table = RunCommandToDataTable(cmd);
            if (table.Rows.Count != 0) ParseFrom(table.Rows[0]);
        }
        public byte[] KeyToBytes()
        {
            var fieldKey = Builder.FieldPKs.FirstOrDefault();
            if (fieldKey == null) return new byte[0];
            var valueKey = this.GetPropertyValue(fieldKey.Name);
            var type = valueKey.GetType();
            var provider = SerializeLibrary.GetByTypeCode(type);
            return provider.Serialize(valueKey, type, null);
        }
        public string GetFieldKeyName()
        {
            var ff = Builder == null ? null : Builder.FieldPKs.FirstOrDefault();
            return ff == null ? string.Empty : ff.FieldName;
        }
        public FieldKeyAttribute GetFieldKey() => Builder == null ? null : Builder.FieldPKs.FirstOrDefault().As<FieldKeyAttribute>();
        public string GetTableName()                               => Builder == null || Builder.TableInfo == null ? string.Empty : Builder.TableInfo.TableName;
        public string GetEntityName()                              => Builder == null || Builder.TableInfo == null ? string.Empty : Builder.TableInfo.Name;
        public int GetTableId()                                    => Builder == null || Builder.TableInfo == null ? 0            : Builder.TableInfo.TableId;
        public string GetFieldsByLanguageAttribute()               => Builder.AllFields.Where(f => f.T2 is LanguageAttribute).JoinString(f => f.T1.Name);
        public string GetFieldByFieldSearchAttribute()             => Builder.AllFields.Where(f => f.T2 is FieldSearchAttribute).JoinString(f => f.T1.Name);
        public string GetFieldByFieldOperatorAttribute()           => Builder.Fields.OfType<FieldOperatorAttribute>().JoinString(f => f.Query);
        public List<FieldSearchAttribute> GetFieldByFieldSearchs() => Builder.Fields.OfType<FieldSearchAttribute>().ToList();

        private DataTable RunCommandToDataTable(ShCommand cmd)
        {
            if (cmd == null) return null;
            return DataBaseService.ExeSql(cmd.Command, cmd.Parameter);
        }
        private int RunCommand(ShCommand cmd)
        {
            if (cmd == null) return -1;
            return DataBaseService.ExeSqlNoneQuery(cmd.Command, cmd.Parameter);
        }
    }

    public interface IModelInsert
    {
        void Insert();
        void InsertNoCheckFieldCondition();
    }
}