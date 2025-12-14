using Core.Attributes;
using Core.Business.Enums;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Newtonsoft.Json;

namespace Core.Business.Entities
{
    [TableInfo(TableName = "[GlobalConfigs]", Name = "Cấu hình chung")]
    public class GlobalConfig : MainDb.Entity<GlobalConfig>, IModel<int>, IConfig
    {
        #region Properties
        [FieldIdentity]                                        public int    GlobalConfigId          { set; get; }
        [Field, Config("Server Api Url")]                      public string ServerApiBaseUrl        { set; get; }
        [Field, ConfigPackageService("Gói dịch vụ mặc định")]  public int    PackageServiceIdDefault { set; get; }
        [Field, ConfigYesNo("Sử dung Worker WebCenter ở IIS")] public YesNo  RunWorkerInWeb          { set; get; }
        [Field]                                                public string VersionMobileAndroid    { set; get; }
        [Field]                                                public string VersionMobileIOS        { set; get; }
                                                                                                     
        [Field, Config("CopyRight")]                           public string CopyRight               { set; get; }
        [Field, Config("Design By")]                           public string DesignBy                { set; get; }
        [Field, Config("Link Design By")]                      public string LinkDesignBy            { set; get; }
                                                                                                     
        [Field, ConfigFile("Đường dẫn Favico")]                public string Favico                  { set; get; }
                                                                                                     
        [Field, Config("Tên công ty")]                         public string CompanyName             { set; get; }
                                                                                                     
        [Field, Config("Link Google")]                         public string Link_Google             { set; get; }
        [Field, Config("Link Facebook")]                       public string Link_Facebook           { set; get; }
        [Field, Config("Link GitHub")]                         public string Link_GitHub             { set; get; }
        [Field, Config("Link Lindedin")]                       public string Link_Linkedin           { set; get; }
                                                                                                     
        [Field, ConfigPageLogin("Cấu hình trang Login")]       public string PageLoginConfigInfoJson { set; get; }
        private PageLoginConfigInfo pageLoginConfig = null;
        [JsonIgnore] public PageLoginConfigInfo PageLoginConfig
        {
            get
            {
                if (pageLoginConfig == null) pageLoginConfig = PageLoginConfigInfoJson.JsonToObject<PageLoginConfigInfo>() ?? new PageLoginConfigInfo();
                return pageLoginConfig;
            }
        }
        #endregion

        public void Format() { }

        public static GlobalConfig Empty = new GlobalConfig();
        public int Key
        {
            get => GlobalConfigId;
            set => GlobalConfigId = value;
        }

        public static GlobalConfig Get()
        {
            var config = Inst.GetFirst();
            config.Format();
            return config;
        }

        public class PageLoginConfigInfo
        {
            [PropertyInfo("Kiểu giao diện")]  public byte   LoginUI          { set; get; }
            [PropertyInfo("Tiêu đề")]         public string LoginTitle       { set; get; }
            [PropertyInfo("Đường dẫn Logo")]  public string Logo             { set; get; }
            [PropertyInfo("Chiều cao Logo")]  public int    LogoHeight       { set; get; }
            [PropertyInfo("Màu thương hiệu")] public string ColorBrand       { set; get; }
            [PropertyInfo("Màu nút bấm")]     public string ColorButton      { set; get; }
            [PropertyInfo("Ảnh nền")]         public string BgImagePageLogin { set; get; }
        }
    }
}