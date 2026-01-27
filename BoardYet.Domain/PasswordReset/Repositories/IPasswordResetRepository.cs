using PasswordResetEntity = BoardYet.Domain.PasswordReset.Entities.PasswordReset;

namespace BoardYet.Domain.PasswordReset.Repositories;

public interface IPasswordResetRepository
{
    Task CreateOrUpdateAsync(string email, string token);
    Task<PasswordResetEntity?> GetByEmailAsync(string email);
    Task DeleteByEmailAsync(string email);
}
