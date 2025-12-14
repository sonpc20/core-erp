using Core.Extensions;
using Core.Web;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
namespace Core.Sites.Hubs
{
    public class AppHubServer
    {
        private readonly ConcurrentDictionary<int, AppHub.CompanyManageUser> Companies = new ConcurrentDictionary<int, AppHub.CompanyManageUser>();

        public AppHub.UserState RemoveByConnectionId(string connectionId) => Companies.RemoveByConnectionId(connectionId);
        public AppHub.UserState NewConnectionId(string connectionId, int companyId, AppHub.UserState u) => Companies.GetOrNew(companyId, c => c.CompanyId = companyId).NewConnectionId(connectionId, u);
        public AppHub.UserState GetByConnectionId(string connectionId) => Companies.FindByConnectionId(connectionId);
        public AppHub.UserState UpdateByConnectionId(string connectionId, Action<AppHub.UserState> action)
        {
            var u = Companies.FindByConnectionId(connectionId);
            if (u != null) action(u);
            return u;
        }

        public IEnumerable<AppHub.UserState> GetUsers(int companyId)
        {
            var company = Companies.TryGet(companyId);
            if (company != null)
            {
                foreach (var kv in company.Users)
                    yield return kv.Value;
            }
        }
        public IEnumerable<AppHub.UserState> GetUsers(int companyId, SessionType sessionType) => GetUsers(companyId).Where(u => u.SessionType == sessionType);        
    }
}