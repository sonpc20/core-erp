using Core.Web.WebBase;
using System;
using System.Collections.Generic;
namespace Core.Attributes.Validators
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public abstract class ValidatorAttribute : Attribute
    {
        public int                        Stt        { set;         get; }
        protected object                  Value      { get; private set; }
        protected string                  FieldName  { get; private set; } = string.Empty;
                                          
        public Type                       ObjectType { set;         get; }
        
        public Dictionary<string, object> Data       { set;         get; }

        public void SetData(object value, string fieldName)
        {
            Value     = value;
            FieldName = fieldName;
        }
        public abstract bool     Validate();
        public abstract string   GetMessage();
        public abstract object[] GetDataFormats();
    }

    public enum ValidatorStatus
    {
        Valid   = 0,
        InValid = 1
    }

    public class ValidatorMessage
    {
        public ValidatorStatus Status      { set; get; }
        public string          Message     { set; get; }
        public string          FieldName   { set; get; }
        public object[]        DataFormats { set; get; }

        public bool IsValid => Status == ValidatorStatus.Valid;

        public static ValidatorMessage GetDefault() => new ValidatorMessage { Status = ValidatorStatus.Valid, Message = "Validated" };
    }

    public class ValidatorException : Exception, IExceptionMessage
    {
        public ValidatorMessage ValidatorMessage { get; } = null;
        public object[] DataFormats => ValidatorMessage?.DataFormats;

        public ValidatorException(ValidatorMessage validatorMessage) : base(validatorMessage.Message) => ValidatorMessage = validatorMessage;
        public ValidatorException(string fieldName, string message, params object[] dataFormats) : base(message) => ValidatorMessage = new ValidatorMessage
        {
            FieldName   = fieldName,
            Message     = message,
            Status      = ValidatorStatus.InValid,
            DataFormats = dataFormats
        };
    }
}