using static Core.Sites.Libraries.Business.WebCenter.Worker.One;

namespace Core.Sites.Libraries.Business
{
    public partial class WebCenter
    {
        public partial class Worker
        {
            public partial class One : WorkerOneSecond.With<CreateNewLabel>
            {

            }
        }
    }
}