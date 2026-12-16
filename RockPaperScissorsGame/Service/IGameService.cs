using RockPaperScissorsGame.Models;

namespace RockPaperScissorsGame.Service
{
    public interface IGameService
    {
        GameRound StartPlay();
        GameResult GetPlayResult(int choiceOfPlayer);
    }
}
