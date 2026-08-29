using authAPI.Models;

namespace authAPI.Middleware
{
    public class CsrfOriginMiddleware
    {
        private readonly RequestDelegate next;
        private readonly HashSet<string> allowedOrigins;

        private static readonly HashSet<string> UnsafeMethods = new(StringComparer.OrdinalIgnoreCase)
        {
            HttpMethods.Post,
            HttpMethods.Put,
            HttpMethods.Patch,
            HttpMethods.Delete
        };

        public CsrfOriginMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            this.next = next;
            allowedOrigins = configuration
                .GetSection("Application:CorsAllowedOrigins")
                .Get<string[]>()?
                .Select(origin => origin.TrimEnd('/'))
                .Where(origin => !string.IsNullOrWhiteSpace(origin))
                .ToHashSet(StringComparer.OrdinalIgnoreCase) ?? [];
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!PrecisaValidarOrigem(context))
            {
                await next(context);
                return;
            }

            bool possuiCabecalhoOrigem = context.Request.Headers.ContainsKey("Origin")
                || context.Request.Headers.ContainsKey("Referer");
            string? origem = ObterOrigemDaRequisicao(context.Request);

            if (possuiCabecalhoOrigem && (origem is null || !allowedOrigins.Contains(origem)))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new ServiceResponse<string>
                {
                    Dados = null,
                    Mensagem = "Origem da requisição não autorizada.",
                    Sucesso = false
                });
                return;
            }

            await next(context);
        }

        private static bool PrecisaValidarOrigem(HttpContext context)
        {
            return context.Request.Path.StartsWithSegments("/api")
                && UnsafeMethods.Contains(context.Request.Method);
        }

        private static string? ObterOrigemDaRequisicao(HttpRequest request)
        {
            string? origin = request.Headers.Origin.FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(origin))
            {
                return NormalizarOrigem(origin);
            }

            string? referer = request.Headers.Referer.FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(referer))
            {
                return NormalizarOrigem(referer);
            }

            return null;
        }

        private static string? NormalizarOrigem(string valor)
        {
            if (!Uri.TryCreate(valor, UriKind.Absolute, out Uri? uri))
            {
                return null;
            }

            return uri.GetLeftPart(UriPartial.Authority).TrimEnd('/');
        }
    }
}
