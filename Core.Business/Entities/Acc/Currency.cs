using Core.Attributes.Validators;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;

namespace Core.Business.Entities.Acc
{
    [TableInfo("[Acc.Currencies]", Name = "Loại tiền", NeedValidateDelete = true, IconCss = "bi bi-currency-exchange")]    
    [ColumnForeignKey("BaseCurrencyId")]
    public partial class Currency : MainDb.EntityFull<Currency>, IModel<int>, IEntityForLogShowName
    {
        #region Properties
        [FieldIdentity, DataValueField0]                                                                     public int    CurrencyId  { set; get; }
        [FieldSearch("Loại tiền"), DataTextField("Loại tiền"), ValidatorRequire, ValidatorLength(Max = 250)] public string Name        { set; get; }
        [FieldSearch("Mã tiền"), DataTextField("Loại tiền"), ValidatorRequire, ValidatorLength(Max = 5)]     public string Code        { set; get; }
        [FieldSearch("Ký hiệu"), ValidatorRequire, ValidatorLength(Max = 5)]                                 public string Symbol      { set; get; }
        [FieldSearch("Tên"), ValidatorRequire, ValidatorLength(Max = 10)]                                    public string Text        { set; get; }
        [Field("Ghi chú"), ValidatorLength(Max = 2000)]                                                      public string Description { set; get; }
        [JsonIgnore]                                                                                         public int    Key         { set => CurrencyId = value; get => CurrencyId; }
        #endregion
    }
}