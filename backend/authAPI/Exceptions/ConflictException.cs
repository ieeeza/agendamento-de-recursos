namespace authAPI.Exceptions
{
    public class ConflictException(string message) : BaseException(message, 409)
    {
    }
}
