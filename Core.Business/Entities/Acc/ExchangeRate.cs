using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Business.Entities.Acc
{
    [TableInfo("[Acc.ExchangeRates]", Name = "Tỷ giá", TableId = TableId.Acc_ExchangeRates, IconCss = "bi bi-calculator")]
    public partial class ExchangeRate : MainDb.EntityFull<ExchangeRate>, IModel<int>, ICompanyValidate, IEntityForLogShowNameByRef, IVersion
    {
        #region Properties
        [FieldIdentity]                                                                                                                           public int      ExchangeRateId { set; get; }
        [Field("Tiền Tệ", Description = "Loại tiền cần nhập tỷ giá", TypeRef = typeof(Currency)), ValidatorDenyValue0]                            public int      CurrencyId     { set; get; }
        [Field("Tỷ giá", Description = "Tỷ giá quy đổi so với đơn vị cơ bản được cấu hình"), ValidatorRequire, ValidatorRange(RangeType.Greater)] public decimal? Rate           { set; get; }

        [JsonIgnore]                                                                                                                              public int      Key            { get => ExchangeRateId; set => ExchangeRateId = value; }
        [JsonIgnore]                                                                                                                              public int      NameKey     => CurrencyId;
        [JsonIgnore]                                                                                                                              public Type     TypeNameKey => typeof(Currency);

        [PropertyInfo("Tiền Tệ")] public string CurrencyName { set; get; }
        #endregion

        public static decimal? GetRate(int companyId, int currencyId)
        {
            var rate = new Query { CompanyId = companyId, CurrencyId = currencyId }.GetList();
            if (rate == null || rate.Count == 0) return 1;
            return rate.First().Rate;
        }

        public static ExchangeRate Get(int companyId, int currencyId) => new Query { CompanyId = companyId, CurrencyId = currencyId }.GetFirst();

        public class Query : QueryBase.ForCompany
        {
            [Where.Equal] public int CurrencyId { get; set; }
            protected override void OnBuilding() => Join<Currency>().Get(f => f.Name, e => e.CurrencyName);
        }

        [TableInfo("[Acc.ExchangeRates]")]
        public class Item : MainDb.Entity<Item>
        {
            [Field] public int      CurrencyId   { set; get; }
                    public string   CurrencyCode { set; get; }
            [Field] public decimal? Rate         { set; get; }

            public class Query : QueryBase.ForCompany
            {
                [Where.In(Field = "CurrencyId")] public List<int> CurrencyIds { set; get; }
                protected override bool Condition => !CurrencyIds.ListEmpty();
                protected override void OnBuilding() => Join<Currency>().Get(f => f.Code, e => e.CurrencyCode);
            }
        }
    }
}