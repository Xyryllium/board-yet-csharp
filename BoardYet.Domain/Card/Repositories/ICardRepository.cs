using CardEntity = BoardYet.Domain.Card.Entities.Card;

namespace BoardYet.Domain.Card.Repositories;

public interface ICardRepository
{
    Task<CardEntity?> GetByIdAsync(int id);
    Task<List<CardEntity?>> GetByColumnIdAsync(int columnId, int organizationId);
    Task<CardEntity> CreateAsync(CardEntity card);
    Task<CardEntity> UpdateAsync(CardEntity card);
    Task<bool> DeleteByIdAsync(int id);
    Task<bool> ColumnExistsInOrganizationAsync(int columnId, int organizationId);
}
