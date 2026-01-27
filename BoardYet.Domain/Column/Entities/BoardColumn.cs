using BoardEntity = BoardYet.Domain.Board.Entities.Board;
using CardEntity = BoardYet.Domain.Card.Entities.Card;

namespace BoardYet.Domain.Column.Entities;

public class BoardColumn
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int BoardId { get; set; }
    public int Order { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public BoardEntity Board { get; set; } = null!;
    public ICollection<CardEntity> Cards { get; set; } = new List<CardEntity>();
}
