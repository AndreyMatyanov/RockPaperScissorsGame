using RockPaperScissorsGame.Models;
using System.Text.Json;

namespace RockPaperScissorsGame.Stores
{
    public class SettingsStore: ISettingsStore
    {
        private const string SessionKey = "Settings";
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IGameRoundStore gameRoundStore;

        public SettingsStore(IHttpContextAccessor httpContextAccessor, IGameRoundStore gameRoundStore)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.gameRoundStore = gameRoundStore;
        }

        private ISession Session =>
            this.httpContextAccessor.HttpContext?.Session ?? throw new InvalidOperationException("Session is not available");

        public Settings Get()
        {
            string? json = Session.GetString(SessionKey);
            if (json is null)
            {
                return new Settings();
            }
            return JsonSerializer.Deserialize<Settings>(json) ?? new Settings();
        }
        public void Set(Settings settings)
        {
            string json = JsonSerializer.Serialize(settings);
            Session.SetString(SessionKey, json);
            gameRoundStore.Remove();
        }
    }
}
