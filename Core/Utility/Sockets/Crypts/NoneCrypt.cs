namespace Core.Utility.Sockets.Crypts
{
    public class NoneCrypt : ICrypter
    {
        public string CreateSessionKey(byte[] messageCode) => string.Empty;
        public Pair<int, byte[]> Crypt(string sessionKey, byte[] data) => new Pair<int, byte[]> { T1 = 0, T2 = data };
        public byte[] DeCrypt(string sessionKey, byte[] messageCode, byte[] data) => data;
    }
}