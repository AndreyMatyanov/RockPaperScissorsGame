namespace RockPaperScissorsGame.Service
{
    public interface IHelpService
    {
        Task<string> AskAsync(string question);
    }
}
