using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;

namespace StarTraider.Bot;

public static class BotInitializer
{
    public static TelegramBotClient BotClient = null!;

    public static async Task StartAsync()
    {
        const string token = "8469531718:AAGXryC9WVH2G3MC5c-zdeerx2XN0Y9MwNI";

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