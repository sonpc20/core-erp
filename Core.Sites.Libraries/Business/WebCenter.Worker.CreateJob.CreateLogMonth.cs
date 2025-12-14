using Core.Business.Entities.Workers;

namespace Core.Sites.Libraries.Business
{
    public partial class WebCenter
    {
        public partial class SettingVariables
        {
            public int Run_CreateMonthDate_Time { get; set; }
        }

        public partial class Worker
        {
            public partial class CreateLog
            {
                public class CreateLogMonth : CreateLogMonth<LogMonth, LogMonthCompany>
                {
                    protected override int  Time => Worker.Center.Setting.Run_CreateMonthDate_Time;
                    protected override int  DayWork => 1;
                    protected override bool ForNext => false;
                }
            }
        }
    }
}