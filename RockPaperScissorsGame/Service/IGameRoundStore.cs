using RockPaperScissorsGame.Models;

namespace RockPaperScissorsGame.Service
{
    public interface IGameRoundStore
    {
        void Save(GameRound gameRound);
        GameRound? Get();
        void Remove();
    }
}
