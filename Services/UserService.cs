using Microsoft.Data.Sqlite;
using StarTraider.Data;
using StarTraider.Models; // для класса User


namespace StarTraider.Bot.Services;

public class UserService
{
    // Проверяет, есть ли пользователь в базе.
    // Если нет — создаёт новую запись с начальными данными.
    public async Task EnsureUserExistsAsync(long chatId, string? username)
    {
        using var connection = Database.GetConnection();
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = """
                                  INSERT OR IGNORE INTO Users (ChatId, Username, Stars)
                                  VALUES ($id, $username, 100)
                              """;
        command.Parameters.AddWithValue("$id", chatId);
        command.Parameters.AddWithValue("$username", username ?? "unknown");

        await command.ExecuteNonQueryAsync();
    }

    // Возвращает текущее количество звёзд (баланс) пользователя по его ChatId.
    public async Task<int> GetBalanceAsync(long chatId)
    {
        using var connection = Database.GetConnection();
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT Stars FROM Users WHERE ChatId = $id";
        command.Parameters.AddWithValue("$id", chatId);

        var result = await command.ExecuteScalarAsync();
        return result == null ? 0 : Convert.ToInt32(result);
    }
    
    // Позволяет прямо задать новый баланс пользователя
    // (например, после админского пополнения или технической корректировки).
    public async Task UpdateBalanceAsync(long chatId, int newBalance)
    {
        using var connection = Database.GetConnection();
        await connection.OpenAsync();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Users SET Stars = $stars WHERE ChatId = $id";
        cmd.Parameters.AddWithValue("$stars", newBalance);
        cmd.Parameters.AddWithValue("$id", chatId);
        await cmd.ExecuteNonQueryAsync();
    }
    
    public async Task<List<User>> GetTopAsync(int limit = 10)
    {
        var topUsers = new List<User>();

        using var connection = Database.GetConnection();
        await connection.OpenAsync();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT ChatId, Username, Stars FROM Users ORDER BY Stars DESC LIMIT $limit";
        cmd.Parameters.AddWithValue("$limit", limit);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            topUsers.Add(new User
            {
                ChatId = reader.GetInt64(0),
                Username = reader.GetString(1),
                Stars = reader.GetInt32(2)
            });
        }

        return topUsers;
    }
    
    public async Task<User?> GetUserAsync(long chatId)
    {
        using var connection = Database.GetConnection();
        await connection.OpenAsync();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT ChatId, Username, Stars FROM Users WHERE ChatId = $id";
        cmd.Parameters.AddWithValue("$id", chatId);

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new User
            {
                ChatId = reader.GetInt64(0),
                Username = reader.GetString(1),
                Stars = reader.GetInt32(2)
            };
        }

        // Пользователь не найден
        return null;
    }

}