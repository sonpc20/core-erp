using Core.Attributes;

namespace Core.Web
{
    public enum SessionType : byte
    {
        Unknown                          = 2,
        [FieldInfo("Nhân viên")] Account = 0,
        [FieldInfo("Đối tác")]   Partner = 1                                 
    }
}