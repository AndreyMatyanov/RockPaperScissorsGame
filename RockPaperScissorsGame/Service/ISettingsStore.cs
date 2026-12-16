using RockPaperScissorsGame.Models;

namespace RockPaperScissorsGame.Service
{
    public interface ISettingsStore
    {
        public Settings Get();

        public void Set(Settings settings);
    }
}
