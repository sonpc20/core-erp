using Core.Attributes.Validators;
using Core.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
namespace Core.Utility
{
    public class Model<T> where T : new()
    {
        public static T              Parse(Dictionary<string, object> dicValues, bool ignoreCase)                         => New(t => t.Parse(dicValues, ignoreCase));
        public static T              ParseWithValidate(Dictionary<string, object> dicValues, bool validateFullProperties) => New(t => { var vm = t.Validate(dicValues, validateFullProperties); if (!vm.IsValid) throw new ValidatorException(vm); t.Parse(dicValues, false); });
        public static T              ParseWithValidate(NameValueCollection values, bool validateFullProperties)           => ParseWithValidate(values.ToDic(), validateFullProperties);
        public static T              Parse(NameValueCollection values, bool ignoreCase)                                   => New(t => t.Parse(values, ignoreCase));
        public static T              Parse(DataRow dr, bool ignoreCase)                                                   => New(t => t.Parse(dr, ignoreCase));
        public static List<T>        ParseToList(DataTable table, bool ignoreCase, Action<T> action = null)               => Cast(table, ignoreCase, action).ToList();
        public static IEnumerable<T> Cast(DataTable table, bool ignoreCase, Action<T> action = null)                      => table.AsEnumerable().Select(dr => { var t = Parse(dr, ignoreCase); action?.Invoke(t); return t; });
        public static T              New(Action<T> func = null) { T t = new T(); func?.Invoke(t); return t; }
    }
}