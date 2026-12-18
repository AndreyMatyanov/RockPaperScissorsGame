using System.Security.Cryptography;
using System.Text;

namespace RockPaperScissorsGame.Service
{
    public class HmacService : IHmacService
    {
        public string ComputeHmac(byte[] key, string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            return Convert.ToHexString(HMACSHA256.HashData(key, data));
        }

        public byte[] GenerateKey()
        {
            byte[] key = RandomNumberGenerator.GetBytes(32);
            return key;
        }
    }
}
