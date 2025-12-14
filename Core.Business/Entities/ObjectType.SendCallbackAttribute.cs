using Core.Attributes;
using Core.Business.Entities.Send;
using Core.Utility;
using System;

namespace Core.Business.Entities
{
    public abstract partial class SendCallbackAttribute : FieldInfoAttribute
    {
        private CallbackProvider callbackProvider = null;
        public CallbackProvider CallbackProvider
        {
            get
            {
                if (callbackProvider == null) callbackProvider = CreateCallbackProvider();
                return callbackProvider;
            }
        }
        protected abstract CallbackProvider CreateCallbackProvider();
    }
    public static class SendCallbackExtension
    {
        public static void OnCallbackProvider(this ObjectType objectType, Action<CallbackProvider> action)
        {
            if (objectType == ObjectType.Unknown) return;
            var otc = EnumHelper<ObjectType, SendCallbackAttribute>.Inst.GetAttribute(objectType);
            if (otc == null) return;
            var callbackProvider = otc.CallbackProvider;
            if (callbackProvider != null) action(callbackProvider);
        }
    }
}