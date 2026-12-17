namespace RockPaperScissorsGame.Service
{
    public interface IHmacService
    {
        string ComputeHmac(byte[] key, string message);

        byte[] GenerateKey();
    }
}
