using Core.Attributes;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using System;

namespace Core.Business.Mappers
{
    public class EntityMapper<T> : PropertyMapper<int> where T : ModelBase, IModel<int>, IEntityForLogShowName, new()
    {
        protected override string Map(int value)
        {
            if (value == 0) return string.Empty;
            var t = new T { Key = value };
            t.GetByKey();
            return t.Name;
        }
    }

    public class EntityMapperAttribute : PropertyMapperAttribute
    {
        public EntityMapperAttribute(Type type): base(type) { }
    }
}