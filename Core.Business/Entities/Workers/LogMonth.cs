using Core.Business.Enums;
using Core.DataBase.ADOProvider.Attributes;

namespace Core.Business.Entities.Workers
{
    [TableInfo("[Workers.LogMonths]")]
    public class LogMonth : LogMonth<LogMonth> { }

    [TableInfo("[Workers.LogMonths.Companies]")]
    public class LogMonthCompany : LogMonthCompany<LogMonthCompany> 
    {
        [Field] public WorkState AnnualLeaveMode_State { set; get; }
        [Field] public string    AnnualLeaveMode_Error { set; get; }
    }
}