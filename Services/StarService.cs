using Microsoft.Data.Sqlite;
using StarTraider.Data;

namespace StarTraider.Bot.Services;

/* Сервис для управления звёздами пользователей */
public class StarService
{
    // Проверяет, зарегистрирован ли пользователь, и добавляет, если нет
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

    // Получает баланс звёзд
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

    // Перевод звёзд между пользователями
    public async Task<bool> TransferStarsAsync(long fromId, long toId, int amount)
    {
        if (amount <= 0) return false;

        using var connection = Database.GetConnection();
        await connection.OpenAsync();

        using var transaction = connection.BeginTransaction();

        try
        {
            // Проверяем баланс отправителя
            var checkCmd = connection.CreateCommand();
            checkCmd.CommandText = "SELECT Stars FROM Users WHERE ChatId = $id";
            checkCmd.Parameters.AddWithValue("$id", fromId);
            checkCmd.Transaction = transaction;

            var result = await checkCmd.ExecuteScalarAsync();
            var balance = result == null ? 0 : Convert.ToInt32(result);

            if (balance < amount)
                return false;

            // Списываем у отправителя
            var deductCmd = connection.CreateCommand();
            deductCmd.CommandText = "UPDATE Users SET Stars = Stars - $amt WHERE ChatId = $id";
            deductCmd.Parameters.AddWithValue("$amt", amount);
            deductCmd.Parameters.AddWithValue("$id", fromId);
            deductCmd.Transaction = transaction;
            await deductCmd.ExecuteNonQueryAsync();

            // Добавляем получателю
            var addCmd = connection.CreateCommand();
            addCmd.CommandText = "UPDATE Users SET Stars = Stars + $amt WHERE ChatId = $id";
            addCmd.Parameters.AddWithValue("$amt", amount);
            addCmd.Parameters.AddWithValue("$id", toId);
            addCmd.Transaction = transaction;
            await addCmd.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // Получить топ пользователей
    public async Task<List<(string Username, int Stars)>> GetTopAsync(int limit = 10)
    {
        var result = new List<(string Username, int Stars)>();

        using var connection = Database.GetConnection();
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT Username, Stars FROM Users ORDER BY Stars DESC LIMIT $limit";
        command.Parameters.AddWithValue("$limit", limit);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var username = reader.GetString(0);
            var stars = reader.GetInt32(1);
            result.Add((username, stars));
        }

        return result;
    }
}
