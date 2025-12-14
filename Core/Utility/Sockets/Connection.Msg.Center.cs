using Core.Extensions;
using Core.Forms;
using Core.Utility.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Utility.Sockets
{
    /// <summary>
    /// Cụ thể lại Connection là Connection này sẽ chỉ chấp nhận những tập lệnh TMsg xử lý riêng cho Connection này.    
    /// Center cũng có nhiều loại ví dụ như Center dành cho các kết nối từ lái xe
    /// Center dành cho những kết nối từ khách hàng.
    /// Vì vậy Connection cũng phải xác định sẽ nó là nằm trên Center nào. Ví dụ Connection từ Driver đến thì nó chỉ được khai báo tại Center driver
    /// => Connection từ Driver sẽ không thể được khai báo sử dụng tại Center Customer hay tại một Center nào khác
    /// Hiểu nôm na là Connection có tập lệnh TMsg phục vụ cho chính nó và được khai báo trên TCenter
    /// </summary>
    /// <typeparam name="TMsg">Loại lệnh cần xử lý bản tin gửi về</typeparam>
    /// <typeparam name="TConnection">Loại connection mà TMsg phụ thuộc</typeparam>
    /// <typeparam name="TCenter">Center mà Connection được khai báo</typeparam>
    public abstract class Connection<TMsg, TConnection, TCenter> : Connection<TCenter>
        where TMsg : Msg<TConnection>
        where TConnection : Connection
        where TCenter : ICenter
    {
        public Connection() : base() => CreateMsgs();

        /// <summary>
        /// Hiển thị thông báo lên màn hình của Center.
        /// Mỗi một Center đều có Console để hiển thị msg => các nơi muốn bắn thông báo lên console
        /// có thể gọi phương thức này. Tuy nhiên. Nếu tại các Center không bật lựa chọn hiển thị thông báo
        /// thì việc gọi phương thức này là vô nghĩa.
        /// => Hạn chế dùng và chỉ gọi khi nào cần thiết vì nhiều Thread cùng truy xuất lên console sẽ gây chậm và đơ chương trình
        /// </summary>
        /// <param name="msg"></param>
        public override void ShowMessage(string msg) => Center.ShowMessage(msg);

        /// <summary>
        /// Danh sách các Msg được Connection lưu trữ chờ đợi bản tin nhận về để xử lý
        /// Mỗi một Msg đã được xác định bởi key (short) chính là mã bản tin
        /// Khi một bản tin được gửi về. Đúng mã bản tin nào thì Msg sẽ được lấy từ dictionary ra và xử lý.
        /// </summary>
        private readonly Dictionary<short, TMsg> msgs = new Dictionary<short, TMsg>();

        /// <summary>
        /// Khởi tạo và đưa msg vào danh sách msgs
        /// Chú ý phương thức này nên được gọi trong CreateMsgs của class kế thừa.
        /// Tuy nhiên đây là phương thức đã lỗi thời từ phiên bản staxi và sẽ không được sử dụng nữa.
        /// Vì đã được cải tiến cho việc tự nhận biết Connection từ luồng nào thì sẽ có những Msg nào rồi.
        /// </summary>        
        protected void AddMsg<TMsgCrete>() where TMsgCrete : TMsg, new()=> AddMsg(new TMsgCrete { });

        /// <summary>
        /// Đưa một Msg cụ thể vào dictionary msgs
        /// Trước khi thêm msg, gán msg.Connection = this => lúc đó Msg<TConnection> phát huy tác dụng
        /// Là biết được tôi là Msg xử lý cho Connection này. 
        /// Việc tham chiếu này là vô cùng quan trọng. Để trong xử lý của Msg có thể truy xuất ngược lên Connection
        /// Và từ đó mà có thể kiểm tra được trạng thái của Connection, đọc được các tham số của Center v.v...
        /// </summary>
        /// <typeparam name="TMsgCrete"></typeparam>
        /// <param name="msg"></param>
        protected void AddMsg<TMsgCrete>(TMsgCrete msg) where TMsgCrete : TMsg
        {
            msg.Connection = this as TConnection;
            msgs[msg.MsgId] = msg;
        }

        /// <summary>
        /// CreateMsgs sẽ nhận biết luồng bản tin và tạo được tập msgs tương ứng
        /// Phương thức này có thể overide lại. Tuy nhiên ko cần thiết.
        /// Chú ý một điều cực kỳ quan trọng. 
        /// 1. các Msg cho dù có đánh Attribute MsgAttribute, nhưng là Astract sẽ không được gọi.
        /// 2. các Msg là Generic không phải abstract thì CreateMsgs sẽ bắn ra Exception
        /// </summary>
        protected virtual void CreateMsgs()
        {
            var msgByFrom = MsgFrom.GetMsgs(GetType()).Select(t => t.CreateInstance<TMsg>());
            msgByFrom.ForEach(msg => AddMsg(msg));
        }

        /// <summary>
        /// Chỉ định Connection đến từ luồng nào. Ví dụ
        /// Connection đến từ Mobile lái xe tới server => 
        /// khi đó CreateMsgs sẽ nhận biết luồng bản tin và tạo được tập msgs tương ứng
        /// </summary>
        protected abstract MsgFrom MsgFrom { get; }

        /// <summary>
        /// Xử lý bản tin được gửi đến
        /// Các bước xử lý gồm: 
        /// 1. Xác định được mã bản tin để từ đó tìm được msg xử lý phù hợp trong dictonary msgs
        /// 2. Lấy được nội dung bản tin
        /// 3. Trước khi đưa bản tin vào msg xử lý phải thực hiện giải mã
        /// </summary>
        /// <param name="packet"></param>
        sealed protected override void Process(byte[] packet)
        {
            var pc = Protocol.CreateProtocolContent(packet);
            if (pc == null) return;

            var msg = msgs.TryGet(pc.Id);
            if (msg == null) return;

            pc.Crypter = Crypter;
            pc.SessionKey = msg.UseSessionKey ? State.SessionKey : string.Empty;

            try
            {
                msg.Process(pc);
            }
            catch (Exception ex)
            {
                FileHelper.WriteLog("Process",
                      "Crypter: " + Crypter.GetType().FullName + Environment.NewLine
                    + " - DateCreated: " + DateCreated + Environment.NewLine
                    + " - SessionKey: " + (State.SessionKey.IsNull() ? string.Empty : Encoding.UTF8.GetBytes(State.SessionKey).JoinString(b => b)) + Environment.NewLine
                    + " - ConnectionState: " + State + Environment.NewLine
                    + " - Msg: " + pc.Id + Environment.NewLine
                    + " - MessageCode: " + pc.Code.JoinString(b => b) + Environment.NewLine
                    + " - Exception: " + ex.Message + Environment.NewLine
                    + " - StackTrace: " + ex.StackTrace + Environment.NewLine
                    + " - SessionKey IsNull: " + State.SessionKey.IsNull() + Environment.NewLine
                    + " - Exception Type: " + ex.GetType() + Environment.NewLine);
            }
        }

        public override void Dispose()
        {
            try { msgs.ForEach(c => c.Value.Dispose()); }
            catch (Exception ex) { FileHelper.WriteLog(ex); }
            base.Dispose();
        }
    }
}