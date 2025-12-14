using Core.Business.Enums;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Business.Entities
{
    public class LogMonth<TLogMonth> : MainDb.Entity<TLogMonth> where TLogMonth : ModelBase, new()
    {
        #region Properties
        [FieldIdentity] public int       Id          { set; get; }
        [Field]         public int       Month       { set; get; }
        [Field]         public int       Year        { set; get; }
        [Field]         public DateTime? CreatedDate { set; get; }
        #endregion

        public class QueryLastestLog : Query<TLogMonth>
        {
            protected override void OnBeforeBuilding()
            {
                FieldOrder = nameof(CreatedDate);
                Dir = Const.DESC;
            }
        }
    }

    public class LogMonthCompany<TLogMonthCompany> : MainDb.Entity<TLogMonthCompany>, ICompanyValidate where TLogMonthCompany : ModelBase, new()
    {
        #region Properties
        [FieldIdentity] public int       Id        { set; get; }
        [Field]         public int       CompanyId { set; get; }
        [Field]         public int       Month     { set; get; }
        [Field]         public int       Year      { set; get; }
        [Field]         public WorkState State     { set; get; }
        [Field]         public string    Error     { set; get; }
        #endregion

        public class Query : Query<TLogMonthCompany>.ForCompany
        {
            //[Where.Equal] public int             Month      { set; get; }
            //[Where.Equal] public int             Year       { set; get; }
                          public List<WorkState> States     { set; get; }
                          public string          FieldState { set; get; }

            protected override void OnBuilding() => Where($"e.{FieldState} IN ({States.Select(s => (byte)s).JoinString()})");
        }
    }    
}
