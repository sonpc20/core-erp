using Core.Business.Enums;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using System;
using System.Collections.Generic;

namespace Core.Business.Entities.Workers
{
    public abstract class Trigger<TTrigger> : MainDb.Entity<TTrigger>, ICompanyValidate where TTrigger : ModelBase, new()
    {
        [FieldIdentity] public int                     Id          { get; set; }
        [Field]         public int                     CompanyId   { set; get; }
        [Field]         public FireTrigger.TriggerType TriggerType { set; get; }
        [Field]         public DateTime?               Date        { set; get; }
        [Field]         public WorkState               State       { set; get; }
        [Field]         public string                  Error       { set; get; }

        public class Query : QueryBase.ForCompany
        {
            [Where.In(Field = nameof(State))] public List<WorkState> States { get; set; }

            protected override void OnBeforeBuilding()
            {
                FieldOrder = nameof(Date);
                Dir        = Const.ASC;
            }
        }
    }
}