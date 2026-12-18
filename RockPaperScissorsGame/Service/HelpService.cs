using Microsoft.Extensions.AI;
using RockPaperScissorsGame.Models;
using RockPaperScissorsGame.Stores;
using System.ClientModel;
using System.ComponentModel;
using System.Text;

namespace RockPaperScissorsGame.Service
{
    public class HelpService: IHelpService
    {
        private const int MaxQuestionLength = 200;
        private readonly IChatClient chatClient;
        private readonly ISettingsStore settingsStore;

        public HelpService(IChatClient chatClient, ISettingsStore settingsStore)
        {
            this.chatClient = chatClient;
            this.settingsStore = settingsStore;
        }

        public async Task<string> AskAsync(string question)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                return "Ask your question about the game.";
            } 
            if (question.Length > MaxQuestionLength)
            {
                return $"Question is so long. Max length - {MaxQuestionLength} symbols";
            }

            List<string> choices = settingsStore.Get().Choices;

            var message = new List<ChatMessage>
            {
                new ChatMessage(ChatRole.System, BuildSystemPrompt(choices)),
                new ChatMessage(ChatRole.User, question)
            };

            try
            {
                var response = await chatClient.GetResponseAsync(message);
                return response.Text;
            }
            catch (ClientResultException ex)
            {
                Console.WriteLine("API: " + ex.GetRawResponse()?.Content.ToString());
                return "Helper is unavailable now.";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception of helper: " + ex);
                return "Helper is unavailable now.";
            }
        }

        private static GameResult ResultOfChoices(List<string> choices, int choiceA, int choiceB)
        {
            int countOfChoices = choices.Count;
            var stepsBetweenChoices = (countOfChoices - 1) / 2;
            var steps = (choiceB - choiceA) % countOfChoices;

            if (steps < 0)
            {
                steps = countOfChoices + steps;
            }

            if (steps == 0)
            {
                return GameResult.Tie;
            }
            else if (steps <= stepsBetweenChoices)
            {
                return GameResult.Win;
            }
            else
            {
                return GameResult.Lose;
            }
        }

        private static string BuildSystemPrompt(List<string> choices)
        {
            var prompt = new StringBuilder();

            prompt.Append("You are helper in game Paper, Rock, Scissors with customizable choices.");
            prompt.Append("Answer briefly, in the language of question");
            prompt.Append("Answer ONLY based on the rules below. The choices and their order are determined by the player,"
                + "classic rules of the game do not apply here.");
            prompt.Append("If a player names a move differently (for example, in Russian or with a typo), " 
                + "try to match it with a move from the list. If no such move exists, " 
                + "inform the player and list the available moves.");
            prompt.Append("Regarding strategy: the computer chooses a move randomly and with equal probability, so no single move " 
                + "offers an advantage; the best strategy is likewise to choose randomly.");
            prompt.Append("For questions unrelated to this game, politely explain that you only provide help with the game.");
            prompt.Append("Current moves in order: " + string.Join(", ", choices) + ".");
            prompt.Append("RUles:");

            for (int i = 0; i< choices.Count; i++)
            {
                var beats = new List<string>();
                var losesTo = new List<string>();

                for (int j = 0; j < choices.Count; j++)
                {
                    GameResult result = ResultOfChoices(choices, i, j);
                    if (result == GameResult.Win)
                    {
                        beats.Add(choices[j]);
                    }
                    else if (result == GameResult.Lose)
                    {
                        losesTo.Add(choices[j]);
                    }
                }
                prompt.Append($"{choices[i]} beat: {string.Join(", ", beats)}, lose to: {string.Join(", ", losesTo)}");
            }
            return prompt.ToString();
        }
    }
}
