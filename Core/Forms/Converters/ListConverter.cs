using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Core.Forms.Converters
{
    public class ListConverter : CollectionConverter
    {
        public override bool GetPropertiesSupported(ITypeDescriptorContext context) => true;

        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
        {
            if (!(value is IList list) || list.Count == 0)
                return base.GetProperties(context, value, attributes);

            var items = new PropertyDescriptorCollection(null);
            for (int i = 0; i < list.Count; i++)
            {
                items.Add(new ExpandableCollectionPropertyDescriptor(list, i));
            }
            return items;
        }

        public class ExpandableCollectionPropertyDescriptor : PropertyDescriptor
        {
            private readonly IList collection;
            private readonly int _index;
            public ExpandableCollectionPropertyDescriptor(IList coll, int idx) : base(GetDisplayName(coll, idx), null)
            {
                collection = coll;
                _index = idx;
            }

            private static string GetDisplayName(IList list, int index) => "[" + index + "]  " + CSharpName(list[index].GetType());

            private static string CSharpName(Type type)
            {
                var sb = new StringBuilder();
                var name = type.Name;
                if (!type.IsGenericType)
                    return name;
                sb.Append(name.Substring(0, name.IndexOf('`')));
                sb.Append("<");
                sb.Append(string.Join(", ", type.GetGenericArguments().Select(CSharpName)));
                sb.Append(">");
                return sb.ToString();
            }

            public override bool CanResetValue(object component) => true;
            public override Type ComponentType => collection.GetType();
            public override object GetValue(object component) => collection[_index];
            public override bool IsReadOnly => false;

            public override string Name => _index.ToString(CultureInfo.InvariantCulture);
            public override Type PropertyType => collection[_index].GetType();
            public override void ResetValue(object component) { }
            public override bool ShouldSerializeValue(object component) => true;
            public override void SetValue(object component, object value) => collection[_index] = value;
        }
    }
}