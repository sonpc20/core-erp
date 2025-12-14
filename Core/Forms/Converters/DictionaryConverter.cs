using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Core.Forms.Converters
{
    public class DictionaryConverter<TKey, TValue> : CollectionConverter
    {
        public override bool GetPropertiesSupported(ITypeDescriptorContext context) => true;
        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
        {
            if (!(value is IDictionary<TKey, TValue> dictionary) || dictionary.Count == 0) return base.GetProperties(context, value, attributes);

            var items = new PropertyDescriptorCollection(null);
            foreach (KeyValuePair<TKey, TValue> dic in dictionary)            
                items.Add(new ExpandableCollectionDicPropertyDescriptor(dictionary, dic.Key));            
            return items;
        }
        public class ExpandableCollectionDicPropertyDescriptor : PropertyDescriptor
        {
            private readonly IDictionary<TKey, TValue> collection;
            private readonly TKey _index;
            public ExpandableCollectionDicPropertyDescriptor(IDictionary<TKey, TValue> coll, TKey idx) : base(GetDisplayName(coll, idx), null)
            {
                collection = coll;
                _index = idx;
            }

            private static string GetDisplayName(IDictionary<TKey, TValue> dic, TKey idx) => "[" + idx + "]  " + CSharpName(dic[idx].GetType());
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
            public override string Name => collection[_index].ToString();
            public override Type PropertyType => collection[_index].GetType();
            public override void ResetValue(object component) { }
            public override bool ShouldSerializeValue(object component) => true;
            public override void SetValue(object component, object value) => collection[_index] = (TValue)value;
        }
    }
}