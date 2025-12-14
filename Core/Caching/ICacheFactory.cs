namespace Core.Caching
{
    public interface ICacheFactory
    {
        ICacheProvider Provider { get; }
    }
}
