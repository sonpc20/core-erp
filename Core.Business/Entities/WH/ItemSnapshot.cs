using Core.Business.Services;
using Core.DataBase.ADOProvider.Attributes;
using System;

namespace Core.Business.Entities.WH
{
    [Table]
    public class ItemSnapshot : MainDb.Entity<ItemSnapshot>
    {
        #region Properties
        [FieldIdentity] public int       Id                { set; get; }
        [Field]         public int       CompanyId         { set; get; }
        [Field]         public int       CompanyBranchId   { set; get; }
        [Field]         public int       ItemTransactionId { set; get; }
        [Field]         public int       ItemId            { set; get; }
        [Field]         public int       UnitId            { set; get; }
        [Field]         public int       WarehouseId       { set; get; }
        [Field]         public DateTime? Date              { set; get; }
        [Field]         public decimal?  TotalQuantity     { set; get; }
        [Field]         public decimal?  TotalCost         { set; get; }
        [Field]         public decimal?  AvgCost           { set; get; }
        #endregion

        public class QueryByItemTransactionId : QueryBase
        {
            [Where.Equal(AllowDefault = true)] public int ItemTransactionId { set; get; }
        }

        public class Query : QueryBase
        {
            [Where.Equal(AllowDefault = true)] public int ItemId { set; get; }
            [Where.LesserOrEqual] public DateTime? Date { set; get; }

            protected override void OnBeforeBuilding()
            {
                FieldOrder = nameof(Date);
                Dir        = Const.DESC;
            }
        }
        
        public class QueryGetLast : QueryBase
        {
            [Where.Equal(AllowDefault = true)] public int       ItemId      { set; get; }
            [Where.Equal(AllowDefault = true)] public int       UnitId      { set; get; }
            [Where.Equal(AllowDefault = true)] public int       WarehouseId { set; get; }
            [Where.Lesser]                     public DateTime? Date        { set; get; }

            protected override void OnBeforeBuilding()
            {
                FieldOrder = nameof(Date);
                Dir        = Const.DESC;
            }
        }

        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[WH.Items.Snapshots]") { }
        }
    }
}