namespace Core.Utility.Sockets
{
    public interface IMsgInfoStep<TStep>
    {
        TStep GetStep(bool result);
    }
}
