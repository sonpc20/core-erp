using Core.Attributes;

namespace Core.Business.Enums
{
    public enum Gender : byte
    {
        [FieldInfo(Name = "Giới tính", Default = true)] Unknown = 0,
        [FieldInfo(Name = "Nam")]                       Male    = 1,
        [FieldInfo(Name = "Nữ")]                        Female  = 2        
    }
}