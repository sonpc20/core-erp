namespace Core.Business.Entities.Send.Enum
{
    public enum SendResult : byte
    {
        Ok = 0,
        Fail = 1,
        Cancel = 2
    }
    public static class SendResultExtension
    {
        public static SendState ConvertResult(this SendResult result)
        {
            switch (result)
            {
                case SendResult.Ok: return SendState.SendOk;
                case SendResult.Fail: return SendState.SendFail;
                case SendResult.Cancel: return SendState.NotSend;
                default: return SendState.Unknown;
            }
        }
    }
}