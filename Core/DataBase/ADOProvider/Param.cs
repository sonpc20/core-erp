using Core.Extensions;
using Core.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
namespace Core.DataBase.ADOProvider
{
    public class Param
    {
        public List<ParamInfoItem> Items { get; } = new List<ParamInfoItem>();
        public object this[string name, string type = "", int? size = null]
        {
            set => Items.Add(new ParamInfoItem { Name = name, Size = size, Type = type, Value = value });
            get
            {
                var item = Items.FirstOrDefault(p => p.Name == name);
                return item.IsNull() ? null : item.Value;
            }
        }

        public void ToCommand(IDbCommand cmd, ParameterDirection direction = ParameterDirection.Input)
        {
            Items.ForEach(p =>
            {
                IDbDataParameter pa = cmd.CreateParameter();
                pa.ParameterName = p.Name;
                if (p.Size.IsNotNull()) pa.Size = p.Size.Value;
                else switch (p.Type)
                {
                    case "datetime":         pa.DbType = DbType.DateTime; break;
                    case "uniqueidentifier": pa.DbType = DbType.Guid;     break;
                }

                // Xử lý value
                if (p.Value == null) pa.Value = DBNull.Value;                
                else
                {
                         if (p.Value is StwId stwId) pa.Value = stwId.Value;                    
                    else if (p.Value is Guid  g)     pa.Value = g;                    
                    else                             pa.Value = p.Value;
                }

                pa.Direction = direction;
                cmd.Parameters.Add(pa);
            });
        }

        public static Param GetParam(LambdaExpression propertyLamda)
        {
            var sp = new Param();
            var dic = propertyLamda.GetValues();
            dic.ToList().ForEach(d => sp[d.Key] = d.Value);
            return sp;
        }
    }

    public class ParamInfoItem
    {
        public string Name { set; get; }
        public int? Size { set; get; }
        public string Type { set; get; }
        public object Value { set; get; }

        public override string ToString() => Name + ": " + Value;
    }
}
