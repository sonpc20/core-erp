using Core.Attributes;

namespace Core.Utility.Sockets
{
    /// <summary>
    /// Attribute cho các Msg là để chỉ ra Msg sẽ xử lý các MsgInfo đến từ khối nào
    /// Để tránh dùng MsgInfoAttribute nhiều lần thì MsgInfoAttribute nên đặt
    /// vào các class astract mà định nghĩa Msg cho từng luồng. 
    /// Như vậy tất cả các Msg cho luồng đó sẽ luôn có Attribute này
    /// </summary>
    public class MsgAttribute : ClassInfoAttribute
    {
        public MsgFrom MsgFrom { set; get; }
    }
}