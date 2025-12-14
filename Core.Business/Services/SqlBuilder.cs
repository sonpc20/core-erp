using Core.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Business.Services
{
    public class SqlBuilder
    {
        public static string GetData(bool distinct, bool selectAll, List<string> fields, string keySearch, string table, string fieldsSearch, int companyId, bool isEntityAuthor, 
            int start, int length, string fieldOrder, string dir, string alias, 
            string join, List<string> whereExtends, string extendFieldSelect)
        {
            var builder = new StringBuilder();

            // SELECT 
            if (alias.IsNull()) alias = "e";
            builder.Append(" SELECT ");

            if (distinct) builder.Append(" DISTINCT ");

            if (start == 0 && length > 0) builder.AppendFormat(" TOP {0} ", length);

            if (selectAll || fields.ListEmpty()) builder.Append($" e.* ");
            else builder.Append(fields.JoinString(f => $"e.{f}"));

            if (extendFieldSelect.IsNotNull()) builder.AppendFormat(", {0}", extendFieldSelect);
            if (start == 0 && isEntityAuthor)            
                builder.Append(",uc.UserName CreatedByUserName,uc.FullName CreatedByFullName, uc.EmployeeCode CreateByEmployeeCode, uu.UserName UpdatedByUserName, uu.FullName UpdatedByFullName");
            if (fieldOrder.IsNotNull()) builder.AppendFormat(", ROW_NUMBER() OVER (ORDER BY {0}.{1} {2}) Row ", alias, fieldOrder, dir);
            builder.AppendFormat(" FROM {0} e ", table);

            if (join.IsNotNull()) builder.Append(join);

            if (start == 0 && isEntityAuthor)
            {
                builder.Append(" LEFT OUTER JOIN [Users] uc ON e.CreatedByUserId = uc.UserId ");
                builder.Append(" LEFT OUTER JOIN [Users] uu ON e.UpdatedByUserId = uu.UserId ");
            }

            // WHERE
            var wheres = Where(companyId, whereExtends, fieldsSearch, keySearch); //new List<string>();
            if (!wheres.ListEmpty()) builder.AppendFormat(" WHERE {0}", wheres.JoinString(w => w, " AND "));

            // Paging
            if (start > 0)
            {
                if (fieldOrder.IsNotNull())                
                    return (isEntityAuthor ? PagingWithAuthor : Paging).Frmat(builder, start, start + length);
            }
            else if (fieldOrder.IsNotNull())
            {
                builder.AppendFormat(" ORDER BY {0}.{1} {2}", alias, fieldOrder, dir);
            }

            return builder.ToString();
        }

        public static string GetDataCount(string keySearch, string table, string fieldsSearch, string fieldsSum, int companyId, string join, List<string> whereExtends)
        {
            var builder = new StringBuilder();

            builder.Append("SELECT COUNT(1) Total");
            if (fieldsSum.IsNotNull()) builder.AppendFormat(", {0}", fieldsSum);
            builder.AppendFormat(" FROM {0} e ", table);
            if (join.IsNotNull()) builder.Append(join);

            var wheres = Where(companyId, whereExtends, fieldsSearch, keySearch); //new List<string>();
            if (!wheres.ListEmpty()) builder.AppendFormat(" WHERE {0}", wheres.JoinString(w => w, " AND "));

            return builder.ToString();
        }

        public static List<string> Where(int companyId, List<string> whereExtends, string fieldsSearch, string keySearch)
        {
            var wheres = new List<string>();
            if (companyId > 0) wheres.Add($"e.CompanyId = {companyId}");
            if (!whereExtends.ListEmpty()) wheres.AddRange(whereExtends);
            if (fieldsSearch.IsNotNull() && keySearch.IsNotNull())
            {
                var search = fieldsSearch.Split(',').Where(f => f.IsNotNull()).Select(f => $"{f} LIKE N'%' + @KeySearch + '%'").JoinString(w => w, " OR ");
                wheres.Add($"({search})");
            }
            return wheres;
        }

        private static readonly string PagingWithAuthor = " " +
            " SELECT tb.*, " +
            "        uc.UserName CreatedByUserName," +
            "        uc.FullName CreatedByFullName," +
            "        uu.UserName UpdatedByUserName," +
            "        uu.FullName UpdatedByFullName" +
            " FROM ({0}) tb LEFT OUTER JOIN [Users] uc ON tb.CreatedByUserId = uc.UserId" +
            "               LEFT OUTER JOIN [Users] uu ON tb.UpdatedByUserId = uu.UserId " +
            " WHERE tb.Row > {1} AND tb.Row <= {2} ";

        private static readonly string Paging = " " +
            "SELECT tb.*" +
            "FROM   ({0}) tb " +
            "WHERE tb.Row > {1} AND tb.Row <= {2}";

        public static string GetSqlUpdate(string keySearch, string table, string fieldsSearch, int companyId, string join, List<string> whereExtends, string set)
        {
            var builder = new StringBuilder();
            builder.AppendFormat("UPDATE e SET {0}", set);
            BuildSqlJoinWhere(builder, keySearch, table, fieldsSearch, companyId, join, whereExtends);
            return builder.ToString();
        }

        public static string GetSqlDelete(string keySearch, string table, string fieldsSearch, int companyId, string join, List<string> whereExtends)
        {
            var builder = new StringBuilder();
            builder.AppendFormat("DELETE e ");
            BuildSqlJoinWhere(builder, keySearch, table, fieldsSearch, companyId, join, whereExtends);
            return builder.ToString();
        }

        public static string GetSqlSummary(string keySearch, string table, string fieldsSearch, int companyId, string join, List<string> whereExtends, string select, string groupBy)
        {
            var builder = new StringBuilder();
            if (groupBy.IsNotNull()) builder.AppendFormat("SELECT {0}", $"{select}, {groupBy} ");
            else builder.AppendFormat("SELECT {0}", $"{select} ");

            BuildSqlJoinWhere(builder, keySearch, table, fieldsSearch, companyId, join, whereExtends);
            if (groupBy.IsNotNull()) builder.AppendFormat(" GROUP BY {0} ", groupBy);
            return builder.ToString();
        }

        private static void BuildSqlJoinWhere(StringBuilder builder, string keySearch, string table, string fieldsSearch, int companyId, string join, List<string> whereExtends)
        {
            builder.AppendFormat(" FROM {0} e ", table);
            if (join.IsNotNull()) builder.Append(join);

            var wheres = Where(companyId, whereExtends, fieldsSearch, keySearch); //new List<string>();
            if (!wheres.ListEmpty()) builder.AppendFormat(" WHERE {0}", wheres.JoinString(w => w, " AND "));
        }
    }
}