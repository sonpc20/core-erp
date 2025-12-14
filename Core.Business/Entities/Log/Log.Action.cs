using Core.Attributes;
using Core.Business.Mappers;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Newtonsoft.Json;
using System;

namespace Core.Business.Entities.Log
{
    [TableInfo("[LOG.Action]", Name="Log hoạt động")]
    public class Log : MainDb.Entity<Log>, IModel<int>
    {
        #region properties
        [FieldIdentity]              public int      LogID       { set; get; }
                                                     
        [Field]                      public int      UserId      { set; get; }
        [Field]                      public int      CompanyId   { set; get; }
                                     
        [Field("IP Address")]        public string   Ip          { set; get; }
        [Field("Ngày thay đổi")]     public DateTime DateInsert  { set; get; }
        [Field("Nội dung")]          public string   Description { set; get; }
                                     
        [Field]                      public string   Content     { set; get; }
        [Field]                      public int      ObjectId    { set; get; }
        [Field]                      public int      TableId     { set; get; }

        [Field]                      public string   Types       { set; get; }
        #endregion                   

        [PropertyInfo("Stt")]        public int      Row         { set; get; }
        [PropertyInfo("Người dùng")] public string   FullName    { set; get; }
        [JsonIgnore]                 public int      Key         { get => LogID; set => LogID = value; }

        public class DataSource : QueryBase.ForCompany
        {
            [Where.Greater(Field = "DateInsert")][DateMapper(Name = "Từ ngày")]  public DateTime? StartTime { set; get; }
            [Where.Lesser (Field = "DateInsert")][DateMapper(Name = "Đến ngày")] public DateTime? EndTime   { set; get; }
            
            [Where.Equal] public int UserId   { set; get; }
            [Where.Equal] public int ObjectId { set; get; }
            [Where.Equal] public int TableId  { get; set; }

            protected override void OnBuilding()
            {
                Join<User>().Get(f => f.FullName);
            }
        }
    }
}