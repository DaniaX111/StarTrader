using StarTraider.Bot;
using StarTraider.Data;

namespace StarTraider;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("🚀 Запуск StarTraider...");

        // Инициализация БД
        Database.Initialize();

        // Инициализация и запуск бота
        await BotInitializer.StartAsync();

        Console.ReadLine();
    }
}