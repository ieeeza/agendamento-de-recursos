using authAPI.Exceptions;
using authAPI.Models;

namespace authAPI.Middleware
{
    public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next(httpContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ocorreu um erro!");

                if (httpContext.Response.HasStarted)
                {
                    logger.LogWarning("A resposta já foi iniciada, não é possível modificar o status code ou o conteúdo da resposta.");
                    throw;
                }

                await HandleExceptionAsync(httpContext, ex);
            }
        }

        public static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            int statusCode = ex switch
            {
                BaseException applicationException => applicationException.StatusCode,
                _ => StatusCodes.Status500InternalServerError
            };

            string message = statusCode == StatusCodes.Status500InternalServerError
                ? "Ocorreu um erro inesperado. Por favor, tente novamente mais tarde."
                : ex.Message;

            ServiceResponse<string> response = new()
            {
                Dados = null,
                Mensagem = message,
                Sucesso = false
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            return context.Response.WriteAsJsonAsync(response);
        }
    }
}
