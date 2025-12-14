using Core.Attributes;
using Core.Extensions;
using Core.Reflectors;
using System.Linq;
using SEnum = System.Enum;
namespace Core.Sites.Libraries.Business.Logs
{
    public partial class FieldConverter
    {
        public class Enum : FieldConverter
        {
            public override string GetName(object vKey)
            {
                var e = SEnum.ToObject(Type, vKey.To(SEnum.GetUnderlyingType(Type)));
                var fi = ReflectFieldInfo<FieldInfoAttribute>.Inst[Type].FirstOrDefault(f => f.FieldValue.Equals(e));
                return fi.Name;
            }
        }
    }
}
