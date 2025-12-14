using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business;
using Core.Business.Entities;
using Core.Business.Enums;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Reflectors;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Caches;
using Core.Sites.Libraries.JControls;
using Core.Sites.Libraries.SControls;
using Core.Types;
using Core.Utility;
using Core.Web.WebBase;
using Core.Web.WebBase.HtmlBuilders;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Linq.Expressions;
using System.Web.UI;

namespace Core.Sites.Libraries.Utilities.Sites
{
    public class PortalModule : ControlBase, IPortalModule, IAjax
    {
        [SetData] public From OpenFrom { set; get; }

        sealed public override void InitData()
        {
            PortalContext.CurrentUser.CheckAndResetCompanyId(this);

            var mp = ReflectClassInfo<ModuleAuthenAttribute>.Inst[BaseType];
            if (mp != null && !mp.IsAuthen) throw new ErrorMessageException(Const.CORE_17, mp.Title.Translate());

            OnInitData();

            if (UseModuleTypeAction)
            {
                ControlName  .Set("ModuleTypeAction");
                ModuleProject.Set("ModuleProject");
                BaseType.Name.Set("NameOfModule");
                ModuleBase   .Set("ModuleBase");
            }
            Controls.Cast<Control>().OfType<ControlBase>().ForEach(c => c.InitData());

            OnEndInitData();

            ReflectTypeListPropertyNonePublicWithAttribute<SetDataAttribute>.Inst[BaseType].ForEach(p => 
            {
                var name = p.T2.Name.IsNull() ? p.T1.Name : p.T2.Name;
                p.T1.GetValue(this).Set(name);
                if (p.T2.Extend) IAjaxExtension.AddExtend(name);
            });
        }

        protected virtual string ModuleBase => "ModuleBase";

        [AttributeUsage(AttributeTargets.Property)]
        public class SetDataAttribute : Attribute 
        {
            public string Name   { set; get; }
            public bool   Extend { set; get; }
        }

        protected virtual void OnEndInitData() { }

        public bool                UseModuleTypeAction { get; set; } = true;
        public bool                NeedRenderHtml      { set; get; } = true;
        public NameValueCollection CoreQuery           { set; get; }

        protected virtual void OnInitData() { }

        protected string Label(string lexico)        => PortalContext.GetLabel(lexico);
        protected CacheCompanyConfig.Data Config     => PortalContext.Config;        
        protected GlobalConfig            Global     => PortalContext.GlobalConfig.Config;
        protected void Set(string name, object data, bool extend = false)
        {
            this.SetData(name, data);
            if (extend) IAjaxExtension.AddExtend(name);
        }

        protected CacheCompanyConfig.Data GetConfig(int companyId) => PortalContext.GetConfig(companyId);
        
        public override void RenderControl(HtmlTextWriter writer)
        {
            if (NeedRenderHtml) base.RenderControl(writer);
            else writer.Write(string.Empty);
        }

        public void Try(Action action)
        {
            try
            {
                action?.Invoke();
            }
            catch (ErrorMessageException ex)
            {
                Set("Error", ex.Message.Translate().Frmat(ex.DataFormats));
            }
            catch (ValidatorException ex)
            {
                Set("Error", ex.Message.Translate().Frmat(ex.DataFormats));
            }
            catch (Exception ex)
            {
                Set("Error", ex.Message);
            }
        }
        public static Dictionary<object, TAttribute> GetDictionary<TEnum, TAttribute>() where TAttribute : FieldInfoAttribute => EnumHelper<TEnum>.Inst.GetDictionary<TAttribute>();
        public static Dictionary<TEnum, TAttribute> GetDictionary2<TEnum, TAttribute>() where TAttribute : FieldInfoAttribute => EnumHelper<TEnum>.Inst.GetDictionary2<TAttribute>();

        protected bool HasPers       (params int[] pers) => PortalContext.HasPers(pers);
        protected bool CompanyHasPers(params int[] pers) => PortalContext.CompanyHasPers(pers);
        protected bool Can           (params int[] pers) => HasPers(pers);

        // Phương thức đặc biệt check đối tượng của đúng công ty. Không đúng công ty reject luôn
        public static TEntity Get<TEntity>      (int   key, bool throwIfZero = true, IDataBaseService service = null) where TEntity : IModelBase, IModel<int>  , new() => PortalContext.CurrentUser.Get<TEntity>      (key, service, throwIfZero);
        public static TEntity Get<TEntity>      (StwId key, bool throwIfZero = true, IDataBaseService service = null) where TEntity : IModelBase, IModel<StwId>, new() => PortalContext.CurrentUser.Get<TEntity>      (key, service, throwIfZero);
        public static TEntity Get<TEntity, TKey>(TKey  key, bool throwIfZero = true, IDataBaseService service = null) where TEntity : IModelBase, IModel<TKey> , new() => PortalContext.CurrentUser.Get<TEntity, TKey>(key, service, throwIfZero);
        public static int LanguageId => PortalContext.Language;

