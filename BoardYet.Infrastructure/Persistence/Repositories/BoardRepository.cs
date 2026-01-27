using BoardYet.Domain.Board.Entities;
using BoardYet.Domain.Board.Repositories;
using BoardYet.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BoardYet.Infrastructure.Persistence.Repositories;

public class  BoardRepository : IBoardRepository
{
    private readonly ApplicationDbContext _context;

    public BoardRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Board?> GetByIdWithCardsAsync(int id, int organizationId)
    {
        return await _context.Boards
            .Where(b => b.Id == id && b.OrganizationId == organizationId)
            .Include(b => b.Columns.OrderBy(c => c.Order))
                .ThenInclude(c => c.Cards.OrderBy(card => card.Order))
            .FirstOrDefaultAsync();
    }

    public async Task<List<Board>> GetByIdAndOrganizationIdAsync(int id, int organizationId)
    {
        return await _context.Boards
            .Where(b => b.Id == id && b.OrganizationId == organizationId)
            .ToListAsync();
    }

    public async Task<List<Board>> GetByNameAndOrganizationIdAsync(string name, int organizationId)
    {
        return await _context.Boards
            .Where(b => b.Name == name && b.OrganizationId == organizationId)
            .ToListAsync();
    }

    public async Task<Board?> GetByOrganizationIdAsync(int organizationId)
    {
        return await _context.Boards
            .FirstOrDefaultAsync(b => b.OrganizationId == organizationId);
    }

    public async Task<Board> CreateAsync(Board board)
    {
        _context.Boards.Add(board);
        await _context.SaveChangesAsync();

        return board;
    }

    public async Task<Board> UpdateAsync(Board board)
    {
        _context.Boards.Update(board);
        await _context.SaveChangesAsync();
        return board;
    }
}