namespace CarpoolClub.Application.Common.Exceptions;
public class ValidationException : Exception
{
    public ValidationException()
        : base("One or more validation failures have occurred.")
    {
        Errors = new List<string>();
    }

    public ValidationException(string failure)
    {
        Errors= new List<string> { failure };
    }

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : this()
    {
        Errors = failures.Select(x => x.ErrorMessage).ToList();

    }

    public List<string> Errors { get; }
}
