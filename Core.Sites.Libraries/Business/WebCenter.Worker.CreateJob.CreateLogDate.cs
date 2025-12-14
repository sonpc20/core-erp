using Core.Business.Entities.Workers;

namespace Core.Sites.Libraries.Business
{
    public partial class WebCenter
    {
        public partial class SettingVariables
        {
            public int Run_CreateLogDate_Time { get; set; }
        }

        public partial class Worker
        {
            public partial class CreateLog
            {
                public class CreateLogDate : CreateLogDate<LogDate, LogDateCompany>
                {
                    protected override int Time => Worker.Center.Setting.Run_CreateLogDate_Time;
                }
            }
        }
    }
}