using Core.Attributes;
using Core.Extensions;
using Core.Sites.Libraries.JControls;
using Core.Utility.Language;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;
using System;
using System.Linq.Expressions;

namespace Core.Sites.Libraries.SControls
{
    public abstract class SInputBase<T, TChain> : Html<TChain>, ISInputBase where TChain: SInputBase<T, TChain>
    {
                     protected int    WidthInput       { private set; get; } public TChain Width      (int width)          => Chain(t => t.WidthInput       = width);
        [JsonIgnore] public string    NameInput        { private set; get; } public TChain Name       (string name)        => Chain(t => t.NameInput        = name);
                     protected string PlaceholderInput { private set; get; } public TChain PlaceHolder(string placeholder) => Chain(t => t.PlaceholderInput = placeholder);

        [JsonIgnore] public IForm     Form             {         set; get; }

        private LambdaExpression expressionName = null;
        public TChain Name<TEntity>(Expression<Func<TEntity, object>> ex) => Chain(t => t.expressionName = ex);
        public TChain Name         (Expression<Func<T, object>> ex)       => Name<T>(ex);
        public TChain Name         (LambdaExpression ex)                  => Chain(t => t.expressionName = ex);
     void ISInputBase.Name         (LambdaExpression ex)                  => Name(ex);
     void ISInputBase.Name         (string         name)                  => Name(name);

        public TChain PlaceHolder  (object placeholder)                   => PlaceHolder(placeholder.ToString());

        sealed public override string ToString()
        {
            if (expressionName != null)
            {
                var member = expressionName.GetMemberInfo();
                var field = member.GetAttribute<PropertyInfoAttribute>();
                if (NameInput.IsNull()) NameInput = member.Name;
                if (PlaceholderInput.IsNull())
                    PlaceholderInput = field != null && field.Name.IsNotNull() ? field.Name : NameInput;
            }

            if (PlaceholderInput.IsNotNull())
                PlaceholderInput = LanguageHelper.GetLabel(PlaceholderInput);

            return Build();
        }

        protected abstract string Build();
        public virtual void StartWithParent() { }
        void ISInputBase.PlaceHolder(object placeholder) => PlaceHolder(placeholder);
    }

    public interface ISInputBase
    {
        void Name(LambdaExpression ex);
        void Name(string name);
        IForm Form { set; get; }
        void StartWithParent();
        void PlaceHolder(object placeholder);
    }
}