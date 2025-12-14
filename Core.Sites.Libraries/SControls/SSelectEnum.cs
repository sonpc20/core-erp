using Core.Attributes;
using Core.Extensions;
using Core.Utility;
using Core.Web.WebBase;
using Core.Web.WebBase.HtmlBuilders;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Libraries.SControls
{
    public abstract class SSelectEnum<TEnum, TChain> : SSelectEnum<TEnum, FieldInfoAttribute, TChain> where TChain : SSelectEnum<TEnum, TChain> { }
    public abstract class SSelectEnum<TEnum, TFieldInfoAttribute, TChain> : SSelect<TFieldInfoAttribute, TChain> , IAjax
        where TChain : SSelectEnum<TEnum, TFieldInfoAttribute, TChain>
        where TFieldInfoAttribute : FieldInfoAttribute
    {
        public SSelectEnum() => UseDefault(false);

        protected virtual List<TFieldInfoAttribute> GetDataHelper() => EnumHelper<TEnum>.Inst.GetAttributes<TFieldInfoAttribute>();
        sealed protected override List<TFieldInfoAttribute> GetData()
        {
            var data = GetDataHelper();
            if (_exclude != null) data = data.Where(item => !_exclude.Contains((TEnum)item.RawValue)).ToList();
            if (_include != null)
            {
                var needIncludes = _include.FindNewItems(data, item => item, dt => (TEnum)dt.RawValue).ToList();
                if (needIncludes.Count > 0)
                {
                    var dts = EnumHelper<TEnum>.Inst.GetAttributes<TFieldInfoAttribute>();
                    data.AddRange(dts.Join(needIncludes, dt => (TEnum)dt.RawValue, nic => nic, (dt, nic) => dt));
                }
            }
            if (_only != null) data = data.Join(_only, item => (TEnum)item.RawValue, o => o, (item, o) => item).ToList();
            return data;
        }

        private string _includes = string.Empty;
        [SelectData("Includes")] protected string includes
        {
            get => _includes;
            set
            {
                _includes = value;
                if (_includes.IsNull()) _include = null;
                else
                {
                    var baseType = Enum.GetUnderlyingType(typeof(TEnum));
                    if (baseType == typeof(int)) _exclude = _includes.SplitTo<int>().Select(s => s.As<TEnum>()).ToArray();
                    else _include = _includes.SplitTo<byte>().Select(s => s.As<TEnum>()).ToArray();
                }
            }
        }
        private TEnum[] _include = null;
        public TChain Include(params TEnum[] values)
        {
            var baseType = Enum.GetUnderlyingType(typeof(TEnum));
            if (baseType == typeof(int)) _includes = values.Select(v => (int)Enum.Parse(v.GetType(), v.ToString())).JoinString(v => v);
            else _includes = values.Select(v => (byte)Enum.Parse(v.GetType(), v.ToString())).JoinString(v => v);

            return Chain(t => t._include = values);
        }

        private string _excludes = string.Empty;
        [SelectData("Excludes")] protected string excludes
        {
            get => _excludes;
            set
            {
                _excludes = value;
                if (_excludes.IsNull()) _exclude = null;
                else
                {
                    var baseType = Enum.GetUnderlyingType(typeof(TEnum));
                    if (baseType == typeof(int)) _exclude = _excludes.SplitTo<int>().Select(s => s.As<TEnum>()).ToArray();
                    else _exclude = _excludes.SplitTo<byte>().Select(s => s.As<TEnum>()).ToArray();
                }
            }
        }
        private TEnum[] _exclude = null;
        public TChain Exclude(params TEnum[] values)
        {
            var baseType = Enum.GetUnderlyingType(typeof(TEnum));
            if (baseType == typeof(int)) _excludes = values.Select(v => (int)Enum.Parse(v.GetType(), v.ToString())).JoinString(v => v);
            else _excludes = values.Select(v => (byte)Enum.Parse(v.GetType(), v.ToString())).JoinString(v => v);

            return Chain(t => t._exclude = values);
        }

        private string _onlyEnum = string.Empty;
        [SelectData("OnlyEnum")] protected string onlyEnum
        {
            get => _onlyEnum;
            set
            {
                _onlyEnum = value;
                if (_onlyEnum.IsNull()) _only = null;
                else
                {
                    var baseType = Enum.GetUnderlyingType(typeof(TEnum));
                    if (baseType == typeof(int)) _only = _onlyEnum.SplitTo<int>().Select(s => s.As<TEnum>()).ToArray();
                    else _only = _onlyEnum.SplitTo<byte>().Select(s => s.As<TEnum>()).ToArray();
                }
            }
        }
        private TEnum[] _only = null;
        public TChain Only(params TEnum[] values)
        {
            var baseType = Enum.GetUnderlyingType(typeof(TEnum));
            if (baseType == typeof(int)) _onlyEnum = values.Select(v => (int)Enum.Parse(v.GetType(), v.ToString())).JoinString(v => v);
            else _onlyEnum = values.Select(v => (byte)Enum.Parse(v.GetType(), v.ToString())).JoinString(v => v);
            return Chain(t => t._only = values);
        }

        protected override string Key => "Select_" + typeof(TEnum).FullName + (_exclude == null ? string.Empty : _exclude.JoinString(s => s));

        public static FieldAndDefault FieldKeyAndDefault_Default  = new FieldAndDefault { Name = "RawValue" };
        public static FieldAndDefault FieldTextAndDefault_Default = new FieldAndDefault { Name = "Name"     };

        protected override FieldAndDefault FieldKeyAndDefault  => FieldKeyAndDefault_Default;
        protected override FieldAndDefault FieldTextAndDefault => FieldTextAndDefault_Default;
        protected override string FieldDisable => string.Empty;
    }
}