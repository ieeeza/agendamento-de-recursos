using authAPI.CookiesAuth.Interface;

namespace authAPI.CookiesAuth
{
    public class CookiesAuthService(
        IHttpContextAccessor httpContextAccessor,
        IHostEnvironment hostEnvironment,
        IConfiguration configuration
        ) : ICookiesAuthInterface
    {
        private const string AccessTokenCookieName = "accessToken";
        private const string RefreshTokenCookieName = "refreshToken";
        private const string AutoLoginCookieName = "autoLogin";
        private const string LoginChallengeCookieName = "loginChallenge";
        private const string LoginChallengeRememberCookieName = "loginChallengeRemember";
        private const int LoginChallengeExpireMinutes = 10;

        public void AdicionarCookiesAutenticacao(string accessToken, string refreshToken, bool manterConectado = false)
        {
            HttpResponse response = httpContextAccessor.HttpContext?.Response
                ?? throw new InvalidOperationException("HttpContext não encontrado.");

            int accessTokenExpireMinutes = configuration.GetValue("Jwt:ExpireMinutes", 10);
            int refreshTokenExpireDays = configuration.GetValue("Jwt:RefreshTokenExpireDays", 7);
            DateTimeOffset? accessTokenExpires = manterConectado
                ? DateTimeOffset.UtcNow.AddMinutes(accessTokenExpireMinutes)
                : null;
            DateTimeOffset? autoLoginExpires = manterConectado
                ? DateTimeOffset.UtcNow.AddDays(refreshTokenExpireDays)
                : null;

            response.Cookies.Append(
                AccessTokenCookieName,
                accessToken,
                CriarCookieOptions(accessTokenExpires)
            );

            response.Cookies.Append(
                RefreshTokenCookieName,
                refreshToken,
                CriarCookieOptions(autoLoginExpires)
            );

            if (manterConectado)
                response.Cookies.Append(AutoLoginCookieName, "true", CriarAutoLoginCookieOptions(autoLoginExpires));
            else
                RemoverCookieAutoLogin(response);

            RemoverCookieDesafioLogin();
        }

        public void AdicionarCookieDesafioLogin(string loginChallengeToken, bool manterConectado)
        {
            HttpResponse response = httpContextAccessor.HttpContext?.Response
                ?? throw new InvalidOperationException("HttpContext não encontrado.");

            CookieOptions authCookieOptions = CriarCookieOptions();
            DateTimeOffset expires = DateTimeOffset.UtcNow.AddMinutes(LoginChallengeExpireMinutes);

            response.Cookies.Delete(AccessTokenCookieName, authCookieOptions);
            response.Cookies.Delete(RefreshTokenCookieName, authCookieOptions);
            RemoverCookieAutoLogin(response);

            response.Cookies.Append(
                LoginChallengeCookieName,
                loginChallengeToken,
                CriarCookieOptions(expires)
            );

            response.Cookies.Append(
                LoginChallengeRememberCookieName,
                manterConectado ? "true" : "false",
                CriarCookieOptions(expires)
            );
        }

        public void RemoverCookieDesafioLogin()
        {
            HttpResponse response = httpContextAccessor.HttpContext?.Response
                ?? throw new InvalidOperationException("HttpContext não encontrado.");

            CookieOptions cookieOptions = CriarCookieOptions();

            response.Cookies.Delete(LoginChallengeCookieName, cookieOptions);
            response.Cookies.Delete(LoginChallengeRememberCookieName, cookieOptions);
        }

        public void RemoverCookiesAutenticacao()
        {
            HttpResponse response = httpContextAccessor.HttpContext?.Response
                ?? throw new InvalidOperationException("HttpContext não encontrado.");

            CookieOptions cookieOptions = CriarCookieOptions();

            response.Cookies.Delete(AccessTokenCookieName, cookieOptions);
            response.Cookies.Delete(RefreshTokenCookieName, cookieOptions);
            RemoverCookieAutoLogin(response);
            response.Cookies.Delete(LoginChallengeCookieName, cookieOptions);
            response.Cookies.Delete(LoginChallengeRememberCookieName, cookieOptions);
        }

        private CookieOptions CriarCookieOptions(DateTimeOffset? expires = null, bool httpOnly = true)
        {
            return new CookieOptions
            {
                HttpOnly = httpOnly,
                Secure = !hostEnvironment.IsDevelopment(),
                SameSite = SameSiteMode.Lax,
                Expires = expires,
                Path = "/"
            };
        }

        private CookieOptions CriarAutoLoginCookieOptions(DateTimeOffset? expires = null)
        {
            CookieOptions options = CriarCookieOptions(expires, httpOnly: false);
            string? sharedDomain = ObterDominioCompartilhadoAutoLogin();

            if (!string.IsNullOrWhiteSpace(sharedDomain))
                options.Domain = sharedDomain;

            return options;
        }

        private void RemoverCookieAutoLogin(HttpResponse response)
        {
            response.Cookies.Delete(AutoLoginCookieName, CriarCookieOptions(httpOnly: false));

            CookieOptions sharedCookieOptions = CriarAutoLoginCookieOptions();

            if (!string.IsNullOrWhiteSpace(sharedCookieOptions.Domain))
                response.Cookies.Delete(AutoLoginCookieName, sharedCookieOptions);
        }

        private string? ObterDominioCompartilhadoAutoLogin()
        {
            string? configuredDomain = configuration["Cookies:AutoLoginDomain"];

            if (!string.IsNullOrWhiteSpace(configuredDomain))
                return configuredDomain;

            return null;
        }
    }
}

