using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using System;
using System.Collections.Generic;

namespace Core.Business.Entities.WH
{
    public class ItemInventory<T> : MainDb.Entity<T> where T : ItemInventory<T>, new()
    {
        #region Properties
        [FieldIdentity] public int      Id                { set; get; } 
        [Field]         public int      CompanyId         { set; get; }
        [Field]         public int      CompanyBranchId   { set; get; }
        [Field]         public int      ItemId            { set; get; }
        [Field]         public int      UnitId            { set; get; }
        [Field]         public decimal? TotalQuantity_In  { set; get; }
        [Field]         public decimal? TotalQuantity_Out { set; get; } 
        [Field]         public decimal? TotalQuantity     { set; get; }
        [Field]         public decimal? TotalCost_In      { set; get; }
        [Field]         public decimal? TotalCost_Out     { set; get; }
        [Field]         public decimal? TotalCost         { set; get; }
        #endregion

        public class QueryUpdateBase : QueryBase.ForCompany
        {
            [Where.Equal(AllowDefault = true)] public int CompanyBranchId { set; get; }
            [Where.Equal(AllowDefault = true)] public int ItemId          { set; get; }
            [Where.Equal(AllowDefault = true)] public int UnitId          { set; get; }
        }
        public class QueryAccumulated : QueryBase.ForCompany, IQueryItemInventoryAccumulated
        {
            [Where.In(Field = nameof(ItemId))] public List<int> ItemIds         { set; get; }
                                               public int       CompanyBranchId { set; get; }
        }
    }

    [Table]
    public class ItemInventoryByDay : ItemInventory<ItemInventoryByDay>
    {
        [Field] public DateTime? Date { set; get; }

        public class QueryUpdate : QueryUpdateBase
        {
            [Where.Equal(AllowDefault = true)] public DateTime? Date { set; get; }

