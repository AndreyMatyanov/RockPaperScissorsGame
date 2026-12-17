using RockPaperScissorsGame.Models;
using RockPaperScissorsGame.Stores;
using System.Security.Cryptography;
using System.Text;

namespace RockPaperScissorsGame.Service
{
    public class GameService: IGameService
    {
        private readonly IGameRoundStore gameRoundStore;
        private readonly ISettingsStore settingsStore;
        private readonly IHmacService hmacService;

        public GameService(IGameRoundStore gameRoundStore, ISettingsStore settingsStore, IHmacService hmacService)
        {
            this.gameRoundStore = gameRoundStore;
            this.settingsStore = settingsStore;
            this.hmacService = hmacService;
        }

        public string StartPlay()
        {
            Settings settings = settingsStore.Get();

            int choiceComputer = RandomNumberGenerator.GetInt32(0, settings.Choices.Count);

            byte[] key = hmacService.GenerateKey();
            string hmac = hmacService.ComputeHmac(key, settings.Choices[choiceComputer].ToString());
            gameRoundStore.Save(new GameRound
            {
                ChoiceOfComputer = choiceComputer,
                HexKey = Convert.ToHexString(key),
                Hmac = hmac
            });
            return hmac;
        }

        public GameRound? GetPlayResult(int choiceOfPlayer)
        {
            GameRound? gameRound = gameRoundStore.Get();

            if (gameRound is null)
            {
                return null;
            }

            int countOfChoices = settingsStore.Get().Choices.Count;
            var stepsBetweenChoices = (countOfChoices - 1) / 2;
            var steps = (gameRound.ChoiceOfComputer - choiceOfPlayer) % countOfChoices;

            if (steps < 0)
            {
                steps = countOfChoices + steps;
            }
            
            if (steps == 0)
            {
                gameRound.Result = GameResult.Tie;
            }
            else if (steps <= stepsBetweenChoices)
            {
                gameRound.Result = GameResult.Win;
            }
            else
            {
                gameRound.Result = GameResult.Lose;
            }

            gameRound.ChoiceOfPlayer = choiceOfPlayer;
            return gameRound;
        }
    }
}
