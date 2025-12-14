using System;
namespace Core.Utility
{
    public class AAAABBBCCCC
    {   
        private AAAABBBCCCC() { }
        public static AAAABBBCCCC Inst { get; } = new AAAABBBCCCC();
        
        private readonly string PrivateKey = "<RSAKeyValue><Modulus>uhhwLgXWDxlRuMAvpexfaa3tfu6LUpY+OAlA7OMpefbN6cyT/G2s09MpfU8UlJwcZKtXB2BhJ7EjNDYJ+Sw8Lu5zx4ZRNlwO07xupeMWaVezcv9zut79OEfjc0GAIU2rOxp/wjuM1JFJn0Qd63/pbqOpwZHkmd/I2w873/4M1FM=</Modulus><Exponent>AQAB</Exponent><P>3/jMMWK8QAc137Swb/nuMgemyfd+1MqJFFTxQKMugxrOmO0Wo+fOakAB10JAc3BHATC4B/DGgcouUpqkkBk58Q==</P><Q>1LUN6nPdGYCZkmm/6IZLh3ulzV0z3jQAGu3xarB2kZwknCouerd34yyBfzENIfVqByoCb3qzZJtAxO/IvokOgw==</Q><DP>QcUAyVvSJgc4Bco8qZU+Ikjm7JYWE4yqNmM/ORjyNqOvmW694EHY9pB3OewFmyCUaUASOpq04DYr5ivtOTd/MQ==</DP><DQ>neEVRyRgxAET+/zKGMk1XoaEdn3rdc6bFWHvgwUfvMxs0AzvGt76+X+bTtEVslL6M/8Wd7BXXyFtXb+s/N+2CQ==</DQ><InverseQ>GNziJpJnzfnQtOeG7DBnZg5x8qRCVvoTXt/waKhIcGX1FR3D90E6/wTUB8ra+YyNUvZvyKqzXh8YMPiqg9mv+w==</InverseQ><D>eAN0rSmUYA5rFqPS1sW2zredV2PNtAgyvf6xwVPKlt5k82e89GlisQUYV7jdQ+3dncqmCJrObUOeuXg0PF6bvGrqy28E/ib4Hfsy+SSUMMdqtAooISQGTrOqMTS4IbC1UXyQQ0eZqEr52J4Qj2EDbw8vCxy2irlRtfp6lMSuCOE=</D></RSAKeyValue>";
        private readonly string PublicKey = "<RSAKeyValue><Modulus>uhhwLgXWDxlRuMAvpexfaa3tfu6LUpY+OAlA7OMpefbN6cyT/G2s09MpfU8UlJwcZKtXB2BhJ7EjNDYJ+Sw8Lu5zx4ZRNlwO07xupeMWaVezcv9zut79OEfjc0GAIU2rOxp/wjuM1JFJn0Qd63/pbqOpwZHkmd/I2w873/4M1FM=</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        private readonly int KeySize = 1024;
        private static readonly string KEYLIB = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        static readonly Random ran = new Random();
        public static string RenderKeyRandom(int length = 20) => RenderKeyRandomHelper(KEYLIB, length);

        private static readonly string KEYLIB_New = "abcdefghijklmnopqrstuvwxyz0123456789";
        public static string RenderKeyRandom_New(int length = 10) => RenderKeyRandomHelper(KEYLIB_New, length);
        public static string RenderKeyRandomHelper(string lib, int length)
        {
            int len = lib.Length;
            string retKey = string.Empty;
            while (retKey.Length < length) retKey += lib[ran.Next(0, len - 1)];
            return retKey;
        }        
        public Pair<string, string> AbcXyz(string data)
        {            
            var keyRandom = RenderKeyRandom();
            return AbcXyz(data, keyRandom);
        }
        public Pair<string, string> AbcXyz(string abcabc, string sss)
        {
            var keyRandomEnCrypt = Cryptography.EnCryptByRSA(sss, KeySize, PublicKey);
            var dataEnCrypt = Cryptography.EncryptDataByTripleDES(abcabc, sss);
            return new Pair<string, string> { T1 = keyRandomEnCrypt, T2 = dataEnCrypt };
        }
        public string Zyxcba(Pair<string, string> data) => Zyxcba(data.T1, data.T2);
        public string Zyxcba(string aaa, string bbb)
        {            
            var keyRandomDeCrypt = Cryptography.DeCryptByRSA(aaa, KeySize, PrivateKey);
            return Cryptography.DecryptDataByTripleDES(bbb, keyRandomDeCrypt);
        }
        public string EnCryptByRSA(string str) => Cryptography.EnCryptByRSA(str, KeySize, PublicKey);
        public string DeCryptByRSA(string str) => Cryptography.DeCryptByRSA(str, KeySize, PrivateKey);
    }
}