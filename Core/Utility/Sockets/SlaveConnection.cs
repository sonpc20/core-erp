using Core.Extensions;
using System.ComponentModel;
using System.Linq;
namespace Core.Utility.Sockets
{
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public abstract class SlaveConnection<TConnection, TCenter, TState> : Connection<Msg<TConnection>, TConnection, TCenter, TState>, ISlaveConnection
        where TConnection : Connection<Msg<TConnection>, TConnection, TCenter>, new()
        where TCenter : ISlaveCenter
        where TState : ConnectionState, new()
    {
        /// <summary>
        /// Viết lại hàm gửi bản tin
        /// Trừ bản tin login, tất cả các bản tin khác đều không thực hiện gửi được
        /// Khi mà Slave chưa đăng nhập tới server
        /// </summary>
        public override bool Send<TMsgInfo>(TMsgInfo msgInfo, bool saveState = true, bool userSessionKey = true)
        {
            var result = false;
            if (msgInfo is IMsgLogin || Center.Logged)
                result = base.Send(msgInfo, saveState, userSessionKey);

            // Nếu gửi không thành công thì lưu lệnh lỗi lại để lần đăng nhập tới gửi đi
            if (!result && !(msgInfo is IMsgLogin)) Center.MsgFails.Add(msgInfo);
            return result;
        }

        public void SendMsgFails()
        {
            var fails = Center.MsgFails.ToList();
            Center.MsgFails.Clear();
            fails.Where(c => !(c is IMsgPing)).ForEach(c => Send(c));
        }

        public int TotalFail => Center.MsgFails.Count;
    }

    public interface ISlaveConnection
    {
        /// <summary>
        /// Thực hiện gửi lại các bản tin bị lỗi
        /// </summary>
        void SendMsgFails();

        /// <summary>
        /// Đếm số bản tin gửi đi bị lỗi
        /// </summary>
        int TotalFail { get; }
    }
}
