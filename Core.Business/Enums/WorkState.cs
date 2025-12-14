using Core.Attributes;

namespace Core.Business.Enums
{
    public enum WorkState : byte
    {
        [WorkState("Chờ thực hiện",  BgColor = "bg-gray") ] Waiting = 0,
        [WorkState("Đang thực hiện", BgColor = "bg-green")] Doing   = 1,
        [WorkState("Đã thực hiện",   BgColor = "bg-blue") ] Done    = 2,
        [WorkState("Có lỗi",         BgColor = "bg-red")  ] Error   = 3
    }

    public class WorkStateAttribute : FieldInfoAttribute
    {
        public string BgColor { set; get; }
        public WorkStateAttribute(string name) : base(name) { }
    }
}