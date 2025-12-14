using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Utility.Sockets
{
    public partial class SlaveCenter<TThread, TCenter, TConnection>
    {
        public SlaveCenter()
        {
            AddWorker(new Worker.CheckingConnectStateAndRestart());
        }

        public partial class Worker 
        {
            public class CheckingConnectStateAndRestart : Worker
            {
                protected override void Work()
                {
                    if (ConditionToRestart.Any(cd => cd()))
                    {
                        Center.Restart();
                        return;
                    }

                    // Định là trên 5 lần gửi lỗi thì bắt đầu show thông báo :D
                    if (Center.Connection.TotalFail >= Center.TotalFailForShow)
                        Center.ShowMessage($"Đã xuất hiện {Center.Connection.TotalFail} Lỗi");
                }

                private readonly List<Func<bool>> ConditionToRestart = new List<Func<bool>> { };

                /// <summary>
                /// Không có điều kiện gì để cản trở worker này
                /// Worker này luôn luôn chạy để check trạng thái của connection
                /// </summary>
                protected override bool ConditionForQuitWork => false;

                /// <summary>
                /// 3s thực hiện Kiểm tra trạng thái connection 1 lần
                /// </summary>
                /// <param name="sender"></param>
                protected override bool OnPrepare(object sender)
                {
                    // Chưa khởi tạo được kết nối thì cũng phải khởi động lại
                    ConditionToRestart.Add(() => Center.Connection == null);

                    // Nếu đang restart, nhưng thời gian thực hiện restart đã trên 10s thì phải restart lại
                    ConditionToRestart.Add(() => Center.IsRestarting && (Stw.DateNow - Center.LastRestart.Value).TotalSeconds >= Center.TotalSecondsTimeoutRestart);

                    // Trên 10 lần gửi không được thì thực hiện Restart lại Center
                    // Tuy nhiên nếu đang thực hiện Restart rồi thì dừng lại chờ lần Restart trước xong đã
                    ConditionToRestart.Add(() => Center.Connection.TotalFail >= Center.TotalFailForRestart && !Center.IsRestarting);

                    //Thread.Sleep(Interval);
                    Task.Delay(Interval).Wait();
                    return true;
                }

                protected override void BeforeRun() => Interval = new TimeSpan(0, 0, Center.CheckingRestartAfterSeconds);
            }
        }
    }
}