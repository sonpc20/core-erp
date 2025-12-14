using Core.Business.Entities;
using Core.Business.Identitier.CRM;
using Core.Business.Identitier.Users;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Utility;
using System;
using System.Collections.Generic;
namespace Core.Business.Identitier
{
    public static class IdentityHelper
    {
        private static readonly Dictionary<ObjectType, Type> Providers = new Dictionary<ObjectType, Type>
        {
            { ObjectType.Employee, typeof(EmployeeIdentity) },
            { ObjectType.Partner , typeof(PartnerIdentity ) },
        };

        public static IIdentityCode CreateNewIdentityCode(this ObjectType objectType, int companyId = 0)
        {
            var identityCode       = Providers.TryGet(objectType)?.CreateInstance<IIdentityCode>();
            identityCode.CompanyId = companyId;
            return identityCode;
        }
        public static void Incerment(this ObjectType objectType, int companyId, IDataBaseService service)
        {
            var identityCode     = objectType.CreateNewIdentityCode(companyId);
            identityCode.Service = service;
            identityCode.Incerment();
        }
        public static string GetCodeAndIncerment(this ObjectType objectType, int companyId, IDataBaseService service)
        {
            var identityCode     = objectType.CreateNewIdentityCode(companyId);
            identityCode.Service = service;
            return identityCode.GetCodeAndIncerment();
        }
        public static string GetCode(this ObjectType objectType, int companyId) => objectType.CreateNewIdentityCode(companyId).GetCode();
    }

    public interface IIdentityCode : ICompanyValidate
    {
        string GetCode();
        void   Incerment();
        string GetCodeAndIncerment();
        IDataBaseService Service { set; }
    }

    public class IdentityCode<TIdentityCode> : IIdentityCode where TIdentityCode : class, IIdentityCode, new()
    {
        public int                   CompanyId   { set; get; }
        public DateTime?             Date        { set; get; }
        public IDataBaseService      Service     { set; get; }
                                                 
        protected virtual ObjectType ObjectType  {      get; }
        protected virtual bool       IsAlphabeta {      get; } = false;
        protected virtual int        PadLeft     {      get; } = 3;
        protected virtual string     DateFormat  {      get; } = string.Empty; // yyMMdd
        protected virtual string     Prefix      {      get; } = string.Empty;
        protected virtual string     Sepeator    {      get; } = string.Empty;
        protected virtual string     EntityValue {      get; } = string.Empty;

        public virtual string GetCode() => Format().JoinString(s => s, Sepeator);

        public string GetCodeAndIncerment()
        {
            string code = string.Empty;
            if (Service == null)
            {
                ShTransaction.Do<MainDb.Service>(service => 
                {
                    Service = service;
                    code = GetCode();
                    Incerment();                    
                });
            }
            else
            {
                code = GetCode();
                Incerment();
            }

            return code;
        }

        public void Incerment()
        {
            var db = Service == null ? Identity.Db.Inst : Identity.Db.New.InService(Service);
            db.UpdateIncermentValue(CompanyId, ObjectType, Date ?? Identity.Date, EntityValue);
        }

        private IEnumerable<string> Format()
        {
            if (Prefix.IsNotNull()) yield return Prefix;

            var prefixOfObjectType = EnumHelper<ObjectType, ObjectTypeAttribute>.Inst.GetAttribute(ObjectType).Prefix;
            if (prefixOfObjectType.IsNotNull()) yield return prefixOfObjectType;

            var date = Date ?? Identity.Date;
            if (DateFormat.IsNotNull()) yield return date.ToString(DateFormat);

            var db = Service == null ? Identity.Db.Inst : Identity.Db.New.InService(Service);
            var identity = db.Get(CompanyId, ObjectType, date, EntityValue);
            var number = identity == null ? 1 : (identity.CurrentValue + 1);

            if (IsAlphabeta)
            {
                int maxNumber = 0;
                for (int i = 0; i < PadLeft; i++)
                    maxNumber = maxNumber * 10 + 9;

                char @char = (char)((number - 1) / maxNumber % 25 + 65);
                var suffix = (number - 1) % maxNumber + 1;

                yield return $"{@char}{suffix.ToString().PadLeft(PadLeft, '0')}";
            }
            else yield return PadLeft == 0 ? number.ToString() : number.ToString().PadLeft(PadLeft, '0');
        }
    }
}