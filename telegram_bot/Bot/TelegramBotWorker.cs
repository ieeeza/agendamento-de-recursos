using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace telegram_bot.Bot;

public class TelegramBotWorker(
    TelegramBotClient botClient,
    IServiceScopeFactory scopeFactory,
    ILogger<TelegramBotWorker> logger
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var me = await botClient.GetMe(stoppingToken);

        logger.LogInformation("Bot @{Username} está rodando", me.Username);

        botClient.OnMessage += OnMessage;
        botClient.OnUpdate += OnUpdate;
        botClient.OnError += OnError;

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task OnMessage(Message mensagem, UpdateType tipo)
    {
        using var scope = scopeFactory.CreateScope();

        var router = scope.ServiceProvider.GetRequiredService<TelegramRouter>();

        await router.RotearMensagem(mensagem);
    }

    private async Task OnUpdate(Update update)
    {
        using var scope = scopeFactory.CreateScope();

        var router = scope.ServiceProvider.GetRequiredService<TelegramRouter>();

        await router.RotearUpdate(update);
    }

    private Task OnError(Exception exception, HandleErrorSource source)
    {
        logger.LogError(exception, "Erro no bot. Origem: {Source}", source);

        return Task.CompletedTask;
    }
}