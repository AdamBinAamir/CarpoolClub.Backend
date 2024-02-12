namespace CarpoolClub.Application.Common.Interfaces;
public interface IEmailSender
{
    Task SendAsync(List<string> recepients, string subject, string body, bool isHtml = true);
}
