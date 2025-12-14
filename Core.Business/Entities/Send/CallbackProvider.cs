using Core.Business.Entities.Send.Enum;
using Core.Extensions;
namespace Core.Business.Entities.Send
{
    public abstract partial class CallbackProvider
    {
        public abstract void DoCallback(int key, ISendCmd sendCmd, SendResult result, CompanySetting setting);
    }
    public abstract class CallbackProvider<T> : CallbackProvider
    {
        public sealed override void DoCallback(int key, ISendCmd sendCmd, SendResult result, CompanySetting setting)
        {
            var data = sendCmd.TypeJson.JsonToObject<T>();
            OnCallback(key, data, result, setting);
        }
        protected abstract void OnCallback(int key, T data, SendResult result, CompanySetting setting);
    }
}