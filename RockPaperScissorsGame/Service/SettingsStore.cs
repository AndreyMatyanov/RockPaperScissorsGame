using RockPaperScissorsGame.Models;
using System.Text.Json;

namespace RockPaperScissorsGame.Service
{
    public class SettingsStore: ISettingsStore
    {
        private const string SessionKey = "Settings";
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SettingsStore(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session =>
            _httpContextAccessor.HttpContext?.Session ?? throw new InvalidOperationException("Session is not available");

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
        }
    }
}
