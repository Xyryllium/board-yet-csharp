using BoardYet.Domain.Column.Entities;

namespace BoardYet.Domain.Card.Entities;

public class Card
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int ColumnId { get; set; }
    public int Order { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public BoardColumn Column { get; set; } = null!;
}