        protected STable<T> STable<T>() => new STable<T> { };
        protected SModule Module(string module) => new SModule().Module(module).Name(module);
        protected SModule Module<TModule>() where TModule : PortalModule => Module(typeof(TModule).Name);

        protected SButtonPanel Button(Action<SButton2> btn) => new SButtonPanel { }.Button(btn);
    }
    public class PortalModule<TEntity> : PortalModule
    {
        [SetData] public TEntity              Entity  { set; get; }
        protected static HtmlBuilder<TEntity> Builder {      get; } = new HtmlBuilder<TEntity>();

        protected SGrid<TEntity>              SGrid       => Builder.SGrid;
        protected JForm<TEntity>              JForm       => Builder.JForm;
        
                                              
        #region Dành cho tìm kiếm             
        protected JSearch<TEntity>            JSearch => Builder.JSearch;
        protected JSearch<TEntity> InputKeyword(Action<STextBoxOption> action = null) => JSearch.TextBox(tb => tb.Name("KeySearch").Width(300).Options(op => { op.Placeholder("Từ khóa tìm kiếm..."); action?.Invoke(op); }));
        protected JSearch<TEntity> InputFromDate  (string name, Action<SDatePickerOption> action = null) => JSearch.Width(145).DatePicker(dp => dp.Name(name).Options(op => { op.Placeholder("Từ ngày"); action?.Invoke(op); }));
        protected JSearch<TEntity> InputToDate    (string name, Action<SDatePickerOption> action = null) => JSearch.Width(145).DatePicker(dp => dp.Name(name).Options(op => { op.Placeholder("Đến ngày"); op.GetEndDate(true); action?.Invoke(op); }));
        protected JSearch<TEntity> InputStartMonth(string name, Action<SDatePickerOption> action = null) => InputFromDate(name, op => { op.StartMonth(); action?.Invoke(op); });
        protected JSearch<TEntity> InputEndMonth  (string name, Action<SDatePickerOption> action = null) => InputToDate(name, op => { op.EndMonth(); action?.Invoke(op); });
        #endregion

        #region Dành cho các input ở form
        public JForm<TEntity> With<TInput>  (Expression<Func<TEntity, object>> expression, int widthLabel, int widthInput, Action<TInput>                   input = null, Action<JLine<TEntity>> line = null) where TInput : IHtml, new() => JForm.With(expression, widthLabel, widthInput, input, line);
        public JForm<TEntity> With<TInput>  (Expression<Func<TEntity, object>> expression, int widthLabel,                 Action<TInput>                   input = null, Action<JLine<TEntity>> line = null) where TInput : IHtml, new() => JForm.With(expression, widthLabel, 0         , input, line);
                                                                                                                                                            
        public JForm<TEntity> TextBox       (Expression<Func<TEntity, object>> expression, int widthLabel, int widthInput, Action<STextBox<TEntity>>        input = null, Action<JLine<TEntity>> line = null) => JForm.TextBox       (expression, widthLabel, widthInput, input, line);
        public JForm<TEntity> TextBox       (Expression<Func<TEntity, object>> expression, int widthLabel,                 Action<STextBox<TEntity>>        input = null, Action<JLine<TEntity>> line = null) => JForm.TextBox       (expression, widthLabel, 0         , input, line);
        public JForm<TEntity> TextBox       (Expression<Func<TEntity, object>> expression,                                 Action<STextBox<TEntity>>        input = null, Action<JLine<TEntity>> line = null) => JForm.TextBox       (expression, 0         , 0         , input, line);
                                                                                                                                                                                                                                                                          
        public JForm<TEntity> TextArea      (Expression<Func<TEntity, object>> expression, int widthLabel, int widthInput, Action<STextArea<TEntity>>       input = null, Action<JLine<TEntity>> line = null) => JForm.TextArea      (expression, widthLabel, widthInput, input, line);
        public JForm<TEntity> TextArea      (Expression<Func<TEntity, object>> expression, int widthLabel                , Action<STextArea<TEntity>>       input = null, Action<JLine<TEntity>> line = null) => JForm.TextArea      (expression, widthLabel, 0         , input, line);
        public JForm<TEntity> TextArea      (Expression<Func<TEntity, object>> expression                                , Action<STextArea<TEntity>>       input = null, Action<JLine<TEntity>> line = null) => JForm.TextArea      (expression, 0         , 0         , input, line);
                                                                                                                                                                                                                                                                          
