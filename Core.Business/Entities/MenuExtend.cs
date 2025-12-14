using Core.Attributes.Validators;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Newtonsoft.Json;

namespace Core.Business.Entities
{
    [TableInfo("[Core.MenuExtends]", Name = "Menu mở rộng", NeedValidateDelete = true)]
    public class MenuExtend : MainDb.EntityAuthor<MenuExtend>, IModel<int>, ICompanyValidate, IVersion, IEntityForLogShowName
    {
        #region Properties
        [FieldIdentity]                                                   public int    MenuExtendId { set; get; }
        [Field]                                                           public int    CompanyId    { set; get; }
        [Field]                                                           public int    Version      { set; get; }
        [Field("Kích hoạt")]                                              public bool   Activated    { set; get; }
        [Field("Tên menu"), ValidatorRequire, ValidatorLength(Max = 200)] public string MenuName     { set; get; }

        [Field("Biểu tượng", TypeRef = typeof(Icon))]                     public int    IconId       { set; get; }
                                                                          public string IconCode     { set; get; }

        [Field("Ảnh"), ValidatorLength(Max = 400)]                        public string IconPath     { set; get; }
        [Field("Đường dẫn"), ValidatorLength(Max = 400)]                  public string Link         { set; get; }
        [JsonIgnore]                                                      public int    Key { get => MenuExtendId; set => MenuExtendId = value; }
        [JsonIgnore]                                                      public string Name => MenuName;
        #endregion

        public class DataSource : QueryBase.ForCompany
        {
            protected override void OnBuilding()
            {
                JoinLeft<Icon>().Get(f => f.IconCode);
            }
        }
    }
}