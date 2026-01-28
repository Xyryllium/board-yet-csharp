

using BoardYet.Domain.Card.Entities;
using BoardYet.Domain.Card.Repositories;
using BoardYet.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BoardYet.Infrastructure.Persistence.Repositories;

public class CardRepository : ICardRepository
{
    private readonly ApplicationDbContext _context;

    public CardRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Card?> GetByIdAsync(int id)
    {
        return await _context.Cards.FindAsync(id);
    }

    public async Task<Card?> GetByIdInOrganizationAsync(int cardId, int organizationId)
    {
        return await _context.Cards
            .Where(c => c.Id == cardId)
            .Where(c => c.Column.Board.OrganizationId == organizationId)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Card>> GetByColumnIdAsync(int columnId, int organizationId)
    {
        return await _context.Cards
            .Where(c => c.ColumnId == columnId)
            .Where(c => c.Column.Board.OrganizationId == organizationId)
            .ToListAsync();
    }

    public async Task<Card> CreateAsync(Card card)
    {
        _context.Cards.Add(card);
        await _context.SaveChangesAsync();
        return card;
    }

    public async Task<Card> UpdateAsync(Card card)
    {
        _context.Cards.Update(card);
        await _context.SaveChangesAsync();
        return card;
    }

    public async Task<bool> DeleteByIdAsync(int id)
    {
        var card = await _context.Cards.FindAsync(id);
        if (card == null)
        {
            return false;
        }
        _context.Cards.Remove(card);
        await _context.SaveChangesAsync();
        return true;
    }
}

