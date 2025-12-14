using Core.Attributes;
using Core.Extensions;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Core.Sites.Libraries.SControls
{
    public class SGrid<T> : Html<SGrid<T>>
    {
        private List<SButton> _buttons;
        private bool          _canAdd    = false;
        private bool          _canExport = false;

        [JsonProperty("options")]    private readonly SGridOption<T> _options = new SGridOption<T> { };
        [JsonProperty("target")]     protected string                _target     { set; get; } = "OfModule";
        [JsonProperty("name")]       protected string                _name       { set; get; } = "grid";
        [JsonProperty("fieldTitle")] protected string                _fieldTitle { set; get; }

        [JsonProperty("buttons")] protected List<SButton>         _Buttons 
        {
            get
            {
                if (_buttons == null) _buttons = new List<SButton>();
                return _buttons;
            }
        }
        public SGrid<T> CanAdd   (bool canAdd                  ) => Chain(t => t._canAdd    = canAdd);
        public SGrid<T> CanExport(bool canExport               ) => Chain(t => t._canExport = canExport);
        public SGrid<T> Button   (Action<SButton> action       ) => Chain(t => { var button = new SButton { }; action(button); _Buttons.Add(button); });
        public SGrid<T> Options  (Action<SGridOption<T>> action) => Chain(t => action?.Invoke(_options));
        public SGrid<T> Target   (string target                ) => Chain(t => t._target    = target);
        public SGrid<T> Name     (string name                  ) => Chain(t => t._name      = name);

        public SGrid<T> FieldTitle(string field)                   => Chain(t => t._fieldTitle = field);
        public SGrid<T> FieldTitle(Expression<Func<T, object>> ex) => FieldTitle<T>(ex);
        public SGrid<T> FieldTitle<TEntity>(Expression<Func<TEntity, object>> ex) => Chain(t =>
        {
            var memberInfo = ex.GetMemberInfo();
            var field = memberInfo.GetAttribute<PropertyInfoAttribute>();
            if (_fieldTitle.IsNull()) _fieldTitle = memberInfo.Name;
        });

        public override string ToString()
        {
            if (_canExport)
            {
                _Buttons.Add(new SButton { InsertPosition = InsertPosition.Prepend, Content = "Xuất Excel".Translate(), IconCss = "bi bi-download", CssClass = "e-info", Click = "exportExcel", 
                    Buttons = new List<SButtonChild> 
                    {
                        new SButtonChild { Content = "Xuất Pdf".Translate(), IconCss = "bi bi-filetype-pdf", Click = "exportPdf" }                    
                    } });
            }

            if (_canAdd) _Buttons.Add(new SButton { InsertPosition = InsertPosition.Prepend, Content = "Thêm mới".Translate(), IconCss = "bi bi-plus-square", CssClass = "e-success", Click = "addNew" });
            _options.AllowExcelExport(_canExport);
            _options.AllowPdfExport(_canExport);

            _options.Format();

            return $"<div data-element='grid' data-json='gridOptions' {GetDataAttribute()}><div hidden>{this.ToJson2()}</div><div data-form-area='grid'></div></div>";
        }
    }

    //public class SGridDefault
    //{
    //    public static string EmptyRecordTemplate = "<div class='d-flex flex-column align-items-center justify-content-center py-5'><i class='bi bi-inbox fs-1 text-muted mb-3'></i><p class='text-muted mb-0'>{0}</div></div>";
    //}

    public class SGridOption<T> : SOption<SGridOption<T>>
    {
        [JsonProperty("allowSorting")]        protected bool?              _allowSorting        { set; get; } = true;
        [JsonProperty("allowMultiSorting")]   protected bool?              _allowMultiSorting   { set; get; }
        [JsonProperty("allowGrouping")]       protected bool?              _allowGrouping       { set; get; }
        [JsonProperty("allowResizing")]       protected bool?              _allowResizing       { set; get; } = true;
        [JsonProperty("allowExcelExport")]    protected bool?              _allowExcelExport    { set; get; }
        [JsonProperty("allowPdfExport")]      protected bool?              _allowPdfExport      { set; get; }
        [JsonProperty("allowPaging")]         protected bool?              _allowPaging         { set; get; } = true;

        [JsonProperty("enableAdaptiveUI")]    protected bool?              _enableAdaptiveUI    { set; get; } = true;
        [JsonProperty("showColumnChooser")]   protected bool?              _showColumnChooser   { set; get; } = true;
        [JsonProperty("showColumnMenu")]      protected bool?              _showColumnMenu      { set; get; }
        [JsonProperty("groupSettings")]       protected SGroupSetting      _groupSetting        { set; get; }
        [JsonProperty("pageSettings")]        protected SPageSetting       _pageSettings        { set; get; } = new SPageSetting       { };
        [JsonProperty("loadingIndicator")]    protected SLoadingIndicator  _loadingIndicator    { set; get; } = new SLoadingIndicator  { };
        [JsonProperty("selectionSettings")]   protected SSelectionSettings _selectionSettings   { get; set; } = new SSelectionSettings { };
        [JsonProperty("sortSettings")]        protected SSortSettings      _sortSettings        { get; set; }

        // [JsonProperty("emptyRecordTemplate")] protected string             _emptyRecordTemplate { set; get; } = SGridDefault.EmptyRecordTemplate.Frmat(Const.CORE_31.Translate());
        [JsonProperty("enableHover")]         protected bool?              _enableHover         { set; get; } = true;
        [JsonProperty("autoFit")]             protected bool?              _autoFit             { get; set; }
        [JsonProperty("allowTextWrap")]       protected bool?              _allowTextWrap       { get; set; }
        [JsonProperty("gridLines")]           protected string             _gridLines           { get; set; } = GridLineStyle.Both.ToString();
        //[JsonProperty("queryCellInfo")]       protected string             _queryCellInfo       { set; get; }
        [JsonProperty("columns")]             protected List<IColumn>      _columns             { set; get; } = new List<IColumn> { };
        [JsonProperty("frozenColumns")]       protected int?               _frozenColumns       { set; get; }

        public SGridOption<T> AllowSorting     (bool? allowSorting               ) => Chain(t => t._allowSorting      = allowSorting                                                                );
        public SGridOption<T> AllowGrouping    (bool? allowGrouping              ) => Chain(t => t._allowGrouping     = allowGrouping                                                               );
        public SGridOption<T> AllowResizing    (bool? allowResizing              ) => Chain(t => t._allowResizing     = allowResizing                                                               );
        public SGridOption<T> AllowExcelExport (bool? allowExcelExport           ) => Chain(t => t._allowExcelExport  = allowExcelExport                                                            );
        public SGridOption<T> AllowPdfExport   (bool? allowPdfExport             ) => Chain(t => t._allowPdfExport    = allowPdfExport                                                              );
        public SGridOption<T> AllowPaging      (bool? allowPaging                ) => Chain(t => t._allowPaging       = allowPaging                                                                 );

        public SGridOption<T> EnableAdaptiveUI (bool? enableAdaptiveUI           ) => Chain(t => t._enableAdaptiveUI  = enableAdaptiveUI                                                            );
        public SGridOption<T> ShowColumnChooser(bool? showColumnChooser          ) => Chain(t => t._showColumnChooser = showColumnChooser                                                           );
        public SGridOption<T> ShowColumnMenu   (bool? showColumnMenu             ) => Chain(t => t._showColumnMenu    = showColumnMenu                                                              );
        public SGridOption<T> EnableHover      (bool? enableHover                ) => Chain(t => t._enableHover       = enableHover                                                                 );
        public SGridOption<T> AutoFit          (bool? value                      ) => Chain(t => t._autoFit           = value                                                                       );
        public SGridOption<T> AllowTextWrap    (bool? value                      ) => Chain(t => t._allowTextWrap     = value                                                                       );
        public SGridOption<T> GridLines        (GridLineStyle style              ) => Chain(t => t._gridLines         = style.ToString()                                                            );
        //public SGridOption<T> QueryCellInfo    (string queryCellInfo             ) => Chain(t => t._queryCellInfo     = queryCellInfo                                                               ); // function args: 
        public SGridOption<T> AllowMultiSorting(bool? allowMultiSorting          ) => Chain(t => t._allowMultiSorting = allowMultiSorting                                                           );
        public SGridOption<T> Frozen           (int? frozenColumns               ) => Chain(t => t._frozenColumns     = frozenColumns                                                               );

        public SGridOption<T> GroupSetting     (Action<SGroupSetting>      action) => Chain(t => { if (_groupSetting == null) _groupSetting = new SGroupSetting { }; action?.Invoke(_groupSetting); });
        public SGridOption<T> PageSettings     (Action<SPageSetting>       action) => Chain(t => { action?.Invoke(_pageSettings);                                                                   });
        public SGridOption<T> LoadingIndicator (Action<SLoadingIndicator>  action) => Chain(t => { action?.Invoke(_loadingIndicator);                                                               });
        public SGridOption<T> SelectionSettings(Action<SSelectionSettings> action) => Chain(t => { action?.Invoke(_selectionSettings);                                                              });
        public SGridOption<T> Col              (Action<SColumn>            action) => Chain(t => { var column = new SColumn(); action?.Invoke(column); _columns.Add(column);                        });
        public SGridOption<T> Sort             (Action<SSortSettings>      action) => Chain(t => { if (_sortSettings == null) _sortSettings = new SSortSettings { }; action?.Invoke(_sortSettings); });

        public SColumn ColDelete(Action<SCommandColumn> action = null)
        {
            SColumn sColumn = null;
            Col(c => sColumn = c.HeaderText("Xóa").Width(60).TextAlign(Align.Center).Cmd(cmd => { cmd.Icon("bi bi-trash").Text("Xóa").Click("delete").Confirm(true); action?.Invoke(cmd); } ));
            sColumn.Freeze(Freeze.Right);
            return sColumn;
        }
        public SColumn ColRow()
        {
            SColumn sColumn = null;
            Col(c => sColumn = c.Field("Row").HeaderText("Stt").Width(40).AllowSorting(false).TextAlign(Align.Center));
            return sColumn;
        }
        public SColumn ColRowColor() => ColRow().CreatedCell("cellRow");

        public SColumn ColCmd(string title, int width, string icon, Action<SCommandColumn> action = null)
        {
            SColumn sColumn = null;
            Col(c => sColumn = c.HeaderText(title).Width(width).TextAlign(Align.Center).Cmd(cmd => { cmd.Icon(icon).Text(title); action?.Invoke(cmd); }));
            return sColumn;
        }

        public void ColAuthor()
        {
            Col(c => c.ForDateTime(null, 130).Field("CreatedDate")      .HeaderText("Ngày tạo" ));
            Col(c => c.For        (null, 130).Field("CreatedByUserName").HeaderText("Người tạo"));
            Col(c => c.ForDateTime(null, 130).Field("UpdatedDate")      .HeaderText("Ngày sửa" ));
            Col(c => c.For        (null, 130).Field("UpdatedByUserName").HeaderText("Người sửa"));
        }

        public class SGroupSetting : SChain<SGroupSetting>
        {
            [JsonProperty("showGroupedColumn")] protected bool?        _showGroupedColumn { set; get; } = true;
            [JsonProperty("showDropArea")]      protected bool?        _showDropArea      { set; get; }
            [JsonProperty("showToggleButton")]  protected bool?        _showToggleButton  { set; get; }
            [JsonProperty("showUngroupButton")] protected bool?        _showUngroupButton { set; get; }
            [JsonProperty("columns")]           protected List<string> _columns           { set; get; }

            public SGroupSetting ShowGroupedColumn(bool? showGroupedColumn                 ) => Chain(t => t._showGroupedColumn = showGroupedColumn                      );
            public SGroupSetting ShowDropArea     (bool? showDropArea                      ) => Chain(t => t._showDropArea      = showDropArea                           );
            public SGroupSetting ShowToggleButton (bool? showToggleButton                  ) => Chain(t => t._showToggleButton  = showToggleButton                       );
            public SGroupSetting ShowUngroupButton(bool? showUngroupButton                 ) => Chain(t => t._showUngroupButton = showUngroupButton                      );
            public SGroupSetting Columns          (params Expression<Func<T, object>>[] exs) => Chain(t => t._columns           = exs.Select(ex => ex.GetName()).ToList());
        }
        public class SPageSetting : SChain<SPageSetting>
        {
            [JsonProperty("pageSize")]    protected int?         _pageSize    { set; get; } = 50;
            [JsonProperty("pageSizes")]   protected List<string> _pageSizes   { set; get; } = new List<string> { "20", "50", "100" };
            [JsonProperty("currentPage")] protected int?         _currentPage { set; get; } = 1;
            [JsonProperty("pageCount")]   protected int?         _pageCount   { set; get; } = 8;

            public SPageSetting PageSize   (int? pageSize)    => Chain(t => t._pageSize    = pageSize);
            public SPageSetting CurrentPage(int? currentPage) => Chain(t => t._currentPage = currentPage);
            public SPageSetting PageCount  (int? pageCount)   => Chain(t => t._pageCount   = pageCount);
        }
        public class SLoadingIndicator : SChain<SLoadingIndicator>
        {
            [JsonIgnore]                    protected Indicator _indicatorType { get; set; } = Indicator.Shimmer;
            [JsonProperty("indicatorType")] protected string    _indicatorTypeName => _indicatorType.ToString();

            public SLoadingIndicator IndicatorType(Indicator type) => Chain(t => t._indicatorType = type);
        }
        public class SSelectionSettings : SChain<SSelectionSettings>
        {
            [JsonProperty("mode")]                          protected string _mode                          { get; set; } = SelectionMode.Row.ToString();
            [JsonProperty("type")]                          protected string _type                          { get; set; } = SelectionType.Single.ToString();
            [JsonProperty("checkboxMode")]                  protected string _checkboxMode                  { get; set; } = SelectionCheckboxMode.Default.ToString();
            [JsonProperty("checkboxOnly")]                  protected bool?  _checkboxOnly                  { get; set; } 
            [JsonProperty("persistSelection")]              protected bool?  _persistSelection              { get; set; }
            [JsonProperty("enableToggle")]                  protected bool?  _enableToggle                  { get; set; }
            [JsonProperty("enableSimpleMultiRowSelection")] protected bool?  _enableSimpleMultiRowSelection { get; set; }

            public SSelectionSettings Mode            (SelectionMode mode)         => Chain(t => t._mode                          = mode.ToString());
            public SSelectionSettings Type            (SelectionType type)         => Chain(t => t._type                          = type.ToString());
            public SSelectionSettings CheckboxMode    (SelectionCheckboxMode mode) => Chain(t => t._checkboxMode                  = mode.ToString());
                                                                                                                                  
            public SSelectionSettings CheckboxOnly    (bool? value)                => Chain(t => t._checkboxOnly                  = value);
            public SSelectionSettings PersistSelection(bool? value)                => Chain(t => t._persistSelection              = value);
            public SSelectionSettings EnableToggle    (bool? value)                => Chain(t => t._enableToggle                  = value);
            public SSelectionSettings SimpleMultiRow  (bool? value)                => Chain(t => t._enableSimpleMultiRowSelection = value);
        }
        public class SSortSettings : SChain<SSortSettings>
        {
            [JsonProperty("columns")] protected List<SortColumn> _columns { get; set; } = new List<SortColumn>();

            public SSortSettings Column(string field,                   SortDirection direction = SortDirection.Ascending) => Chain(t => t._columns.Add(new SortColumn { _field = field,        _direction = direction.ToString() }));
            public SSortSettings Column(Expression<Func<T, object>> ex, SortDirection direction = SortDirection.Ascending) => Chain(t => t._columns.Add(new SortColumn { _field = ex.GetName(), _direction = direction.ToString() }));

            public SSortSettings Asc (Expression<Func<T, object>> ex) => Column(ex, SortDirection.Ascending);
            public SSortSettings Desc(Expression<Func<T, object>> ex) => Column(ex, SortDirection.Descending);

            public class SortColumn
            {
                [JsonProperty("field")]     public string _field     { get; set; }
                [JsonProperty("direction")] public string _direction { get; set; }
            }
        }

        #region Định nghĩa Column
        public interface IColumn { }
        public class SColumn : SChain<SColumn>, IColumn
        {
            [JsonProperty("field")]               protected string               _field               { set; get; }
            [JsonProperty("headerText")]          protected string               _headerText          { set; get; }
            [JsonProperty("width")]               protected int?                 _width               { set; get; }
            [JsonProperty("template")]            protected string               _template            { set; get; }
            [JsonProperty("textAlign")]           protected string               _textAlign           { set; get; }
            [JsonProperty("headerTextAlign")]     protected string               _headerTextAlign     { get; set; } = SControls.Align.Center.ToString();
            [JsonProperty("type")]                protected string               _type                { get; set; }
            [JsonProperty("clipMode")]            protected string               _clipMode            { get; set; }
            [JsonProperty("format")]              protected string               _format              { get; set; }
            [JsonProperty("visible")]             protected bool?                _visible             { get; set; }
            [JsonProperty("allowSorting")]        protected bool?                _allowSorting        { get; set; }
            [JsonProperty("allowFiltering")]      protected bool?                _allowFiltering      { get; set; }
            [JsonProperty("allowGrouping")]       protected bool?                _allowGrouping       { get; set; }
            [JsonProperty("isPrimaryKey")]        protected bool?                _isPrimaryKey        { get; set; }
            [JsonProperty("showInColumnChooser")] protected bool?                _showInColumnChooser { get; set; }
            [JsonProperty("sortComparer")]        protected string               _sortComparer        { set; get; }
            [JsonProperty("freeze")]              protected string               _freeze              { set; get; }
            [JsonProperty("sclick")]              protected string               _click               { set; get; }
            [JsonProperty("createdCell")]         protected string               _createdCell         { set; get; }
            [JsonProperty("autoFit")]             protected bool?                _autoFit             { get; set; }

            [JsonProperty("commands")]            protected List<SCommandColumn> _commands            { get; set; } // Dành cho các chức năng biểu tượng Icon
                                                  protected MemberInfo           _memberInfo          { get; set; }

            public SColumn AutoFit(bool? autoFit) => Chain(t => t._autoFit = autoFit);

            public  SColumn Field              (string                            field              ) => Chain(t => t._field               = field                                                                    );
            public  SColumn Field              (Expression<Func<T, object>>       ex                 ) => Field<T>(ex);
            public  SColumn HeaderText         (string                            headerText         ) => Chain(t => t._headerText          = headerText.Translate()                                                   );
            public  SColumn Width              (int?                              width              ) => Chain(t => t._width               = width                                                                    );
            public  SColumn Template           (string                            template           ) => Chain(t => t._template            = template                                                                 ); // Đây là một function (e) return: string html| DOM element | ej input v.v...
            public  SColumn TextAlign          (Align                             textAlign          ) => Chain(t => t._textAlign           = textAlign.ToString()                                                     );
            public  SColumn HeaderTextAlign    (Align                             align              ) => Chain(t => t._headerTextAlign     = align.ToString()                                                         );
            public  SColumn Type               (ColumnType                        type               ) => Chain(t => t._type                = type.ToString().ToLower()                                                );
            public  SColumn ClipMode           (ClipMode                          mode               ) => Chain(t => t._clipMode            = mode.ToString()                                                          );
            public  SColumn Format             (string                            format             ) => Chain(t => t._format              = format                                                                   );
            public  SColumn Visible            (bool?                             visible            ) => Chain(t => t._visible             = visible                                                                  );
            public  SColumn AllowSorting       (bool?                             allowSorting       ) => Chain(t => t._allowSorting        = allowSorting                                                             );
            public  SColumn AllowFiltering     (bool?                             allowFiltering     ) => Chain(t => t._allowFiltering      = allowFiltering                                                           );
            public  SColumn AllowGrouping      (bool?                             allowGrouping      ) => Chain(t => t._allowGrouping       = allowGrouping                                                            );
            public  SColumn IsPrimaryKey       (bool?                             isPrimaryKey       ) => Chain(t => t._isPrimaryKey        = isPrimaryKey                                                             );
            public  SColumn ShowInColumnChooser(bool?                             showInColumnChooser) => Chain(t => t._showInColumnChooser = showInColumnChooser                                                      );
            public  SColumn SortComparer       (string                            sortComparer       ) => Chain(t => t._sortComparer        = sortComparer                                                             );
            public  SColumn Freeze             (Freeze                            freeze             ) => Chain(t => t._freeze              = freeze.ToString()                                                        );
            public  SColumn Click              (string                            click              ) => Chain(t => t._click               = click                                                                    );
            public  SColumn CreatedCell        (string                            createdCell        ) => Chain(t => t._createdCell         = createdCell                                                              );

            private SColumn Cmds               (Action<List<SCommandColumn>>      action             ) => Chain(t => { if (t._commands == null) t._commands = new List<SCommandColumn>(); action?.Invoke(t._commands); });
            public  SColumn Cmd                (Action<SCommandColumn>            action             ) => Cmds(cmds => { var cmd = new SCommandColumn { }; action?.Invoke(cmd); cmds.Add(cmd);                         });

            public SColumn Cmd                 (string icon, string method) => TextAlign(Align.Center).Cmd(cmd => cmd.Icon(icon).Click(method));                
            public SColumn CmdBit(string textTrue, string textFalse, string iconTrue, string iconFalse, bool canPost = true, string method = "updateBit", Action<SCommandColumn> cmd = null)
            {
                return TextAlign(Align.Center).Cmd(cmdc => { cmdc.TextTrue(textTrue).TextFalse(textFalse).IconTrue(iconTrue).IconFalse(iconFalse).FieldData(_field).Click(canPost ? method : null); cmd?.Invoke(cmdc); });
            }
            public SColumn CmdActived(bool canPost = true, string method = "updateBit", Action<SCommandColumn> cmd = null) => CmdBit("Bỏ kích hoạt", "Kích hoạt", "bi bi-eye"           , "bi bi-eye-slash" , canPost, method, cmd);
            public SColumn ForActived(Action<SCommandColumn> cmd = null) => CmdActived(true, cmd: cmd);

            public SColumn CmdIsLock (bool canPost = true, string method = "updateBit", Action<SCommandColumn> cmd = null) => CmdBit("Mở khóa"     , "Khóa"     , "bi bi-unlock"        , "bi bi-lock"      , canPost, method, cmd);
            public SColumn ForIsLock (Action<SCommandColumn> cmd = null) => CmdIsLock(true, cmd: cmd);

            public SColumn CmdSuccess(bool canPost = true, string method = "updateBit", Action<SCommandColumn> cmd = null) => CmdBit("Thành công"  , "Thất bại" , "bi-check-circle-fill", "bi-x-circle-fill", canPost, method, cmd);
            public SColumn ForSuccess(Action<SCommandColumn> cmd = null) => CmdSuccess(true, cmd: cmd);

            public SColumn CmdCheckbox(bool canPost = true, string method = "updateBit", Action<SCommandColumn> cmd = null) => CmdBit("Đánh dấu", "Bỏ đánh dấu", "bi bi-check-square", "bi bi-square", canPost, method, cmd);
            public SColumn ForCheckbox(Action<SCommandColumn> cmd = null) => CmdCheckbox(true, cmd: cmd);

            public SColumn Field<TEntity>(Expression<Func<TEntity, object>> ex) => Chain(t => 
            {
                if (ex == null) return;
                _memberInfo = ex.GetMemberInfo();

                var field   = _memberInfo.GetAttribute<PropertyInfoAttribute>();
                if (_field.IsNull()) _field = _memberInfo.Name;
                if (_headerText.IsNull()) _headerText = field != null && field.Name.IsNotNull() ? field.Name : _memberInfo.Name;
            });

            #region Hàm hỗ trợ tạo nhanh các column            
            public SColumn For(Expression<Func<T, object>> ex, int? width = null, bool? allowSorting = null) => Chain(t =>
            {
                t.Field(ex).Width(width).AllowSorting(allowSorting);
                switch (_memberInfo.Eval("PropertyType").As<Type>())
                {
                    case Type tp when tp == typeof(int)      : t.Type(ColumnType.Number).Format("###")     .TextAlign(Align.Right);  break;
                    case Type tp when tp == typeof(int?)     : t.Type(ColumnType.Number).Format("###")     .TextAlign(Align.Right);  break;
                    case Type tp when tp == typeof(long)     : t.Type(ColumnType.Number).Format("###")     .TextAlign(Align.Right);  break;
                    case Type tp when tp == typeof(long?)    : t.Type(ColumnType.Number).Format("###")     .TextAlign(Align.Right);  break;
                    case Type tp when tp == typeof(float)    : t.Type(ColumnType.Number).Format("#,##0.##").TextAlign(Align.Right);  break;
                    case Type tp when tp == typeof(float?)   : t.Type(ColumnType.Number).Format("#,##0.##").TextAlign(Align.Right);  break;
                    case Type tp when tp == typeof(decimal)  : t.Type(ColumnType.Number).Format("#,##0.##").TextAlign(Align.Right);  break;
                    case Type tp when tp == typeof(decimal?) : t.Type(ColumnType.Number).Format("#,##0.##").TextAlign(Align.Right);  break;
                    case Type tp when tp == typeof(bool)     : t.Type(ColumnType.Boolean);                                           break;
                    case Type tp when tp == typeof(bool?)    : t.Type(ColumnType.Boolean);                                           break;
                    case Type tp when tp == typeof(DateTime) : t.Type(ColumnType.Date).Format("dd/MM/yyyy").TextAlign(Align.Center); break;
                    case Type tp when tp == typeof(DateTime?): t.Type(ColumnType.Date).Format("dd/MM/yyyy").TextAlign(Align.Center); break;
                }
            });
            public SColumn ForDateTime(Expression<Func<T, object>> ex, int? width = null, bool? allowSorting = null) => Field(ex).Width(width).AllowSorting(allowSorting).Type(ColumnType.DateTime).Format("HH:mm dd/MM/yyyy");
            #endregion            

            public SColumn ClickEdit() => Click("edit");
        }
        public class SCommandColumn : SChain<SCommandColumn>
        {
            [JsonProperty("click")]        protected string       _click        { get; set; }
            [JsonProperty("confirm")]      protected bool?        _confirm      { get; set; }
            [JsonProperty("buttonOption")] protected ButtonOption _buttonOption { get; set; } = new ButtonOption();
            [JsonProperty("confirmMsg")]   protected string       _confirmMsg   { set; get; }
            
            [JsonProperty("fieldData")]    protected string       _fieldData    { set; get; }

            [JsonProperty("iconTrue")]     protected string       _iconTrue     { set; get; }
            [JsonProperty("iconFalse")]    protected string       _iconFalse    { set; get; }
            [JsonProperty("textTrue")]     protected string       _textTrue     { set; get; }
            [JsonProperty("textFalse")]    protected string       _textFalse    { set; get; }

            public SCommandColumn IconTrue (string iconTrue                ) => Chain(t => t._iconTrue              = $"{iconTrue} fs-5-5" ).Icon(iconTrue);
            public SCommandColumn IconFalse(string iconFalse               ) => Chain(t => t._iconFalse             = $"{iconFalse} fs-5-5");
            public SCommandColumn TextTrue (string textTrue                ) => Chain(t => t._textTrue              = textTrue             );
            public SCommandColumn TextFalse(string textFalse               ) => Chain(t => t._textFalse             = textFalse            );
                                                                                                                                           
            public SCommandColumn Click     (string click                  ) => Chain(t => t._click                 = click                ); // function rowData
            public SCommandColumn Icon      (string iconCss                ) => Chain(t => t._buttonOption.IconCss  = $"{iconCss} fs-5-5"  );
            public SCommandColumn Css       (string css                    ) => Chain(t => t._buttonOption.CssClass = css                  );
            public SCommandColumn Text      (string text                   ) => Chain(t => t._buttonOption.Content  = text.IsNull() ? string.Empty : text.Translate());
            public SCommandColumn Confirm   (bool?  confirm                ) => Chain(t => t._confirm               = confirm              );
            public SCommandColumn ConfirmMsg(string confirmMsg             ) => Chain(t => t._confirmMsg            = confirmMsg           );

            public SCommandColumn FieldData(string field) => Chain(t => t._fieldData = field);
            public SCommandColumn FieldData(Expression<Func<T, object>> ex) => FieldData<T>(ex);
            public SCommandColumn FieldData<TEntity>(Expression<Func<TEntity, object>> ex) => Chain(t =>
            {
                var memberInfo = ex.GetMemberInfo();
                var field = memberInfo.GetAttribute<PropertyInfoAttribute>();
                if (_fieldData.IsNull()) _fieldData = memberInfo.Name;
            });

            public class ButtonOption
            {
                [JsonProperty("iconCss")]  public string IconCss  { get; set; }
                [JsonProperty("cssClass")] public string CssClass { get; set; }
                [JsonProperty("text")]     public string Content  { get; set; }
            }
        }
        #endregion

        public void Format()
        {
            if (_allowPaging == false) _pageSettings = null;
        }
    }

    public enum Indicator             { Shimmer,   Spinner                                               }
    public enum SelectionMode         { Row,       Cell,            Both                                 }
    public enum SelectionType         { Single,    Multiple                                              }
    public enum SelectionCheckboxMode { Default,   ResetOnRowClick, ResetOnRowDoubleClick                }
    public enum GridLineStyle         { Both,      None,            Horizontal,           Vertical       }
    public enum Align                 { Left,      Right,           Center,               Justify        }
    public enum ColumnType            { String,    Number,          Boolean,              Date, DateTime }
    public enum ClipMode              { Clip,      Ellipsis,        EllipsisWithTooltip                  }
    public enum SortDirection         { Ascending, Descending                                            }
    public enum Freeze                { Left,      Right                                                 }
}