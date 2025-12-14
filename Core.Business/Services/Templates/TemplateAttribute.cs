using Core.Attributes;
using Core.Extensions;
using Core.Reflectors;
using Core.Utility;
using System;

namespace Core.Business.Services.Templates
{
    [AttributeUsage(AttributeTargets.Property)]
    public class TemplateAttribute : Attribute
    {
        public bool      NoReplace { set; get; }
        public string    Sample    { set; get; }
        public virtual string Format(object value) => Convert.ToString(value);
    }

    public class TemplateMoneyAttribute : TemplateAttribute
    {
        public sealed override string Format(object value) => Format((decimal?)value);
        protected virtual string Format(decimal? value) => value.FormatNumber();
    }
    public class TemplateMoney2Attribute : TemplateMoneyAttribute
    {
        protected override string Format(decimal? value) => value.FormatNumber2();
    }
    public class TemplateDateAttribute : TemplateAttribute
    {
        public sealed override string Format(object value) => Format((DateTime?)value);
        protected virtual string Format(DateTime? value) => value == null ? string.Empty : value.Value.ToString("dd/MM/yyyy");
    }
    public class TemplateDateTimeAttribute : TemplateDateAttribute
    {
        protected override string Format(DateTime? value) => value == null ? string.Empty : value.Value.ToString("dd/MM/yyyy HH:mm");
    }
    public class TemplateEnumAttribute : TemplateAttribute { }

    public interface ITemplateProvider
    {
        string Format(object value);
    }
    public abstract class TemplateProvider<TData> : ITemplateProvider
    {
        public string Format(object value) => Format(value.As<TData>());
        public abstract string Format(TData data);
    }

    public abstract class TemplateByProviderAttribute : TemplateAttribute
    {
        protected abstract string TypeProvider { get; }
        sealed public override string Format(object value) => TypeProvider.CreateInstance<ITemplateProvider>().Format(value);
    }
    public class TemplateByTypeProviderAttribute : TemplateAttribute
    {
        public Type Type { private set; get; }
        public TemplateByTypeProviderAttribute(Type type) => Type = type;
        public override string Format(object value) => Type.CreateInstance<ITemplateProvider>().Format(value);
    }

    public static class IMsgContentExtension
    {
        public static void Format<TContent>(this TContent content, Type typeInfo, object obj) where TContent : IMsgContent
        {
            var fields = ReflectTypeListPropertyWithAttribute<PropertyInfoAttribute>.Inst[typeInfo]; //TSqlBuilderCache.Inst[typeInfo].Fields;
            var templates = ReflectTypeListPropertyWithAttribute<TemplateAttribute>.Inst[typeInfo];

            fields.SJoin(templates, f => f.T1.Name, t => t.T1.Name, (f, t) =>
            {
                if (t.T2.NoReplace) return;
                var value = t.T2.Format(obj.Eval(f.T1.Name));
                if (content.Subject.IsNotNull())
                    content.Subject = content.Subject.Replace($"#{f.T1.Name}#", value);
                if (content.Body.IsNotNull())
                    content.Body = content.Body.Replace($"#{f.T1.Name}#", value);
            });
        }
        public static void Format<TContent>(this TContent content, object obj) where TContent : IMsgContent => content.Format(obj.GetType(), obj);
        public static void Format<TContent>(this TContent content)             where TContent : IMsgContent => content.Format(content);
    }
}