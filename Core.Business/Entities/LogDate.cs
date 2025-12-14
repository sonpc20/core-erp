using Core.Business.Entities.Workers;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using System;

namespace Core.Business.Entities
{
    public class LogDate<TLogDate> : MainDb.Entity<TLogDate> where TLogDate : ModelBase, new()
    {
        #region Properties
        [FieldIdentity] public int       Id          { set; get; }
        [Field]         public DateTime? Date        { set; get; }
        [Field]         public DateTime? CreatedDate { set; get; }
        #endregion

        public class QueryLastestLog : QueryBase
        {
            protected override void OnBeforeBuilding()
            {
                FieldOrder = nameof(CreatedDate);
                Dir        = Const.DESC;
            }
        }
    }

    public class LogDateCompany<TLogDateCompany> : WorkerItem<TLogDateCompany> where TLogDateCompany : LogDateCompany<TLogDateCompany>, new ()
    {

    }
}