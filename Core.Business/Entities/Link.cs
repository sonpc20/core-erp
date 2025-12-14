using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Newtonsoft.Json;

namespace Core.Business.Entities
{
    [TableInfo("[Core.Links]", Name = "Thư viện hữu ích", IconCss = "bi bi-files")]
    public class Link : MainDb.EntityAuthor<Link>, IModel<int>, ICompanyValidate, ICommonSystem, IEntityForLogShowName, IVersion
    {
        #region Properties
        [FieldIdentity]                                                        public int       LinkId       { set; get; }
        [Field("Tên đường dẫn"), ValidatorRequire, ValidatorLength(Max = 300)] public string    Name         { set; get; }
        [Field("Đường dẫn")]                                                   public string    PathLink     { set; get; }
        [Field("Công ty")]                                                     public int       CompanyId    { set; get; }
        [Field("Hệ thống")]                                                    public bool      IsSystem     { set; get; }
        [Field("Ghi chú")]                                                     public string    Description  { set; get; }
        [Field]                                                                public int       Version      { set; get; }
        [Field("Loại đường dẫn")]                                              public Type      LinkType     { set; get; }
        [Field("Đường link")]                                                  public string    ExternalLink { set; get; }

        [PropertyInfo("Đường dẫn")] public string FinalPath
        {
            get
            {
                switch(LinkType)
                {
                    case Type.ExternalLink: return ExternalLink;
                    case Type.Library     : return PathLink;
                }
                return string.Empty;
            }
        }

        [JsonIgnore] public int Key { get => LinkId; set => LinkId = value; }
        #endregion        

        public enum Type : byte
        {
            [FieldInfo("Loại thư viện", Default = true)] Unknown      = 0,
            [FieldInfo("Link ngoài")]                    ExternalLink = 1,
            [FieldInfo("Thư viện")]                      Library      = 2
        }

        public class DataSource : Query<Link>, ICompanyValidate
        {
            new public int  CompanyId      { set; get; }
                public bool IsCompanyAdmin { set; get; }

            protected override void OnBuilding()
            {
                if (CompanyId > 0)
                {
                    if (IsCompanyAdmin) On(w => w.AndEq(e => e.CompanyId, CompanyId));
                    else On(w => w.AndAlso(b => b.AndEq(e => e.CompanyId, CompanyId).OrEq(e => e.IsSystem, true)));
                }
            }
        }
    }
}