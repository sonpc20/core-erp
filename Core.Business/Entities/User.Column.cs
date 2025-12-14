using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Web;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Core.Business.Entities
{
    public partial class User
    {
        [TableInfo(TableName = "[Users.Columns]")]
        public class Column : MainDb.Entity<Column>
        {
            #region Properties
            [FieldIdentity] public int UserColumnId { set; get; }
            [Field] public int UserId { set; get; }
            [Field] public string Module { set; get; }
            [Field, JsonIgnore] public string Columns { set; get; }
            [Field] public int? FixedLeft { set; get; }
            [Field] public int? FixedRight { set; get; }
            [Field] public string SortColumn { set; get; }
            [Field] public string SortDir { set; get; }
            [Field, JsonIgnore] public string ColumnStt { set; get; }
            [Field] public SessionType SessionType { set; get; }
            [Field] public bool? NoWrap { set; get; } = true;
            [Field] public string Options { set; get; }
            #endregion

            public List<Info> ViewColumns
            {
                get
                {
                    if (Columns.IsNull()) return new List<Info> { };
                    return Columns.JsonToObject<List<Info>>();
                }
            }

            public static Column GetByModule(int userId, string module, SessionType sessionType) => Inst.ExeStoreToFirst("sp_Users_Columns_GetByModule", userId, module, sessionType);

            public class Info
            {
                public string F { set; get; } // ColumnField    
                public string T { set; get; } // ColumnRootText: Trường hợp không có ColumnField thì dùng ColumnRootText
                public int? CWidth { set; get; }
            }
        }
    }
}