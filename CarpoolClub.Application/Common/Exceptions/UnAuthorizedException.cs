namespace CarpoolClub.Application.Common.Exceptions;
public class UnAuthorizedException : ApplicationException
{
    public UnAuthorizedException(string message) : base(message)
    {

    }
}
