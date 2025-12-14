using Core.Extensions;

namespace Core.DataBase.ADOProvider.Attributes
{
    public class FieldSearchAttribute : FieldAttribute 
    {
        public FieldSearchAttribute() { }
        public FieldSearchAttribute(string name) :base(name) { }
    }
    public abstract class FieldOperatorAttribute : FieldAttribute
    {
        public string Operator { set; get; }

        private string query = string.Empty;
        public string Query
        {
            get
            {
                if (query.IsNull()) query = $"{Operator}(e.{FieldName}) {FieldName}";
                return query;
            }
        }
    }
    public class FieldSumAttribute : FieldOperatorAttribute
    {
        public FieldSumAttribute() => Operator = "SUM";
        public FieldSumAttribute(string name) { Name = name; Operator = "SUM"; }
    }
    public class FieldCountAttribute : FieldOperatorAttribute
    {
        public FieldCountAttribute() => Operator = "COUNT";
        public FieldCountAttribute(string name) { Name = name; Operator = "COUNT"; }
    }
    public class FieldMinAttribute : FieldOperatorAttribute 
    {
        public FieldMinAttribute() => Operator = "MIN";
        public FieldMinAttribute(string name) { Name = name; Operator = "MIN"; }
    }
    public class FieldMaxAttribute : FieldOperatorAttribute
    {
        public FieldMaxAttribute() => Operator = "MAX";
        public FieldMaxAttribute(string name) { Name = name; Operator = "MAX"; }
    }
}