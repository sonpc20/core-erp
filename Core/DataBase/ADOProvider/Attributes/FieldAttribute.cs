using Core.Attributes;
using Core.Extensions;
using Core.Types;
using System;

namespace Core.DataBase.ADOProvider.Attributes
{
    /// <summary>
    /// Thông tin Field dữ liệu tương ứng cột trong cơ sở dữ liệu
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class FieldAttribute : PropertyInfoAttribute, IFieldLogChange
    {
        public bool    IsKey         { set; get; }
        public KeyType KeyType       { set; get; }
        public string  FieldName     { set; get; }
        public bool    LogWhenChange { get; set; } = true;

        public FieldAttribute() : base() { }
        public FieldAttribute(string name) : base(name) { }
    }

    public class FieldKeyAttribute : FieldAttribute
    {
        public FieldKeyAttribute() => IsKey = true;
        public virtual bool IsEmpty(object keyValue, Type type) => Equals(keyValue, Activator.CreateInstance(type));
        public virtual void SetDefault(object model, Type type) { }
    }
    public class FieldIdentityAttribute : FieldKeyAttribute
    {
        public FieldIdentityAttribute() : base() => KeyType = KeyType.Identity;
        public override bool IsEmpty(object keyValue, Type type) => (int)keyValue == 0;
    }
    public class FieldUUIDV7Attribute : FieldKeyAttribute
    {
        public FieldUUIDV7Attribute() : base() => KeyType = KeyType.UUIDV7;
        public override bool IsEmpty(object keyValue, Type type) => ((StwId)keyValue).Value == Guid.Empty;
        public override void SetDefault(object model, Type type) => model.SetValueToProperty(FieldName, StwId.New());
    }

    public enum KeyType : byte
    {
        None     = 0,
        Identity = 1,
        UUIDV7   = 2
    }

    public class FieldParentAttribute : FieldAttribute 
    {
        public FieldParentAttribute() : base() { }
        public FieldParentAttribute(string name) : base(name) { }
    }
    public interface IFieldUpdateByCondition
    {
        bool Condition(ModelBase t);
    }
    /// <summary>
    /// When save form. By default Core system will call func entity.Upsert(). It'll save all fields of entity. So, you must set FieldDenyUpdate if you want specifict field not update when save.
    /// </summary>
    public class FieldDenyUpdateAttribute : FieldAttribute, IFieldUpdateByCondition
    {
        public bool Condition(ModelBase t) => false;

        public FieldDenyUpdateAttribute() : base() { }
        public FieldDenyUpdateAttribute(string name) : base(name) { }
    }
    public abstract class FieldUpdateByConditionAttribute : FieldAttribute, IFieldUpdateByCondition
    {
        public abstract bool Condition(ModelBase t);
    }
}