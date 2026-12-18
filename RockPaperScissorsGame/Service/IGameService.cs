using RockPaperScissorsGame.Models;

namespace RockPaperScissorsGame.Service
{
    public interface IGameService
    {
        string StartPlay();
        GameRound? GetPlayResult(int choiceOfPlayer);
    }
}
