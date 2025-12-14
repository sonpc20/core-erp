using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using System;
using System.Collections.Generic;

namespace Core.Business.Entities.Send
{
    public abstract partial class Send<TSend> : MainDb.Entity<TSend>, ISendCmd where TSend : ModelBase, ISendCmd, new()
    {
        #region Properties
        [Field] public int        CompanyId       { set; get; }
        [Field] public DateTime?  DateNeedSend    { set; get; }
        [Field] public DateTime?  DateSend        { set; get; }
        [Field] public int        TotalSend       { set; get; }
        [Field] public int        TotalFail       { set; get; }
        [Field] public bool       SendOk          { set; get; }
        [Field] public bool       Cancel          { set; get; }
        [Field] public DateTime?  CreatedDate     { set; get; }
        [Field] public int        CreatedByUserId { set; get; }
        [Field] public string     TypeJson        { set; get; }

        // Id của Log theo từng module gửi
        [Field] public int        ObjectId        { set; get; }
        [Field] public ObjectType ObjectType      { set; get; }
        [Field] public string     Exception       { set; get; }

        public void SaveResult() => Update(nameof(SendOk), nameof(Cancel), nameof(Exception), nameof(TotalSend), nameof(TotalFail));

        public class Source : MainDb.Entity<Source>, ISourceSend<TSend>
        {
            public List<TSend> GetData() => ExeStoreToList<TSend>("sp_Send_GetData", Send<TSend>.Inst.GetTableName());
        }
        #endregion
    }
    public interface ISourceSend<TSend>
    {
        List<TSend> GetData();
    }
    public interface ISendCmd : ICompanyValidate
    {
        DateTime?  DateNeedSend { set; get; }
        DateTime?  DateSend     { set; get; }

        int        TotalSend    { set; get; }
        int        TotalFail    { set; get; }
        bool       SendOk       { set; get; }
        bool       Cancel       { set; get; }
        string     TypeJson     { set; get; }

        int        ObjectId     { set; get; }
        ObjectType ObjectType   { set; get; }
        string     Exception    { set; get; }

        void SaveResult();
    }
}