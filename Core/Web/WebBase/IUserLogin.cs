using Core.DataBase.ADOProvider;
using System;
using System.Data;

namespace Core.Web.WebBase
{
    public interface IUserLogin
    {
        int    UserId          { set; get; }
        int    CompanyId       { get; }
        int    CompanyParentId { get; }
        string Avatar          { get; }
        string FullName        { get; }
        string Email           { get; }
        string Mobile          { get; }
        string UserName        { set; get; }
        bool   IsAdmin         { get; }
        string Password        { set; get; }
        string PasswordApi     { set; get; }
        int    TotalLoginFail  { get; }
        bool   RuleAccept      { get; }
        string EmployeeCode    { get; }
        int    PartnerId       { get; }

        void ParseFrom(DataRow dr);

        bool FirstChangePassword { get; }
        DateTime? LastChangePassword { get; }

        DataTable DoLogin(string userName, string domain);
        void UpdateLoginSuccess(int userId);
        void UpdateLoginFail(int userId);
        bool GetByKey();
        void SetDataBaseService(IDataBaseService service);

        void UpdateInfo();
    }
    public enum Device : byte
    {
        Browser = 0,
        Android = 1,
        IOS = 2
    }
}