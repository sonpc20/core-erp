using Core.Attributes;

namespace Core.Business.Enums
{
    public enum YesNo : byte
    {
        [FieldInfo("Không")] No  = 0,
        [FieldInfo("Có")]    Yes = 1
    }
}