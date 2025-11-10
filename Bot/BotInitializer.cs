using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;
using DotNetEnv;

namespace StarTraider.Bot;

public static class BotInitializer
{
    public static TelegramBotClient BotClient = null!;

    public static async Task StartAsync()
    {
        // Загружаем переменные из .env
        Env.Load();

        string? token = Environment.GetEnvironmentVariable("BOT_TOKEN");

        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("❌ Ошибка: BOT_TOKEN не найден в .env");
            return;
        }

        BotClient = new TelegramBotClient(token);

        var receiverOptions = new ReceiverOptions
        {
            AllowedUpdates = Array.Empty<UpdateType>()
        };

        BotClient.StartReceiving(
            BotHandlers.HandleUpdateAsync,
            BotHandlers.HandleErrorAsync,
            receiverOptions
        );

        var me = await BotClient.GetMe();
        Console.WriteLine($"✅ Бот @{me.Username} запущен!");
    }
}