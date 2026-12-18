using RockPaperScissorsGame.Models;

namespace RockPaperScissorsGame.Stores
{
    public interface ISettingsStore
    {
        public Settings Get();

        public void Set(Settings settings);
    }
}
