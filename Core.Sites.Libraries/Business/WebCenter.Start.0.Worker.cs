using Core.Forms;

namespace Core.Sites.Libraries.Business
{
    [PlayInfo(TypePlay = typeof(WorkerPlay), Stt = 1)]
    public partial class WebCenter
    {
        public class WorkerPlay : Play
        {
            public override void Start()
            {
                // Worker One gồm:
                // Worker CreateNewLabel: => Chuyên tạo nhãn mà web cần
                Center.AddWorker<Worker.One>();

                // Worker Send gồm:
                // Worker SendNotification: Gửi thông báo cho web, mobile
                // Worker WorkerEmail: Gửi email và nội dung Email từ bảng Send.Emails
                // Worker WorkerFireBáe
                // Worker WorkerSms
                Center.AddWorker<Worker.Send>();

                // Worker CreateLog được dùng để tạo Log hay còn gọi là tạo Job cho các worker khác làm việc
                Center.AddWorker<Worker.CreateLog>();

                Center.AddWorker<Worker.Three>();
            }
        }
    }
}