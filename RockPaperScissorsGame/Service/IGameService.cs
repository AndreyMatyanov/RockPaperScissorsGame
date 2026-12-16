using RockPaperScissorsGame.Models;

namespace RockPaperScissorsGame.Service
{
    public interface IGameService
    {
        Task<byte[]> StartPlay();
        Task<GameResult> GetPlayResult(int choiceOfPlayer, int lengthOfChoices);
    }
}