            public static void Exe(int companyId, int companyBranchId, int itemId, int unitId, DateTime? date,
                decimal? totalQuantity_In, decimal? totalQuantity_Out, decimal? totalQuantity, 
                decimal? totalCost_In,     decimal? totalCost_Out,     decimal? totalCost, IDataBaseService service)
            {
                var rowEffected = new QueryUpdate { CompanyId = companyId, CompanyBranchId = companyBranchId, ItemId = itemId, UnitId = unitId, Date = date }
                    .SetC(f => f.TotalQuantity_In,  totalQuantity_In )
                    .SetC(f => f.TotalQuantity_Out, totalQuantity_Out)
                    .SetC(f => f.TotalQuantity,     totalQuantity    )
                    .SetC(f => f.TotalCost_In,      totalCost_In     )
                    .SetC(f => f.TotalCost_Out,     totalCost_Out    )
                    .SetC(f => f.TotalCost,         totalCost        )
                    .Exe(service);

                if (rowEffected == 0) new ItemInventoryByDay 
                { 
                    CompanyId         = companyId        ,
                    CompanyBranchId   = companyBranchId  ,
                    ItemId            = itemId           ,
                    UnitId            = unitId           ,
                    Date              = date             ,
                    TotalQuantity_In  = totalQuantity_In ,
                    TotalQuantity_Out = totalQuantity_Out,
                    TotalQuantity     = totalQuantity    ,
                    TotalCost_In      = totalCost_In     ,
                    TotalCost_Out     = totalCost_Out    ,
                    TotalCost         = totalCost
                }
                .InService(service).Insert();
            }
        }
        public class QueryInRangeDate : QueryAccumulated
        {
            [Where.GreaterOrEqual(Field = "Date")] public DateTime? FromDate { set; get; }
            [Where.LesserOrEqual(Field = "Date")]  public DateTime? ToDate   { set; get; }
        }

        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[WH.Items.Inventories.ByDays]") { }
        }
    }

    [Table]
    public class ItemInventoryByMonth : ItemInventory<ItemInventoryByMonth>
    {
        [Field] public int Month     { set; get; }
        [Field] public int Year      { set; get; }
        [Field] public int MonthYear { set; get; }

        public class QueryUpdate : QueryUpdateBase
        {
            [Where.Equal(AllowDefault = true)] public int MonthYear { set; get; }

            public static void Exe(int companyId, int companyBranchId, int itemId, int unitId, int month, int year, int monthYear,
                decimal? totalQuantity_In, decimal? totalQuantity_Out, decimal? totalQuantity,
                decimal? totalCost_In    , decimal? totalCost_Out    , decimal? totalCost, IDataBaseService service)
            {
                var rowEffected = new QueryUpdate { CompanyId = companyId, CompanyBranchId = companyBranchId, ItemId = itemId, UnitId = unitId, MonthYear = monthYear }
                    .SetC(f => f.TotalQuantity_In , totalQuantity_In )
                    .SetC(f => f.TotalQuantity_Out, totalQuantity_Out)
                    .SetC(f => f.TotalQuantity    , totalQuantity    )
                    .SetC(f => f.TotalCost_In     , totalCost_In     )
                    .SetC(f => f.TotalCost_Out    , totalCost_Out    )
                    .SetC(f => f.TotalCost        , totalCost        )
                    .Exe(service);

                if (rowEffected == 0) new ItemInventoryByMonth
                {
                    CompanyId         = companyId        ,
                    CompanyBranchId   = companyBranchId  ,
                    ItemId            = itemId           ,
                    UnitId            = unitId           ,
                    Month             = month            ,
                    Year              = year             ,
                    MonthYear         = monthYear        ,
                    TotalQuantity_In  = totalQuantity_In ,
                    TotalQuantity_Out = totalQuantity_Out,
                    TotalQuantity     = totalQuantity    ,
                    TotalCost_In      = totalCost_In     ,
                    TotalCost_Out     = totalCost_Out    ,
                    TotalCost         = totalCost
                }
                .InService(service).Insert();
            }
        }

        public class QueryLesserMonthYear : QueryAccumulated
        {
            [Where.LesserOrEqual(AllowDefault = true)] public int MonthYear { set; get; }
        }
        public class QueryInMonthYear : QueryAccumulated
        {
            [Where.Equal(AllowDefault = true)] public int MonthYear { set; get; }
        }
        public class QueryInRangeMonthYear : QueryAccumulated
        {
            [Where.GreaterOrEqual(Field = nameof(MonthYear))] public int FromMonthYear { set; get; }
            [Where.LesserOrEqual(Field  = nameof(MonthYear))] public int ToMonthYear   { set; get; }
        }

        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[WH.Items.Inventories.ByMonths]") { }
        }
    }

    public interface IQueryItemInventoryAccumulated
    {
        int       CompanyId       { set; get; }
        int       CompanyBranchId { set; get; }
        List<int> ItemIds         { set; get; }
    }
    public class ItemInventoryDataAccumulated : IAccumulatedDataItem<string>
    {
        public string  Key      => $"{ItemId}.{UnitId}";
        public decimal InValue  { set => TotalQuantity_In  = value; get => TotalQuantity_In;  }
        public decimal OutValue { set => TotalQuantity_Out = value; get => TotalQuantity_Out; }
        public decimal Total    { set => TotalQuantity     = value; get => TotalQuantity;     } 

        public int     ItemId            { set; get; }
        public int     UnitId            { set; get; }
        public decimal TotalQuantity_In  { set; get; }
        public decimal TotalQuantity_Out { set; get; }
        public decimal TotalQuantity     { set; get; }
        public decimal TotalCost_In      { set; get; }
        public decimal TotalCost_Out     { set; get; }
        public decimal TotalCost         { set; get; }
    }
    public class ItemInventoryAccumulated : IAccumulatedItem<string>
    {
        public string  Key          
        {
            get => $"{ItemId}.{UnitId}"; set 
            {
                var ss = value.Split('.');
                ItemId = Convert.ToInt32(ss[0]);
                UnitId = Convert.ToInt32(ss[1]);
            }
        }
        public decimal Previous         { set; get; }
        public decimal InPeriod_In      { set; get; }
        public decimal InPeriod_Out     { set; get; }
        public decimal InPeriod         { set; get; }
        public decimal Final            { set; get; }

        public decimal PreviousCost     { set; get; }
        public decimal InPeriodCost_In  { set; get; }
        public decimal InPeriodCost_Out { set; get; }
        public decimal InPeriodCost     { set; get; }
        public decimal FinalCost        { set; get; }

        public int     ItemId           { set; get; }
        public int     UnitId           { set; get; }
    }
}