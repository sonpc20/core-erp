using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Settings;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Business.Entities
{
    //[TableInfo(TableName = MainDbTable.CompanyConfigs, Name = "Cấu hình Công ty")]
    //public class CompanyConfig : MainDb.Entity<CompanyConfig>, IModel<int>, ICompanyValidate
    //{
    //    #region Properties
    //    [FieldIdentity]                             public int    ConfigId   { set; get; }
    //    [Field("Công ty")]                          public int    CompanyId  { set; get; }
    //    [Field("Tên đầy đủ"), Config("Tên đầy đủ")] public string FullName   { set; get; }
    //    [Field("Tên ngắn")  , Config("Tên ngắn")]   public string ShortName  { set; get; }
    //    [Field("Domain")    , Config("Domain")]     public string DomainName { set; get; }
                                                                  
    //    [Field]                                     public bool   UseBranch  { set; get; }
    //                                                public byte   UseBranchB => UseBranch ? (byte)1 : (byte)0;
    //    #endregion

    //    protected void Format() { }
    //    public CompanyConfig GetByCompanyId(int companyId)
    //    {
    //        var config = SelectToList(rc => rc.CompanyId == companyId).FirstOrDefault();
    //        config?.Format();
    //        return config;
    //    }
    //    public static List<CompanyConfig> Get() => Inst.GetAllCastToList().Select(c => { c.Format(); return c; }).ToList();
    //    public int Key
    //    {
    //        get => ConfigId;
    //        set => ConfigId = value;
    //    }
    //}

    public class CompanySetting
    {
        public Company                   Company            { get; set; }
        //public CompanyConfig             ConfigByAdmin      { set; get; }

        public Company.Config.Item       ConfigByCompany    { set; get; }
        public Company.Config.Item       OldConfigByCompany { set; get; }

        public Dictionary<int, UserInfo> Users              { set; get; }
        public Func<List<int>>           GetPers            { set; get; }

        private List<int> pers = null;
        public List<int>  Pers
        {
            get
            {
                if (pers == null) pers = GetPers?.Invoke();
                return pers;
            }
        }
        public void ResetPers() => pers = null;

        public class UserInfo
        {
            public List<int>      Pers { set; get; }
            public User.ForServer Data { set; get; }

            public bool HasPers(bool coverAllPermission, params int[] permissions)
            {
                if (Data.IsAdmin) return true;
                if (Pers == null) return false;
                var join = Pers.Join(permissions, pu => pu, p => p, (pu, p) => true);
                if (coverAllPermission) return join.Count() == permissions.Length;
                return join.Any();
            }
        }

        public bool UserHasPers(UserInfo user, bool coverAllPermission, params int[] permissions)
        {
            if (user.Data.UserId == BackendSetting.UserIdAdmin) return true;
            if (user.Data.IsAdmin)                              return true;
            if (Pers == null)                                   return false;

            var join = Pers.Join(permissions, pc => pc, p => p, (pc, p) => true);
            var hasPers = false;
            if (coverAllPermission) hasPers = join.Count() == permissions.Length;
            else hasPers = join.Any();
            if (hasPers) return true;
            
            return user.HasPers(coverAllPermission, permissions);
        }
        public bool UserHasPers(int userId, bool coverAllPermission, params int[] permissions) => UserHasPers(Users.GetOrNew(userId), coverAllPermission, permissions);
        public bool HasPers(params int[] permissions) => Pers.Join(permissions, pc => pc, p => p, (pc, p) => true).Any();
    }
}