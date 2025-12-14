using Core.Extensions;
using System;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Core.Utility.Sockets
{
    /// <summary>
    /// Lưu trữ trạng thái của một Connection
    /// </summary>
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class ConnectionState : IDisposable
    {
        /// <summary>
        /// Mỗi một Connection bao giờ cũng cần có một SessionKey để phục vụ cho việc mã hóa và giải mã bản tin trong quá trình truyền và nhận
        /// Những connection đến từ lái xe, khách hàng và điều hành thì SessionKey này sẽ được khởi tạo sau khi thực hiện Login
        /// SessionKey sẽ lưu trữ trong toàn bộ quá trình kết nối giữa các khối với nhau
        /// SessionKey sẽ được sinh ra bởi IStaxiCrypt.CreateSessionKey(byte[] messageCode)
        /// </summary>
        public string SessionKey
        {
            set
            {
                sessionKey = value;
                var bytes = Encoding.UTF8.GetBytes(sessionKey);
                SumSessionKey = bytes.Sum(b => b);
                SessionKeyBytes = bytes.JoinString(b => b);
            }
            get => sessionKey;
        }

        private string sessionKey = string.Empty;

        public int SumSessionKey { get; private set; } = 0;
        public string SessionKeyBytes { get; private set; } = string.Empty;

        /// <summary>
        /// Cổng mà Connection kết nối đến
        /// </summary>
        public int Port { set; get; }

        /// <summary>
        /// Lưu lại mảng byte (bản tin) cuối cùng mà Connection thực hiện gửi đi
        /// Nhằm mục đích lưu lại bản tin cuối gửi lỗi và để thực hiện gửi lại trong lần sau
        /// </summary>
        public byte[] LastBytes { get; internal set; }

        public virtual void Dispose() => GC.SuppressFinalize(this);
    }
}
