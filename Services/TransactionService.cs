using StarTraider.Data;

namespace StarTraider.Bot.Services;

public class TransactionService
{
    private readonly UserService _userService = new();

    public async Task<bool> DepositAsync(long chatId, int amount)
    {
        if (amount <= 0) return false;

        using var connection = Database.GetConnection();
        await connection.OpenAsync();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Users SET Stars = Stars + $amt WHERE ChatId = $id";
        cmd.Parameters.AddWithValue("$amt", amount);
        cmd.Parameters.AddWithValue("$id", chatId);

        await cmd.ExecuteNonQueryAsync();
        return true;
    }

    public async Task<bool> WithdrawAsync(long chatId, int amount)
    {
        if (amount <= 0) return false;

        var balance = await _userService.GetBalanceAsync(chatId);
        if (balance < amount) return false;

        using var connection = Database.GetConnection();
        await connection.OpenAsync();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Users SET Stars = Stars - $amt WHERE ChatId = $id";
        cmd.Parameters.AddWithValue("$amt", amount);
        cmd.Parameters.AddWithValue("$id", chatId);

        await cmd.ExecuteNonQueryAsync();
        return true;
    }
}