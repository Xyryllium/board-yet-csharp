using BoardYet.Domain.Column.Entities;

namespace BoardYet.Domain.Column.Repositories;

public interface IColumnRepository
{
    Task<BoardColumn?> GetByIdAsync(int id, int organizationId);
    Task<List<BoardColumn>> GetByBoardIdAsync(int boardId, int organizationId);
    Task<int> GetMaxOrderAsync(int boardId, int organizationId);
    Task<BoardColumn> CreateAsync(BoardColumn column);
    Task<List<BoardColumn>> CreateBulkAsync(List<BoardColumn> columns);
    Task<BoardColumn> UpdateAsync(BoardColumn column, int organizationId);
    Task ReorderBulkAsync(List<BoardColumn> columns, int organizationId);
    Task DeleteAsync(BoardColumn column);
    Task<bool> BoardExistsInOrganizationAsync(int boardId, int organizationId);
}
