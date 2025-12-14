using Core.Attributes;
using Core.Attributes.Validators;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Utility;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Business.Entities
{
    public partial class CompanyPackageService
    {
        public static CompanyPackageService GetByCompanyId(int companyId) => Inst.SelectToList(c => c.CompanyId == companyId).FirstOrDefault();
        public static List<CompanyPackageService> GetListByCompanyId(int companyId) => Inst.SelectToList(c => c.CompanyId == companyId).ToList();

        public class DataSource : QueryBase<CompanyPackageService>.Module
        {
            public string CompanyName { set; get; }

            [PropertyInfo("Ngày áp dụng"), ValidatorIsDate]                                    public DateTime? StartTime        { set; get; }
            [PropertyInfo("Ngày hết hạn"), ValidatorIsDate, ValidatorDateGreater("StartTime")] public DateTime? EndTime          { set; get; }
                                                                                               public int       PackageServiceId { set; get; }
                                                                                               public bool      ShowHistory      { set; get; }

            protected override List<CompanyPackageService> GetEntities()
            {
                if (ShowHistory) return Inst.ExeStoreToList<CompanyPackageService>("sp_CompanyPackageServiceHistories_GetData", CompanyName, StartTime, EndTime, Start, Length, FieldOrder, Dir);
                else return Inst.ExeStoreToList("sp_CompanyPackageServices_GetData", CompanyName, PackageServiceId, StartTime, EndTime, Start, Length, FieldOrder, Dir);
            }

            protected override int GetTotal()
            {
                if (ShowHistory) return Inst.ExeStore("sp_CompanyPackageServiceHistories_GetDataCount", CompanyName, StartTime, EndTime).Rows[0][0].To<int>();
                else return Inst.ExeStore("sp_CompanyPackageServices_GetData_Count", CompanyName, PackageServiceId, StartTime, EndTime).Rows[0][0].To<int>();
            }
        }
    }
}