using Core.Business.Entities.Log;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Utility;
using Core.Web.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace Core.Sites.Libraries.Helpers
{
    public class LogEntityHelper
    {
        public static void Save(int tableId, object objectId, List<LogEntity> logEntities, bool checkWhenOneLog)
        {
            if (logEntities.Count == 0) return;
            if (checkWhenOneLog && logEntities.Count == 1 && logEntities[0].Details.Count == 0) return;

            var dicTypes = new Dictionary<string, string>();

            logEntities.ForEach(le => 
            {
                if (le.TypeConrete.IsNotNull())
                {
                    var tc = dicTypes.TryGet(le.TypeConrete);
                    if (tc.IsNull())
                    {
                        tc = $"Type_{Singleton<Random>.Inst.Next(99999)}";
                        dicTypes[le.TypeConrete] = tc;
                    }
                    le.TypeConrete = tc;
                }
                le.Details?.ForEach(dt => 
                {
                    if (dt.TypeRef.IsNotNull())
                    {
                        var tc = dicTypes.TryGet(dt.TypeRef);
                        if (tc.IsNull())
                        {
                            tc = $"Type_{Singleton<Random>.Inst.Next(99999)}";
                            dicTypes[dt.TypeRef] = tc;
                        }
                        dt.TypeRef = tc;
                    }
                });
            });

            dicTypes = dicTypes.ToDictionary(dt => dt.Value, dt => dt.Key);

            var log         = Log.New;
            log.DateInsert  = Stw.DateNow;

            log.UserId      = PortalContext.Session.IAccountInfo.UserLogin1.UserId;
            log.CompanyId   = PortalContext.Session.IAccountInfo.UserLogin1.CompanyId;

            log.Description = logEntities.First().ToJson2();
            log.Content     = logEntities.ToJson2();
            log.Ip          = HttpContext.Current.Request.GetVisitorIPAddress();
            log.TableId     = tableId;
            log.Types       = dicTypes.ToJson2();

            if (objectId is int entityId) log.ObjectId = entityId;
            log.Insert();
        }
    }
}
