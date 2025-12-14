using Core.Web.Api;
using Core.Business.Entities;
using System.Collections.Generic;

namespace Core.Api.Drivers.Server.Entities
{
    public class SendNotificationByPermissions
    {
        public class Request
        {
            public int               CompanyId          { set; get; }
            public List<int>         UserIds            { set; get; }
            public List<int>         Permissions        { set; get; }
            public string            Title              { set; get; }
            public Notification.Json Content            { set; get; }
            public bool              CoverAllPermission { set; get; }
            public string            TypeEmail          { set; get; }
            public bool              SendFirebase       { set; get; }
        }

        public class Response : ResponseBase { }
    }
}