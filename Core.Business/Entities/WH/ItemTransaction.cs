using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using System;
using System.Collections.Generic;

namespace Core.Business.Entities.WH
{
    public class ItemTransaction : ItemTransaction<ItemTransaction>
    {
        public TAdjust Adjust => TransactionType.GetFieldInfo<Type, TypeAttribute>().Adjust;

        public enum Type : byte
        {
            [Type(Name = "Loại giao dịch", Default = true)]         Unknown    = 0,
            [Type(Name = "Bán hàng",        Adjust = TAdjust.Down)] Sale       = 1,
            [Type(Name = "Mua hàng",        Adjust = TAdjust.Up)]   Purchase   = 2,
            [Type(Name = "Xuất hủy",        Adjust = TAdjust.Down)] Waste      = 3,
            [Type(Name = "Điều chỉnh tăng", Adjust = TAdjust.Up)]   AdjustUp   = 4,
            [Type(Name = "Điều chỉnh giảm", Adjust = TAdjust.Down)] AdjustDown = 5
        }

        public class TypeAttribute : FieldInfoAttribute
        {
            public TAdjust Adjust { set; get; }
        }

        public enum TAdjust : byte
        {
            Unknown = 0,
            Up      = 1,
            Down    = 2
        }

        public class QueryNext : QueryBase.ForCompany
        {
            [Where.Equal]                      public int       ItemId          { set; get; }
            [Where.Equal]                      public int       CompanyBranchId { set; get; }
            [Where.Equal(AllowDefault = true)] public int       UnitId          { set; get; }
            [Where.Equal(AllowDefault = true)] public int       WarehouseId     { set; get; }
            [Where.Greater]                    public DateTime? Date            { set; get; }

            protected override void OnBeforeBuilding()
            {
                FieldOrder = nameof(Date);
                Dir        = Const.ASC;
            }
        }
        public class Query : QueryBase.ForCompany
        {
            [Where.Equal] public int        CompanyBranchId  { set; get; }
            [Where.Equal] public int        ObjectId         { set; get; }
            [Where.Equal] public ObjectType ObjectType       { set; get; }
            [Where.Equal] public int        ObjectDetailId   { set; get; }
            [Where.Equal] public ObjectType ObjectDetailType { set; get; }
        }

        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[WH.Items.Transactions]") { }
        }

        public class Item<TItem> : ItemTransaction<TItem> where TItem : Item<TItem>, new()
        {
            [PropertyInfo("Stt")]     public int      Row         { set; get; }
            [PropertyInfo("Vào kho")] public decimal? QuantityIn  { set; get; }
            [PropertyInfo("Ra kho")]  public decimal? QuantityOut { set; get; }
            [PropertyInfo("Lũy kế")]  public decimal  Accumulated { set; get; }
                                      public RowType? Type        { set; get; }

            public enum RowType : byte
            {
                First = 0,
                Last  = 1
            }
            public class DataSource : QueryBase.ForCompany
            {
                [Where.Equal]                                                                                                             public int       CompanyBranchId { set; get; }
                [Where.Equal]                                                                                                             public int       ItemId          { set; get; }
                [Where.GreaterOrEqual(Field = "Date"), PropertyInfo("Từ ngày"), ValidatorRequire]                                         public DateTime? FromDate        { set; get; }
                [Where.LesserOrEqual(Field = "Date"), PropertyInfo("Đến ngày"), ValidatorRequire, ValidatorDateGreater(nameof(FromDate))] public DateTime? ToDate          { set; get; }

                protected override bool Condition => ItemId > 0;

                protected override void OnAfterGet(List<TItem> data)
                {
                    var toDate       = FromDate.Value.AddSeconds(-1);
                    var fromDate     = toDate.Date.AddMonths(-1);
                    
                    var accumulateds = new ReportItemInventory { CompanyId = CompanyId, CompanyBranchId = CompanyBranchId, ItemIds = new List<int> { ItemId} }.Get(fromDate, toDate);
                    var accumulated  = accumulateds.Count == 0 ? 0 : accumulateds[0].Final;

                    decimal quantityIn  = 0;
                    decimal quantityOut = 0;

                    data.Insert(0, new TItem { InvoiceDescription = "Đầu kỳ", Accumulated = accumulated, Type = RowType.First });
                    
                    data.ForEach(item => 
                    {
                        switch(item.TransactionType.GetFieldInfo<Type, TypeAttribute>().Adjust)
                        {
                            case TAdjust.Up  : quantityIn  += (item.QuantityIn  = item.Quantity) ?? 0; break;
                            case TAdjust.Down: quantityOut += (item.QuantityOut = item.Quantity) ?? 0; break;
                        }

                        accumulated = item.Accumulated = accumulated + (item.QuantityIn ?? 0) - (item.QuantityOut ?? 0);
                    });
                    data.Add(new TItem { InvoiceDescription = "Cuối kỳ", QuantityIn = quantityIn.ZeroToNull(), QuantityOut = quantityOut.ZeroToNull(), Accumulated = accumulated, Type = RowType.Last });
                }
            }
        }

        public class Item : Item<Item> { }
    }

    [ItemTransaction.Table]
    public class ItemTransaction<T> : MainDb.Entity<T>, ICompanyValidate where T : ItemTransaction<T>, new()
    {
        #region Properties
        [FieldIdentity]     public int                  ItemTransactionId  { set; get; }
        [Field]             public int                  CompanyId          { set; get; }
        [Field]             public int                  CompanyBranchId    { set; get; }
        [Field]             public DateTime?            Date               { set; get; } 
        [Field]             public int                  ObjectId           { set; get; }
        [Field]             public ObjectType           ObjectType         { set; get; }
        [Field]             public int                  ObjectDetailId     { set; get; } 
        [Field]             public ObjectType           ObjectDetailType   { set; get; }
        [Field]             public int                  ItemId             { set; get; }
        [Field]             public int                  UnitId             { set; get; }
        [Field]             public int                  WarehouseId        { set; get; }
        [Field]             public ItemTransaction.Type TransactionType    { set; get; }
        [Field]             public decimal?             Quantity           { set; get; }
        [Field]             public decimal?             UnitCost           { set; get; }
        [Field]             public decimal?             UnitCostUsed       { set; get; }
        [Field("Mã phiếu")] public string               InvoiceCode        { set; get; }
        [Field("Ghi chú")]  public string               InvoiceDescription { set; get; }
        #endregion
    }
}