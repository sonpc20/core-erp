using Core.Extensions;
using Core.Sites.Libraries.SControls;
using Core.Web.WebBase.HtmlBuilders;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Core.Sites.Libraries.JControls
{
    public abstract class JForm<T, TChain> : Html<TChain>, IForm where TChain : JForm<T, TChain>
    {
        protected LambdaExpression Ex         { private set; get; }
        protected string           _fieldName {         set; get; }
                                             
        protected IHtml            Input      { private set; get; }
        protected bool            _show       { private set; get; } = true;

        public TChain Field<TMember>(Expression<Func<T, TMember>> fieldname) => Chain(t => t.Ex = fieldname);
        public TChain Field         (string                       fieldName) => Chain(t => t._fieldName = fieldName);

        public TChain With<TInput>(Action<TInput> action = null) where TInput : IHtml, new() => Chain(t =>
        {
            var tInput = new TInput { };

            ISInputBase baseInput = null;
            if (tInput.Is<ISInputBase>()) baseInput = tInput.As<ISInputBase>();
            if (baseInput != null) baseInput.Form = this;

            if (Ex != null)             baseInput?.Name(Ex);
            if (_fieldName.IsNotNull()) baseInput?.Name(_fieldName);

            action?.Invoke(tInput);

            baseInput?.StartWithParent();
            Input = tInput;
        });

        public         TChain TextBox       (Action<STextBox<T>>        input = null) => With(input);
        public         TChain TextArea      (Action<STextArea<T>>       input = null) => With(input);
        public         TChain MaskedTextBox (Action<SMaskedTextBox<T>>  input = null) => With(input);
        public         TChain NumericTextBox(Action<SNumericTextBox<T>> input = null) => With(input);
        public virtual TChain Checkbox      (Action<SCheckbox<T>>       input = null) => With(input);
        public         TChain Radio         (Action<SRadio<T>>          input = null) => With(input);
        public         TChain ColorPicker   (Action<SColorPicker<T>>    input = null) => With(input);
        public         TChain DatePicker    (Action<SDatePicker<T>>     input = null) => With(input);
        public         TChain Code          (Action<SCodeInput<T>>      input = null) => With(input);
        public         TChain Image         (Action<SImage<T>>          input = null) => With(input);
        public         TChain File          (Action<SFile<T>>           input = null) => With(input);
        public         TChain RichTextEditor(Action<SRichTextEditor<T>> input = null) => With(input);

        public         TChain Show          (bool show)                                => Chain(t => t._show = show);

        void IForm.Show(bool show) => Show(show);
    }

    public class JForm<T> : Html<JForm<T>>, IForm
    {
        private int    _gutter       = 2;                                 public JForm<T> Gutter      (int    gutter      ) => Chain(t => t._gutter       = gutter      );
        private int    _marginBottom = 2;                                 public JForm<T> MarginBottom(int    marginBottom) => Chain(t => t._marginBottom = marginBottom);
        private bool   _alignCenter {         set; get; } = true;         public JForm<T> AlignCenter (bool   alignCenter ) => Chain(t => t._alignCenter  = alignCenter );
        protected bool _show        { private set; get; } = true;         public JForm<T> Show        (bool   show        ) => Chain(t => t._show         = show        );

        private string _css         {         set; get; } = string.Empty; public JForm<T> Css         (string css         ) => Chain(t => t._css          = css         );

        #region Input
        protected List<IHtml> Htmls { private set; get; } = new List<IHtml> { };
        public JForm<T> Input(Action<JLine<T>> action) => Chain(t => { var line = new JLine<T>(); action(line); Htmls.Add(line); });

        public JForm<T> With<TInput>  (Expression<Func<T, object>> fieldname, int widthLabel, int widthInput, Action<TInput>             input = null, Action<JLine<T>> line = null) where TInput : IHtml, new() => Input(ln => ln.For(fieldname, widthLabel, widthInput).With(input).Self(line));
        public JForm<T> With<TInput>  (Expression<Func<T, object>> fieldname, int widthLabel                , Action<TInput>             input = null, Action<JLine<T>> line = null) where TInput : IHtml, new() => With(fieldname, widthLabel, 0, input, line);

        public JForm<T> With<TInput>  (string                      fieldName, int widthLabel, int widthInput, Action<TInput>             input = null, Action<JLine<T>> line = null) where TInput : IHtml, new() => Input(ln => ln.For(fieldName, widthLabel, widthInput).With(input).Self(line));
        public JForm<T> With<TInput>  (string                      fieldName, int widthLabel                , Action<TInput>             input = null, Action<JLine<T>> line = null) where TInput : IHtml, new() => With(fieldName, widthLabel, 0, input, line);

        public JForm<T> TextBox       (Expression<Func<T, object>> fieldname, int widthLabel, int widthInput, Action<STextBox<T>>        input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).TextBox(input).Self(line));
        public JForm<T> TextBox       (Expression<Func<T, object>> fieldname, int widthLabel                , Action<STextBox<T>>        input = null, Action<JLine<T>> line = null) => TextBox(fieldname, widthLabel, 0, input, line);
        public JForm<T> TextBox       (Expression<Func<T, object>> fieldname                                , Action<STextBox<T>>        input = null, Action<JLine<T>> line = null) => TextBox(fieldname, 0, 0, input, line);

        public JForm<T> TextBox       (string                      fieldName, int widthLabel, int widthInput, Action<STextBox<T>>        input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldName, widthLabel, widthInput).TextBox(input).Self(line));
        public JForm<T> TextBox       (string                      fieldName, int widthLabel                , Action<STextBox<T>>        input = null, Action<JLine<T>> line = null) => TextBox(fieldName, widthLabel, 0, input, line);
        public JForm<T> TextBox       (string                      fieldName                                , Action<STextBox<T>>        input = null, Action<JLine<T>> line = null) => TextBox(fieldName, 0, 0, input, line);        

        public JForm<T> TextArea      (Expression<Func<T, object>> fieldname, int widthLabel, int widthInput, Action<STextArea<T>>       input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).TextArea(input).Self(line));
        public JForm<T> TextArea      (Expression<Func<T, object>> fieldname, int widthLabel                , Action<STextArea<T>>       input = null, Action<JLine<T>> line = null) => TextArea(fieldname, widthLabel, 0, input, line);
        public JForm<T> TextArea      (Expression<Func<T, object>> fieldname                                , Action<STextArea<T>>       input = null, Action<JLine<T>> line = null) => TextArea(fieldname, 0, 0, input, line);

        public JForm<T> TextArea      (string                      fieldName, int widthLabel, int widthInput, Action<STextArea<T>>       input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldName, widthLabel, widthInput).TextArea(input).Self(line));
        public JForm<T> TextArea      (string                      fieldName, int widthLabel                , Action<STextArea<T>>       input = null, Action<JLine<T>> line = null) => TextArea(fieldName, widthLabel, 0, input, line);
        public JForm<T> TextArea      (string                      fieldName                                , Action<STextArea<T>>       input = null, Action<JLine<T>> line = null) => TextArea(fieldName, 0, 0, input, line);
                                                                                                                                          
        public JForm<T> MaskedTextBox (Expression<Func<T, object>> fieldname, int widthLabel, int widthInput, Action<SMaskedTextBox<T>>  input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).MaskedTextBox(input).Self(line));
        public JForm<T> MaskedTextBox (Expression<Func<T, object>> fieldname, int widthLabel                , Action<SMaskedTextBox<T>>  input = null, Action<JLine<T>> line = null) => MaskedTextBox(fieldname, widthLabel, 0, input, line);
        public JForm<T> MaskedTextBox (Expression<Func<T, object>> fieldname                                , Action<SMaskedTextBox<T>>  input = null, Action<JLine<T>> line = null) => MaskedTextBox(fieldname, 0, 0, input, line);

        public JForm<T> MaskedTextBox (string                      fieldName, int widthLabel, int widthInput, Action<SMaskedTextBox<T>>  input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldName, widthLabel, widthInput).MaskedTextBox(input).Self(line));
        public JForm<T> MaskedTextBox (string                      fieldName, int widthLabel                , Action<SMaskedTextBox<T>>  input = null, Action<JLine<T>> line = null) => MaskedTextBox(fieldName, widthLabel, 0, input, line);
        public JForm<T> MaskedTextBox (string                      fieldName                                , Action<SMaskedTextBox<T>>  input = null, Action<JLine<T>> line = null) => MaskedTextBox(fieldName, 0, 0, input, line);

        public JForm<T> NumericTextBox(Expression<Func<T, object>> fieldname, int widthLabel, int widthInput, Action<SNumericTextBox<T>> input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).NumericTextBox(input).Self(line));
        public JForm<T> NumericTextBox(Expression<Func<T, object>> fieldname, int widthLabel                , Action<SNumericTextBox<T>> input = null, Action<JLine<T>> line = null) => NumericTextBox(fieldname, widthLabel, 0, input, line);
        public JForm<T> NumericTextBox(Expression<Func<T, object>> fieldname                                , Action<SNumericTextBox<T>> input = null, Action<JLine<T>> line = null) => NumericTextBox(fieldname, 0, 0, input, line);
                                           
        public JForm<T> NumericTextBox(string                      fieldname, int widthLabel, int widthInput, Action<SNumericTextBox<T>> input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).NumericTextBox(input).Self(line));
        public JForm<T> NumericTextBox(string                      fieldname, int widthLabel                , Action<SNumericTextBox<T>> input = null, Action<JLine<T>> line = null) => NumericTextBox(fieldname, widthLabel, 0, input, line);
        public JForm<T> NumericTextBox(string                      fieldname                                , Action<SNumericTextBox<T>> input = null, Action<JLine<T>> line = null) => NumericTextBox(fieldname, 0, 0, input, line);

        public JForm<T> ColorPicker   (Expression<Func<T, object>> fieldname, int widthLabel, int widthInput, Action<SColorPicker<T>>    input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).ColorPicker(input).Self(line));
        public JForm<T> ColorPicker   (Expression<Func<T, object>> fieldname, int widthLabel                , Action<SColorPicker<T>>    input = null, Action<JLine<T>> line = null) => ColorPicker(fieldname, widthLabel, 0, input, line);
        public JForm<T> ColorPicker   (Expression<Func<T, object>> fieldname                                , Action<SColorPicker<T>>    input = null, Action<JLine<T>> line = null) => ColorPicker(fieldname, 0, 0, input, line);

        public JForm<T> ColorPicker   (string                      fieldname, int widthLabel, int widthInput, Action<SColorPicker<T>>    input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).ColorPicker(input).Self(line));
        public JForm<T> ColorPicker   (string                      fieldname, int widthLabel                , Action<SColorPicker<T>>    input = null, Action<JLine<T>> line = null) => ColorPicker(fieldname, widthLabel, 0, input, line);
        public JForm<T> ColorPicker   (string                      fieldname                                , Action<SColorPicker<T>>    input = null, Action<JLine<T>> line = null) => ColorPicker(fieldname, 0, 0, input, line);
                                                                                                                                          
        public JForm<T> DatePicker    (Expression<Func<T, object>> fieldname, int widthLabel, int widthInput, Action<SDatePicker<T>>     input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).DatePicker(input).Self(line));
        public JForm<T> DatePicker    (Expression<Func<T, object>> fieldname, int widthLabel                , Action<SDatePicker<T>>     input = null, Action<JLine<T>> line = null) => DatePicker(fieldname, widthLabel, 0, input, line);
        public JForm<T> DatePicker    (Expression<Func<T, object>> fieldname                                , Action<SDatePicker<T>>     input = null, Action<JLine<T>> line = null) => DatePicker(fieldname, 0, 0, input, line);

        public JForm<T> DatePicker    (string                      fieldname, int widthLabel, int widthInput, Action<SDatePicker<T>>     input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).DatePicker(input).Self(line));
        public JForm<T> DatePicker    (string                      fieldname, int widthLabel                , Action<SDatePicker<T>>     input = null, Action<JLine<T>> line = null) => DatePicker(fieldname, widthLabel, 0, input, line);
        public JForm<T> DatePicker    (string                      fieldname                                , Action<SDatePicker<T>>     input = null, Action<JLine<T>> line = null) => DatePicker(fieldname, 0, 0, input, line);
                                                                                                                                          
        public JForm<T> Code          (Expression<Func<T, object>> fieldname, int widthLabel, int widthInput, Action<SCodeInput<T>>      input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).Code(input).Self(line));
        public JForm<T> Code          (Expression<Func<T, object>> fieldname, int widthLabel                , Action<SCodeInput<T>>      input = null, Action<JLine<T>> line = null) => Code(fieldname, widthLabel, 0, input, line);
        public JForm<T> Code          (Expression<Func<T, object>> fieldname                                , Action<SCodeInput<T>>      input = null, Action<JLine<T>> line = null) => Code(fieldname, 0, 0, input, line);

        public JForm<T> Code          (string                      fieldname, int widthLabel, int widthInput, Action<SCodeInput<T>>      input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).Code(input).Self(line));
        public JForm<T> Code          (string                      fieldname, int widthLabel                , Action<SCodeInput<T>>      input = null, Action<JLine<T>> line = null) => Code(fieldname, widthLabel, 0, input, line);
        public JForm<T> Code          (string                      fieldname                                , Action<SCodeInput<T>>      input = null, Action<JLine<T>> line = null) => Code(fieldname, 0, 0, input, line);
                                                                                                                                          
        public JForm<T> Image         (Expression<Func<T, object>> fieldname, int widthLabel, int widthInput, Action<SImage<T>>          input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).Image(input).Self(line));
        public JForm<T> Image         (Expression<Func<T, object>> fieldname, int widthLabel                , Action<SImage<T>>          input = null, Action<JLine<T>> line = null) => Image(fieldname, widthLabel, 0, input, line);
        public JForm<T> Image         (Expression<Func<T, object>> fieldname                                , Action<SImage<T>>          input = null, Action<JLine<T>> line = null) => Image(fieldname, 0, 0, input, line);

        public JForm<T> Image         (string                      fieldname, int widthLabel, int widthInput, Action<SImage<T>>          input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).Image(input).Self(line));
        public JForm<T> Image         (string                      fieldname, int widthLabel                , Action<SImage<T>>          input = null, Action<JLine<T>> line = null) => Image(fieldname, widthLabel, 0, input, line);
        public JForm<T> Image         (string                      fieldname                                , Action<SImage<T>>          input = null, Action<JLine<T>> line = null) => Image(fieldname, 0, 0, input, line);
                                                                                                                                          
        public JForm<T> File          (Expression<Func<T, object>> fieldname, int widthLabel, int widthInput, Action<SFile<T>>           input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).File(input));
        public JForm<T> File          (Expression<Func<T, object>> fieldname, int widthLabel                , Action<SFile<T>>           input = null, Action<JLine<T>> line = null) => File(fieldname, widthLabel, 0, input, line);
        public JForm<T> File          (Expression<Func<T, object>> fieldname                                , Action<SFile<T>>           input = null, Action<JLine<T>> line = null) => File(fieldname, 0, 0, input, line);

        public JForm<T> File          (string                      fieldname, int widthLabel, int widthInput, Action<SFile<T>>           input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).File(input));
        public JForm<T> File          (string                      fieldname, int widthLabel                , Action<SFile<T>>           input = null, Action<JLine<T>> line = null) => File(fieldname, widthLabel, 0, input, line);
        public JForm<T> File          (string                      fieldname                                , Action<SFile<T>>           input = null, Action<JLine<T>> line = null) => File(fieldname, 0, 0, input, line);
                                                                                                                                          
        public JForm<T> RichTextEditor(Expression<Func<T, object>> fieldname, int widthLabel, int widthInput, Action<SRichTextEditor<T>> input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).RichTextEditor(input).Self(line));
        public JForm<T> RichTextEditor(Expression<Func<T, object>> fieldname, int widthLabel,                 Action<SRichTextEditor<T>> input = null, Action<JLine<T>> line = null) => RichTextEditor(fieldname, widthLabel, 0, input, line);
        public JForm<T> RichTextEditor(Expression<Func<T, object>> fieldname,                                 Action<SRichTextEditor<T>> input = null, Action<JLine<T>> line = null) => RichTextEditor(fieldname, 0, 0, input, line);

        public JForm<T> RichTextEditor(string                      fieldname, int widthLabel, int widthInput, Action<SRichTextEditor<T>> input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, widthLabel, widthInput).RichTextEditor(input).Self(line));
        public JForm<T> RichTextEditor(string                      fieldname, int widthLabel,                 Action<SRichTextEditor<T>> input = null, Action<JLine<T>> line = null) => RichTextEditor(fieldname, widthLabel, 0, input, line);
        public JForm<T> RichTextEditor(string                      fieldname,                                 Action<SRichTextEditor<T>> input = null, Action<JLine<T>> line = null) => RichTextEditor(fieldname, 0, 0, input, line);
                                                                                                                                          
        public JForm<T> Checkbox      (Expression<Func<T, object>> fieldname, int widthInput                , Action<SCheckbox<T>>       input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, 0, widthInput).Checkbox(input).Self(line));
        public JForm<T> Checkbox      (Expression<Func<T, object>> fieldname                                , Action<SCheckbox<T>>       input = null, Action<JLine<T>> line = null) => Checkbox(fieldname, 0, input, line);

        public JForm<T> Checkbox      (string                      fieldname, int widthInput                , Action<SCheckbox<T>>       input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, 0, widthInput).Checkbox(input).Self(line));
        public JForm<T> Checkbox      (string                      fieldname                                , Action<SCheckbox<T>>       input = null, Action<JLine<T>> line = null) => Checkbox(fieldname, 0, input, line);
                                                                                                                                          
        public JForm<T> Radio         (Expression<Func<T, object>> fieldname, int widthInput                , Action<SRadio<T>>          input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, 0, widthInput).Radio(input).Self(line));
        public JForm<T> Radio         (Expression<Func<T, object>> fieldname                                , Action<SRadio<T>>          input = null, Action<JLine<T>> line = null) => Radio(fieldname, 0, input, line);

        public JForm<T> Radio         (string                      fieldname, int widthInput                , Action<SRadio<T>>          input = null, Action<JLine<T>> line = null) => Input(ln => ln.For(fieldname, 0, widthInput).Radio(input).Self(line));
        public JForm<T> Radio         (string                      fieldname                                , Action<SRadio<T>>          input = null, Action<JLine<T>> line = null) => Radio(fieldname, 0, input, line);
        #endregion

        public JForm<T> Tag  (int col, int width, string content) => Chain(t => Htmls.Add(new Html { Content = RenderDiv(col, width, content, string.Empty, true) }));
        public JForm<T> Tag  (         int width, string content) => Tag(12, width, content);
        public JForm<T> Empty(         int width = 0            ) => Tag(width, string.Empty);

        public override string ToString() => $"<div {(_show ? "" : "hidden")} class=\"row {_css} {(_alignCenter ? "align-items-center" : "")} g-{_gutter} mb-{_marginBottom}\">" + Htmls.JoinString(html => html, string.Empty) + $"</div>";
        // public static string RenderDiv(int col, int width, string content, bool show) => $"<div {(show ? "" : "hidden")} class='col-{col} {(width == 0 ? "col-md flex-grow-1" : "col-md-auto")}' {(width == 0 ? string.Empty : $"style='min-width: {width}px'")}>{content}</div>";
        public static string RenderDiv(int col, int width, string content, string css, bool show) => $"<div {(show ? "" : "hidden")} class='col-{col} {(width == 0 ? "col-md flex-grow-1" : "col-md-auto")} {css}' {(width == 0 ? string.Empty : $"style='width: {width}px'")}>{content}</div>";

        void IForm.Show(bool show) => Show(show);
    }

    public interface IForm
    {
        void Show(bool show);
    }
}