namespace Core.Business.Entities.Send.Enum
{
    public enum SendState : byte
    {
        Unknown = 0,
        NeedSend = 1,
        Sending = 2,
        NotSend = 3,
        SendOk = 4,
        SendFail = 5
    }
}