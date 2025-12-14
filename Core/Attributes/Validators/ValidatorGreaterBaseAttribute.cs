using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Utility;
using System;
namespace Core.Attributes.Validators
{
    public abstract class ValidatorGreaterBaseAttribute : ValidatorAttribute
    {
        private readonly string _fieldCompare = string.Empty;
        public ValidatorGreaterBaseAttribute(string fieldCompare) => _fieldCompare = fieldCompare;

        public override string GetMessage() => "MB11_{0}_{1}";
        public override object[] GetDataFormats()
        {
            string nameAlias = string.Empty;

            var pi = ObjectType.GetProperty(_fieldCompare);
            if (pi != null)
            {
                var fa = MemberInfoHelper.Inst.GetAttribute<FieldAttribute>(pi, true);
                if (fa != null)
                    nameAlias = fa.Name;
            }

            return new object[] { FieldName, nameAlias ?? _fieldCompare };
        }
        public override bool Validate()
        {
            if (!Data.TryGetValue(_fieldCompare, out object valueCompare)) return true;
            if (valueCompare == null || Value == null) return true;
            return IsValueGreater(valueCompare);
        }
        protected abstract bool IsValueGreater(object valueCompare);
    }
    public class ValidatorGreaterAttribute : ValidatorGreaterBaseAttribute
    {
        public ValidatorGreaterAttribute(string fieldName) : base(fieldName) { }

        protected override bool IsValueGreater(object valueCompare)
        {
            if (Value == null || valueCompare == null || string.IsNullOrEmpty(Value.ToString().Trim())
                || string.IsNullOrEmpty(valueCompare.ToString().Trim())) return true;
            return Convert.ToDouble(Value) >= Convert.ToDouble(valueCompare);
        }
    }
    public class ValidatorDateGreaterAttribute : ValidatorGreaterBaseAttribute
    {
        public bool AllowEqual { set; get; } = true;
        public ValidatorDateGreaterAttribute(string fieldName) : base(fieldName) { }

        protected override bool IsValueGreater(object valueCompare)
        {
            if (Value == null || string.IsNullOrEmpty(Value.ToString().Trim())) return true;
            if (valueCompare == null || string.IsNullOrEmpty(valueCompare.ToString().Trim())) return true;

            var to = Value.To<DateTime>();
            if (to == DateTime.MinValue) return true;

            var from = valueCompare.To<DateTime>();
            if (from == DateTime.MinValue) return true;

            if (AllowEqual) return to >= from;
            else return to > from;
        }
    }
    public class ValidatorTimeGreaterAttribute : ValidatorGreaterBaseAttribute
    {
        public bool AllowEqual { set; get; } = true;
        public ValidatorTimeGreaterAttribute(string fieldName) : base(fieldName) { }

        protected override bool IsValueGreater(object valueCompare)
        {
            if (Value == null || string.IsNullOrEmpty(Value.ToString().Trim())) return true;
            if (valueCompare == null || string.IsNullOrEmpty(valueCompare.ToString().Trim())) return true;

            var to = Value.To<TimeSpan>();
            if (to == TimeSpan.MinValue) return true;

            var from = valueCompare.To<TimeSpan>();
            if (from == TimeSpan.MinValue) return true;

            if (AllowEqual) return to >= from;
            else return to > from;
        }
    }
    public class ValidatorDateGreaterNowAttribute : ValidatorAttribute
    {
        public bool AllowEqual { set; get; } = true;

        public override bool Validate()
        {
            if (Value == null || string.IsNullOrEmpty(Value.ToString().Trim())) return true;
            if (AllowEqual) return Value.To<DateTime>() >= DateTime.Today;
            return Value.To<DateTime>() > DateTime.Today;
        }

        public override string GetMessage() => "MB25_{0}";
        public override object[] GetDataFormats() => new object[] { FieldName };
    }
}