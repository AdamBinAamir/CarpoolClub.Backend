namespace CarpoolClub.Domain.Entities;
public class Setting : AuditableEntity
{
    public Guid UserId { get; set; }
    public int TextSize { get; set; }
    public string TextColor { get; set; }
    public string PrimaryColor { get; set; }
    public string SecondaryColor { get; set; }
    public User User { get; set; }
}