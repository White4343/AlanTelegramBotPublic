using Newtonsoft.Json;
using Telegram.Bot;
using Telegram.Bot.Polling;

namespace AlanTelegramBotV2.TelegramBot.BotHandlers;

public class RunHandler(ITelegramBotClient botClient, UpdateHandler updateHandler)
{
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var receiverOptions = new ReceiverOptions();

        botClient.StartReceiving(
            updateHandler.HandleUpdateAsync,
            HandleErrorAsync,
            receiverOptions,
            cancellationToken
        );

        Console.WriteLine("Bot started!");

        await Task.Delay(-1, cancellationToken);
    }

    private static async Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception,
        CancellationToken cancellationToken)
    {
        Console.WriteLine(JsonConvert.SerializeObject(exception));
    }
}