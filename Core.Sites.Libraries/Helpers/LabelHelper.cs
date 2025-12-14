using Core.Business;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Web.WebBase;
using System.Collections.Generic;
using System.Linq;
using static Core.Business.Entities.Label;

namespace Core.Sites.Libraries.Helpers
{
    public class LabelHelper : IAjax
    {
        public void SendNewLabel(List<string> items)
        {
            try
            {
                var newLabels = items.Select(item => 
                {
                    var newItem = new QueueItem
                    {
                        Lexicon = item,
                        Value = item,
                        ForJs = true
                    };

                    var labelAttr = Const.Data.TryGet(newItem.Lexicon);
                    if (labelAttr != null) newItem.Value = labelAttr.Value;

                    return newItem;
                }).ToList();
                PortalContext.ApiToServer.SendNewLabel(newLabels);

                this.SetData("Labels", newLabels);
            }
            catch { }
        }
    }
}