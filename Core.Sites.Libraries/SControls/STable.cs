using Core.Attributes;
using Core.Extensions;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Core.Sites.Libraries.SControls
{
    public class STable<T> : Html<STable<T>>
    {
        [JsonProperty("options")] private readonly STableOption<T> _options = new STableOption<T> { };
                                  protected bool                   _deny { set; get; }
        
        public STable<T> Deny    (bool                   deny = true) => Chain(t => t._deny = deny);
        public STable<T> Data    (string                 data    ) => Data("data-list", data);
        public STable<T> GridType(string                 gridType) => Data("grid-type", gridType);
        public STable<T> Options(Action<STableOption<T>> action  ) => Chain(t => action?.Invoke(_options));

        public override string ToString() => $"<div hidden data-element='hot'{(_deny ? " data-deny" : "")}>" +
                $"<div class='tb-no-left border-without-top table-header-nowrap' data-form='content-hot' {GetDataAttribute()}></div>" +
                $"<div hidden>{_options.ToJson2()}</div>" +
                $"</div>";
    }

    #region Định nghĩa các column
    public interface IColumn
    {
        void Data(string data);
        void Title(string title);
    }

    public abstract class Column<TChain> : SChain<TChain>, IColumn where TChain : Column<TChain>
    {
        [JsonProperty("typeCreate")]     public virtual string    Type => $"create{GetType().Name}";

        private Dictionary<string, object> values;
        protected Dictionary<string, object> Values
        {
            get
            {
                if (values == null) values = new Dictionary<string, object> { };
                return values;
            }
        }

        [JsonProperty("options")] protected Dictionary<string, object> Options => values;

        public event Action<TChain> BuildColumn;
        public void FireBuildColumn() => BuildColumn?.Invoke(this.As<TChain>());

        public TChain Data     (string      data     ) => Chain(t => t.Values["data"     ] = data     );
        public TChain Width    (int         width    ) => Chain(t => t.Values["width"    ] = width    );
        public TChain Title    (string      title    ) => Chain(t => t.Values["title"    ] = title    );
        public TChain Align    (ColumnAlign align    ) => Chain(t => t.Values["align"    ] = align    );
        public TChain ShowFunc (string      showFunc ) => Chain(t => t.Values["showFunc" ] = showFunc );
                                                                                                      
        public TChain MinWidth (int         minWidth ) => Chain(t => t.Values["minWidth" ] = minWidth );
        public TChain ReadOnly (bool        readOnly ) => Chain(t => t.Values["readOnly" ] = readOnly );
        public TChain OnChanged(string      onChanged) => Chain(t => t.Values["onChanged"] = onChanged);

        void IColumn.Data (string data ) => Data(data);
        void IColumn.Title(string title) => Title(title);
    }

    public class ColumnText : Column<ColumnText> { }
    public abstract class ColumnNumeric<TChain> : Column<TChain>  where TChain : ColumnNumeric<TChain>
    {
        public ColumnNumeric() => Format("0,0[.]0[0]").Width(90);

        public TChain Format       (string format       ) => Chain(t => t.Values["format"]        = format       );
        public TChain AllowEmpty   (bool   allowEmpty   ) => Chain(t => t.Values["allowEmpty"]    = allowEmpty   );
        public TChain AllowInvalid (bool   allowInvalid ) => Chain(t => t.Values["allowInvalid"]  = allowInvalid );
        public TChain CorrectFormat(bool   correctFormat) => Chain(t => t.Values["correctFormat"] = correctFormat);
    }
    public class ColumnNumeric : ColumnNumeric<ColumnNumeric> { }
    public class ColumnPercent : ColumnNumeric<ColumnPercent>
    {
        public ColumnPercent ConvertPercent(bool convertPercent) => Chain(t => t.Values["convertPercent"] = convertPercent);
    }
    public class ColumnDate : Column<ColumnDate> { }
    public class ColumnCheckbox : Column<ColumnCheckbox> 
    {
        public ColumnCheckbox() => Width(90);

        public ColumnCheckbox CheckedTemplate  (object        checkedTemplate  ) => Chain(t => t.Values["checkedTemplate"]   = checkedTemplate                   );
        public ColumnCheckbox UncheckedTemplate(object        uncheckedTemplate) => Chain(t => t.Values["uncheckedTemplate"] = uncheckedTemplate                 );
        public ColumnCheckbox Label            (string        label            ) => Chain(t => t.Values["label"]             = label                             );
        public ColumnCheckbox AllowEmpty       (bool          allowEmpty       ) => Chain(t => t.Values["allowEmpty"]        = allowEmpty                        );
        public ColumnCheckbox LabelPosition    (LabelPosition labelPosition    ) => Chain(t => t.Values["labelPosition"]     = labelPosition.ToString().ToLower());
    }
    public abstract class ColumnDropdown<TChain> : Column<TChain> where TChain : ColumnDropdown<TChain>
    {
        public TChain FieldId         (string fieldId         ) => Chain(t => t.Values["fieldId"]          = fieldId         );
        public TChain FieldsRelated   (string fieldsRelated   ) => Chain(t => t.Values["fieldsRelated"]    = fieldsRelated   );
        public TChain FieldName       (string fieldName       ) => Chain(t => t.Values["fieldName"]        = fieldName       );
        public TChain Duplicate       (bool   duplicate       ) => Chain(t => t.Values["duplicate"]        = duplicate       );
        public TChain ClearWhenNotExit(bool   clearWhenNotExit) => Chain(t => t.Values["clearWhenNotExit"] = clearWhenNotExit);
        public TChain FieldFollow     (string fieldFollow     ) => Chain(t => t.Values["fieldFollow"]      = fieldFollow     );
        public TChain FieldIdFollow   (string fieldIdFollow   ) => Chain(t => t.Values["fieldIdFollow"]    = fieldIdFollow   );
        public TChain Cache           (bool   cache           ) => Chain(t => t.Values["cache"]            = cache           );
        public TChain FieldDropdown   (string fieldDropdown   ) => Chain(t => t.Values["fieldDropdown"]    = fieldDropdown   );

        public TChain Strict          (bool   strict          ) => Chain(t => t.Values["strict"]           = strict          );
        public TChain Filter          (bool   filter          ) => Chain(t => t.Values["filter"]           = filter          );
        public TChain AllowInvalid    (bool   allowInvalid    ) => Chain(t => t.Values["allowInvalid"]     = allowInvalid    );
        public TChain TrimDropdown    (bool   trimDropdown    ) => Chain(t => t.Values["trimDropdown"]     = trimDropdown    );
        public TChain VisibleRows     (int    visibleRows     ) => Chain(t => t.Values["visibleRows"]      = visibleRows     );
        public TChain AllowEmpty      (bool   allowEmpty      ) => Chain(t => t.Values["allowEmpty"]       = allowEmpty      );
    }

    public class ColumnUser : ColumnDropdown<ColumnUser> { }
    #endregion

    #region Các định nghĩa enum
    public enum ColumnAlign : byte
    {
        Left   = 0,
        Right  = 1,
        Center = 2,
    }
    public enum StretchH : byte
    {
        None = 0,
        All  = 1,
        Last = 2
    }
    public enum PasteMode : byte
    {
        Overwrite   = 0,
        Shift_Down  = 1,
        Shift_Right = 2
    }
    #endregion

    public class STableOption<T> : SChain<STableOption<T>>
    {
        #region Thuộc tính
        [JsonProperty("columns")]                       protected List<IColumn> _columns                      { set; get; } = new List<IColumn> { };
        [JsonProperty("name")]                          protected string        _name                         { set; get; }
        [JsonProperty("deltaWidth")]                    protected int?          _deltaWidth                   { set; get; }
        [JsonProperty("canCopyRow")]                    protected bool?         _canCopyRow                   { set; get; }

        [JsonProperty("noContextMenu")]                 public    bool?         _noContextMenu                { set; get; }
        [JsonProperty("minSpareRows")]                  public    int?          _minSpareRows                 { set; get; }
                                                                                
         // 🔹 Structure settings                                               
        [JsonProperty("startRows")]                     protected int?          _startRows                    { set; get; }
        [JsonProperty("startCols")]                     protected int?          _startCols                    { set; get; }
        [JsonProperty("minRows")]                       protected int?          _minRows                      { set; get; }
        [JsonProperty("maxRows")]                       protected int?          _maxRows                      { set; get; }
        [JsonProperty("minCols")]                       protected int?          _minCols                      { set; get; }
        [JsonProperty("maxCols")]                       protected int?          _maxCols                      { set; get; }
        [JsonProperty("minSpareCols")]                  protected int?          _minSpareCols                 { set; get; }
        [JsonProperty("fixedRowsTop")]                  protected int?          _fixedRowsTop                 { set; get; }
        [JsonProperty("fixedRowsBottom")]               protected int?          _fixedRowsBottom              { set; get; }
        [JsonProperty("fixedColumnsLeft")]              protected int?          _fixedColumnsLeft             { set; get; }
                                                                                
        [JsonProperty("autoColumnSize")]                protected object        _autoColumnSize               { set; get; }
        [JsonProperty("autoRowSize")]                   protected object        _autoRowSize                  { set; get; }
        [JsonProperty("colWidths")]                     protected object        _colWidths                    { set; get; }
        [JsonProperty("rowHeights")]                    protected object        _rowHeights                   { set; get; }
        [JsonProperty("stretchH")]                      protected string        _stretchH                     { set; get; }
        [JsonProperty("viewportRowRenderingOffset")]    protected object        _viewportRowRenderingOffset   { set; get; } // int | "auto"
        [JsonProperty("viewportColumnRenderingOffset")] protected object        _viewportColumnRenderingOffset{ set; get; }
                                                                                
        [JsonProperty("renderAllRows")]                 protected bool?         _renderAllRows                { set; get; }
        [JsonProperty("wordWrap")]                      protected bool?         _wordWrap                     { set; get; }
                                                                                
        [JsonProperty("allowInvalid")]                  protected bool?         _allowInvalid                 { set; get; }
        [JsonProperty("validateCells")]                 protected bool?         _validateCells                { set; get; }
        [JsonProperty("currentRowClassName")]           protected string        _currentRowClassName          { set; get; }
        [JsonProperty("currentColClassName")]           protected string        _currentColClassName          { set; get; }
        [JsonProperty("trimWhitespace")]                protected bool?         _trimWhitespace               { set; get; }
                                                                                
        [JsonProperty("readOnly")]                      protected bool?         _readOnly                     { set; get; }
        [JsonProperty("fillHandle")]                    protected object        _fillHandle                   { set; get; } // bool | "vertical" | "horizontal"
        [JsonProperty("copyable")]                      protected bool?         _copyable                     { set; get; }
        [JsonProperty("copyPaste")]                     protected bool?         _copyPaste                    { set; get; }
        [JsonProperty("pasteMode")]                     protected string        _pasteMode                    { set; get; } // overwrite, shift_down, shift_right
        [JsonProperty("fragmentSelection")]             protected bool?         _fragmentSelection            { set; get; }
        [JsonProperty("enterBeginsEditing")]            protected bool?         _enterBeginsEditing           { set; get; }
        [JsonProperty("enterMoves")]                    protected object        _enterMoves                   { set; get; } // {row:int, col:int}
        [JsonProperty("tabMoves")]                      protected object        _tabMoves                     { set; get; } // {row:int, col:int}
        [JsonProperty("autoWrapRow")]                   protected bool?         _autoWrapRow                  { set; get; }
        [JsonProperty("autoWrapCol")]                   protected bool?         _autoWrapCol                  { set; get; }
        [JsonProperty("undo")]                          protected bool?         _undo                         { set; get; }
        [JsonProperty("search")]                        protected bool?         _search                       { set; get; }
        [JsonProperty("observeChanges")]                protected bool?         _observeChanges               { set; get; }
        #endregion

        #region Phương thức thiết lập cho thuộc tính
        public STableOption<T> AutoColumnSize                    (bool    enable)                                                                     => Chain(t => t._autoColumnSize = enable);
        public STableOption<T> AutoColumnSize                    (int?    syncLimit = null, double? samplingRatio = null, bool? useHeaders = null)
        {
            var config = new Dictionary<string, object>();
            if (syncLimit    != null) config["syncLimit"]    = syncLimit;
            if (samplingRatio!= null) config["samplingRatio"]= samplingRatio;
            if (useHeaders   != null) config["useHeaders"]   = useHeaders;
            return Chain(t => t._autoColumnSize = config);
        } 
                                                                                                                                                          
        public STableOption<T> AutoRowSize                       (bool    enable)                                                                     => Chain(t => t._autoRowSize = enable);
        public STableOption<T> AutoRowSize                       (int?    syncLimit = null, double? samplingRatio = null)
        {
            var config = new Dictionary<string, object>();
            if (syncLimit    != null) config["syncLimit"]    = syncLimit.Value;
            if (samplingRatio!= null) config["samplingRatio"]= samplingRatio.Value;
            return Chain(t => t._autoRowSize = config);
        }                          
                                                                                                                                                         
        public STableOption<T> ColWidths                         (int?    colWidths)                                                                  => Chain(t => t._colWidths = colWidths);
        public STableOption<T> AutoColWidths                     ()                                                                                   => Chain(t => t._colWidths = "auto");
                                                                                                                                                      
        public STableOption<T> RowHeights                        (int?    rowHeights)                                                                 => Chain(t => t._rowHeights = rowHeights);
        public STableOption<T> AutoRowHeights                    ()                                                                                   => Chain(t => t._rowHeights = "auto");
                                                                                                                                                      
        public STableOption<T> StretchH                          (StretchH stretchH)                                                                  => Chain(t => t._stretchH = stretchH.ToString().ToLower());
                                                                                                                                                      
        public STableOption<T> ViewportRowRenderingOffset        (int?    viewportRowRenderingOffset)                                                 => Chain(t => t._viewportRowRenderingOffset = viewportRowRenderingOffset);
        public STableOption<T> AutoViewportRowRenderingOffset    ()                                                                                   => Chain(t => t._viewportRowRenderingOffset = "auto");
                                                                                                                                                      
        public STableOption<T> ViewportColumnRenderingOffset     (int?    viewportColumnRenderingOffset)                                              => Chain(t => t._viewportColumnRenderingOffset = viewportColumnRenderingOffset);
        public STableOption<T> AutoViewportColumnRenderingOffset ()                                                                                   => Chain(t => t._viewportColumnRenderingOffset = "auto");
                                                                                                                                                      
        public STableOption<T> RenderAllRows                     (bool?   renderAllRows)                                                              => Chain(t => t._renderAllRows = renderAllRows);
        public STableOption<T> WordWrap                          (bool?   wordWrap)                                                                   => Chain(t => t._wordWrap = wordWrap);
                                                                                                                                                      
        public STableOption<T> Name                              (string  name)                                                                       => Chain(t => t._name = name);
        public STableOption<T> DeltaWidth                        (int?    deltaWidth)                                                                 => Chain(t => t._deltaWidth = deltaWidth);
        public STableOption<T> CanCopyRow                        (bool?   canCopyRow)                                                                 => Chain(t => t._canCopyRow = canCopyRow);
                                                                                                                                                      
        public STableOption<T> NoContextMenu                     (bool?   noContextMenu)                                                              => Chain(t => t._noContextMenu = noContextMenu);
        public STableOption<T> MinSpareRows                      (int?    minSpareRows)                                                               => Chain(t => t._minSpareRows = minSpareRows);
                                                                                                                                                      
        public STableOption<T> StartRows                         (int?    startRows)                                                                  => Chain(t => t._startRows = startRows);
        public STableOption<T> StartCols                         (int?    startCols)                                                                  => Chain(t => t._startCols = startCols);
        public STableOption<T> MinRows                           (int?    minRows)                                                                    => Chain(t => t._minRows = minRows);
        public STableOption<T> MaxRows                           (int?    maxRows)                                                                    => Chain(t => t._maxRows = maxRows);
        public STableOption<T> MinCols                           (int?    minCols)                                                                    => Chain(t => t._minCols = minCols);
        public STableOption<T> MaxCols                           (int?    maxCols)                                                                    => Chain(t => t._maxCols = maxCols);
        public STableOption<T> MinSpareCols                      (int?    minSpareCols)                                                               => Chain(t => t._minSpareCols = minSpareCols);
        public STableOption<T> FixedRowsTop                      (int?    fixedRowsTop)                                                               => Chain(t => t._fixedRowsTop = fixedRowsTop);
        public STableOption<T> FixedRowsBottom                   (int?    fixedRowsBottom)                                                            => Chain(t => t._fixedRowsBottom = fixedRowsBottom);
        public STableOption<T> FixedColumnsLeft                  (int?    fixedColumnsLeft)                                                           => Chain(t => t._fixedColumnsLeft = fixedColumnsLeft);
                                                                                                                                                      
        public STableOption<T> AllowInvalid                      (bool?   allowInvalid)                                                               => Chain(t => t._allowInvalid = allowInvalid);
        public STableOption<T> ValidateCells                     (bool?   validateCells)                                                              => Chain(t => t._validateCells = validateCells);
        public STableOption<T> CurrentRowClassName               (string  className)                                                                  => Chain(t => t._currentRowClassName = className);
        public STableOption<T> CurrentColClassName               (string  className)                                                                  => Chain(t => t._currentColClassName = className);
        public STableOption<T> TrimWhitespace                    (bool?   trimWhitespace)                                                             => Chain(t => t._trimWhitespace = trimWhitespace);
                                                                                                                                                      
        public STableOption<T> ReadOnly                          (bool?   readOnly)                                                                   => Chain(t => t._readOnly = readOnly);
        public STableOption<T> FillHandle                        (object  fillHandle)                                                                 => Chain(t => t._fillHandle = fillHandle);
        public STableOption<T> Copyable                          (bool?   copyable)                                                                   => Chain(t => t._copyable = copyable);
        public STableOption<T> CopyPaste                         (bool?   copyPaste)                                                                  => Chain(t => t._copyPaste = copyPaste);
        public STableOption<T> PasteMode                         (PasteMode pasteMode)                                                                => Chain(t => t._pasteMode = pasteMode.ToString().ToLower());
        public STableOption<T> FragmentSelection                 (bool?   fragmentSelection)                                                          => Chain(t => t._fragmentSelection = fragmentSelection);
        public STableOption<T> EnterBeginsEditing                (bool?   enterBeginsEditing)                                                         => Chain(t => t._enterBeginsEditing = enterBeginsEditing);
        public STableOption<T> EnterMoves                        (int?    row, int? col)                                                              => Chain(t => t._enterMoves = new { row, col });
        public STableOption<T> TabMoves                          (int?    row, int? col)                                                              => Chain(t => t._tabMoves = new { row, col });
        public STableOption<T> AutoWrapRow                       (bool?   autoWrapRow)                                                                => Chain(t => t._autoWrapRow = autoWrapRow);
        public STableOption<T> AutoWrapCol                       (bool?   autoWrapCol)                                                                => Chain(t => t._autoWrapCol = autoWrapCol);
        public STableOption<T> Undo                              (bool?   undo)                                                                       => Chain(t => t._undo = undo);
        public STableOption<T> Search                            (bool?   search)                                                                     => Chain(t => t._search = search);
        public STableOption<T> ObserveChanges                    (bool?   observeChanges)                                                             => Chain(t => t._observeChanges = observeChanges);
        #endregion

        #region Phương thức tạo Column
        public TColumn Column<TColumn>() where TColumn : IColumn, new()
        {
            var column = new TColumn { };
            _columns.Add(column);
            return column;
        }
        public TColumn Column<TColumn>(Expression<Func<T, object>> ex) where TColumn : IColumn, new()
        {
            var _memberInfo = ex.GetMemberInfo();
            var field = _memberInfo.GetAttribute<PropertyInfoAttribute>();

            var column = Column<TColumn>();

            column.Data(_memberInfo.Name);
            column.Title(field != null && field.Name.IsNotNull() ? field.Name : _memberInfo.Name);

            return column;
        }

        public ColumnText ColumnText(Expression<Func<T, object>> ex) => Column<ColumnText>(ex);
        public ColumnText ColumnText() => Column<ColumnText>();

        public ColumnNumeric ColumnNumeric(Expression<Func<T, object>> ex) => Column<ColumnNumeric>(ex);
        public ColumnNumeric ColumnNumeric() => Column<ColumnNumeric>();

        public ColumnPercent ColumnPercent(Expression<Func<T, object>> ex) => Column<ColumnPercent>(ex);
        public ColumnPercent ColumnPercent() => Column<ColumnPercent>();

        public ColumnDate ColumnDate(Expression<Func<T, object>> ex) => Column<ColumnDate>(ex);
        public ColumnDate ColumnDate() => Column<ColumnDate>();

        public ColumnCheckbox ColumnCheckbox(Expression<Func<T, object>> ex) => Column<ColumnCheckbox>(ex);
        public ColumnCheckbox ColumnCheckbox() => Column<ColumnCheckbox>();

        public ColumnUser ColumnUser(Expression<Func<T, object>> ex) => Column<ColumnUser>(ex);
        public ColumnUser ColumnUser() => Column<ColumnUser>();
        #endregion
    }
}