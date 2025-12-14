using Core.Business.Enums;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Business.Entities.Workers
{
    public abstract class WorkerItem<TWorkerItem> : MainDb.Entity<TWorkerItem>, ICompanyValidate where TWorkerItem : WorkerItem<TWorkerItem>, new()
    {
        #region Properties
        [FieldIdentity] public int       Id        { set; get; }
        [Field]         public int       CompanyId { set; get; }
        [Field]         public DateTime? Date      { set; get; }
        [Field]         public WorkState State     { set; get; }
        [Field]         public string    Error     { set; get; }
        #endregion

        public class Query : QueryBase
        {
            public List<WorkState> States     { set; get; }
            public string          FieldState { set; get; }

            protected override void OnBuilding() => Where($"e.{FieldState} IN ({States.Select(s => (byte)s).JoinString()})");

            protected override void OnBeforeBuilding()
            {
                FieldOrder = nameof(Date);
                Dir        = Const.ASC;
            }
        }
    }
}