using Core.DataBase.ADOProvider;
using Core.Utility.Trees;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Core.Business.Entities
{
    public partial class Company : ITreeItem
    {
        public class Tree : Tree<Company> 
        {
            public int              ParentId { set; get; }
            public IDataBaseService Service  { set; get; }

            protected override List<Company> GetData() => new DataSource { ParentId = ParentId, Service = Service }.GetList();
        }

        [JsonIgnore]                                                       public int    TreeItemId     => CompanyId;
        [JsonIgnore, TreeParent(Name = "Công ty cha", Field = "ParentId")] public int    TreeItemParent => ParentId;
                                                                           public string TreeItemName { get => Name; set => Name = value; }
                                                                           public int    TreeLevel    { set; get; }
    }
}