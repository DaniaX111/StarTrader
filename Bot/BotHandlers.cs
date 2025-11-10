using StarTraider.Data;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace StarTraider.Bot;

public static class BotHandlers
{
    public static async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken token)
    {
        if (update.Message is not { } msg || msg.Text is not { } text)
            return;

        var chatId = msg.Chat.Id;
        var userRepo = new UserRepository();

        if (text.StartsWith("/start"))
        {
            userRepo.EnsureUser(chatId, msg.From?.Username ?? "anon");
            await bot.SendMessage(chatId: chatId, text: "🌟 Добро пожаловать в StarTraider!\nИспользуй /balance или /trade.");
        }
        else if (text.StartsWith("/balance"))
        {
            var balance = userRepo.GetBalance(chatId);
            await bot.SendMessage(chatId: chatId, text: $"💰 Ваш баланс: {balance} звёзд.");
        }
        else if (text.StartsWith("/trade"))
        {
            await bot.SendMessage(chatId: chatId, text: "🚀 Торговля пока не реализована.");
        }
        else
        {
            await bot.SendMessage(chatId: chatId, text: "❓ Неизвестная команда. Попробуйте /balance или /start.");
        }
    }

    public static Task HandleErrorAsync(ITelegramBotClient bot, Exception ex, CancellationToken token)
    {
        Console.WriteLine($"⚠️ Ошибка: {ex.Message}");
        return Task.CompletedTask;
    }
}