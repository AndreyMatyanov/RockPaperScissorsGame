using RockPaperScissorsGame.Models;

namespace RockPaperScissorsGame.Stores
{
    public interface IGameRoundStore
    {
        void Save(GameRound gameRound);
        GameRound? Get();
        void Remove();
    }
}
