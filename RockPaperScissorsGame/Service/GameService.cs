using RockPaperScissorsGame.Models;
using System.Security.Cryptography;
using System.Text;

namespace RockPaperScissorsGame.Service
{
    public class GameService: IGameService
    {
        private readonly IGameRoundStore _gameRoundStore;

        public GameService(IGameRoundStore gameRoundStore)
        {
            _gameRoundStore = gameRoundStore;
        }

        public Task<byte[]> StartPlay()
        {
            byte[] key = RandomNumberGenerator.GetBytes(32);
            int choiceComputer = RandomNumberGenerator.GetInt32(0, _gameRoundStore.Get().CountOfChoicesOnStart);
            byte[] data = Encoding.UTF8.GetBytes(choiceComputer.ToString());
            byte[] hmac = GenerateComputerStepHash(key, data);
            _gameRoundStore.Save(new GameRound
            {
                ChoiceOfComputer = choiceComputer,
                ChoiceOfComputerName = choiceComputer.ToString(),
                Key = Convert.ToBase64String(key),
                Hmac = Convert.ToBase64String(hmac),
                CountOfChoicesOnStart = _gameRoundStore.Get().CountOfChoicesOnStart
            });

            return Task.FromResult(hmac);
        }

        public Task<GameResult> GetPlayResult(int choiceOfPlayer, int choiceComputer)
        {
            var stepsBetweenChoices = (_gameRoundStore.Get().CountOfChoicesOnStart - 1) / 2;
            var steps = (choiceComputer - choiceOfPlayer) % _gameRoundStore.Get().CountOfChoicesOnStart;
            if (steps < 0)
            {
                steps = _gameRoundStore.Get().CountOfChoicesOnStart + steps;
            }

            if (steps == 0)
            {
                return Task.FromResult(GameResult.Tie);
            }
            else if (steps <= stepsBetweenChoices)
            {
                return Task.FromResult(GameResult.Win);
            }
            else
            {
                return Task.FromResult(GameResult.Lose);
            }
        }

        //public static GameResult Play(int choiceOfPlayer, int choiceComputer, int lengthOfChoices)
        //{
        //    var result = GetPlayResult(choiceOfPlayer, choiceComputer, lengthOfChoices);
        //    return result;
        //}

        public static byte[] GenerateComputerStepHash(byte[] key, byte[] data)
        {
            return HMACSHA256.HashData(key, data);
        }
    }
}
