using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using System;

namespace Core.Business.Entities.WH
{
    public class ItemInventoryWarehouse<T> : ItemInventory<T> where T : ItemInventoryWarehouse<T>, new()
    {
        [Field] public int WarehouseId { set; get; }

        public class QueryUpdateByWarehouse : QueryUpdateBase
        {
            [Where.Equal(AllowDefault = true)] public int WarehouseId { set; get; }
        }
    }

    [TableInfo("[WH.Items.Inventories.Warehouses.ByDays]")]
    public class ItemInventoryWarehouseByDay : ItemInventoryWarehouse<ItemInventoryWarehouseByDay>
    {
        [Field] public DateTime? Date { set; get; }

        public class QueryUpdate : QueryUpdateByWarehouse
        {
            [Where.Equal(AllowDefault = true)] public DateTime? Date { set; get; }

            public static void Exe(int companyId, int companyBranchId, int itemId, int unitId, int warehouseId, DateTime? date,
                decimal? totalQuantity_In, decimal? totalQuantity_Out, decimal? totalQuantity,
                decimal? totalCost_In,     decimal? totalCost_Out,     decimal? totalCost, IDataBaseService service)
            {
                var rowEffected = new QueryUpdate { CompanyId = companyId, CompanyBranchId = companyBranchId, ItemId = itemId, UnitId = unitId, WarehouseId = warehouseId, Date = date }
                    .SetC(f => f.TotalQuantity_In , totalQuantity_In )
                    .SetC(f => f.TotalQuantity_Out, totalQuantity_Out)
                    .SetC(f => f.TotalQuantity    , totalQuantity    )
                    .SetC(f => f.TotalCost_In     , totalCost_In     )
                    .SetC(f => f.TotalCost_Out    , totalCost_Out    )
                    .SetC(f => f.TotalCost        , totalCost        )
                    .Exe(service);

                if (rowEffected == 0) new ItemInventoryWarehouseByDay
                {
                    CompanyId         = companyId        ,
                    CompanyBranchId   = companyBranchId  ,
                    ItemId            = itemId           ,
                    UnitId            = unitId           ,
                    WarehouseId       = warehouseId      ,   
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
    }

    [TableInfo("[WH.Items.Inventories.Warehouses.ByMonths]")]
    public class ItemInventoryWarehouseByMonth : ItemInventoryWarehouse<ItemInventoryWarehouseByMonth>
    {
        [Field] public int Month     { set; get; }
        [Field] public int Year      { set; get; }
        [Field] public int MonthYear { set; get; }

        public class QueryUpdate : QueryUpdateByWarehouse
        {
            [Where.Equal(AllowDefault = true)] public int MonthYear { set; get; }

            public static void Exe(int companyId, int companyBranchId, int itemId, int unitId, int warehouseId, int month, int year, int monthYear,
                decimal? totalQuantity_In, decimal? totalQuantity_Out, decimal? totalQuantity,
                decimal? totalCost_In,     decimal? totalCost_Out,     decimal? totalCost, IDataBaseService service)
            {
                var rowEffected = new QueryUpdate { CompanyId = companyId, CompanyBranchId = companyBranchId, ItemId = itemId, UnitId = unitId, WarehouseId = warehouseId, MonthYear = monthYear }
                    .SetC(f => f.TotalQuantity_In , totalQuantity_In )
                    .SetC(f => f.TotalQuantity_Out, totalQuantity_Out)
                    .SetC(f => f.TotalQuantity    , totalQuantity    )
                    .SetC(f => f.TotalCost_In     , totalCost_In     )
                    .SetC(f => f.TotalCost_Out    , totalCost_Out    )
                    .SetC(f => f.TotalCost        , totalCost        )
                    .Exe(service);

                if (rowEffected == 0) new ItemInventoryWarehouseByMonth
                {
                    CompanyId         = companyId        ,
                    CompanyBranchId   = companyBranchId  ,
                    ItemId            = itemId           ,
                    UnitId            = unitId           ,
                    WarehouseId       = warehouseId      ,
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
    }
}