using Core.Extensions;
using Core.Reflectors;
using Core.Utility;
using Core.Web.WebBase;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Core.Sites.Libraries.SControls
{
    public abstract class SSelect<T, TChain> : SInputBase<T, TChain>, IAjax where TChain : SSelect<T, TChain>
    {
        [JsonProperty("buttons")]                      protected List<SDropdown>            _buttons { set; get; } 

        [JsonProperty("options")]                      protected SSelectOption              _options        { set; get; } = new SSelectOption { };
        [JsonProperty("fireField")]                    protected string                     _fireField      { set; get; }
        [JsonProperty("textField")]                    protected string                     _textField      { set; get; }

        [JsonProperty("alias")]                        protected List<AliasField>           _alias          { set; get; } = new List<AliasField> { };

        [JsonProperty("dataTextField")]                protected string                     _dataTextField  { set; get; }
        [JsonProperty("dataValueField")]               protected string                     _dataValueField { set; get; }
        [JsonProperty("disabledField")]                protected string                     _disabledField  { set; get; }

        [JsonProperty("textDefault")]                  protected object                     _textDefault    { set; get; }
        [JsonProperty("valueDefault")]                 protected object                     _valueDefault   { set; get; }
        [JsonProperty("valueIsNumber")]                protected bool                       _valueIsNumber  { set; get; } = true;
                                                                                                            
                                                       protected bool                       _isEmpty        { set; get; }
                                                       protected string                     Keysearch       { set; get; } = string.Empty;
                                                       protected int                        Skip            { set; get; }
                                                       protected int                        Take            { set; get; }

        [JsonProperty("useDefault")]                   protected bool                       _useDefault     { set; get; } = true;
        [JsonProperty("useFireChange")]                protected bool                       _useFireChange  { set; get; } = true;
        [JsonProperty("remote"), SelectData("remote")] protected bool                       _remote         { get; set; }
        [JsonProperty("multiple")]                     protected bool                       _multiple       { set; get; }
        [JsonProperty("useFirst")]                     protected bool                       _useFirst       { set; get; }
                                                       protected T                          _oneEntity      { set; get; }
        [JsonProperty("assembly")]                     protected string                     _assembly       { set; get; }
        [JsonProperty("typeAction")]                   protected string                     _typeAction     { set; get; }
        [JsonProperty("dataAjax")]                     protected List<string>               _dataAjax       { set; get; }
        [JsonProperty("dataAlias")]                    protected string                     _dataAlias      { set; get; }
        [JsonProperty("optionKey")]                    protected string                     _optionKey      { set; get; }
                                                                                                            
        [JsonProperty("items")]                        protected List<T>                    _items          { set; get; }
        [JsonProperty("data")]                         protected Dictionary<string, object> _data => data;
        [JsonProperty("name")]                         protected string                     _name => NameInput;

        protected void BuildParamFromQuery()
        {
            Keysearch = this.Query<string>("query");
            Skip      = this.Query<int>("skip");
            Take      = this.Query<int>("take");

            if (Keysearch.IsNull()) Keysearch = string.Empty;
            var qAlias = this.Query<string>("alias");
            if (qAlias.IsNotNull()) _alias = qAlias.Split(';').Where (a => a.IsNotNull())
                                                              .Select(a => a.Split(':'))
                                                              .Where (a => a.Length == 2)
                                                              .Select(a => new AliasField { FromField = a[0], ToField = a[1] }).ToList();

            ReflectTypeListPropertyNonePublicWithAttribute<SelectDataAttribute>.Inst[GetType()].ForEach(ps =>
            {
                var findAlias = _alias.FirstOrDefault(a => a.FromField == ps.T2.Name);
                var value     = this.Query<string>(findAlias != null ? findAlias.ToField : ps.T2.Name);
                SetValueFrom(ps, value);
            });
        }
        private void SetValueFrom(Pair<PropertyInfo, SelectDataAttribute> ps, object value)
        {
            if (ps.T2.NeedBuildValue) ps.T1.SetValue(this, ps.T2.BuildValue(value.ConvertToType(ps.T1.PropertyType)));
            else ps.T1.SetValue(this, value.ConvertToType(ps.T1.PropertyType));
        }
        public void ParseValueFrom(object obj)
        {
            var dic = obj.GetType().GetProperties().ToDictionary(p => p.Name, p => p.GetValue(obj));
            if (dic.ContainsKey("Query")) Keysearch = Convert.ToString(dic["Query"]);

            ReflectTypeListPropertyNonePublicWithAttribute<SelectDataAttribute>.Inst[GetType()].ForEach(ps =>
            {
                var findAlias = _alias.FirstOrDefault(a => a.FromField == ps.T2.Name);
                var name = findAlias == null ? ps.T2.Name : findAlias.ToField;

                if (!dic.ContainsKey(name)) return;
                var value = dic[name];
                SetValueFrom(ps, value);
            });
        }
        protected virtual void BeforeGetData() => ReflectTypeListPropertyNonePublicWithAttribute<SelectDataAttribute>.Inst[GetType()].ForEach(p =>
        {
            if (p.T2.NeedBuildValue) p.T1.SetValue(this, dataAjax[p.T2.Name] = p.T2.BuildValue(p.T1.GetValue(this)));
        });
        private Dictionary<string, object> dataAjax = null;
        protected Dictionary<string, object> DataAjax
        {
            get
            {
                if (dataAjax == null)
                {
                    dataAjax = new Dictionary<string, object>();
                    ReflectTypeListPropertyNonePublicWithAttribute<SelectDataAttribute>.Inst[GetType()].ForEach(p =>
                    {
                        if (p.T2.NeedBuildValue)
                        {
                            p.T1.SetValue(this, dataAjax[p.T2.Name] = p.T2.BuildValue(p.T1.GetValue(this)));
                        }
                        else
                        {
                            if (!p.T1.PropertyType.IsEnum) dataAjax[p.T2.Name] = p.T1.GetValue(this);
                            else
                            {
                                dataAjax[p.T2.Name] = Convert.ChangeType(p.T1.GetValue(this), Enum.GetUnderlyingType(p.T1.PropertyType));
                            }
                        }
                    });
                }
                return dataAjax;
            }
        }

        protected virtual Type GetTypeOfT() => typeof(T);
        protected abstract List<T> GetData();
        protected virtual  List<T> DoGetDataAjax() => GetData();
        protected virtual T GetOneWhenSelectAjax() => default;
        protected virtual void FormatWhenOneEntity(List<T> data) { }
        protected virtual void FormatWhenGetData  (List<T> data) { }

        protected abstract FieldAndDefault FieldKeyAndDefault  { get; }
        protected abstract FieldAndDefault FieldTextAndDefault { get; }
        protected abstract string          FieldDisable        { get; }

        protected bool LoadViaAjax { set; get; }

        private void SearchingHelper(string name)
        {
            BuildParamFromQuery();
            LoadViaAjax = true;
            this.SetData(name, _remote && (Keysearch.IsNull() || Keysearch.Length <= 2) ? new List<T> { } : DoGetDataAjax());
        }

        public void Searching()   => SearchingHelper("Items");

        public TChain Alias        (string fromField, string toField) => Chain(t => t._alias.Add(new AliasField { FromField = fromField, ToField = toField }));
        public TChain FireField    (string fireField                ) => Chain(t => t._fireField      = fireField                                            );
        public TChain TextField    (Expression<Func<T, object>> ex  ) => Chain(t => t._textField      = ex.GetName()                                         );
        public TChain TextField    (string textField                ) => Chain(t => t._textField      = textField                                            );

        public TChain DisabledField(string disabledField            ) => Chain(t => t._disabledField  = disabledField                                        );

        public TChain TextDefault  (string textDefault              ) => Chain(t => t._textDefault    = $"-- {textDefault.Translate()} --"                   );
        public TChain ValueDefault (object valueDefault             ) => Chain(t => t._valueDefault   = valueDefault                                         );
        public TChain UseDefault   (bool useDefault = true          ) => Chain(t => t._useDefault     = useDefault                                           );
        public TChain UseFireChange(bool useFireChange              ) => Chain(t => t._useFireChange  = useFireChange                                        );
        public TChain Remote       (bool remote = true              ) => Chain(t => t._remote         = remote                                               );
        public TChain Multiple     (bool multiple = true            ) => Chain(t => t._multiple       = multiple                                             );
        public TChain UseFirst     (bool useFirst = true            ) => Chain(t => t._useFirst       = useFirst                                             );
        public TChain SetOneEntity (T oneEntity                     ) => Chain(t => t._oneEntity      = oneEntity                                            );
        public TChain Options      (Action<SSelectOption> action    ) => Chain(t => action(t._options)                                                       );
        public TChain OptionKey    (string optionKey = "op"         ) => Chain(t => t._optionKey      = optionKey                                            );
        public TChain ValueIsNumber(bool valueIsNumber              ) => Chain(t => t._valueIsNumber  = valueIsNumber                                        );

        public TChain AddButton(string text, string icon, string method) => Chain(t => 
        {
            if (_buttons == null) _buttons = new List<SDropdown> { };
            _buttons.Add(new SDropdown { Text = text, Click = method, IconCss = icon });
        });

        protected virtual string Key => "Select_" + typeof(T).FullName + "_" + _alias.JoinString(a => a, "_");
        protected virtual void BeforeRender() { }

        sealed protected override string Build()
        {
            BeforeRender();

            if (_useFireChange)
            {
                if (_fireField.IsNull())
                {
                    var fireFieldAttr = ReflectClassInfo<SelectFireFieldAttribute>.Inst[GetType()];
                    if (fireFieldAttr != null && fireFieldAttr.FireField.IsNotNull()) _fireField = fireFieldAttr.FireField;
                }
            }
            else _fireField = null;

            var type = GetType();
            _assembly   = type.Assembly.FullName.Split(',')[0];
            _typeAction = type.FullName.Replace($"{_assembly}.", string.Empty);

            DataAjax.ForEach(d =>
            {
                var findAlias = _alias.FirstOrDefault(a => a.FromField == d.Key);
                var key       = findAlias == null ? d.Key : findAlias.ToField;
                if (d.Value == null) Data(key, string.Empty);
                else Data(key, d.Value);
            });
            _dataAjax = DataAjax.Select(d =>
            {
                var findAlias = _alias.FirstOrDefault(a => a.FromField == d.Key);
                return findAlias == null ? d.Key : findAlias.ToField;
            }).ToList();
            _dataAlias = _alias.JoinString(a => a.FromField + ":" + a.ToField, ";");

            var typeT = GetTypeOfT(); // typeof(T);

            if (_isEmpty) _items = new List<T> { };
            else
            {
                // Chỉ có 1 Item duy nhất

                if (!Equals(_oneEntity, default(T)))
                {
                    _items = new List<T> { _oneEntity };
                    FormatWhenOneEntity(_items);
                }

                else if (_remote) _items = Context.Get(Key, () =>
                {
                    var one = GetOneWhenSelectAjax();
                    if (Equals(one, default(T))) return new List<T> { };
                    else return new List<T> { one };
                });
                else
                {
                    _items = Context.Get(Key, () => GetData());
                    FormatWhenGetData(_items);
                }
            }

            if (_dataValueField.IsNull())
            {
                var dvf = FieldKeyAndDefault;
                if (dvf != null)
                {
                    _dataValueField = dvf.Name; //dataValueField = dvf.T1.Name;
                    if (_valueDefault.IsNull()) _valueDefault = dvf.Default; //valueDefault = dvf.T2.Default;
                }
            }

            // Tìm xem property nào đóng vai trò là text
            if (_dataTextField.IsNull())
            {
                var dtf = FieldTextAndDefault;
                if (dtf != null)
                {
                    _dataTextField = dtf.Name; //dataTextField = dtf.T1.Name;
                    if (_textDefault.IsNull()) _textDefault = dtf.Default; //textDefault = dtf.T2.Default;
                }
            }

            if (_disabledField.IsNull())            
                _disabledField = FieldDisable;            

            if (_options.GetPlaceholder().IsNull()) _options.Placeholder(PlaceholderInput);
                                                    _options.Name(NameInput);

            return $"<div data-element='select' hidden {(WidthInput == 0 ? string.Empty : $"style='min-width:{WidthInput}px'")}>" +
                $"<input {GetDataAttribute()} />" +
                $"<div hidden>{this.ToJson2()}</div>" +
                $"</div>";
        }

        public class AliasField
        {
            public string FromField { set; get; }
            public string ToField   { set; get; }
            public override string ToString() => $"{FromField}.{ToField}";
        }
    }

    public class SSelectOption : SOption<SSelectOption>
    {
        [JsonProperty("allowFiltering")]         protected bool     _allowFiltering         { set; get; }
        [JsonProperty("value")]              new protected object[] _value                  { set; get; }

        [JsonProperty("mode")]                   protected string   _mode                   { set; get; }
        [JsonProperty("delimiterChar")]          protected string   _delimiterChar          { set; get; }

        [JsonProperty("maximumSelectionLength")] protected int?     _maximumSelectionLength { set; get; }
        [JsonProperty("enableSelectionOrder")]   protected bool?    _enableSelectionOrder   { set; get; }
        [JsonProperty("showDropDownIcon")]       protected bool?    _showDropDownIcon       { set; get; }
        [JsonProperty("showSelectAll")]          protected bool?    _showSelectAll          { set; get; }
        [JsonProperty("selectAllText")]          protected string   _selectAllText          { set; get; }
        [JsonProperty("unSelectAllText")]        protected string   _unSelectAllText        { set; get; }

        [JsonProperty("filterBarPlaceholder")]   protected string   _filterBarPlaceholder   { set; get; }
        [JsonProperty("popupHeight")]            protected string   _popupHeight            { set; get; }
        [JsonProperty("allowCustomValue")]       protected bool?    _allowCustomValue       { set; get; }
        [JsonProperty("ignoreAccent")]           protected bool?    _ignoreAccent           { set; get; }
        [JsonProperty("enableGroupCheckBox")]    protected bool?    _enableGroupCheckBox    { set; get; }
        [JsonProperty("allowResize")]            protected bool?    _allowResize            { set; get; }    
        [JsonProperty("enableVirtualization")]   protected bool?    _enableVirtualization   { set; get; }
        [JsonProperty("hideSelectedItem")]       protected bool?    _hideSelectedItem       { set; get; }
        [JsonProperty("closePopupOnSelect")]     protected bool?    _closePopupOnSelect     { set; get; }

        public bool ValueIsNull() => _value == null;

        public SSelectOption AllowFiltering        (bool            allowFiltering) => Chain(t => t._allowFiltering      = allowFiltering     );
        public SSelectOption Value                 (params object[] values        ) => Chain(t => t._value               = values             );
        
        public SSelectOption DelimiterChar         (string          delimiterChar ) => Chain(t => t._delimiterChar       = delimiterChar      );
        public SSelectOption Mode                  (SSelectMode     mode          )
        {
            switch(mode)
            {
                case SSelectMode.CheckBox:SelectAllText("Chọn tất cả").UnSelectAllText("Bỏ tất cả"); break;
                default                  :SelectAllText(null         ).UnSelectAllText(null       ); break;
            }

            return Chain(t => t._mode = mode.ToString());
        }

        public SSelectOption MaximumSelectionLength(int             length        ) => Chain(t => t._maximumSelectionLength = length         );
        public SSelectOption EnableSelectionOrder  (bool            enable        ) => Chain(t => t._enableSelectionOrder   = enable         );        
        public SSelectOption ShowDropDownIcon      (bool            show          ) => Chain(t => t._showDropDownIcon       = show           );
        public SSelectOption ShowSelectAll         (bool            show          ) => Chain(t => t._showSelectAll          = show           );
        public SSelectOption SelectAllText         (string          text          ) => Chain(t => t._selectAllText          = text           );
        public SSelectOption UnSelectAllText       (string          text          ) => Chain(t => t._unSelectAllText        = text           );

        public SSelectOption FilterBarPlaceholder  (string          placeholder   ) => Chain(t => t._filterBarPlaceholder   = placeholder    );
        public SSelectOption PopupHeight           (string          height        ) => Chain(t => t._popupHeight            = height         );
        public SSelectOption AllowCustomValue      (bool            allow         ) => Chain(t => t._allowCustomValue       = allow          );
        public SSelectOption IgnoreAccent          (bool            ignore        ) => Chain(t => t._ignoreAccent           = ignore         );
        public SSelectOption EnableGroupCheckBox   (bool            enable        ) => Chain(t => t._enableGroupCheckBox    = enable         );
        public SSelectOption AllowResize           (bool            allow         ) => Chain(t => t._allowResize            = allow          );    
        public SSelectOption EnableVirtualization  (bool            enable        ) => Chain(t => t._enableVirtualization   = enable         );
        public SSelectOption HideSelectedItem      (bool            hide          ) => Chain(t => t._hideSelectedItem       = hide           );
        public SSelectOption ClosePopupOnSelect    (bool            close         ) => Chain(t => t._closePopupOnSelect     = close          );
    }

    public enum SSelectMode
    {
        Default,    // hiển thị "n selected"
        Box,        // hiển thị từng giá trị dưới dạng ô
        Delimiter,  // hiển thị text phân cách bởi dấu ,
        CheckBox    // có checkbox trong dropdown
    }

    public abstract class SSelectItem<T, TChain> : SSelect<T, TChain> where TChain : SSelectItem<T, TChain>
    {
        protected string _fieldText { set; get; }
        public TChain FieldText(string fieldText) => Chain(t => { t._fieldText = fieldText; fieldTextAndDefault = null; });

        private FieldAndDefault fieldKeyAndDefault = null;
        sealed protected override FieldAndDefault FieldKeyAndDefault
        {
            get
            {
                if (fieldKeyAndDefault != null) return fieldKeyAndDefault;

                var dvf = GetTypeOfT().GetListPairPropertyAttribute<DataValueFieldAttribute>().FirstOrDefault();
                fieldKeyAndDefault = new FieldAndDefault { Name = dvf.T1.Name, Default = dvf.T2.Default };
                return fieldKeyAndDefault;
            }
        }

        private FieldAndDefault fieldTextAndDefault = null;
        sealed protected override FieldAndDefault FieldTextAndDefault
        {
            get
            {
                if (fieldTextAndDefault != null) return fieldTextAndDefault;

                var dtfs = GetTypeOfT().GetListPairPropertyAttribute<DataTextFieldAttribute>();
                var dtf = _fieldText.IsNull() ? dtfs.FirstOrDefault() : dtfs.FirstOrDefault(df => df.T1.Name == _fieldText);

                fieldTextAndDefault = new FieldAndDefault { Name = dtf.T1.Name, Default = dtf.T2.Default };
                return fieldTextAndDefault;
            }
        }

        protected sealed override string FieldDisable
        {
            get
            {
                var dtfs = GetTypeOfT().GetListPairPropertyAttribute<DataDisableFieldAttribute>();
                return dtfs.FirstOrDefault()?.T1.Name;
            }
        }
    }
}