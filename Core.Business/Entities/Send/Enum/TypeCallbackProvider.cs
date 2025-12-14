using Core.Attributes;
using System;
using Core.Extensions;
namespace Core.Business.Entities.Send.Enum
{
    public enum TypeCallbackProvider
    {
        Unknown = 0
    }

    public class TypeCallbackProviderAttribute : FieldInfoAttribute
    {
        public Type TypeOfProvider { set; get; }

        private CallbackProvider callbackProvider = null;
        public CallbackProvider CallbackProvider
        {
            get
            {
                if (callbackProvider == null) callbackProvider = TypeOfProvider.CreateInstance<CallbackProvider>();
                return callbackProvider;
            }
        }
    }
}
