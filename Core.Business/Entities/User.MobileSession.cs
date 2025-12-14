using Core.Business.Services;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Web.WebBase;
using System;

namespace Core.Business.Entities
{
    public partial class User
    {
        [TableInfo(TableName = "[Users.DeviceSessions]")]
        public class DeviceSession : MainDb.Entity<DeviceSession>
        {
            #region Properties
            [FieldIdentity] public int UserDeviceSessionId { set; get; }
            [Field] public int UserId { set; get; }            
            [Field] public string TokenFireBase { set; get; }
            [Field] public DateTime? DateLogin { set; get; }
            [Field] public Device Device { set; get; }
            [Field] public string DeviceId { set; get; }
            [Field] public string SessionKey { set; get; }
            [Field] public string Token { set; get; }
            #endregion

            public string CreateSessionKey() => $"{UserId}.{Device}.{DeviceId}.{DateLogin.Value.GetSecondFromDateTime()}";

            public class QueryByUser : Query<DeviceSession>
            {
                [Where.Equal(AllowDefault = true)] public int UserId { set; get; }
                [Where.Equal] public string SessionKey { set; get; }
            }
        }
    }
}
