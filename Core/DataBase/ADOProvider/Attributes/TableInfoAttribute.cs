using Core.Extensions;
using Newtonsoft.Json;
using System;
namespace Core.DataBase.ADOProvider.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class TableInfoAttribute : Attribute
    {
        private string name = string.Empty;
        public string Name
        {
            set => name = value;
            get
            {
                if (name.IsNull()) return string.Empty;
                return name.Translate();
            }
        }

                     public string IconCss            { set; get; }
        [JsonIgnore] public string TableName          { set; get; }
        [JsonIgnore] public bool   NeedValidateDelete { set; get; }
                     public int    TableId            { set; get; }

                     //public string FieldKey           { set; get; }
                     //public bool   IsIdentity         { set; get; }

        public TableInfoAttribute() { }
        public TableInfoAttribute(string tableName) => TableName = tableName;

        [JsonIgnore] public override object TypeId => base.TypeId;
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class TableExcludeValidateDeleteAttribute : Attribute
    {
        public string TableName { set; get; }
        public TableExcludeValidateDeleteAttribute() { }
        public TableExcludeValidateDeleteAttribute(string tableName) => TableName = tableName;
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class ColumnForeignKeyAttribute : Attribute
    {
        public string ColumnName { set; get; }
        public ColumnForeignKeyAttribute() { }
        public ColumnForeignKeyAttribute(string columnName) => ColumnName = columnName;
    }
}