        public JForm<TEntity> MaskedTextBox (Expression<Func<TEntity, object>> expression, int widthLabel, int widthInput, Action<SMaskedTextBox<TEntity>>  input = null, Action<JLine<TEntity>> line = null) => JForm.MaskedTextBox (expression, widthLabel, widthInput, input, line);
        public JForm<TEntity> MaskedTextBox (Expression<Func<TEntity, object>> expression, int widthLabel,                 Action<SMaskedTextBox<TEntity>>  input = null, Action<JLine<TEntity>> line = null) => JForm.MaskedTextBox (expression, widthLabel, 0         , input, line);
        public JForm<TEntity> MaskedTextBox (Expression<Func<TEntity, object>> expression,                                 Action<SMaskedTextBox<TEntity>>  input = null, Action<JLine<TEntity>> line = null) => JForm.MaskedTextBox (expression, 0         , 0         , input, line);
                                                                                                                                                                                                                                                                          
        public JForm<TEntity> NumericTextBox(Expression<Func<TEntity, object>> expression, int widthLabel, int widthInput, Action<SNumericTextBox<TEntity>> input = null, Action<JLine<TEntity>> line = null) => JForm.NumericTextBox(expression, widthLabel, widthInput, input, line);
        public JForm<TEntity> NumericTextBox(Expression<Func<TEntity, object>> expression, int widthLabel,                 Action<SNumericTextBox<TEntity>> input = null, Action<JLine<TEntity>> line = null) => JForm.NumericTextBox(expression, widthLabel, 0         , input, line);
        public JForm<TEntity> NumericTextBox(Expression<Func<TEntity, object>> expression,                                 Action<SNumericTextBox<TEntity>> input = null, Action<JLine<TEntity>> line = null) => JForm.NumericTextBox(expression, 0         , 0         , input, line);
                                                                                                                                                                                                                                                                          
        public JForm<TEntity> ColorPicker   (Expression<Func<TEntity, object>> expression, int widthLabel, int widthInput, Action<SColorPicker<TEntity>>    input = null, Action<JLine<TEntity>> line = null) => JForm.ColorPicker   (expression, widthLabel, widthInput, input, line);
        public JForm<TEntity> ColorPicker   (Expression<Func<TEntity, object>> expression, int widthLabel,                 Action<SColorPicker<TEntity>>    input = null, Action<JLine<TEntity>> line = null) => JForm.ColorPicker   (expression, widthLabel, 0         , input, line);
        public JForm<TEntity> ColorPicker   (Expression<Func<TEntity, object>> expression,                                 Action<SColorPicker<TEntity>>    input = null, Action<JLine<TEntity>> line = null) => JForm.ColorPicker   (expression, 0         , 0         , input, line);
                                                                                                                                                                                                                                                                          
        public JForm<TEntity> DatePicker    (Expression<Func<TEntity, object>> expression, int widthLabel, int widthInput, Action<SDatePicker<TEntity>>     input = null, Action<JLine<TEntity>> line = null) => JForm.DatePicker    (expression, widthLabel, widthInput, input, line);
        public JForm<TEntity> DatePicker    (Expression<Func<TEntity, object>> expression, int widthLabel                , Action<SDatePicker<TEntity>>     input = null, Action<JLine<TEntity>> line = null) => JForm.DatePicker    (expression, widthLabel, 0         , input, line);
        public JForm<TEntity> DatePicker    (Expression<Func<TEntity, object>> expression                                , Action<SDatePicker<TEntity>>     input = null, Action<JLine<TEntity>> line = null) => JForm.DatePicker    (expression, 0         , 0         , input, line);
                                                                                                                                                                                                                                                                          
        public JForm<TEntity> Code          (Expression<Func<TEntity, object>> expression, int widthLabel, int widthInput, Action<SCodeInput<TEntity>>      input = null, Action<JLine<TEntity>> line = null) => JForm.Code          (expression, widthLabel, widthInput, input, line);
        public JForm<TEntity> Code          (Expression<Func<TEntity, object>> expression, int widthLabel                , Action<SCodeInput<TEntity>>      input = null, Action<JLine<TEntity>> line = null) => JForm.Code          (expression, widthLabel, 0         , input, line);
        public JForm<TEntity> Code          (Expression<Func<TEntity, object>> expression                                , Action<SCodeInput<TEntity>>      input = null, Action<JLine<TEntity>> line = null) => JForm.Code          (expression, 0         , 0         , input, line);
                                                                                                                                                                                                                                                                          
