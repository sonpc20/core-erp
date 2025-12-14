namespace Core.Web.WebBase
{
    //[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    //public class ScriptTagAttribute : Attribute
    //{
    //    public static readonly string VerJs = DateTime.Now.ToString("ddMMyyyyhhmmss");
    //    private string src = string.Empty;
    //    public int Index { set; get; }
    //    public virtual string Src
    //    {
    //        get { return src; }
    //        set
    //        {
    //            if (value.IsNotNull()) src = $"{value}?v={VerJs}";
    //            else src = string.Empty;
    //        }
    //    }
    //}
    //public class ReflectTypeListScriptAttribute<T> : DictionaryCacheBase<MemberInfo, List<T>, ReflectTypeListScriptAttribute<T>> where T : ScriptTagAttribute
    //{
    //    protected override List<T> GetValueForDic(MemberInfo key) => key.GetCustomAttributes(typeof(T), true).Cast<T>().OrderBy(s => s.Index).ToList();
    //}
    //public class ReflectTypeListScriptAttribute : ReflectTypeListScriptAttribute<ScriptTagAttribute> { }

    //public class Script
    //{
    //    public int Index { set; get; }
    //    public string Src { set; get; }

    //    public static implicit operator Script(ScriptTagAttribute s) => new Script { Index = s.Index, Src = s.Src };
    //}
    //public static class ScriptAttributeExtension
    //{
    //    public static List<Script> GetScriptItems<T>(this List<T> sa) where T : ScriptTagAttribute => sa.Select<T, Script>(s => s).ToList();
    //}
}