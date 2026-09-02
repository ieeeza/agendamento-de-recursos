using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using System.Collections.Concurrent;

namespace telegram_bot.Bot;

public class TelegramBotWorker(
    TelegramBotClient botClient,
    IServiceScopeFactory scopeFactory,
    ILogger<TelegramBotWorker> logger
) : BackgroundService
{
    private readonly ConcurrentDictionary<long, SemaphoreSlim> chatLocks = new();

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
        if (mensagem.Chat.Type != ChatType.Private)
        {
            await botClient.SendMessage(mensagem.Chat.Id, "Por segurança, use este bot somente em uma conversa privada.");
            return;
        }

        await ProcessarSequencialmente(mensagem.Chat.Id, async () =>
        {
            using IServiceScope scope = scopeFactory.CreateScope();
            TelegramRouter router = scope.ServiceProvider.GetRequiredService<TelegramRouter>();
            await router.RotearMensagem(mensagem);
        });
    }

    private async Task OnUpdate(Update update)
    {
        Message? callbackMessage = update.CallbackQuery?.Message;
        if (callbackMessage is null || callbackMessage.Chat.Type != ChatType.Private)
            return;

        await ProcessarSequencialmente(callbackMessage.Chat.Id, async () =>
        {
            using IServiceScope scope = scopeFactory.CreateScope();
            TelegramRouter router = scope.ServiceProvider.GetRequiredService<TelegramRouter>();
            await router.RotearUpdate(update);
        });
    }

    private Task OnError(Exception exception, HandleErrorSource source)
    {
        logger.LogError(exception, "Erro no bot. Origem: {Source}", source);

        return Task.CompletedTask;
    }

    private async Task ProcessarSequencialmente(long chatId, Func<Task> action)
    {
        SemaphoreSlim chatLock = chatLocks.GetOrAdd(chatId, _ => new SemaphoreSlim(1, 1));
        await chatLock.WaitAsync();
        try
        {
            await action();
        }
        finally
        {
            chatLock.Release();
        }
    }
}
