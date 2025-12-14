namespace Core.Utility.Sockets
{
    /// <summary>
    /// Cụ thể hóa là Msg này sẽ phải thuộc Connection nào và chỉ xử lý dữ liệu nhận về Connection ấy
    /// Ví dụ Connection từ mobile lái xe kết nối tới server thì sẽ chỉ có riêng Msg cho Connection này.
    /// <example>
    /// Msg<Client> => nghĩa là Msg dành cho Mobile kết nối tới
    /// Khi đó 
    /// Msg<Client> không thể dùng cho Connection khác, ví dụ như Client
    /// </example>
    /// </summary>
    /// <typeparam name="TConnection">Loại kết nối</typeparam>
    public abstract class Msg<TConnection> : Msg where TConnection : Connection
    {
        public TConnection Connection { set; get; }

        /// <summary>
        /// Có thực hiện giải mã bằng sessionKey để lấy được data content hay không?
        /// </summary>
        public virtual bool UseSessionKey => true;
    }
}
