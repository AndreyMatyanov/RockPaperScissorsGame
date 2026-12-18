using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RockPaperScissorsGame.Models;
using RockPaperScissorsGame.Service;

namespace RockPaperScissorsGame.Pages
{
    public class SettingsModel : PageModel
    {
        private readonly ISettingsService settingsService;

        [BindProperty]
        public Settings Settings { get; set; } = new();

        public SettingsModel(ISettingsService settingsService)
        {
            this.settingsService = settingsService;
        }

        public void OnGet()
        {
            Settings = settingsService.GetSettings();
        }

        public IActionResult OnPost()
        {
            var choices = Settings.Choices;

            foreach(var errors in settingsService.Validate(Settings.Choices))
            {
                ModelState.AddModelError(string.Empty, errors);
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            settingsService.Save(Settings);
            return RedirectToPage("/Index");
        }
    }
}
