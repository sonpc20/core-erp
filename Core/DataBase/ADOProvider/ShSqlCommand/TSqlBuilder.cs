using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Reflectors;
using Core.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
namespace Core.DataBase.ADOProvider.ShSqlCommand
{
    public class TSqlBuilder
    {
        public TSqlBuilder(Type typeOfT) => TypeOfT = typeOfT;
        protected Type TypeOfT { get; } = null;

        private TableInfoAttribute tableInfo = null;
        public TableInfoAttribute TableInfo
        {
            get
            {                
                if (tableInfo == null) tableInfo = TypeOfT.GetAttribute<TableInfoAttribute>();
                return tableInfo;
            }
        }

        private List<TableExcludeValidateDeleteAttribute> tableSlaves = null;
        public List<TableExcludeValidateDeleteAttribute> TableSlaves
        {
            get
            {
                if (tableSlaves == null) tableSlaves = TypeOfT.GetAttributes<TableExcludeValidateDeleteAttribute>();
                return tableSlaves;
            }
        }

        private List<ColumnForeignKeyAttribute> columnForeignKeys = null;
        public List<ColumnForeignKeyAttribute> ColumnForeignKeys
        {
            get
            {
                if (columnForeignKeys == null) columnForeignKeys = TypeOfT.GetAttributes<ColumnForeignKeyAttribute>();
                return columnForeignKeys;
            }
        }

        private List<FieldAttribute> fieldPKs = null;
        public List<FieldAttribute> FieldPKs
        {
            get
            {                
                if (fieldPKs == null) fieldPKs = AllFields.Where(f => f.T2.IsKey).Select(f => 
                {
                    f.T2.FieldName = f.T1.Name;
                    return f.T2;
                }).ToList();                
                return fieldPKs;
            }
        }

        private List<FieldAttribute> fields = null;
        public List<FieldAttribute> Fields
        {
            get
            {
                if (fields == null) fields = AllFields.Select(f => { f.T2.FieldName = f.T1.Name; return f.T2; }).ToList();
                return fields;
            }
        }

        private List<Pair<PropertyInfo, FieldAttribute>> allFields = null;
        public List<Pair<PropertyInfo, FieldAttribute>> AllFields
        {
            get
            {
                if (allFields == null) allFields = ReflectTypeListPropertyWithAttribute<FieldAttribute>.Inst[TypeOfT];
                return allFields;
            }
        }

        private List<PropertyInfo> allProperties = null;
        public List<PropertyInfo> AllProperties
        {
            get
            {
                if (allProperties == null) allProperties = AllFields.Select(f => f.T1).ToList();
                return allProperties;
            }
        }

        public ShCommand BuildCommand<TCommand>(ModelBase t, params string[] fields) where TCommand : ShCommand, new()
        {   
            var cmd = new TCommand();
            if (!cmd.IsValid(this)) return null;
            cmd.Build(t, this, fields);
            return cmd;
        }

        public string BuildSelectAllField(int top = 0)
        {   
            string str = " SELECT";
            if (top != 0) str += " TOP " + top;
            AllProperties.ForEach(p => str += " t.[{0}],".Frmat(p.Name));
            return str.TrimEnd(',') + " FROM {0} t".Frmat(TableInfo.TableName);
        }
    }

    public class TSqlBuilderCache : DictionaryCacheBase<Type, TSqlBuilder, TSqlBuilderCache>
    {
        protected override TSqlBuilder GetValueForDic(Type key) => new TSqlBuilder(key);
    }
}
