using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RockPaperScissorsGame.Models;
using RockPaperScissorsGame.Service;

namespace RockPaperScissorsGame.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IGameService _gameService;
        private readonly IGameRoundStore _gameRoundStore;
        private readonly ISettingsStore _settingsStore;

        public string Hmac { get; private set; } = "";
        public int? Choiced { get; set; }
        public GameRound? GameRound { get; set; } = null;
        public GameResult? Result { get; set; }

        public Settings Settings { get; set; }

        public IndexModel(IGameService gameService, IGameRoundStore gameRoundStore, ISettingsStore settingsStore)
        {
            _gameService = gameService;
            _gameRoundStore = gameRoundStore;
            _settingsStore = settingsStore;
        }

        public void OnGet()
        {
            Settings = _settingsStore.Get();
            StartGame();
        }   

        public void OnPostChoose(int choice)
        {
            Choiced = choice;
            Result = _gameService.GetPlayResult(choice);
            Console.WriteLine(Result);
            GameRound = _gameRoundStore.Get();
        }

        public void StartGame()
        {
            var gameRound = _gameService.StartPlay();
            _gameRoundStore.Save(gameRound);
            Hmac = gameRound.Hmac;
            GameRound = gameRound;
            Console.WriteLine("Game started. HMAC: " + gameRound.Hmac);
        }
    }
}
