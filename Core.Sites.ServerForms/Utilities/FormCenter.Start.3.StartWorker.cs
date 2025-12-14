using Core.Forms;
namespace Core.Sites.ServerForms.Utilities
{
    [PlayInfo(TypePlay = typeof(StartWorker), Stt = 3)]
    public partial class FormCenter
    {
        public class StartWorker : Play
        {
            public override void Start() => Center.AddWorker<Worker.One>();
        }
    }
}