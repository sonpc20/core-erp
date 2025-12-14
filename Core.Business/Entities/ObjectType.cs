using Core.Attributes;
using Newtonsoft.Json;
namespace Core.Business.Entities
{
    public enum ObjectType
    {
        [ObjectType("Loại đối tượng",      Default = true)] Unknown     = 0,
        [ObjectType("Nhân viên",           Prefix = "NV" )] Employee    = 1,
                                                                        
        [ObjectType("Đối tác",             Prefix = "P"  )] Partner     = 4,
        [ObjectType("Khách hàng",          Prefix = "KH" )] Customer    = 2,
        [ObjectType("Nhà cung cấp",        Prefix = "NCC")] Supplier    = 3,

        [ObjectType("Tài khoản ngân hàng", Prefix = "TKQ")] AccountBank = 20,
    }

    public class ObjectTypeAttribute : FieldInfoAttribute
    {
        public ObjectTypeAttribute(string name) : base(name) { }

        public string Prefix  { get; set; }
        public string BgColor { set; get; }
    }

    public abstract partial class ObjectTypeModuleAttribute : ObjectTypeAttribute
    {
        public ObjectTypeModuleAttribute(string name) : base(name) { }

                     public string Module   { set; get; }
                     public string FieldKey { set; get; }
        [JsonIgnore] public int    Pers     { set; get; }
    }
}