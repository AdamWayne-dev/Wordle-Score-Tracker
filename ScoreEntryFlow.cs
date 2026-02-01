using Spectre.Console;
using Wordle_Score_Tracker.Repository;

internal static class ScoreEntryFlow
{
    public static void EnterScoresForCurrentMonth(GameDataRepository repo)
    {
        int year = DateTime.Now.Year;
        int month = DateTime.Now.Month;

        var players = repo.GetAllPlayers();
        if (players.Count == 0)
        {
            AnsiConsole.MarkupLine("No players found. Add players first.");
            return;
        }

        AnsiConsole.MarkupLine($"Entering scores for {year}-{month:00}");
       AnsiConsole.WriteLine();

        foreach (var player in players)
        {
            int score = PromptInt($"Score for {player.Name}: ", min: 0);
            repo.UpsertMonthlyScore(year, month, player.Id, score);
        }

        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("Done. Scores saved.");
    }

    private static int PromptInt(string prompt, int min)
    {
        while (true)
        {
            AnsiConsole.MarkupLine(prompt);
            var input = Console.ReadLine();

            if (int.TryParse(input, out var value) && value >= min)
                return value;

            AnsiConsole.MarkupLine($"Please enter a whole number >= {min}.");
        }
    }
}
