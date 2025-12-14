using Core.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Libraries.SControls
{
    public class SDatePicker<T> : SInputBase<T, SDatePicker<T>>
    {
        private readonly SDatePickerOption _options = new SDatePickerOption { };

        public SDatePicker<T> Options(Action<SDatePickerOption> action) => Chain(t => action(t._options));

        protected override string Build()
        {
            if (_options.GetPlaceholder() == null) _options.Placeholder(PlaceholderInput);
                                                   _options.Name(NameInput);

            return $"<div data-element='datepicker' hidden {(WidthInput == 0 ? string.Empty : $"style='min-width:{WidthInput}px'")}>" +
                   $"<input autocomplete='off' {GetDataAttribute()} />" +
                   $"<div hidden>{_options.ToJson2()}</div>" +
                   $"</div>";
        }
    }

    public class SDatePickerOption : SOption<SDatePickerOption>
    {
        [JsonProperty("value")]            new protected DateTime?      _value                { get; set; }
        [JsonProperty("min")]                  protected DateTime?      _min                  { get; set; }
        [JsonProperty("max")]                  protected DateTime?      _max                  { get; set; }
        [JsonProperty("format")]               protected string         _format               { get; set; } = "dd/MM/yyyy";
        [JsonProperty("allowEdit")]            protected bool?          _allowEdit            { get; set; } = true;
        [JsonProperty("showClearButton")]      protected bool?          _showClearButton      { get; set; } = true;
        [JsonProperty("showTodayButton")]      protected bool?          _showTodayButton      { get; set; } = true;
        [JsonProperty("firstDayOfWeek")]       protected int?           _firstDayOfWeek       { get; set; }
        [JsonProperty("enableMask")]           protected bool?          _enableMask           { get; set; } = true;
        [JsonProperty("depth")]                protected string         _depth                { get; set; } = DatePickerDepth.Month.ToString();
        [JsonProperty("start")]                protected string         _start                { get; set; } = DatePickerDepth.Month.ToString();
        [JsonProperty("locale")]               protected string         _locale               { get; set; } = "en";

        [JsonProperty("zIndex")]               protected int?           _zIndex               { get; set; }
        [JsonProperty("width")]                protected object         _width                { get; set; }
        [JsonProperty("strictMode")]           protected bool?          _strictMode           { get; set; }
        [JsonProperty("dayHeaderFormat")]      protected string         _dayHeaderFormat      { get; set; } = SControls.DayHeaderFormat.Short.ToString();
        [JsonProperty("openOnFocus")]          protected bool?          _openOnFocus          { get; set; }
        [JsonProperty("serverTimezoneOffset")] protected int?           _serverTimezoneOffset { get; set; }
        [JsonProperty("enabledDates")]         protected List<DateTime> _enabledDates         { get; set; }
        [JsonProperty("disabledDates")]        protected List<DateTime> _disabledDates        { get; set; }

        [JsonProperty("step")]                 protected int?           _step                 { get; set; }
        [JsonProperty("enableTimePicker")]     protected bool?          _enableTimePicker     { get; set; }
        [JsonProperty("showPopupButton")]      protected bool?          _showPopupButton      { get; set; }

        [JsonProperty("getEndDate")]           protected bool?          _getEndDate           { set; get; }

        public SDatePickerOption Value            (DateTime? val          ) => Chain(t => t._value              = val                           );
        public SDatePickerOption Min              (DateTime? min          ) => Chain(t => t._min                = min                           );
        public SDatePickerOption Max              (DateTime? max          ) => Chain(t => t._max                = max                           );
        public SDatePickerOption Format           (string format          ) => Chain(t => t._format             = format                        );
        public SDatePickerOption AllowEdit        (bool? val = true       ) => Chain(t => t._allowEdit          = val                           );
        public SDatePickerOption ShowClear        (bool? val = true       ) => Chain(t => t._showClearButton    = val                           );
        public SDatePickerOption ShowToday        (bool? val = true       ) => Chain(t => t._showTodayButton    = val                           );
        public SDatePickerOption FirstDayOfWeek   (int? day               ) => Chain(t => t._firstDayOfWeek     = day                           );
        public SDatePickerOption EnableMask       (bool? val = true       ) => Chain(t => { t._enableMask       = val; Locale("en"); }          );
        public SDatePickerOption Depth            (DatePickerDepth depth  ) => Chain(t => t._depth              = depth.ToString()              );
        public SDatePickerOption Start            (DatePickerDepth start  ) => Chain(t => t._start              = start.ToString()              );
        public SDatePickerOption Locale           (string locale          ) => Chain(t => t._locale             = locale                        );
                                                                                                                                                
        public SDatePickerOption ZIndex           (int? zIndex            ) => Chain(t => t._zIndex             = zIndex                        );
        public SDatePickerOption StrictMode       (bool? val = true       ) => Chain(t => t._strictMode         = val                           );
        public SDatePickerOption DayHeaderFormat  (DayHeaderFormat format ) => Chain(t => t._dayHeaderFormat    = format.ToString()             );
        public SDatePickerOption OpenOnFocus      (bool? val = true       ) => Chain(t => t._openOnFocus        = val                           );
        public SDatePickerOption EnabledDates     (params DateTime[] dates) => Chain(t => t._enabledDates       = dates.ToList()                );
        public SDatePickerOption DisabledDates    (params DateTime[] dates) => Chain(t => t._disabledDates      = dates.ToList()                );
                                                                                                                                                
        public SDatePickerOption Step             (int? step              ) => Chain(t => t._step               = step                          );
        public SDatePickerOption ShowPopupButton  (bool? val = true       ) => Chain(t => t._showPopupButton    = val                           );
        public SDatePickerOption EnableTimePicker (bool? val = true       ) => Chain(t => { t._enableTimePicker = val; FormatTime(); Step(30); });

        public SDatePickerOption FormatTime       (                       ) => Format("HH:mm dd/MM/yyyy");

        public SDatePickerOption GetEndDate       (bool?        getEndDate) => Chain(t => t._getEndDate = getEndDate);
        public SDatePickerOption StartMonth       (                       ) => Value(Stw.DateNow.StartMonth());
        public SDatePickerOption EndMonth         (                       ) => Value(Stw.DateNow.EndMonth());
    }

    public enum DatePickerDepth { Month, Year, Decade }
    public enum DayHeaderFormat { Short, Narrow, Abbreviated, Wide }
}