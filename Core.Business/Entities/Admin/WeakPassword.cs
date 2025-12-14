using Core.Attributes.Validators;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Newtonsoft.Json;

namespace Core.Business.Entities.Admin
{
    [TableInfo("[Core.WeakPasswords]", Name = "Mật khẩu yếu", IconCss = "bi bi-exclamation-circle")]
    public class WeakPassword : MainDb.EntityAuthor<WeakPassword>, IModel<int>, IEntityForLogShowName
    {
        #region Properties
        [FieldIdentity]                                 public int    WeakPasswordId { set; get; }
        [FieldSearch("Mật khẩu yếu"), ValidatorRequire] public string Password       { set; get; }
        #endregion

        [JsonIgnore] public int    Key { set => WeakPasswordId = value; get => WeakPasswordId; }
        [JsonIgnore] public string Name => Password;
    }
}