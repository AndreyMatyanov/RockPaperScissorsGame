namespace RockPaperScissorsGame.Models
{
    public record GameRound
    {
        public required int ChoiceOfComputer { get; set; }
        public required string ChoiceOfComputerName { get; set; }
        public required string Key { get; set; }
        public required string Hmac { get; set; }
        public required int CountOfChoicesOnStart { get; set; } = 3;
    }
}
