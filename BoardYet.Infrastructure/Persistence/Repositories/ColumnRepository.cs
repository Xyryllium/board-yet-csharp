using BoardYet.Domain.Column.Entities;
using BoardYet.Domain.Column.Repositories;
using BoardYet.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BoardYet.Infrastructure.Persistence.Repositories;

public class ColumnRepository : IColumnRepository
{
    private readonly ApplicationDbContext _context;

    public ColumnRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BoardColumn?> GetByIdAsync(int id, int organizationId)
    {
        return await _context.BoardColumns
            .Where(c => c.Id == id && c.Board.OrganizationId == organizationId)
            .FirstOrDefaultAsync();
    }

    public async Task<List<BoardColumn>> GetByBoardIdAsync(int boardId, int organizationId)
    {
        return await _context.BoardColumns
            .Where(c => c.BoardId == boardId && c.Board.OrganizationId == organizationId)
            .OrderBy(c => c.Order)
            .ToListAsync();
    }

    public async Task<int> GetMaxOrderAsync(int boardId, int organizationId)
    {
        return await _context.BoardColumns
            .Where(c => c.BoardId == boardId && c.Board.OrganizationId == organizationId)
            .MaxAsync(c => (int?)c.Order) ?? 0;
    }

    public async Task<BoardColumn> CreateAsync(BoardColumn column)
    {
        _context.BoardColumns.Add(column);
        await _context.SaveChangesAsync();
        return column;
    }

    public async Task<List<BoardColumn>> CreateBulkAsync(List<BoardColumn> columns)
    {
        _context.BoardColumns.AddRange(columns);
        await _context.SaveChangesAsync();
        return columns;
    }

    public async Task<BoardColumn> UpdateAsync(BoardColumn column, int organizationId)
    {
        _context.BoardColumns.Update(column);
        await _context.SaveChangesAsync();
        return column;
    }

    public async Task ReorderBulkAsync(List<BoardColumn> columns, int organizationId)
    {
        _context.BoardColumns.UpdateRange(columns);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(BoardColumn column)
    {
        _context.BoardColumns.Remove(column);
        await _context.SaveChangesAsync();
    }
}
