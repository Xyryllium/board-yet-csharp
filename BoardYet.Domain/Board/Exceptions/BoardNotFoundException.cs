namespace BoardYet.Domain.Board.Exceptions;

public class BoardNotFoundException: Exception
{
    public BoardNotFoundException()
        : base("Board not found") {}

    public BoardNotFoundException(int boardId)
        : base($"Board with ID {boardId} not found") { }

    public static BoardNotFoundException WithId(int boardId) 
        => new(boardId);
}