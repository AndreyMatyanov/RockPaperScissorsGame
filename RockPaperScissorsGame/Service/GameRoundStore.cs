using RockPaperScissorsGame.Models;
using System.Text.Json;

namespace RockPaperScissorsGame.Service
{
    public class GameRoundStore : IGameRoundStore
    {
        private const string SessionKey = "GameRound";
        private readonly IHttpContextAccessor _httpContextAccessor;
        public GameRoundStore(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session =>
            _httpContextAccessor.HttpContext?.Session ?? throw new InvalidOperationException("Session is not available");

        public GameRound? Get()
        {
            string? json = Session.GetString(SessionKey);
            if (json is null)
            {
                return null;
            }
            return JsonSerializer.Deserialize<GameRound>(json);
        }

        public void Remove()
        {
            Session.Remove(SessionKey);
        }

        public void Save(GameRound gameRound)
        {
            string json = JsonSerializer.Serialize(gameRound);
            Session.SetString(SessionKey, json);
        }
    }
}
