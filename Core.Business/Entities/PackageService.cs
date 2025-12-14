using Core.Attributes;
using Core.Attributes.Validators;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Web.WebBase.HtmlBuilders;

namespace Core.Business.Entities
{
    [TableInfo(MainDbTable.PackageServices, Name = "Gói dịch vụ", NeedValidateDelete = true, IconCss = "bi bi-box")]
    [TableExcludeValidateDelete("[PackageServiceModules]")]
    public class PackageService : MainDb.Entity<PackageService>, IModel<int>
    {
        #region Properties
        [FieldIdentity, DataValueField0]                                                                              public int    PackageServiceId   { set; get; }
        [FieldSearch("Tên dịch vụ", Description = "Tên gói dịch vụ"), ValidatorRequire, DataTextField("Gói dịch vụ")] public string Name               { set; get; }
        
        [Field("Mẫu bảng tin của")]                                                                                   public int    UserIdForDashBoard { set; get; }
        [Field("Bảng tin")]                                                                                           public string DashBoardTabIds    { set; get; }
        #endregion

        [PropertyInfo("Stt")]                                                                                         public int    Row                { get; set; }
        public int Key
        {
            get => PackageServiceId;
            set => PackageServiceId = value;
        }
    }
}