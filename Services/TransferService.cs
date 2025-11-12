using StarTraider.Data;

namespace StarTraider.Bot.Services;

public class TransferService
{
    public async Task<long?> GetUserIdByUsernameAsync(string username)
    {
        using var connection = Database.GetConnection();
        await connection.OpenAsync();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT ChatId FROM Users WHERE Username = $username LIMIT 1";
        cmd.Parameters.AddWithValue("$username", username);

        var result = await cmd.ExecuteScalarAsync();
        return result != null ? (long?)Convert.ToInt64(result) : null;
    }
    
    public async Task<bool> TransferAsync(long fromId, long toId, int amount)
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
}