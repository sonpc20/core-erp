namespace Core.Utility
{
    /// <summary>
    /// Đối tượng dùng để khởi tạo một Instance cho các đối tượng khác
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Singleton<T> where T : new()
    {
        public static T Inst { get; } = new T();
        public static T New => new T();
        public static T One =  new T();
    }
}