namespace CarpoolClub.API.Models;

public class ApiError
{
    public string Error { get; set; }

    public List<string> ValidationErrors { get; set; }

    public ApiError(List<string> ValidationErrors)
    {
        this.ValidationErrors = ValidationErrors;
    }

    public ApiError(string Error)
    {
        this.Error = Error;
    }


}
