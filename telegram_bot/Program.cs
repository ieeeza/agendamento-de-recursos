using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Telegram.Bot;
using telegram_bot.Bot;
using telegram_bot.Commands;
using telegram_bot.Helpers;
using telegram_bot.Interface;
using telegram_bot.Services;
using telegram_bot.Services.AgendamentosNotebooks;
using telegram_bot.Services.AgendamentosSala;
using telegram_bot.Services.Notebooks;
using telegram_bot.Services.RefreshToken;
using telegram_bot.Services.Sala;
using telegram_bot.Validacoes.AgendamentosSalaValidacao;
using telegram_bot.Validacoes.DomainServicesValidation;
using telegram_bot.Wrappers;

var builder = Host.CreateApplicationBuilder(args);

string botToken = builder.Configuration["Telegram:BotToken"]
    ?? throw new InvalidOperationException("Token do Telegram não configurado.");

builder.Services.AddSingleton(new TelegramBotClient(botToken));

builder.Services.AddHttpClient<IApiServiceInterface, ApiService>(client =>
{
    string baseUrl = builder.Configuration["AgendamentosApi:BaseUrl"]
        ?? throw new InvalidOperationException("BaseUrl da API não configurada.");

    client.BaseAddress = new Uri(baseUrl);
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    UseCookies = false
});

builder.Services.AddSingleton<ITelegramContextoServiceInterface, TelegramContextoService>();

builder.Services.AddScoped<AutenticarService>();
builder.Services.AddScoped<IFuncionarioServiceInterface, FuncionarioService>();
builder.Services.AddScoped<RefreshTokenService>();

builder.Services.AddScoped<IAgendamentosSalaInterface, AgendamentosSalaService>();
builder.Services.AddScoped<ResetContextoAgendamentosSala>();

builder.Services.AddScoped<ValidarEntradasAgendamentosWrapper>();

builder.Services.AddScoped<IAgendamentosNotebooksServiceInterface, AgendamentosNotebooksService>();
builder.Services.AddScoped<ResetContextoAgendamentosNotebooks>();

builder.Services.AddScoped<INotebooksInterface, NotebooksService>();

builder.Services.AddScoped<ISalaServiceInterface, SalaService>();

builder.Services.AddScoped<ITelegramMensagemServiceInterface, TelegramMensagemService>();
builder.Services.AddScoped<IAuthApiServiceInterface, AuthApiService>();
builder.Services.AddScoped<IHealthCheckInterface, HealthCheckService>();

builder.Services.AddScoped<TelegramRouter>();

builder.Services.AddScoped<CommandsWrapper>();
builder.Services.AddScoped<StartCommand>();
builder.Services.AddScoped<AutenticarCommand>();
builder.Services.AddScoped<MeusAgendamentosCommand>();
builder.Services.AddScoped<AgendarSalaCommand>();
builder.Services.AddScoped<AgendarNotebookCommand>();

builder.Services.AddScoped<ValidateUserIsAutenticated>();

builder.Services.AddHostedService<TelegramBotWorker>();

builder.Services.AddValidatorsFromAssemblyContaining<ValidarEntradasDataAgendamentosSala>();

var app = builder.Build();

await app.RunAsync();
