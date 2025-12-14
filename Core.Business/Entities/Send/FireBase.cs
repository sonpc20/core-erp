using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;

namespace Core.Business.Entities.Send
{
    [TableInfo(TableName = "[Send.FireBases]")]
    public class FireBase : Send<FireBase>, IModel<int>
    {
        #region Properties
        [FieldIdentity] public int    FireBaseId    { set; get; }
        [Field]         public string TokenFireBase { set; get; }
        [Field]         public string Title         { set; get; }
        [Field]         public string Body          { set; get; }
                        public int    Key           { get => FireBaseId; set => FireBaseId = value; }
        #endregion

        public class Db : MainDb.Entity<Db>
        {
            public void InsertFromNotifycations(int notificationId, int afterNotLoginMobileNotReceiveNotify) => ExeStoreNoneQuery("sp_Send_FireBases_InsertFromNotifycations", notificationId, afterNotLoginMobileNotReceiveNotify);
        }
    }
}
