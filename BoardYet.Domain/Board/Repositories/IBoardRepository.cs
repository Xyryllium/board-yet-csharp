using BoardYet.Domain.Board.Entities;

namespace BoardYet.Domain.Board.Repositories;

public interface IBoardRepository
{
    Task<List<Board?>> GetByIdWithCardsAsync(int id);
    Task<List<Board?>> GetByIdAndOrganizationIdAsync(int id, int organizationId);
    Task<List<Board?>> GetByNameAndOrganizationIdAsync(string name, int organizationId);
    Task<Board?> GetByOrganizationIdAsync(int organizationId);
    Task<Board> CreateAsync(Board board);
    Task<Board> UpdateAsync(Board board);
}
