using RockPaperScissorsGame.Models;
using System.Security.Cryptography;
using System.Text;

namespace RockPaperScissorsGame.Service
{
    public class GameService: IGameService
    {
        private readonly IGameRoundStore _gameRoundStore;
        private readonly ISettingsStore _settingsStore;

        public GameService(IGameRoundStore gameRoundStore, ISettingsStore settingsStore)
        {
            _gameRoundStore = gameRoundStore;
            _settingsStore = settingsStore;
        }

        public GameRound StartPlay()
        {
            byte[] key = RandomNumberGenerator.GetBytes(32);
            int choiceComputer = RandomNumberGenerator.GetInt32(0, _settingsStore.Get().Choices.Count);
            byte[] data = Encoding.UTF8.GetBytes(choiceComputer.ToString());
            byte[] hmac = GenerateComputerStepHash(key, data);
            Console.WriteLine($"Выбор компьютера: {choiceComputer}");
            return new GameRound
            {
                ChoiceOfComputer = choiceComputer,
                ChoiceOfComputerName = choiceComputer.ToString(),
                Key = Convert.ToHexString(key),
                Hmac = Convert.ToHexString(hmac),
                CountOfChoicesOnStart = _settingsStore.Get().Choices.Count
            };
        }

        public GameResult GetPlayResult(int choiceOfPlayer)
        {
            GameRound gameRound = _gameRoundStore.Get();
            Console.WriteLine($"Перепроверка что выбрал комп: {_gameRoundStore.Get()}");
            var stepsBetweenChoices = (_gameRoundStore.Get().CountOfChoicesOnStart - 1) / 2;
            var steps = (_gameRoundStore.Get().ChoiceOfComputer - choiceOfPlayer) % _gameRoundStore.Get().CountOfChoicesOnStart;
            if (steps < 0)
            {
                steps = _gameRoundStore.Get().CountOfChoicesOnStart + steps;
            }

            if (steps == 0)
            {
                return GameResult.Tie;
            }
            else if (steps <= stepsBetweenChoices)
            {
                return GameResult.Win;
            }
            else
            {
                return GameResult.Lose;
            }
        }

        public static byte[] GenerateComputerStepHash(byte[] key, byte[] data)
        {
            return HMACSHA256.HashData(key, data);
        }
    }
}
