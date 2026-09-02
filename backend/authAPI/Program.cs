using AspNetCoreRateLimit;
using authAPI.AgendamentosDispositivosDiversos;
using authAPI.AgendamentosDispositivosDiversos.CriarAgendamentosDispositivosDiversos;
using authAPI.AgendamentosDispositivosDiversos.Interface;
using authAPI.AgendamentosDispositivosDiversos.Validadores;
using authAPI.AgendamentosNotebooks;
using authAPI.AgendamentosNotebooks.CriarAgendamentosNotebooks;
using authAPI.AgendamentosNotebooks.Interface;
using authAPI.AgendamentosNotebooks.Validadores;
using authAPI.AgendamentosNotebooksDesejado;
using authAPI.AgendamentosNotebooksDesejado.DomainServices;
using authAPI.AgendamentosNotebooksDesejado.Interface;
using authAPI.AgendamentosSala;
using authAPI.AgendamentosSala.CriarAgendamentosSala;
using authAPI.AgendamentosSala.CriarAgendamentosSala.DomainService;
using authAPI.AgendamentosSala.CriarAgendamentosSala.wrappers;
using authAPI.AgendamentosSala.Interface;
using authAPI.AgendamentosSalaDesejado;
using authAPI.AgendamentosSalaDesejado.DomainServices;
using authAPI.AgendamentosSalaDesejado.Interface;
using authAPI.Alertas;
using authAPI.Alertas.Interface;
using authAPI.CookiesAuth;
using authAPI.CookiesAuth.Interface;
using authAPI.DataContext;
using authAPI.DiasBloqueados;
using authAPI.DiasBloqueados.Interface;
using authAPI.DispositivosDiversos;
using authAPI.DispositivosDiversos.Interface;
using authAPI.Email;
using authAPI.FuncaoSala.DomainServices;
using authAPI.FuncaoSala.Interface;
using authAPI.FuncaoSala.Repositorys;
using authAPI.FuncaoSala.Services;
using authAPI.Funcionario;
using authAPI.Funcionario.Helpers;
using authAPI.Funcionario.Interface;
using authAPI.FuncionarioFuncoes;
using authAPI.FuncionarioFuncoes.DomainService;
using authAPI.FuncionarioFuncoes.Interface;
using authAPI.FuncionarioFuncoes.Validadores;
using authAPI.Funcoes;
using authAPI.Funcoes.DomainServices;
using authAPI.Funcoes.Interface;
using authAPI.Hangfire;
using authAPI.Hangfire.Interfaces;
using authAPI.Hangfire.Services;
using authAPI.Jwt;
using authAPI.Middleware;
using authAPI.Notebooks;
using authAPI.Notebooks.Interface;
using authAPI.Notebooks.Validadores;
using authAPI.RefreshToken;
using authAPI.RefreshToken.Interface;
using authAPI.Sala;
using authAPI.Sala.Interface;
using authAPI.Security;
using authAPI.Tokens;
using authAPI.Tokens.Interface;
using FluentValidation;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.HttpOverrides;
using System.Net;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddJwtConfiguration(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CurrentUserService>();

builder.Services.AddScoped<IAgendamentosInterface, AgendamentosService>();
builder.Services.AddScoped<IAgendamentosRepository, AgendamentosRepository>();

builder.Services.AddScoped<ICriarAgendamentoSalaInterface, CriarAgendamentoService>();
builder.Services.AddScoped<CriarAgendamentoServiceWrapper>();
builder.Services.AddScoped<VerificarCriarAgendamentoFuncao>();

builder.Services.AddScoped<IAgendamentosSalaDesejadoInterface, AgendamentosSalaDesejadoService>();
builder.Services.AddScoped<IAgendamentosSalaDesejadoRepositoryInterface, AgendamentosSalaDesejadoRepository>();
builder.Services.AddScoped<CriarAgendamentoDesejadoVerificacoes>();

builder.Services.AddScoped<IFuncionarioInterface, FuncionarioService>();
builder.Services.AddScoped<IFuncionarioRepositoryInterface, FuncionarioRepository>();

builder.Services.AddScoped<ISalaInterface, SalaService>();
builder.Services.AddScoped<ISalaRepository, SalaRepository>();

builder.Services.AddScoped<INotebooksInterface, NotebooksService>();
builder.Services.AddScoped<INotebooksRepository, NotebooksRepository>();
builder.Services.AddScoped<NotebooksValidador>();

builder.Services.AddScoped<IAgendamentosNotebooksInterface, AgendamentosNotebooksService>();
builder.Services.AddScoped<IAgendamentosNotebooksRepository, AgendamentosNotebooksRepository>();
builder.Services.AddScoped<AgendamentoNotebookValidador>();

builder.Services.AddScoped<ICriarAgendamentosNotebooksInterface, CriarAgendamentosNotebooksService>();

builder.Services.AddScoped<IAgendamentosDispositivosDiversosInterface, AgendamentosDispositivosDiversosService>();
builder.Services.AddScoped<IAgendamentosDispositivosDiversosRepository, AgendamentosDispositivosDiversosRepository>();
builder.Services.AddScoped<AgendamentoDispositivoDiversoValidador>();
builder.Services.AddScoped<ICriarAgendamentosDispositivosDiversosInterface, CriarAgendamentosDispositivosDiversosService>();

builder.Services.AddScoped<IAgendamentosNotebooksDesejadoInterface, AgendamentosNotebooksDesejadoService>();
builder.Services.AddScoped<IAgendamentosNotebooksDesejadoRepositoryInterface, AgendamentosNotebooksDesejadoRepository>();
builder.Services.AddScoped<CriarAgendamentoNotebooksDesejadoVerificacao>();

builder.Services.AddScoped<IAlertasInterface, AlertasService>();
builder.Services.AddScoped<IAlertasRepository, AlertasRepository>();

builder.Services.AddScoped<IDiasBloqueadosInterface, DiasBloqueadosService>();
builder.Services.AddScoped<IDiasBloqueadosRepository, DiasBloqueadosRepository>();

builder.Services.AddScoped<IRefreshTokenInterface, RefreshTokenService>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

builder.Services.AddScoped<IFuncoesServiceInterface, FuncoesService>();
builder.Services.AddScoped<IFuncoesRepositoryInterface, FuncoesRepository>();
builder.Services.AddScoped<CriarFuncaoVerificação>();

builder.Services.AddScoped<IFuncionarioFuncoesInterface, FuncionarioFuncoesService>();
builder.Services.AddScoped<IFuncionarioFuncoesRepositoryInterface, FuncionarioFuncoesRepository>();
builder.Services.AddScoped<ValidarEntradasAtribuirFuncao>();
builder.Services.AddScoped<VerificarAtribuirFuncaoFuncionario>();

builder.Services.AddScoped<IFuncionarioFuncaoSalaPermissaoInterface, FuncionarioFuncaoSalaPermissaoService>();
builder.Services.AddScoped<IFuncionarioFuncaoSalaPermissaoRepositoryInterface, FuncionarioFuncaoSalaPermissaoRepository>();
builder.Services.AddScoped<VerificarCriarFuncionarioFuncaoSalaPermissao>();

builder.Services.AddScoped<IFuncionarioFuncaoSalaPermitidaRepositoryInterface, FuncionarioFuncaoSalaPermitidaRepository>();

builder.Services.AddScoped<IDispositivosDiversosInterface, DispositivosDiversosService>();
builder.Services.AddScoped<IDispositivosDiversosRepositoryInterface, DispositivosDiversosRepository>();

builder.Services.AddScoped<IHangfireWatchDogInterface, HangfireWatchDogService>();

builder.Services.AddScoped<ICookiesAuthInterface, CookiesAuthService>();

builder.Services.AddScoped<ITokensRepositoryInterface, TokensRepository>();

builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<HangfireEmailService>();
builder.Services.AddScoped<TokenHelpers>();
builder.Services.AddSingleton<JwtService>();

builder.Services.AddValidatorsFromAssemblyContaining<AgendamentosSalaDesejadoModel>();

// Database context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Hangfire configuration
builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new SqlServerStorageOptions { SchemaName = "Hangfire" }
    )
);

