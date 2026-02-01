using System.ComponentModel;

namespace Wordle_Score_Tracker.Models;

public enum MainMenuOptions
{
    [Description("Add Today's Score")]
    AddTodayScore = 0,
    [Description("Stats")]
    Stats = 1,
    [Description("Add Player")]
    AddPlayer = 2,
    [Description("Exit")]
    Exit = 3
}

public enum StatScreen
{
    [Description("Monthly Stats")]
    MonthlyStats = 0,
    //[Description("All Stats")]
    //AllStats = 1,
    //[Description("Player Stats By Month")]
    //PlayerStatsByMonth = 2,
    [Description("Back To Menu")]
    BackToMenu = 3
}
