using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Newtonsoft.Json;

namespace Core.Business.Entities.WH
{
    public class Item : Item<Item>
    {
        public class TableAttribute : TableInfoAttribute 
        {
            public TableAttribute() : base("[WH.Items]") { }
        }
    }

    [Item.Table]
    public class Item<TItem> : MainDb.Entity<TItem>, ICompanyValidate, IModel<int> where TItem : Item<TItem>, new()
    {
        #region Properties
        [FieldIdentity] public int        ItemId     { set; get; }
        [Field]         public int        CompanyId  { set; get; }
        [Field]         public int        ObjectId   { set; get; }
        [Field]         public ObjectType ObjectType { set; get; }
        [Field]         public string     ItemName   { set; get; }
        [Field]         public string     ItemCode   { set; get; }
        [JsonIgnore]    public int        Key        { get => ItemId; set => ItemId = value; }
        #endregion
    }
}