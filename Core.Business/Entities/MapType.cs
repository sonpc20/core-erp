using Core.DataBase.ADOProvider.Attributes;
namespace Core.Business.Entities
{
    [TableInfo(TableName = MainDbTable.MapTypes, Name="Loại bản đồ")]
    public class MapType : MainDb.Entity<MapType>
    {
        [FieldIdentity]
        public int MapTypeId { set; get; }

        [Field]
        public string Name { set; get; }
    }
}
