using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RockPaperScissorsGame.Models;
using RockPaperScissorsGame.Service;

namespace RockPaperScissorsGame.Pages
{
    public class SettingsModel : PageModel
    {
        private readonly ISettingsStore _settingsStore;
        public Settings Settings { get; set; }

        public SettingsModel(ISettingsStore settingsStore)
        {
            _settingsStore = settingsStore;
        }

        public void OnGet()
        {
            Settings = _settingsStore.Get();
        }
    }
}
