using Core.Attributes;
using Core.Extensions;
using System;
using System.Linq;

namespace Core.Utility.Sockets
{
    /// <summary>
    /// MsgInfo là bản tin cần truyền đi giữa các khối 
    /// Trong đó nội tại MsgInfo có thể tự Serialize và Deserialize theo một cách thức tổng quát theo tài liệu protocol
    /// Người lập trình chỉ việc kế thừa và khai báo lệnh cần truyền đi là MsgType là bao nhiêu
    /// Các thông tin lệnh là các property cần được đánh dấu PropertyIndex theo đúng thứ tự tài liệu protocol các bản tin
    /// </summary>
    [Serializable]
    public abstract class MsgInfo : IMsgInfo
    {
        /// <summary>
        /// Mã của một MsgInfo. Mỗi một bản tin đi đều phải có một Mã lệnh duy nhất để biết được mã lệnh đó truyền đi để làm gì và sẽ gồm những thông tin gì
        /// Các mã lệnh được quy định theo như tài liệu cấu trúc protocol        
        /// </summary>
        public abstract short MsgType { get; }

        /// <summary>
        /// Tên của lệnh.
        /// MsgName dùng để ghi ra log cho người kiểm tra khi tra cứu log. 
        /// Thay vì xem MsgType là một số thì phải vào tài liệu tra cứu xem là lệnh gì thì đọc MsgName sẽ dễ hơn nhiều.        
        public abstract string MsgName { get; }

        /// <summary>
        /// Ngày giờ bản tin được tạo ở khối truyền đi. 
        /// Lưu ý ngày giờ này ở các khối có thể là sẽ không đồng bộ nhau
        /// </summary>
        public DateTime Date { set; get; }

        /// <summary>
        /// Đây là mảng byte được dùng để mã hóa và giải mã bản tin
        /// Mỗi bản tin gửi đi đều sẽ được mã hóa trước khi gửi đi, và MessageCode là mảng byte dùng để mã hóa
        /// Khi khối nhận được MessageCode thì dùng để thực hiện giải mã lại
        /// </summary>
        public byte[] Code { set; get; }

        /// <summary>
        /// Tạo ra log từ thông tin lệnh. Log bao gồm cả thông tin loại lệnh và thông tin các trường trong lệnh
        /// Tham số date: được dùng tùy theo date là thời gian lệnh được tạo từ khối gửi đi hoặc nhận.
        /// Tùy theo nơi gọi hàm này
        /// </summary>
        public string CreateStringLog(DateTime date) => FormatString.Frmat(CreatePrefixMsg(date), CreateString());

        /// <summary>
        /// Hàm hỗ trợ cho việc tạo string để ghi ra log từ thông tin lệnh
        /// Hay nói cách khác là tạo Header của string log.
        /// Tạo ra chuỗi để cho biết là lệnh tên là gì vã mã lệnh là bao nhiêu.
        /// Ví dụ tạo ra string log: "DriverLogin@6200#05/10/2015 15:30:23" Có nghĩa là. đây là lệnh DriverLogin, mã lệnh 6200 vào thời điểm 05/10/2015 15:30:23
        /// </summary>
        /// <param name="date">Thời gian mong muốn ghi ra log. Tùy theo yêu cầu date có thể là thời gian từ khối gửi đi hoặc từ khối nhận về</param>        
        protected string CreatePrefixMsg(DateTime date) => FormatCreatePrefixMsg.Frmat(MsgName, MsgType, date.ToString(FormatTime));

        /// <summary>
        /// Hàm hỗ trợ cho việc tạo string để ghi ra log từ thông tin lệnh
        /// Đọc tất cả các properties của MsgInfo được đánh dấu bởi PropertyIndex
        /// Theo thứ ghi nối các giá trị của các property lại với nhau bằng dấu #
        /// </summary>
        protected string CreateString() => this.SerializeFormatString();

        /// <summary>
        /// Tạo ra string header của log.
        /// Với thời gian là ngày giờ lệnh được tạo theo khối gửi đi
        /// Ví dụ: TenBanTin@6200#05/10/2015 15:30:23 Có nghĩa là. đây là lệnh TenBanTin, mã lệnh 6200 vào thời điểm 05/10/2015 15:30:23 của phía mobile
        /// </summary>
        protected string PrefixMsg => CreatePrefixMsg(Date);

        /// <summary>
        /// Lấy được log hoàn chỉnh của một lệnh để ghi ra file hoặc màn hình
        /// Log gồm: loại lệnh, ngày giờ ở khối gửi đi và các thông tin lệnh được ngăn cách bởi dấu #
        /// </summary>
        public override string ToString() => FormatString.Frmat(PrefixMsg, CreateString());

        public virtual void Dispose() => GC.SuppressFinalize(this);

        public const string Sharp = "_";
        public const string FormatCreatePrefixMsg = "{0}@{1}_{2}_";
        public const string FormatTime = "dd/MM/yyyy HH:mm:ss.fff";
        public const string FormatString = "{0}{1}";

        public void CopyTo<TMsgInfo>(TMsgInfo msgInfo) where TMsgInfo : IMsgInfo
        {
            var pd = TypePropertyIndex.Inst[msgInfo.GetType()];
            var ps = TypePropertyIndex.Inst[GetType()];
            pd.SJoin(ps, pdi => pdi.T1.Name, psi => psi.T1.Name, (pdi, psi) => pdi.T1.SetValue(msgInfo, psi.T1.GetValue(this), null));
        }
    }

    public class Word
    {
        [PropertyIndex(Index = 0)] public byte[] Bytes { get; }
        public Word(params byte[] bytes) => Bytes = bytes;
        public byte this[int index] => Bytes[index];
        public override string ToString() => Bytes.Select(x => x.ToString()).Aggregate((b1, b2) => $"{b1.PadLeft(2, '0')}.{b2.PadLeft(2, '0')}");
    }
}
