using System;
using System.ComponentModel;
using System.Globalization;
namespace Core.Types
{
    /// <summary>
    /// TypeConvert của Sơn
    /// </summary>
    public abstract class ShTypeConverter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) => GetTypeCodeCanConvert().IsSet(SqlTypeDescriptor.Inst.GetShTypeCode(sourceType));
        public sealed override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) => ConvertFrom(context, culture, value, value == null ? ShTypeCode.DBNull : SqlTypeDescriptor.Inst.GetShTypeCode(value.GetType()));

        public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value, ShTypeCode typeCode) =>
            // Mặc định là Convert theo class Base
            base.ConvertFrom(context, culture, value);

        public abstract ShTypeCode GetTypeCodeCanConvert();
    }
}
