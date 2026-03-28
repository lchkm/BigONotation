namespace BigONotation.Domain.Entities.User;

public class User
{
    public Guid Id { get; set; }
    public int IdentityId { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
}