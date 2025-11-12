using StarTraider.Bot.Services;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace StarTraider.Bot;

/* Главный обработчик команд бота */
public static class BotHandlers
{
    private static readonly UserService _userService = new();
    private static readonly TransactionService _transactionService = new();
    private static readonly TransferService _transferService = new();

    public static async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken token)
    {
        if (update.Message is not { } msg || msg.Text is not { } text)
            return;

        var chatId = msg.Chat.Id;
        var username = msg.From?.Username ?? "anon";

        // Убедимся, что пользователь зарегистрирован
        await _userService.EnsureUserExistsAsync(chatId, username);

        // --- Команды ---
        if (text.StartsWith("/start"))
        {
            await bot.SendMessage(chatId, 
                "🌟 Добро пожаловать в StarTraider!\n\n" +
                "Команды:\n" +
                "💰 /balance — проверить баланс\n" +
                "💸 /send @user 10 — перевести звёзды\n" +
                "💎 /deposit 50 — пополнить баланс\n" +
                "🏧 /withdraw 20 — вывести звёзды\n" +
                "🏆 /top — рейтинг богатейших\n" +
                "👤 /profile — ваш профиль");
        }
        else if (text.StartsWith("/balance"))
        {
            var balance = await _userService.GetBalanceAsync(chatId);
            await bot.SendMessage(chatId, $"💰 Ваш баланс: {balance} ⭐");
        }
        else if (text.StartsWith("/send"))
        {
            var parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3)
            {
                await bot.SendMessage(chatId, "❗ Формат: /send @username количество");
                return;
            }

            var targetUsername = parts[1].TrimStart('@');
            if (!int.TryParse(parts[2], out var amount) || amount <= 0)
            {
                await bot.SendMessage(chatId, "⚠️ Укажите корректное количество звёзд (>0).");
                return;
            }

            var targetId = await _transferService.GetUserIdByUsernameAsync(targetUsername);
            if (targetId == null)
            {
                await bot.SendMessage(chatId, "❌ Пользователь не найден или не использовал бота.");
                return;
            }

            var success = await _transferService.TransferAsync(chatId, targetId.Value, amount);
            if (success)
                await bot.SendMessage(chatId, $"✅ Вы перевели {amount} ⭐ пользователю @{targetUsername}!");
            else
                await bot.SendMessage(chatId, "❌ Недостаточно звёзд для перевода.");
        }
        else if (text.StartsWith("/deposit"))
        {
            var parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2 || !int.TryParse(parts[1], out var amount) || amount <= 0)
            {
                await bot.SendMessage(chatId, "💡 Используйте формат: /deposit 50");
                return;
            }

            await _transactionService.DepositAsync(chatId, amount);
            await bot.SendMessage(chatId, $"💎 Вы пополнили баланс на {amount} ⭐!");
        }
        else if (text.StartsWith("/withdraw"))
        {
            var parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2 || !int.TryParse(parts[1], out var amount) || amount <= 0)
            {
                await bot.SendMessage(chatId, "💡 Используйте формат: /withdraw 20");
                return;
            }

            var success = await _transactionService.WithdrawAsync(chatId, amount);
            if (success)
                await bot.SendMessage(chatId, $"🏧 Вы вывели {amount} ⭐!");
            else
                await bot.SendMessage(chatId, "❌ Недостаточно звёзд на балансе.");
        }
        else if (text.StartsWith("/top"))
        {
            var top = await _userService.GetTopAsync();
            if (top.Count == 0)
            {
                await bot.SendMessage(chatId, "📭 Пока нет данных для рейтинга.");
                return;
            }

            string result = "🏆 Топ богатейших:\n\n";
            int rank = 1;
            foreach (var (name, stars) in top)
                result += $"{rank++}. @{name} — {stars} ⭐\n";

            await bot.SendMessage(chatId, result);
        }
        else if (text.StartsWith("/profile"))
        {
            var user = await _userService.GetUserAsync(chatId);
            if (user != null)
            {   
                string message = $"Пользователь {user.Username} имеет {user.Stars}⭐";
                await bot.SendMessage(chatId, message);
            }
            else
            {
                string errMessage = "Ошибка! Пользователь не найден";
                await bot.SendMessage(chatId, errMessage);
            }
        }
        else
        {
            await bot.SendMessage(chatId, "❓ Неизвестная команда. Используй /start, /balance, /send, /deposit, /withdraw, /top, /profile.");
        }
    }

    /* Обработчик ошибок */
    public static Task HandleErrorAsync(ITelegramBotClient bot, Exception ex, CancellationToken token)
    {
        Console.WriteLine($"⚠️ Ошибка: {ex.Message}");
        return Task.CompletedTask;
    }
}
