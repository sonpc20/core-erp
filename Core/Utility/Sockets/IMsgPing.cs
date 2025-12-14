namespace Core.Utility.Sockets
{
    /// <summary>
    /// Đánh dấu xem MsgInfo nào là lệnh Ping.
    /// Mục đích các lệnh Ping thì không ghi ra log màn hình
    /// Để tiện việc theo dõi. 
    /// </summary>
    public interface IMsgPing
    {
    }

    /// <summary>
    /// Đánh đâu MsgInfo nào là để thực hiện đăng nhập
    /// </summary>
    public interface IMsgLogin
    {

    }
}
