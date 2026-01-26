using BoardYet.Domain.Card.Entities;

namespace BoardYet.Domain.Card.Repositories;

public interface ICardRepository
{
    Task<Card?> GetByIdAsync(int id);
    Task<List<Card?>> GetByColumnIdAsync(int columnId, int organizationId);
    Task<Card> CreateAsync(Card card);
    Task<Card> UpdateAsync(Card card);
    Task<bool> DeleteByIdAsync(int id);
    Task<bool> ColumnExistsInOrganizationAsync(int columnId, int organizationId);
}
