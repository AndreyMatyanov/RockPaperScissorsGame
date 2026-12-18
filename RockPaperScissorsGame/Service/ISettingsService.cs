using Microsoft.AspNetCore.Mvc;
using RockPaperScissorsGame.Models;

namespace RockPaperScissorsGame.Service
{
    public interface ISettingsService
    {
        Settings GetSettings();

        IReadOnlyList<string> Validate(IReadOnlyList<string?> tracks);
        void Save(Settings settings);
    }
}
