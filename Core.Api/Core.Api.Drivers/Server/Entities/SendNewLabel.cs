using Core.Business.Entities;
using Core.Web.Api;
using System.Collections.Generic;

namespace Core.Api.Drivers.Server.Entities
{
    public class SendNewLabel
    {
        public class Request
        {
            public List<Label.QueueItem> Items { set; get; }
        }

        public class Response : ResponseBase
        {

        }
    }
}