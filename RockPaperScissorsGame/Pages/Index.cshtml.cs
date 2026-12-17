using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RockPaperScissorsGame.Models;
using RockPaperScissorsGame.Service;

namespace RockPaperScissorsGame.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IGameService gameService;
        private readonly ISettingsService settingsService;

        public string? PlayerChoiceName { get; set; }
        public GameRound? GameRound { get; set; } = null;
        public string? Hmac { get; set; } = "";
        public Settings Settings { get; set; } = new();

        public IndexModel(IGameService gameService, ISettingsService settingsService)
        {
            this.gameService = gameService;
            this.settingsService = settingsService;
        }

        public void OnGet()
        {
            Settings = settingsService.GetSettings();
            StartGame();
        }   

        public IActionResult OnPostChoose(int choice)
        {
            Settings = settingsService.GetSettings();
            GameRound = gameService.GetPlayResult(choice);

            if (GameRound is null)
            {
                return RedirectToPage();
            }

            if (choice > Settings.Choices.Count - 1 || choice < 0)
            {
                return RedirectToPage();
            }

            PlayerChoiceName = Settings.Choices[choice];

            return Page();
        }

        public IActionResult OnPostStartNewGame()
        {
            return RedirectToPage();
        }

        public void StartGame()
        {
            var hex_hmac = gameService.StartPlay();
            Hmac = hex_hmac;
        }
    }
}
