using OrganizationEntity = BoardYet.Domain.Organization.Entities.Organization;
using BoardYet.Domain.Column.Entities;

namespace BoardYet.Domain.Board.Entities;

public class Board
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int OrganizationId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public OrganizationEntity Organization { get; set; } = null!;
    public ICollection<BoardColumn> Columns { get; set; } = new List<BoardColumn>();
}
