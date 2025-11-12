using Microsoft.Data.Sqlite;

namespace StarTraider.Data;

/*Класс для работы с базой данных*/
public static class Database
{
    private const string FileName = "stars.db";

    public static void Initialize()
    {
        if (!File.Exists(FileName))
        {
            using var connection = new SqliteConnection($"Data Source={FileName}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = """
                                      CREATE TABLE Users (
                                          ChatId INTEGER PRIMARY KEY,
                                          Username TEXT,
                                          Stars INTEGER
                                      );
                                  """;
            command.ExecuteNonQuery();

            Console.WriteLine("🪙 База данных создана.");
        }
    }

    public static SqliteConnection GetConnection() =>
        new($"Data Source={FileName}");
}