using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RockPaperScissorsGame.Service;

namespace RockPaperScissorsGame.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IGameService _gameService;
        private readonly IGameRoundStore _gameRoundStore;

        public IndexModel(IGameService gameService, IGameRoundStore gameRoundStore)
        {
            _gameService = gameService;
            _gameRoundStore = gameRoundStore;
        }

        public void OnGet()
        {
            _gameRoundStore.Save(new Models.GameRound
            {
                ChoiceOfComputer = 0,
                ChoiceOfComputerName = "test",
                Key = string.Empty,
                Hmac = string.Empty,
                CountOfChoicesOnStart = 0
            });

            Console.WriteLine(_gameRoundStore.Get());
        } 
    }
}
