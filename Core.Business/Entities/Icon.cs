using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Newtonsoft.Json;

namespace Core.Business.Entities
{
    [TableInfo("[Core.Icons]", Name = "Biểu tượng")]
    public class Icon : MainDb.Entity<Icon>, IEntityForLogShowName, IModel<int>
    {
        #region Properties
        [FieldIdentity]           public int    IconId    { set; get; }
        [FieldSearch]                              public string IconCode  { set; get; }
        [FieldSearch] public string IconTitle { set; get; }        
        [JsonIgnore]                               public int    Key       { get => IconId; set => IconId = value; }
        [JsonIgnore]                               public string Name => IconTitle;
        #endregion

        public class DataSource : Query<Icon> { }
    }
}