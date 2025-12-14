using Core.Business.Entities;
using Core.Business.Entities.Log;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Business.Logs;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.Extensions;
using Core.Web.WebBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace Core.Sites.Apps.Web.Projects.Core.LogActions
{
    [Module]
    [Js("/Web/Projects/Core/LogActions/FormViewLogActionDetail.js")]
    public partial class FormViewLogActionDetail : PortalModule<Log>, IAjax
    {
                  public string Json  { set; get; }
                  public int    LogID { set; get; }

        [SetData] public string Title { set; get; }

        protected override void OnInitData()
        {
            List<LogEntity> data;
            if (Json.IsNotNull())
            {
                data = Json.JsonToObject<List<LogEntity>>();
                Title = "Chi tiết Log".Translate();
            }
            else
            {
                Entity          = Get<Log>(LogID);
                data            = Entity.Content.JsonToObject<List<LogEntity>>();
                Entity.FullName = Get<User>(Entity.UserId).FullName;

                Title = "Chi tiết log người dùng <span class='text-red ms-1 me-1'>{0}</span> đã thực hiện thao tác".Translate(Entity.FullName);
            }
            
            data.BindTo(rpLog);
        }

        protected void rpLog_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (!e.IsItem()) return;
            var details = e.Item.DataItem.As<LogEntity>().Details;
            if (details.Count == 0) return;
            details.BindTo(e.Find<Repeater>("rpDetail"));
        }

        public void GetLogField()
        {
            var type = Type.GetType(this.Query("type"));
            if (type.IsNull()) return;

            var values = this.Query("values");
            if (values.IsNull()) return;

            var vs = values.Split(',').Where(v => v.IsNotNull()).Distinct();

            var fca = type.GetAttribute<FieldConverterAttribute>();

            FieldConverter fc = null;
            if (fca != null && fca.Type != null)
            {
                fc = fca.Type.CreateInstance<FieldConverter>();
                fc.Type = type;
            }
            else
            {
                if (type.IsEnum) fc = new FieldConverter.Enum { };
                else if (type.CompareType(typeof(FieldConverter))) fc = type.CreateInstance<FieldConverter>();
                else fc = new FieldConverter.Default { };

                fc.Type = type;
            }
            this.SetData("Results", vs.ToDictionary(v => v, v => fc.GetName(v)));
        }
    }
}