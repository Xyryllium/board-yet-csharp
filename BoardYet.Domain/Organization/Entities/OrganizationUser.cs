using UserEntity = BoardYet.Domain.User.Entities.User;

namespace BoardYet.Domain.Organization.Entities;

public class OrganizationUser
{
    public int UserId { get; set; }
    public int OrganizationId { get; set; }
    public string Role { get; set; } = "member";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public UserEntity User { get; set; } = null!;
    public Organization Organization { get; set; } = null!;
}