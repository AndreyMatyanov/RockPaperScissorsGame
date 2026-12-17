namespace RockPaperScissorsGame.Models
{
    public record GameRound
    {
        public int? ChoiceOfPlayer { get; set; }
        public required int ChoiceOfComputer { get; set; }
        public required string HexKey { get; set; }
        public required string Hmac { get; set; }
        public GameResult Result { get; set; }
    }
}
