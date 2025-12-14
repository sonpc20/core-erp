using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Utility;

namespace Core.Business.Entities.Send
{
    [TableInfo(TableName = "[Send.Emails]")]
    public class Email : Send<Email>, IMsgContent, IModel<int>
    {
        #region Properties
        [FieldIdentity] public int    EmailId { set; get; }
        [Field]         public string Subject { set; get; }
        [Field]         public string Body    { set; get; }
        [Field]         public string ToEmail { set; get; }
                        public int    Key     { get => EmailId; set => EmailId = value; }
        #endregion
    }
}