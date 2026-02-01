using Wordle_Score_Tracker.Repository;
using Dapper;
using Spectre.Console;
using Wordle_Score_Tracker.Models;

namespace Wordle_Score_Tracker.User_Interface
{
    internal class UserInterface
    {
        private readonly GameDataRepository _dataRepository;
        public UserInterface(GameDataRepository gameData)
        {
            this._dataRepository = gameData;
        }

        public void PromptMainMenu()
        {
            while (true)
            {
                Console.Clear();

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<MainMenuOptions>()
                    .Title("Please choose an option: ")
                    .UseConverter(option => option.ToDisplayString())
                    .AddChoices(Enum.GetValues<MainMenuOptions>()));

                switch (choice)
                {
                    case MainMenuOptions.AddTodayScore:
                        ScoreEntryFlow.EnterScoresForCurrentMonth(_dataRepository);
                        break;
                    case MainMenuOptions.Stats:
                        PromptStatsMenu();
                        break;
                    case MainMenuOptions.AddPlayer:
                        AddPlayer();
                        break;
                    case MainMenuOptions.Exit:
                        return;
                }

            }
        }

        public void PromptStatsMenu()
        {
            Console.Clear();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<StatScreen>()
                .Title("Please choose an option: ")
                .UseConverter(option => option.ToDisplayString())
                .AddChoices(Enum.GetValues<StatScreen>()));

            switch (choice)
            {
                case StatScreen.MonthlyStats:
                    GetThisMonthsScores();
                    break;
                //case StatScreen.PlayerStatsByMonth:
                //    AddPlayer();
                //    break;
                //case StatScreen.AllStats:
                //    break;
                case StatScreen.BackToMenu:
                    return;
            }
        }

        public void AddPlayer()
        {
            var playerName = AnsiConsole.Ask<string>("Please enter a player Name: ");
            _dataRepository.AddPlayer(playerName);
        }

        public void GetThisMonthsScores()
        {
            var year = DateTime.Now.Year;
            var month = DateTime.Now.Month;

            var scores = _dataRepository.GetAllScoresForMonth(year, month);
            var players = _dataRepository.GetAllPlayers();

            // Map PlayerId -> Score
            var scoreByPlayerId = scores.ToDictionary(s => s.PlayerId, s => s.Score);

            var table = new Table()
                .Border(TableBorder.Rounded)
                .AddColumn("Player")
                .AddColumn("Score");

            foreach (var player in players) // keeps stable ordering (whatever your repo returns)
            {
                var score = scoreByPlayerId.TryGetValue(player.Id, out var s) ? s : 0;
                table.AddRow(player.Name, score.ToString());
            }

            AnsiConsole.Write(table);
            Console.ReadKey();
        }
    }
}