        public JForm<TEntity> Image         (Expression<Func<TEntity, object>> expression, int widthLabel, int widthInput, Action<SImage<TEntity>>          input = null, Action<JLine<TEntity>> line = null) => JForm.Image         (expression, widthLabel, widthInput, input, line);
        public JForm<TEntity> Image         (Expression<Func<TEntity, object>> expression, int widthLabel                , Action<SImage<TEntity>>          input = null, Action<JLine<TEntity>> line = null) => JForm.Image         (expression, widthLabel, 0         , input, line);
        public JForm<TEntity> Image         (Expression<Func<TEntity, object>> expression                                , Action<SImage<TEntity>>          input = null, Action<JLine<TEntity>> line = null) => JForm.Image         (expression, 0         , 0         , input, line);
                                                                                                                                                                                                                                                                          
        public JForm<TEntity> File          (Expression<Func<TEntity, object>> expression, int widthLabel, int widthInput, Action<SFile<TEntity>>           input = null, Action<JLine<TEntity>> line = null) => JForm.File          (expression, widthLabel, widthInput, input, line);
        public JForm<TEntity> File          (Expression<Func<TEntity, object>> expression, int widthLabel                , Action<SFile<TEntity>>           input = null, Action<JLine<TEntity>> line = null) => JForm.File          (expression, widthLabel, 0         , input, line);
        public JForm<TEntity> File          (Expression<Func<TEntity, object>> expression                                , Action<SFile<TEntity>>           input = null, Action<JLine<TEntity>> line = null) => JForm.File          (expression, 0         , 0         , input, line);
                                                                                                                                                                                                                                                                          
        public JForm<TEntity> RichTextEditor(Expression<Func<TEntity, object>> expression, int widthLabel, int widthInput, Action<SRichTextEditor<TEntity>> input = null, Action<JLine<TEntity>> line = null) => JForm.RichTextEditor(expression, widthLabel, widthInput, input, line);
        public JForm<TEntity> RichTextEditor(Expression<Func<TEntity, object>> expression, int widthLabel                , Action<SRichTextEditor<TEntity>> input = null, Action<JLine<TEntity>> line = null) => JForm.RichTextEditor(expression, widthLabel, 0         , input, line);
        public JForm<TEntity> RichTextEditor(Expression<Func<TEntity, object>> expression                                , Action<SRichTextEditor<TEntity>> input = null, Action<JLine<TEntity>> line = null) => JForm.RichTextEditor(expression, 0         , 0         , input, line);
                                                                                                                                                                                                                                                                          
        public JForm<TEntity> Checkbox      (Expression<Func<TEntity, object>> expression, int widthInput                , Action<SCheckbox<TEntity>>       input = null, Action<JLine<TEntity>> line = null) => JForm.Checkbox      (expression, widthInput            , input, line);
        public JForm<TEntity> Checkbox      (Expression<Func<TEntity, object>> expression                                , Action<SCheckbox<TEntity>>       input = null, Action<JLine<TEntity>> line = null) => JForm.Checkbox      (expression, 0                     , input, line);
                                                                                                                                                                                                                                                                          
        public JForm<TEntity> Radio         (Expression<Func<TEntity, object>> expression, int widthInput                , Action<SRadio<TEntity>>          input = null, Action<JLine<TEntity>> line = null) => JForm.Radio         (expression, widthInput            , input, line);
        public JForm<TEntity> Radio         (Expression<Func<TEntity, object>> expression                                , Action<SRadio<TEntity>>          input = null, Action<JLine<TEntity>> line = null) => JForm.Radio         (expression, 0                     , input, line);

        public JForm<TEntity> Tag(int col, int width, string content) => JForm.Tag(col, width, content);
        public JForm<TEntity> Tag(         int width, string content) => JForm.Tag(width, content);
        public JForm<TEntity> Empty(       int width = 0            ) => JForm.Empty(width);
        #endregion
    }
    public class Empty { }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public abstract class ModuleAuthenAttribute : ClassInfoAttribute
    {
        public virtual bool IsAuthen => true;
        public string       Title { set; get; }
    }
    public class ModulePersAttribute : ModuleAuthenAttribute
    {
        private int[] Permissions { set; get; }
        public ModulePersAttribute(string title, params int[] permissions)
        {
            Permissions = permissions;
            Title       = title;
        }
        public override bool IsAuthen => Permissions == null || PortalContext.HasPers(Permissions);
    }

    public class HtmlBuilder<T>
    {
        public SGrid<T>   SGrid   => new SGrid<T>   { };
        public JSearch<T> JSearch => new JSearch<T> { };
        public JForm<T>   JForm   => new JForm<T>   { };
    }
}