builder.Services.AddHangfireServer();

builder.Services.AddCors(options =>
{
    options.AddPolicy("cors", policy =>
    {
        string[] allowedOrigins = builder.Configuration
            .GetSection("Application:CorsAllowedOrigins")
            .Get<string[]>() ?? [];

        if (allowedOrigins.Length == 0)
            throw new InvalidOperationException("Configure at least one origin in Application:CorsAllowedOrigins.");

        policy.WithOrigins(allowedOrigins)
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

// Rate Limiting configuration
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddInMemoryRateLimiting();

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardLimit = 1;

    string[] knownProxies = builder.Configuration
        .GetSection("Application:KnownProxies")
        .Get<string[]>() ?? [];

    foreach (string proxy in knownProxies)
    {
        if (IPAddress.TryParse(proxy, out IPAddress? address))
            options.KnownProxies.Add(address);
    }
});

var app = builder.Build();

HangfireJobsConfig.RegisterRecurringJobs(app.Services);

app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = [new HangfireAuthService.HangfireAuthorizationFilter()]
    });
}

app.UseMiddleware<ExceptionMiddleware>();

app.Use(async (context, next) =>
{
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    await next();
});

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseRouting();

app.UseCors("cors");
app.UseMiddleware<CsrfOriginMiddleware>();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/hangfire"),
    appBuilder => appBuilder.UseIpRateLimiting()
);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("index.html");

await app.RunAsync();
