using Core.Business.Entities;
using Core.Forms;

namespace Core.Sites.Libraries.Business
{
    [PlayInfo(TypePlay = typeof(GlobalConfigPlay), Stt = -1)]
    public partial class WebCenter
    {        
        public class GlobalConfigPlay : Play
        {
            public override void Start() => Center.GlobalConfig = GlobalConfig.Get();   
        }
    }
}