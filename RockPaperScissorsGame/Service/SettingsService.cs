using Microsoft.AspNetCore.Mvc;
using RockPaperScissorsGame.Models;
using RockPaperScissorsGame.Stores;

namespace RockPaperScissorsGame.Service
{
    public class SettingsService : ISettingsService
    {
        private const int MinChoices = 3;
        private readonly ISettingsStore settingsStore;

        public SettingsService(ISettingsStore settingsStore)
        {
            this.settingsStore = settingsStore;
        }

        public Settings GetSettings()
        {
            return settingsStore.Get();
        }
        public IReadOnlyList<string> Validate(IReadOnlyList<string?> choices)
        {
            var errors = new List<string>();

            if (choices.Count < MinChoices)
            {
                errors.Add($"Choices must be more than {MinChoices}.");
            }
            
            if (choices.Any(string.IsNullOrWhiteSpace))
            {
                errors.Add("Choice must have a value");
            }

            if (choices.Count % 2 == 0)
            {
                errors.Add("The number of choices must be odd");
            }

            if (choices.Distinct().Count() != choices.Count)
            {
                errors.Add("Choices must be unique");
            }

            return errors;
        }

        public void Save(Settings settings)
        {
            settingsStore.Set(settings);
        }
    }
}
