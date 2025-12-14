using Core.Attributes;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
namespace Core.Business.Entities
{
    [TableInfo(MainDbTable.UserConfigs, Name="Cấu hình người dùng")]
    public class UserConfig : MainDb.Entity<UserConfig>, IModel<int>
    {
        #region properties
        [FieldIdentity]         public int   UserConfigId { set; get; }
        [Field]                 public int   UserId       { set; get; }
                                                          
        [Field("Vĩ độ")]        public float MapCenterLat { set; get; }
        [Field("Kinh độ")]      public float MapCenterLng { set; get; }
        [Field("Loại bản đồ")]  public int   MapTypeId    { set; get; }
        [Field("Mức Zoom")]     public int   MapZoom      { set; get; }
        #endregion

        public static UserConfig GetByUserId           (int userId) => Inst.SelectFirst(u => u.UserId == userId);
        public static UserConfig GetByUserIdWithDefault(int userId) => GetByUserId(userId) ?? GetByUserId(0);

        public int Key
        {
            get => UserConfigId;
            set => UserConfigId = value;
        }
    }
}