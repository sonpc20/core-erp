using Core.Business.Enums;
using Core.DataBase.ADOProvider.Attributes;

namespace Core.Business.Entities.Workers
{
    [TableInfo("[Workers.LogDates]")]
    public class LogDate : LogDate<LogDate> { }

    [TableInfo("[Workers.LogDates.Companies]")]
    public class LogDateCompany : LogDateCompany<LogDateCompany> 
    {
        [Field] public WorkState PartnerBirthday_State     { set; get; }
        [Field] public string    PartnerBirthday_Error     { set; get; }
    }
}