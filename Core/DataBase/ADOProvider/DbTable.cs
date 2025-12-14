using Core.Extensions;
using Core.Utility;
using System;
using System.Collections.Generic;
using System.Data;
namespace Core.DataBase.ADOProvider
{
    public class DbTable<T> where T : ModelBase, new()
    {
        public static List<T> GetAllToList(Action<T> afterParse = null)
        {
            var table = GetAll();
            return table.IsNull() ? new List<T>() : Model<T>.ParseToList(table, false, afterParse);
        }
        public static DataTable GetAll() => Singleton<T>.Inst.GetAll();
    }
}