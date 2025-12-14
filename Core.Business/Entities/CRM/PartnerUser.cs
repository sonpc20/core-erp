using Core.Attributes;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Types;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Core.Business.Entities.CRM
{
    public class PartnerUser : PartnerUser<PartnerUser>
    {
        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[CRM.Partners.Users]") { Name = "Người phụ trách"; }
        }
        public class Item : PartnerUser<Item>, IModelForeign<StwId, Item>, IEmpty, IModel<int>
        {
            [JsonIgnore]                public StwId  KeyForeign   { get => PartnerId; set => PartnerId = value; }
                                        public int    Stt          { set; get; }
                                        public bool   Editted      { set; get; }

                                        public string FullName     { set; get; }
                                        public string EmployeeCode { set; get; }
                                        public string UserName     { set; get; }
            [PropertyInfo("Nhân viên")] public string FulleNameEmployeeCode => $"{EmployeeCode} - {FullName}";

            [JsonIgnore]                public bool   IsEmpty => UserId == 0;

            [JsonIgnore] public int Key { get => Id; set => Id = value; }

            public class Query : QueryBase
            {
                [Where.Equal] public StwId PartnerId { set; get; }

                protected override void OnBuilding() => Join<User>().Gets(f => f.FullName, f => f.EmployeeCode, f => f.UserName);
            }

            public List<Item> GetDetails(StwId key) => new Query { PartnerId = key }.GetList();
        }

        public class QueryDelete : QueryBase.ForCompany
        {
            [Where.Equal(AllowDefault = true)] public StwId PartnerId { set; get; }
        }
    }

    [PartnerUser.Table]
    public class PartnerUser<T> : MainDb.Entity<T> where T : PartnerUser<T>, new ()
    {
        #region Properties
        [FieldIdentity]    public int    Id          { set; get; }
        [Field]            public StwId  PartnerId   { set; get; }
        [Field]            public int    UserId      { set; get; }
        [Field("Ghi chú")] public string Description { set; get; }
        #endregion
    }
}