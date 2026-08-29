namespace authAPI.Exceptions
{
    public class UnauthorizedException(string message) : BaseException(message, 401)
    {
    }
}
