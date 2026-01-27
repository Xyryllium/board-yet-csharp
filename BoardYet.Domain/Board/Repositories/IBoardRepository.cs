using BoardEntity = BoardYet.Domain.Board.Entities.Board;

namespace BoardYet.Domain.Board.Repositories;

public interface IBoardRepository
{
    Task<BoardEntity?> GetByIdWithCardsAsync(int id, int organizationId);
    Task<List<BoardEntity>> GetByIdAndOrganizationIdAsync(int id, int organizationId);
    Task<List<BoardEntity>> GetByNameAndOrganizationIdAsync(string name, int organizationId);
    Task<BoardEntity?> GetByOrganizationIdAsync(int organizationId);
    Task<BoardEntity> CreateAsync(BoardEntity board);
    Task<BoardEntity> UpdateAsync(BoardEntity board);
}
