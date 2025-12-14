using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;

namespace Core.Business.Entities.Send
{
    [TableInfo("[Send.Sms]")]
    public class Sms : Send<Sms>, IModel<int>
    {
        #region Properties
        [FieldIdentity] public int    SmsId   { set; get; }
        [Field]         public string Message { set; get; }
        [Field]         public string ToPhone { set; get; }
                        public int    Key     { get => SmsId; set => SmsId = value; }
        #endregion
    }
}