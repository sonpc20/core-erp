using System;

namespace Core.Utility.Sockets
{
    /// <summary>
    /// Định nghĩa một xử lý trong một Connection khi nhận mảng byte từ các khối gửi đến
    /// Mỗi một Connection sẽ có nhiều Msg. Ứng với mỗi một MsgInfo thì sẽ có một Msg để xử lý
    /// Vì vậy mỗi Msg cần xác định rõ MsgId => để xác định được MsgInfo nhận xử lý.
    /// </summary>
    public abstract class Msg : IDisposable
    {
        /// <summary>
        /// Mã lệnh => hay còn gọi là loại lệnh
        /// </summary>
        public abstract short MsgId { get; }

        /// <summary>
        /// Xử lý mảng byte nhận được 
        /// </summary>
        /// <param name="msgCode">Bảng byte dùng để giải mã</param>
        /// <param name="time">Ngày giờ khối kia gửi bản tin đi</param>
        /// <param name="data">Dữ liệu cần Desialize để lấy được thông tin lệnh</param>
        /// <param name="protocol">Toàn bộ mảng byte mà khối kia gửi đến</param>
        /// <param name="dataCryted">Là dữ liệu data trước khi được giải mã</param>        
        public abstract void Process(IProtocolContent pc);

        public void Dispose() => GC.SuppressFinalize(this);
    }
}
