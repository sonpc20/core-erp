namespace Core.Utility.Sockets
{
    /// <summary>
    /// Enum định nghĩa các luồng bản tin trong hệ thống
    /// Các Msg sẽ được đánh dấu là sẽ xử lý IMsgInfo được đi từ khối nào đến
    /// Việc đánh dấu này sẽ tránh cho sự nhầm lẫn xử lý nhầm các MsgInfo từ các khối khác. 
    /// Và chỉ định là Msg này sẽ chỉ xử lý cho các MsgInfo đến từ một khối duy nhất
    /// </summary>
    public enum MsgFrom
    {
        ECabinetToServer = 0
    }
}
