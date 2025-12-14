using Core.Utility.Sockets.Crypts;
using System;
using System.Collections.Generic;

namespace Core.Utility.Sockets
{
    public abstract class Protocol
    {
        public abstract IEnumerable<byte[]> Split(byte[] data); // Phân tách bản tin nhận được khi thiết bị gửi
        public abstract bool IsValid(byte[] packet);
        public abstract IProtocolContent CreateProtocolContent(byte[] packet);
        public abstract byte[] CreatePacket(IMsgInfo msgInfo, ICrypter crypter, string sessionKey);
    }

    public interface IProtocolContent
    {
        ICrypter Crypter { set; get; }
        string SessionKey { set; get; }

        short Id { get; }
        byte[] Code { get; }
        DateTime Date { get; }

        void Deserialize(IMsgInfo msgInfo);
    }

    public abstract class ProtocolContent : IProtocolContent
    {
        private byte[] packet = null;
        public byte[] Packet
        {
            set
            {
                packet = value;
                OnInit();
            }
            get => packet;
        }

        protected virtual void OnInit() { }

        public byte[] Code { protected set; get; }
        public ICrypter Crypter { set; get; }
        public DateTime Date { protected set; get; }
        public short Id { protected set; get; }
        public string SessionKey { set; get; }

        public abstract void Deserialize(IMsgInfo msgInfo);
    }
}