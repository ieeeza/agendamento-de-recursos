using System.Net.Http.Json;
using System.Text.Json;
using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Services
{
    public class ApiService(HttpClient httpClient) : IApiServiceInterface
    {
        public async Task<ServiceResponse<TResponse>> PostAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            string? authCookieHeader = null,
            CancellationToken cancellationToken = default
        )
        {
            using HttpRequestMessage request = new(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(body)
            };

            return await EnviarAsync<TResponse>(
                request,
                authCookieHeader,
                cancellationToken
            );
        }

        public async Task<ServiceResponse<TResponse>> PostAsync<TResponse>(
            string url,
            string? authCookieHeader = null,
            CancellationToken cancellationToken = default
        )
        {
            using HttpRequestMessage request = new(HttpMethod.Post, url);

            return await EnviarAsync<TResponse>(
                request,
                authCookieHeader,
                cancellationToken
            );
        }

        public async Task<ServiceResponse<TResponse>> GetAsync<TResponse>(
            string url,
            string? authCookieHeader = null,
            CancellationToken cancellationToken = default
        )
        {
            using HttpRequestMessage request = new(HttpMethod.Get, url);

            return await EnviarAsync<TResponse>(
                request,
                authCookieHeader,
                cancellationToken
            );
        }

        public async Task<ServiceResponse<T>?> LerServiceResponse<T>(
            HttpResponseMessage response,
            CancellationToken cancellationToken
        )
        {
            try
            {
                return await response.Content.ReadFromJsonAsync<ServiceResponse<T>>(
                    cancellationToken: cancellationToken
                );
            }
            catch (JsonException)
            {
                return null;
            }
            catch
            {
                return null;
            }
        }

        private async Task<ServiceResponse<TResponse>> EnviarAsync<TResponse>(
            HttpRequestMessage request,
            string? authCookieHeader,
            CancellationToken cancellationToken
        )
        {
            try
            {
                AdicionarCookies(request, authCookieHeader);

                HttpResponseMessage response = await httpClient.SendAsync(
                    request,
                    cancellationToken
                );

                string responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
                ServiceResponse<TResponse>? resultado = LerServiceResponse<TResponse>(responseBody);

                string? cookiesAtualizados = ExtrairAuthCookieHeader(response);

                if (resultado is not null)
                {
                    resultado.StatusCode = (int)response.StatusCode;
                    resultado.AuthCookieHeader = cookiesAtualizados;

                    return resultado;
                }

                return new ServiceResponse<TResponse>
                {
                    Mensagem = string.IsNullOrWhiteSpace(responseBody)
                        ? $"A API retornou uma resposta inválida. Código: {(int)response.StatusCode}."
                        : $"A API retornou uma resposta inválida. Código: {(int)response.StatusCode}. Corpo: {responseBody}",
                    Sucesso = false,
                    StatusCode = (int)response.StatusCode,
                    AuthCookieHeader = cookiesAtualizados
                };
            }
            catch (HttpRequestException)
            {
                return new ServiceResponse<TResponse>
                {
                    Sucesso = false,
                    Mensagem = "Não foi possível conectar com a API."
                };
            }
            catch (TaskCanceledException)
            {
                return new ServiceResponse<TResponse>
                {
                    Sucesso = false,
                    Mensagem = "A solicitação demorou demais para responder."
                };
            }
        }

        private static ServiceResponse<TResponse>? LerServiceResponse<TResponse>(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return null;

            try
            {
                return JsonSerializer.Deserialize<ServiceResponse<TResponse>>(
                    responseBody,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private static void AdicionarCookies(
            HttpRequestMessage request,
            string? authCookieHeader
        )
        {
            if (string.IsNullOrWhiteSpace(authCookieHeader))
                return;

            request.Headers.TryAddWithoutValidation("Cookie", authCookieHeader);
        }

        private static string? ExtrairAuthCookieHeader(HttpResponseMessage response)
        {
            if (!response.Headers.TryGetValues("Set-Cookie", out IEnumerable<string>? setCookieHeaders))
                return null;

            Dictionary<string, string> cookies = new(StringComparer.OrdinalIgnoreCase);

            foreach (string setCookieHeader in setCookieHeaders)
            {
                string cookie = setCookieHeader.Split(';', 2)[0].Trim();
                int separatorIndex = cookie.IndexOf('=');

                if (separatorIndex <= 0)
                    continue;

                string nome = cookie[..separatorIndex].Trim();
                string valor = cookie[(separatorIndex + 1)..].Trim();

                if (string.IsNullOrWhiteSpace(valor))
                {
                    cookies.Remove(nome);
                    continue;
                }

                if (string.Equals(nome, "accessToken", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(nome, "refreshToken", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(nome, "loginChallenge", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(nome, "loginChallengeRemember", StringComparison.OrdinalIgnoreCase))
                {
                    cookies[nome] = valor;
                }
            }

            if (cookies.Count == 0)
                return null;

            List<string> cookieParts = [];

            if (cookies.TryGetValue("accessToken", out string? accessToken))
                cookieParts.Add($"accessToken={accessToken}");

            if (cookies.TryGetValue("refreshToken", out string? refreshToken))
                cookieParts.Add($"refreshToken={refreshToken}");

            if (cookies.TryGetValue("loginChallenge", out string? loginChallenge))
                cookieParts.Add($"loginChallenge={loginChallenge}");

            if (cookies.TryGetValue("loginChallengeRemember", out string? loginChallengeRemember))
                cookieParts.Add($"loginChallengeRemember={loginChallengeRemember}");

            return string.Join("; ", cookieParts);
        }
    }
}
