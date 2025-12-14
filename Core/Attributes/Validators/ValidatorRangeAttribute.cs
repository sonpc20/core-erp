using Core.Extensions;
using System;
namespace Core.Attributes.Validators
{
    public class ValidatorRangeAttribute : ValidatorAttribute
    {
        private readonly RangeType range = RangeType.Between;
        public double              Min { set; get; }
        public double              Max { set; get; }

        public ValidatorRangeAttribute(RangeType range) => this.range = range;

        public override bool Validate()
        {
            if (Value == null || Value.ToString().IsNull()) return true;

            // Giá trị cần so sánh
            var value = Convert.ToDouble(Value);

            // Thực hiện so sánh
            switch (range)
            {
                case RangeType.Between:        return value >= Min && value <= Max;
                case RangeType.Greater:        return value > Min;
                case RangeType.GreaterOrEqual: return value >= Min;
            }

            // Mặc định là luôn đúng
            return true;
        }

        public override string GetMessage()
        {
            switch (range)
            {
                case RangeType.Between:        return "MB13_{0}_{1}_{2}";
                case RangeType.GreaterOrEqual: return "MB12_{0}_{1}";
                default:                       return "MB11_{0}_{1}";
            }
        }

        public override object[] GetDataFormats()
        {
            switch (range)
            {
                case RangeType.Between: return new object[] { FieldName, Min, Max };
                default:                return new object[] { FieldName, Min      };
            }
        }
    }

    public enum RangeType
    {
        Between        = 0,
        Greater        = 1,
        GreaterOrEqual = 2
    }
}