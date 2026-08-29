namespace authAPI.CookiesAuth.Interface
{
    public interface ICookiesAuthInterface
    {
        void AdicionarCookiesAutenticacao(string accessToken, string refreshToken, bool manterConectado = false);
        void AdicionarCookieDesafioLogin(string loginChallengeToken, bool manterConectado);
        void RemoverCookieDesafioLogin();
        void RemoverCookiesAutenticacao();
    }
}
