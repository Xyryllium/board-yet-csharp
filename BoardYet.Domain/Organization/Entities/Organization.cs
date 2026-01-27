using BoardEntity = BoardYet.Domain.Board.Entities.Board;
using UserEntity = BoardYet.Domain.User.Entities.User;

namespace BoardYet.Domain.Organization.Entities;

public class Organization
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Subdomain { get; set; }
    public int OwnerId { get; set; }
    public Dictionary<string, object>? Settings { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public UserEntity Owner { get; set; } = null!;
    public ICollection<OrganizationUser> OrganizationUsers { get; set; } = new List<OrganizationUser>();
    public ICollection<BoardEntity> Boards { get; set; } = new List<BoardEntity>();
}

