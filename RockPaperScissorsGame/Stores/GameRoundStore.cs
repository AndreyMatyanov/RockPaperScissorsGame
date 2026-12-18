using RockPaperScissorsGame.Models;
using System.Text.Json;

namespace RockPaperScissorsGame.Stores
{
    public class GameRoundStore : IGameRoundStore
    {
        private const string SessionKey = "GameRound";
        private readonly IHttpContextAccessor httpContextAccessor;
        public GameRoundStore(IHttpContextAccessor httpContextAccessor)
        {
            this.httpContextAccessor = httpContextAccessor;
        }

        private ISession Session =>
            httpContextAccessor.HttpContext?.Session ?? throw new InvalidOperationException("Session is not available");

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
