using Core.Utility.MsgSerialize;

namespace Core.Utility.Sockets
{
    /// <summary>
    /// Cụ thể hóa Msg sẽ thuộc Connection nào và sẽ xử lý bản tin nào được được gửi đến
    /// Tại Class này, msg sẽ không quan tâm tới mảng byte nhận về nữa
    /// Thay vào đó nhờ TMsgInfo đã có phương thức Deserialize
    /// Vì vậy khi mảng byte được nhận về thì ngay lập tức được Parse ra thông tin đối tượng TMsgInfo.
    /// Việc xử lý bản tin nhận về sẽ làm việc hoàn toàn với đối tượng thông qua phương thức DoMsg
    /// </summary>
    /// <typeparam name="TConnection">Loại Connection</typeparam>
    /// <typeparam name="TMsgInfo">Loại bản tin mà Msg sẽ nhận để xử lý</typeparam>    
    public abstract class Msg<TConnection, TMsgInfo> : Msg<TConnection>
        where TConnection : Connection
        where TMsgInfo : IMsgInfo, new()
    {
        /// <summary>
        /// Xử lý MsgInfo
        /// Đây là phương thức người lập trình cuối không cần quan tâm mảng byte nhận về
        /// Chỉ việc làm việc với đối tượng TMsgInfo
        /// </summary>
        /// <param name="msg"></param>
        protected abstract void DoMsg(TMsgInfo msg);

        /// <summary>
        /// Bản thân TMsgInfo đã có mã bản tin MsgType
        /// Vì vậy tại Class này MsgId sẽ dùng luôn MsgType để map giữa Msg và MsgInfo
        /// Có nghĩa là map Msg nào thì xử lý MsgInfo nào được gửi đến
        /// </summary>
        public override short MsgId => Singleton<TMsgInfo>.Inst.MsgType;

        /// <summary>
        /// Xử lý dữ liệu nhận về
        /// </summary>
        sealed public override void Process(IProtocolContent pc)
        {            
            using (var msg = new TMsgInfo())
            {
                try { pc.Deserialize(msg); }
                catch (SerializeException se)
                {
                    Connection.OnErrorDeserialize(se.Type, se.Value);
                    return;
                }

                msg.Date = pc.Date;
                msg.Code = pc.Code;

                DoMsg(msg);

                if (!(msg is IMsgPing))
                {
                    // Có hiển thị thông báo gửi Message thành công lên màn hình Console
                    if (Connection.NeedShowMessage) Connection.ShowMessage($"Đã nhận {Connection.State}: {msg}");

                    //// Ghi log bản tin gửi đi => test gửi sai lệch byte
                    //if (Connection.NeedLog) ;
                }
            }
        }

        /// <summary>
        /// Key để thực hiện log
        /// </summary>
        protected virtual string KeyLog => null;
    }
}