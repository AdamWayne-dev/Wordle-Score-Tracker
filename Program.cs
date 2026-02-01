using Wordle_Score_Tracker.Data;
using Wordle_Score_Tracker.Repository;
using Wordle_Score_Tracker.User_Interface;

const string connectionString = @"Data Source=wordlescore.db";

DatabaseInitialiser db = new(connectionString);
GameDataRepository gameData = new(connectionString);
UserInterface ui = new(gameData);

db.InitialiseDatabase();
ui.PromptMainMenu();