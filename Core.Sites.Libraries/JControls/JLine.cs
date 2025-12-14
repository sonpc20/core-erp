using Core.Attributes;
using Core.Attributes.Validators;
using Core.Extensions;
using Core.Sites.Libraries.SControls;
using System;
using System.Linq.Expressions;

namespace Core.Sites.Libraries.JControls
{
    public class JLine<T> : JForm<T, JLine<T>>
    {
        private int    _widthLabel = 0;            public JLine<T> WidthLabel   (int      widthLabel   ) => Chain(t => t._widthLabel    = widthLabel   );
        private int    _colLabel   = 12;           public JLine<T> ColLabel     (int      colLabel     ) => Chain(t => t._colLabel      = colLabel     );
        private string _textLabel  = string.Empty; public JLine<T> TextLabel    (string   labelText    ) => Chain(t => t._textLabel     = labelText    );
        private bool?  _require    = null;         public JLine<T> Require      (bool?    require      ) => Chain(t => t._require       = require      );
        private bool?  _showLabel  = true;         public JLine<T> ShowLabel    (bool?    showLabel    ) => Chain(t => t._showLabel     = showLabel    );
                                                                                                       
        private int    _widthInput = 0;            public JLine<T> WidthInput   (int      withInput    ) => Chain(t => t._widthInput    = withInput    );        
        private int    _colInput   = 12;           public JLine<T> ColInput     (int      colInput     ) => Chain(t => t._colInput      = colInput     );
                                                                                                       
        private string _labelCss = string.Empty;   public JLine<T> LabelCss     (string   labelCss     ) => Chain(t => t._labelCss      = labelCss     );
        private string _inputCss = string.Empty;   public JLine<T> InputCss     (string   inputCss     ) => Chain(t => t._inputCss      = inputCss     );
                                                                                                       
        private string _guide    = string.Empty;   public JLine<T> Guide        (string   guide        ) => Chain(t => t._guide         = guide        );
        private Position? _guidePosition = null;   public JLine<T> GuidePosition(Position guidePosition) => Chain(t => t._guidePosition = guidePosition);

        public JLine<T> For<TMember>(Expression<Func<T, TMember>> expression, int widthLabel = 0, int widthInput = 0) => Chain(t => 
        {
            Field(expression);
            Width(widthLabel, widthInput);
        });
        public JLine<T> For(string fieldName, int widthLabel = 0, int widthInput = 0) => Chain(t =>
        {
            Field(fieldName);
            Width(widthLabel, widthInput);
        });

        public JLine<T> Width(int widthLabel, int widthInput) => Chain(t => { t._widthLabel = widthLabel; _widthInput = widthInput; });
        public JLine<T> Col  (int colLabel,   int colInput)   => Chain(t => { t._colLabel = colLabel;     _colInput   = colInput;   });

        public JLine<T> Self(Action<JLine<T>> line) { if (line == null) return this; return Chain(t => line(t)); }

        public override JLine<T> Checkbox(Action<SCheckbox<T>> action = null)
        {
            _showLabel = false;
            return base.Checkbox(action);
        }
        public override string ToString()
        {
            if (Ex != null)
            {
                var member = Ex.GetMemberInfo(); _fieldName = member.Name;
                var field  = member.GetAttribute<PropertyInfoAttribute>();

                if (_textLabel.IsNull())
                    _textLabel = field.IsNull() || field.Name.IsNull() ? member.Name : field.Name;

                if (field.IsNotNull())
                {
                    if (_guide.IsNull())         _guide         = field.Description.Translate();
                    if (_guidePosition.IsNull()) _guidePosition = field.Position;
                }    

                if (_require == null)
                {
                    var vra = member.GetAttribute<ValidatorRequireAttribute>();
                    if (vra != null) _require = true;
                    else
                    {
                        var vdd = member.GetAttribute<ValidatorDenyValueAttribute>();
                        if (vdd != null) _require = true;
                    }
                }
            }

            if (_textLabel.IsNotNull()) _textLabel = _textLabel.Translate();

            var label = _showLabel == true ? JForm<T>.RenderDiv(_colLabel, _widthLabel, $"<label {(_guide.IsNull() ? string.Empty : $"data-for-guide='{_fieldName}'")} class='form-label mb-0'>{_textLabel}{(_require == null || _require == false ? string.Empty : " <span class='required-star'>(*)</span>")}</label>", _labelCss, _show) : string.Empty;
            return $"{label}{JForm<T>.RenderDiv(_colInput, _widthInput, $"{Input}{(_guide.IsNull() ? string.Empty : $"<div hidden data-guide>{new Des { Content = _guide, Field = _fieldName, Text = _textLabel, Position = _guidePosition?.ToString()?.ToLower() }.ToJson()}</div>")}", _inputCss, _show)}";
        }

        public class Des
        {
            public string Content  { set; get; }
            public string Field    { set; get; }
            public string Position { set; get; }
            public string Text     { set; get; }
        }
    }
}