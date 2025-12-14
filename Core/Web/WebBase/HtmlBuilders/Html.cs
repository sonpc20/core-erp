using Core.Attributes;
using Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Core.Web.WebBase.HtmlBuilders
{
    public abstract class Html<TChain> : SChain<TChain>, IHtml where TChain : class
    {
        protected Dictionary<string, object> data = new Dictionary<string, object>();
        public TChain Data(string name, object data) => Chain(t => this.data[name] = data);
        protected string GetDataAttribute() => data.Count == 0 ? string.Empty : data.Where(item => item.Value != null).JoinString(d => "data-" + d.Key + "=\"" + d.Value + "\"", " ");
    }

    public class Html : IHtml
    {
        public string Content { set; get; }
        public override string ToString() => Content;
    }

    public interface IHtml { }

    public class SChain<TChain> where TChain : class
    {
        protected TChain Chain(Action<TChain> action)
        {
            var t = this as TChain;
            action(t);
            return t;
        }
    }

    public class FieldAndDefault
    {
        public string Name    { set; get; }
        public object Default { set; get; }
    }
    public class DataValueFieldAttribute : Attribute
    {
        public object Default { set; get; }
    }
    public class DataValueField0Attribute : DataValueFieldAttribute
    {
        public DataValueField0Attribute() => Default = 0;
    }
    public class DataTextFieldAttribute : Attribute
    {
        public string Default { set; get; }
        public DataTextFieldAttribute() { }
        public DataTextFieldAttribute(string @default) => Default = $"-- {@default} --";
    }
    public class DataDisableFieldAttribute : Attribute
    {

    }
    public class SelectDataAttribute : Attribute
    {
        public SelectDataAttribute(string name) => Name = name;
        public string Name { private set; get; }
        public virtual bool NeedBuildValue => false;
        public virtual object BuildValue(object value) => value;
    }
    public class SelectFireFieldAttribute : ClassInfoAttribute
    {
        public string FireField { set; get; }
        public SelectFireFieldAttribute(string fireField) => FireField = fireField;
    }
}